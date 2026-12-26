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
    // VoxelSystem의 격자 좌표와 칸 조회.
    public partial struct VoxelSystem
    {
        // 격자

        float3 Origin() => new float3(-_dim.x * 0.5f, 0f, -_dim.z * 0.5f) * _cell;
        float3 Center(int3 c) => Origin() + ((float3)c + 0.5f) * _cell;
        bool Inside(int3 c) => math.all(c >= 0) && math.all(c < _dim);

        // 격자 안의 온전한 칸이면 true.
        bool TrySolid(int3 c, out int index)
        {
            index = Inside(c) ? Index(c) : -1;
            return index >= 0 && _grid[index] == VoxelCellState.Solid;
        }

        int Index(int3 c) => c.x + _dim.x * (c.z + _dim.z * c.y); // 아래층부터 번호가 매겨진다
        int3 Coord(int i) => new int3(i % _dim.x, i / (_dim.x * _dim.z), i / _dim.x % _dim.z);

        bool Exposed(int3 c)
        {
            for (int side = 0; side < 6; side++)
            {
                int3 n = c + VoxelFaces.Offset(side);
                if (n.y < 0) continue; // 바닥 쪽은 막혀 있다
                if (!Inside(n)) continue; // 동굴 바깥쪽은 바위로 친다. 바깥 겉면까지 블록을 만들지 않는다

                if (_grid[Index(n)] == VoxelCellState.Empty) return true;
            }

            return false;
        }

        float4 ColorOf(int3 c) => VoxelColors.Cave(c, Index(c), _cell);

        /// <summary>벽 종류(1~)가 한 번의 타격에서 받는 피해 비율. 단단할수록 작다.</summary>
        static float Resist(int tier) => CaveLayout.Tier(tier).DamageRate;
    }
}
