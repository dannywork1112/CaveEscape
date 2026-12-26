using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Rendering;
using Unity.Transforms;
using EcsEntity = Unity.Entities.Entity;

namespace CaveEscape
{
    // VoxelSystem의 지형 만들기.
    public partial struct VoxelSystem
    {
        // 지형 만들기

        void Build(EntityManager em, EcsEntity prefab, int shape, float cell)
        {
            // 서브씬에 미리 구운 블록이 지금 설계와 맞으면 처음 한 번만 그대로 쓴다. 아니면 모두 지우고 예전처럼 만든다.
            // 구조 변경을 하면 버퍼가 무효가 되므로 저장된 지형을 먼저 꺼낸다.
            DynamicBuffer<SavedTerrainCell> savedBuffer = em.GetBuffer<SavedTerrainCell>(_bridge);
            var saved = new NativeArray<byte>(savedBuffer.AsNativeArray().Reinterpret<byte>(), Allocator.Temp);
            savedBuffer.Clear();
            // 미리 구운 블록은 처음 지형의 겉면이라 저장된 지형에는 쓸 수 없다.
            bool useBaked = !_bakedTried && saved.Length == 0 && CanUseBaked(em, cell);
            _bakedTried = true;
            em.DestroyEntity(useBaked ? _unbaked : _blocks);
            if (!useBaked) em.DestroyEntity(_bakedInfo);
            _falling.Clear();
            _chainRemoved.Clear();
            em.GetBuffer<ChainCell>(_bridge).Clear();
            em.GetBuffer<WaveHit>(_bridge).Clear();
            if (_damage.IsCreated) _damage.Clear();
            if (_grid.IsCreated) _grid.Dispose();
            if (_entities.IsCreated) _entities.Dispose();

            _shape = shape;
            _cell = cell;
            _blockScale = em.GetComponentData<LocalTransform>(prefab).Scale * cell;
            _dim = CaveLayout.DimFor(cell); // 지형의 실제 크기(m)는 칸 크기와 상관없이 같다
            int length = _dim.x * _dim.y * _dim.z;
            _grid = new NativeArray<byte>(length, Allocator.Persistent);
            _entities = new NativeArray<EcsEntity>(length, Allocator.Persistent);

            // 미리 만든 지형 파일(메뉴: Tools > Cave Escape > 동굴 맵 > 지형 굽기)이 있으면 그것을 쓴다.
            CaveTool.Load(_grid, _dim, cell);
            if (saved.Length == length) _grid.CopyFrom(saved);
            else if (saved.Length > 0) UnityEngine.Debug.LogWarning("저장된 지형의 크기가 달라 처음 지형을 씁니다.");

            if (useBaked)
            {
                NativeArray<EcsEntity> bakedEntities = _baked.ToEntityArray(Allocator.Temp);
                NativeArray<CaveBlockIndex> bakedIndices = _baked.ToComponentDataArray<CaveBlockIndex>(Allocator.Temp);
                for (int k = 0; k < bakedEntities.Length; k++) _entities[bakedIndices[k].Index] = bakedEntities[k];
                UnityEngine.Debug.Log($"동굴 블록: 서브씬에 미리 구운 {bakedEntities.Length}개를 썼습니다.");
                return;
            }

            var surface = new NativeList<int>(Allocator.Temp);
            for (int i = 0; i < length; i++)
            {
                if (_grid[i] != VoxelCellState.Empty && Exposed(Coord(i))) surface.Add(i);
            }

            NativeArray<EcsEntity> created = em.Instantiate(prefab, surface.Length, Allocator.Temp);
            for (int k = 0; k < created.Length; k++) Place(em, created[k], surface[k]);
        }

        bool CanUseBaked(EntityManager em, float cell)
        {
            if (_bakedInfo.CalculateEntityCount() != 1) return false;

            CaveBakedBlocks info = _bakedInfo.GetSingleton<CaveBakedBlocks>();
            bool match = info.Signature == CaveLayout.Signature()
                         && info.Dim.Equals(CaveLayout.DimFor(cell))
                         && math.abs(info.Cell - cell) < 1e-4f
                         && info.Count == _baked.CalculateEntityCount();
            if (!match) UnityEngine.Debug.LogWarning("서브씬에 구운 동굴 블록이 지금 설계와 달라 쓰지 않습니다. 메뉴에서 서브씬 블록을 다시 구워 주세요.");
            return match;
        }

        void Place(EntityManager em, EcsEntity entity, int index)
        {
            em.SetComponentData(entity, LocalTransform.FromPositionRotationScale(Center(Coord(index)), quaternion.identity, _blockScale));
            em.SetComponentData(entity, new URPMaterialPropertyBaseColor { Value = ColorOf(Coord(index)) });
            _entities[index] = entity;
        }
    }
}
