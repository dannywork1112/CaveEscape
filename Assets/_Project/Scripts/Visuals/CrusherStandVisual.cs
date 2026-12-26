using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>바닥에 놓인 분쇄기 모양. 위치와 크기는 <see cref="VoxelSell"/>의 판정과 같다.</summary>
    public sealed class CrusherStandVisual
    {
        static WorldVisualRules Look => GameData.Visuals;

        readonly RuntimeResources _resources;
        GameObject _root;

        public CrusherStandVisual(RuntimeResources resources) => _resources = resources;

        /// <summary>지금 만들어 둔 지형 모양 번호. 만들기 전에는 0.</summary>
        public int Shape { get; private set; }

        public void Build(int shape)
        {
            Shape = shape;
            if (_root != null) Object.Destroy(_root);
            _root = new GameObject("Crusher");

            float3 center = VoxelSell.Center;
            float width = VoxelSell.HalfX * 2f, depth = VoxelSell.HalfZ * 2f;
            WorldVisualRules look = Look;
            float floor = look.CrusherFloorHeight, rim = look.CrusherRimWidth, rimHeight = look.CrusherRimHeight;
            AddCube(center + new float3(0f, floor * 0.5f, 0f), new float3(width, floor, depth), look.CrusherFloorColor);
            for (int side = -1; side <= 1; side += 2)
            {
                AddCube(center + new float3(side * (VoxelSell.HalfX + rim * 0.5f), rimHeight * 0.5f, 0f), new float3(rim, rimHeight, depth + rim * 2f), look.CrusherFrameColor);
                AddCube(center + new float3(0f, rimHeight * 0.5f, side * (VoxelSell.HalfZ + rim * 0.5f)), new float3(width, rimHeight, rim), look.CrusherFrameColor);
            }
            // 분쇄 날이 보이는 격자
            for (int i = -look.CrusherBladeSides; i <= look.CrusherBladeSides; i++)
                AddCube(center + new float3(i * VoxelSell.HalfX * look.CrusherBladeSpacing, look.CrusherBladeHeight * 0.5f, 0f), new float3(look.CrusherBladeWidth, look.CrusherBladeHeight, depth), look.CrusherBladeColor);
            // 멀리서도 찾을 수 있는 기둥
            float3 pillar = look.CrusherPillarSize;
            AddCube(center + new float3(VoxelSell.HalfX + look.CrusherPillarGap, pillar.y * 0.5f, VoxelSell.HalfZ + look.CrusherPillarGap), pillar, look.CrusherPillarColor);
        }

        void AddCube(float3 position, float3 size, Color color) =>
            PrimitiveParts.Box(_root.transform, position, size, color, _resources); // _root는 원점에 있다
    }
}
