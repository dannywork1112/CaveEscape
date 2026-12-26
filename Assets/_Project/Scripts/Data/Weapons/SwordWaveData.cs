using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>검의 우클릭: 지속시간 동안 벨 때마다 관통하는 검기가 나가고, 끝나면 큰 검기가 나간다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Skill/Sword Wave", fileName = "SwordWave")]
    public sealed class SwordWaveData : SkillData
    {
        [Tooltip("지속시간 (초, 강화 전)")]
        public float Duration;
        [Tooltip("효과가 끝난 뒤의 쿨타임 (초)")]
        public float Cooldown;
        [Tooltip("한 번 벨 때 나가는 검기 수 (강화 전)")]
        public int Count;
        [Tooltip("여러 발일 때 검기 사이 각도 (도)")]
        public float SpreadAngle;
        [Tooltip("눈에서 검기가 시작하는 거리 (m)")]
        public float StartDistance;
        [Tooltip("검기 기울기 (도). 한 발마다 무작위로 고른다. 0이면 수평")]
        public float[] Tilts;
        [Tooltip("마무리 검기의 모양. 발동할 때마다 무작위로 고른다. 비우면 ㅡ 한 획")]
        public SlashPattern[] FinisherPatterns;
        public WaveLook Look;
        public WaveShape Wave;
        [Tooltip("지속시간이 끝날 때 나가는 큰 검기")]
        public WaveShape Finisher;

        [Header("문구")]
        [Tooltip("{0} 지속시간, {1} 검기 수")]
        public string ReadyKey;
        public string ReadyText => StringTable.Get(ReadyKey);
        [Tooltip("{0} 남은 시간")]
        public string ActiveKey;
        public string ActiveText => StringTable.Get(ActiveKey);
        [Tooltip("{0} 남은 시간")]
        public string CooldownKey;
        public string CooldownText => StringTable.Get(CooldownKey);
        [Tooltip("조준선 아래 게이지. {0} 남은 시간")]
        public string GaugeKey;
        public string GaugeText => StringTable.Get(GaugeKey);

        public override WeaponSkill CreateSkill(SkillContext context, WeaponProfile weapon) => new SwordWaveSkill(context, weapon, this);

        public override float BaseValue(ItemKind kind, float fallback) =>
            kind == ItemKind.WaveCount ? Count : kind == ItemKind.WaveTime ? Duration : fallback;
    }
}
