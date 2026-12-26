using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 소리와 효과의 창구. 게임 코드는 여기로 사건만 알리고, 실제 연출은 Fx 폴더의 클래스가 한다.
    /// </summary>
    public class GameFx : MonoBehaviour
    {

        /// <summary>1이면 기본, 0이면 화면 흔들림과 시야 변화를 끈다.</summary>
        public float ShakeScale { get; set; } = 1f;

        readonly RuntimeResources _resources = new RuntimeResources();
        FxContext _fx;
        ImpactFx _impact;
        SkillFx _skill;
        VacuumFx _vacuum;
        float _nextCoin;

        /// <summary>지금 시야각에 더할 값.</summary>
        public float FovOffset => _fx.Lens.FovOffset(_fx.Mood, ShakeScale);

        /// <summary>흔들림과 시야 변화를 카메라에 등록한다.</summary>
        public void AddCameraEffects(GameCamera camera)
        {
            camera.Add(new ShakeEffect(_fx.Shake));
            camera.Add(new FovEffect(this));
        }

        void Awake()
        {
            if (FindFirstObjectByType<AudioListener>() == null && Camera.main != null)
                Camera.main.gameObject.AddComponent<AudioListener>();

            _fx = new FxContext(transform, _resources);
            _impact = new ImpactFx(_fx);
            _skill = new SkillFx(_fx, _impact);
            _vacuum = new VacuumFx(_fx);
        }

        void OnDestroy()
        {
            _resources.Release();
        }

        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f); // 프레임이 크게 끊겨도 용수철이 폭주하지 않게 한다
            _fx.Shake.Update(dt, ShakeScale);
            _fx.Mood.Update(dt);
            _fx.Lens.Update(dt, _fx.Mood, ShakeScale);
            _fx.Overlay.Update(dt);
            _fx.HitLight.Update(dt);
            _fx.Rubble.Update(dt);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            PixelUi.ApplyScale();
            _fx.Overlay.Draw(_fx.Mood);
        }

        // 타격

        /// <summary>타격이 처리됐을 때. count는 부서진 블록 수, tier는 벽 종류(1~4).</summary>
        public void Hit(Vector3 point, Vector3 normal, int count, int tier, bool blocked, Color wall) =>
            _impact.Hit(point, normal, count, tier, blocked, wall);

        /// <summary>공격마다 정해 둔 흔들림과 반동. 더 센 흔들림이 있으면 줄이지 않는다.</summary>
        public void HitShake(float trauma, float kick)
        {
            _fx.Shake.HoldTrauma(trauma);
            if (kick > 0f) _fx.Shake.Kick(kick);
        }

        public void Swing(SwingSoundSetting sound)
        {
            AudioClip clip = sound.Heavy ? _fx.Sounds.SwingHeavy : _fx.Sounds.SwingLight;
            _fx.PlayUi(clip, sound.Volume, Random.Range(sound.Pitch.x, sound.Pitch.y));
        }

        // 특수 공격

        /// <summary>충전을 멈췄을 때 화면 분위기를 되돌린다.</summary>
        public void ChargeStop() => _skill.ChargeStop();
        /// <summary>지속 스킬이 켜져 있는 동안 true.</summary>
        public void SkillActive(bool on) => _skill.Active(on);
        /// <summary>연속 공격 게이지가 단계를 넘을 때.</summary>
        public void ComboStep(int step) => _skill.ComboStep(step);
        public void RageStart() => _skill.RageStart();
        /// <summary>곡괭이 연쇄 채굴 버프가 켜지고 꺼질 때.</summary>
        public void ChainStart() => _skill.ChainStart();
        public void ChainEnd() => _skill.ChainEnd();
        /// <summary>분노 지속시간이 끝났을 때.</summary>
        public void RageEnd() => _skill.RageEnd();
        /// <summary>특수 기술을 중간에 끊었을 때. 충전 취소와 분노 해제가 함께 쓴다.</summary>
        public void SkillCancel() => _skill.Cancel();
        /// <summary>해머를 충전하는 동안 매 프레임. stage는 0 일반, 1 강타, 2 초강타.</summary>
        public void ChargeLevel(float t01, int stage) => _skill.ChargeLevel(t01, stage);
        public void ChargeStage(int stage) => _skill.ChargeStage(stage);
        public void ChargeRelease(int stage) => _skill.ChargeRelease(stage);

        // 청소기와 알림음

        /// <summary>청소기 소리와 효과. 매 프레임 부른다.</summary>
        public void UpdateVacuum(bool suck, bool blow, float fill, int stored, int capacity, Vector3 nozzle, Vector3 forward, float range, float angleDeg) =>
            _vacuum.Update(suck, blow, fill, stored, capacity, nozzle, forward, range, angleDeg);

        public void Coin()
        {
            if (Time.unscaledTime < _nextCoin) return;
            _nextCoin = Time.unscaledTime + GameData.Sound.CoinInterval;
            _fx.PlayUi(_fx.Sounds.Coin, GameData.Sound.CoinVolume, Random.Range(GameData.Sound.CoinPitch.x, GameData.Sound.CoinPitch.y));
        }

        public void Chime() => _fx.PlayUi(_fx.Sounds.Chime, GameData.Sound.ChimeVolume);
        public void Buy() => _fx.PlayUi(_fx.Sounds.Buy, GameData.Sound.BuyVolume);
        public void Deny() => _fx.PlayUi(_fx.Sounds.Deny, GameData.Sound.DenyVolume);
    }
}
