using Unity.Entities;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>저장과 복원의 순서를 관리한다. 지형을 먼저 되돌리고, 지형이 만들어진 뒤 나머지를 되돌린다.</summary>
    public sealed class SaveSession
    {
        enum Phase { Starting, LoadingTerrain, Playing }

        readonly DigEcs _ecs;
        readonly ISaveable[] _parts; // 되돌리는 순서대로
        Phase _phase = Phase.Starting;
        SaveData _loading;
        float _nextAutoSave;
        readonly float _interval;
        bool _requested;

        public SaveSession(DigEcs ecs, float autoSaveSeconds, params ISaveable[] parts)
        {
            _ecs = ecs;
            _interval = autoSaveSeconds;
            _parts = parts;
        }

        /// <summary>복원이 끝나 저장해도 되는가. 복원 중에 저장하면 처음 상태가 파일을 덮는다.</summary>
        public bool IsPlaying => _phase == Phase.Playing;

        /// <summary>다음 갱신에서 저장한다.</summary>
        public void Request() => _requested = true;

        /// <summary>자동 저장을 한 간격 뒤로 미룬다. 새 게임의 지형이 만들어지기 전에 저장하지 않게 한다.</summary>
        public void Postpone()
        {
            _requested = false;
            _nextAutoSave = Time.unscaledTime + _interval;
        }

        /// <summary>ECS가 준비되고 조작을 처리한 뒤 매 프레임 부른다.</summary>
        public void Tick(ref VoxelCommand voxel)
        {
            switch (_phase)
            {
                case Phase.Starting: BeginLoad(ref voxel); break;
                case Phase.LoadingTerrain: FinishLoad(); break;
                default:
                    if (_requested || Time.unscaledTime >= _nextAutoSave) Save();
                    break;
            }
        }

        public void Save()
        {
            if (!IsPlaying || !_ecs.IsAlive || !_ecs.TryGetGrid(out VoxelGrid grid)) return;

            var data = new SaveData
            {
                LayoutSignature = CaveLayout.Signature(),
                CellSize = grid.Cell,
                Terrain = SaveService.Pack(grid.Cells.ToArray()),
            };
            foreach (ISaveable part in _parts) part.Capture(data);
            SaveService.Write(data);
            _requested = false;
            _nextAutoSave = Time.unscaledTime + _interval;
        }

        void BeginLoad(ref VoxelCommand voxel)
        {
            // 돈과 적재량을 담을 엔티티가 생길 때까지 기다린다
            if (_ecs.Sell.IsEmptyIgnoreFilter || _ecs.Vacuum.IsEmptyIgnoreFilter || !_ecs.TryGetGrid(out _)) return;

            _loading = SaveService.Read();
            if (_loading != null && _loading.LayoutSignature != CaveLayout.Signature())
            {
                Debug.LogWarning("동굴 설계가 바뀌어 저장을 불러오지 않습니다.");
                _loading = null;
            }

            if (_loading == null)
            {
                StartPlaying();
                return;
            }

            byte[] cells = SaveService.Unpack(_loading.Terrain);
            DynamicBuffer<SavedTerrainCell> buffer = _ecs.SavedTerrain;
            buffer.Clear();
            foreach (byte cell in cells) buffer.Add(new SavedTerrainCell { Value = cell });
            voxel.Rebuild = TerrainShape.Cave;
            voxel.CellSize = _loading.CellSize;
            _phase = Phase.LoadingTerrain;
        }

        void FinishLoad()
        {
            if (_ecs.SavedTerrain.Length > 0) return; // VoxelSystem이 아직 가져가지 않았다
            foreach (ISaveable part in _parts) part.Restore(_loading);
            _loading = null;
            StartPlaying();
        }

        void StartPlaying()
        {
            _phase = Phase.Playing;
            _nextAutoSave = Time.unscaledTime + _interval;
        }
    }
}
