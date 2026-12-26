using UnityEngine;

namespace CaveEscape
{
    /// <summary>동굴 장식의 배치, 색, 후처리, 떠다니는 먼지. 범위 값은 x가 최소, y가 변동폭이다.</summary>
    public sealed class CaveDecorRules : ScriptableObject
    {
        [Tooltip("출구 방 색")]
        public Color ExitGlow;
        [Tooltip("장식 바위에 섞는 색")]
        public Color RockShadeColor;
        [Tooltip("섞는 비율")]
        public float RockShade;
        [Tooltip("배치 난수 시작값")]
        public int Seed;
        [Tooltip("방마다 더하는 값")]
        public int SeedStep;
        [Tooltip("방 반지름 중 장식을 놓는 비율")]
        public float ReachRatio;
        [Tooltip("방 조명 높이")]
        public float LightHeight;
        [Tooltip("방 조명 범위 = 장식 반경 + 이 값")]
        public float LightRangeExtra;
        [Tooltip("방 조명 세기")]
        public float LightIntensity;
        [Header("장식 무리")]
        [Tooltip("바닥 수정 무리")]
        public CrystalCluster Crystals;
        [Tooltip("바닥 석순")]
        public SpikeGroup Stalagmites;
        [Tooltip("천장 종유석")]
        public SpikeGroup Stalactites;
        [Tooltip("천장 수정. 너비는 x만 쓴다")]
        public SpikeGroup CeilingCrystals;
        [Tooltip("천장에 겹쳐 붙이는 높이")]
        public float HangOverlap;
        [Tooltip("붙은 칸을 확인하는 점의 높이")]
        public float AnchorHeight;
        [Tooltip("수정 바탕색을 어둡게 하는 비율")]
        public float CrystalDarken;
        [Tooltip("수정 발광 세기")]
        public float CrystalEmission;
        [Tooltip("수정 매끄러움")]
        public float CrystalSmoothness;
        [Tooltip("바위 매끄러움")]
        public float RockSmoothness;
        [Tooltip("이보다 먼 방의 장식은 끈다 (m)")]
        public float CullDistance;
        [Tooltip("장식 정리 간격 (초)")]
        public float RefreshInterval;
        [Tooltip("빛 번짐 시작 밝기")]
        public float BloomThreshold;
        [Tooltip("빛 번짐 세기")]
        public float BloomIntensity;
        [Tooltip("빛 번짐 퍼짐")]
        public float BloomScatter;
        [Tooltip("빛 번짐 색")]
        public Color BloomTint;
        [Tooltip("비네트 세기")]
        public float VignetteIntensity;
        [Tooltip("비네트 부드러움")]
        public float VignetteSmoothness;
        [Tooltip("노출 보정")]
        public float Exposure;
        [Tooltip("대비")]
        public float Contrast;
        [Tooltip("채도")]
        public float Saturation;
        [Tooltip("먼지 최대 수")]
        public int MoteMax;
        [Tooltip("먼지 수명 (최소, 최대)")]
        public Vector2 MoteLifetime;
        [Tooltip("먼지 속도 (최소, 최대)")]
        public Vector2 MoteSpeed;
        [Tooltip("먼지 크기 (최소, 최대)")]
        public Vector2 MoteSize;
        [Tooltip("먼지 색 1")]
        public Color MoteWarm;
        [Tooltip("먼지 색 2")]
        public Color MoteCool;
        [Tooltip("초당 먼지 수")]
        public float MoteRate;
        [Tooltip("먼지가 생기는 상자 (m)")]
        public Vector3 MoteArea;
        [Tooltip("흔들림 세기")]
        public float MoteNoiseStrength;
        [Tooltip("흔들림 빠르기")]
        public float MoteNoiseFrequency;
        [Tooltip("뾰족 장식 세 종류의 옆면 수")]
        public Vector3Int SpikeSides;
        [Tooltip("먼지가 다 나타나는 시점과 사라지기 시작하는 시점 (수명 비율)")]
        public Vector2 MoteFadeTimes;
        [Tooltip("동굴 후처리 볼륨의 우선순위")]
        public float VolumePriority;
    }
}
