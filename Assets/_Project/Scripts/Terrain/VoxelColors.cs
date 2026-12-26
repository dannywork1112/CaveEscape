using Unity.Mathematics;

namespace CaveEscape
{
    /// <summary>지형 블록과 조각의 색.</summary>
    public static class VoxelColors
    {
        static TerrainRules Rules => GameData.TerrainRules;
        static float3 Rgb(UnityEngine.Color c) => new float3(c.r, c.g, c.b);

        /// <summary>동굴 블록의 색. 서브씬에 미리 구울 때도 같은 값을 쓰려고 따로 뺐다.</summary>
        public static float4 Cave(int3 c, int index, float cell)
        {
            var random = Random.CreateFromIndex((uint)index + 1u);
            float3 color = CaveLayout.TierColor(CaveLayout.TierOf(c, cell));
            TerrainRules rules = Rules;
            if (c.y * cell >= rules.CeilingHeight) color *= rules.CeilingShade; // 천장은 조금 더 어둡다
            return new float4(color * random.NextFloat(rules.BlockShadeRange.x, rules.BlockShadeRange.y), 1f);
        }

        /// <summary>조각은 원래 벽과 구분되도록 밝은 모래빛으로 섞는다.</summary>
        public static float4 Debris(float4 wall, float shade)
        {
            float3 tint = Rgb(Rules.DebrisTint);
            return new float4(math.saturate(math.lerp(wall.xyz, tint, Rules.DebrisTintMix) * shade), 1f);
        }
    }
}
