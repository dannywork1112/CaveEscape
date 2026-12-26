using UnityEngine;

namespace CaveEscape
{
    /// <summary>지속되는 화면 분위기(충전, 난타)의 현재 값. 여러 화면 효과가 함께 읽는다.</summary>
    public sealed class FxMood
    {
        public float Charge { get; private set; }
        public float Flurry { get; private set; }
        /// <summary>초강타 구간. 테두리가 빠르게 깜빡인다.</summary>
        public bool Super { get; set; }
        public float ChargeTarget { get; set; }
        public float FlurryTarget { get; set; }

        public void Update(float dt)
        {
            Charge = Mathf.MoveTowards(Charge, ChargeTarget, dt * GameData.ScreenFx.ChargeMood.Speed);
            Flurry = Mathf.MoveTowards(Flurry, FlurryTarget, dt * GameData.ScreenFx.FlurryMood.Speed);
        }
    }
}
