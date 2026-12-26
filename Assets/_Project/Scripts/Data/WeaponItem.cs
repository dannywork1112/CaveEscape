using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>무기 강화 항목 하나. 항목마다 따로 산다.</summary>
    [Serializable]
    public sealed class WeaponItem
    {
        public WeaponProfile Weapon;
        public ItemKind Kind;
        [Tooltip("문구 키 (StringTable)")]
        public string NameKey;
        public string Name => StringTable.Get(NameKey);
        [Tooltip("살 수 있는 횟수")]
        public int Max;
        [Tooltip("첫 구매 비용 (원)")]
        public int BaseCost;
        [Tooltip("해금하는 단서 번호. 0이면 처음부터")]
        public int Clue;
        [Tooltip("먼저 사야 하는 항목 종류. 없으면 None")]
        public ItemKind Requires;
        [Tooltip("0단계의 수치. 무기·특수 공격 에셋에 있는 수치를 쓰는 항목은 비워 둔다")]
        public float BaseValue;
        [Tooltip("한 단계마다 더하는 값")]
        public float PerLevel;
        [Tooltip("업그레이드 창의 수치 표시 형식. {0}이 수치")]
        public string FormatKey;
        public string Format => StringTable.Get(FormatKey);

        /// <summary>단서를 clues개 얻었을 때 살 수 있는 최대 단계.</summary>
        public int Cap(int clues) => clues >= Clue ? Max : 0;
        public bool IsUnlock => Kind == ItemKind.ChainUnlock || Kind == ItemKind.RageUnlock || Kind == ItemKind.StrongUnlock || Kind == ItemKind.SuperUnlock;
    }
}
