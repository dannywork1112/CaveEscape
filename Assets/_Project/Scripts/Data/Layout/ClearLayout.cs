using UnityEngine;

namespace CaveEscape
{
    /// <summary>탈출 화면. 높이 위치는 창 위쪽 기준.</summary>
    [System.Serializable]
    public struct ClearLayout
    {
        [Tooltip("글자 크기는 HudRules의 ClearTitleSize")]
        public TextSlot Title;
        public TextSlot Time;
        public float KeysTop;
        public float KeysHeight;
        [Tooltip("설명 너비에 더하는 키 모양 몫")]
        public float KeysPadding;
        [Tooltip("줄 바꿈을 막는 여유")]
        public float KeysExtra;
    }
}
