using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 타격 실행: 타격 값을 ECS 명령에 쓰고, 결과를 받아 연출한다.
    /// 휘두르는 중인 타격과 결과 연출이 있어서, 든 도구와 상관없이 매 프레임 돈다. 특수 기술의 시간 진행은 <see cref="GameManager"/>가 한다.
    /// </summary>
    public sealed class StrikeRunner
    {
        readonly DigEcs _ecs;
        readonly AttackTimer _timer;
        readonly WeaponInventory _inventory;
        readonly SkillSet _skills;
        readonly StrikeComposer _strikes;
        readonly PlayerMovement _movement;
        readonly GameCamera _camera;
        readonly GameFx _fx;
        readonly Notice _notice;
        readonly WeaponViews _views;
        readonly StrikeOutlineVisual _outline;

        const string BasicEvent = "Basic", SpecialEvent = "Special";

        // 휘두르기를 시작한 타격은 애니메이션 이벤트가 올 때 내보낸다
        bool _pending, _hitRequested;
        float _hitDeadline;
        WeaponProfile _pendingWeapon;
        int _castIndex = -1;
        int _seenBlockedTick, _seenHitTick;
        float _softHitAt;
        float _hitShake, _hitKick; // 보낸 타격의 흔들림. 결과가 올 때 쓴다

        public StrikeRunner(DigEcs ecs, AttackTimer timer, WeaponInventory inventory, SkillSet skills, StrikeComposer strikes,
            PlayerMovement movement, GameCamera camera, GameFx fx, Notice notice, WeaponViews views, StrikeOutlineVisual outline)
        {
            _ecs = ecs;
            _timer = timer;
            _inventory = inventory;
            _skills = skills;
            _strikes = strikes;
            _movement = movement;
            _camera = camera;
            _fx = fx;
            _notice = notice;
            _views = views;
            views.AttackEvent += OnAttackEvent;
            _outline = outline;
        }

        /// <summary>이번 프레임에 좌클릭 타격을 원하는가. <see cref="StrikeAction"/>이 켠다.</summary>
        public bool PrimaryHeld { get; set; }

        /// <summary>조준한 곳에 때릴 수 있는 블록이 있다.</summary>
        public bool Aiming { get; private set; }

        public void BeginFrame() => PrimaryHeld = false;

        /// <summary>바깥에서 특수 기술을 부르는 입구. 동작(Special 번호)이 있으면 그 이벤트 때, 없으면 바로 쓴다.</summary>
        public void UseSpecial(int index)
        {
            if (_views.PlayCast(index)) _castIndex = index;
            else _skills.Use(index);
        }

        /// <summary>새 판: 아직 내보내지 않은 타격과 기술을 버린다.</summary>
        public void Cancel()
        {
            _pending = _hitRequested = false;
            _castIndex = -1;
        }

        void OnAttackEvent(string kind, int index)
        {
            if (kind == SpecialEvent && index == _castIndex)
            {
                _castIndex = -1;
                _skills.Use(index);
            }
            else if (kind == BasicEvent || kind == SpecialEvent) _hitRequested = _pending;
            else Debug.LogWarning($"알 수 없는 공격 이벤트: \"{kind}\" {index}");
        }

        /// <summary>VoxelSystem이 남긴 타격 결과를 알림, 소리, 화면 효과로 보여 준다.</summary>
        public void PlayFeedback()
        {
            VoxelFeedback feedback = _ecs.Feedback;
            if (feedback.Tick != _seenBlockedTick)
            {
                _seenBlockedTick = feedback.Tick;
                _notice.Show(string.Format(StringTable.Get(TextKey.MessageTooHard), feedback.Need, _strikes.Strength), GameData.Messages.ShortTime);
            }

            _fx.SkillActive(_skills.Boosted);

            if (feedback.HitTick == _seenHitTick) return;
            _seenHitTick = feedback.HitTick;
            if (feedback.HitSoft) // 검기가 깨는 것은 화면을 멈추지 않고, 소리와 효과도 띄엄띄엄 낸다
            {
                if (Time.unscaledTime < _softHitAt) return;
                _softHitAt = Time.unscaledTime + GameData.Skill.SoftHitGap;
            }
            else _timer.StopFor(feedback.HitBlocked ? _timer.PendingStop * GameData.Skill.BlockedStopScale : _timer.PendingStop);
            _fx.Hit((Vector3)feedback.HitPoint, (Vector3)feedback.HitNormal, feedback.HitCount, feedback.HitTier,
                feedback.HitBlocked, new Color(feedback.HitColor.x, feedback.HitColor.y, feedback.HitColor.z, 1f));
            if (!feedback.HitSoft && !feedback.HitBlocked) _fx.HitShake(_hitShake, _hitKick);
        }

        /// <summary>타격 값을 명령에 쓰고, 범위를 표시하고, 입력이 있으면 타격을 보낸다.</summary>
        public void Run(bool canAct, ref VoxelCommand voxel)
        {
            StrikeValues strike = _strikes.Compose();
            // 물리 단계는 프레임보다 드물게 돌아서, 보낸 타격이 아직 처리되지 않았을 수 있다(Hit가 켜진 채).
            // 그동안 타격 값을 덮어쓰면 처리될 때 다른 공격(평타 값)이 나가므로, 처리될 때까지 값을 그대로 둔다.
            bool hitPending = voxel.Hit;
            voxel.CellSize = CaveLayout.Cell;
            if (!hitPending) Write(ref voxel, strike);

            Ray ray = _movement.AimRay;
            Aiming = false;
            _outline.Hide();
            if (!_inventory.VacuumEquipped && _ecs.TryGetGrid(out VoxelGrid grid))
                Aiming = _outline.Show(grid, ray, strike.Range, strike, _camera.Position);

            // 휘두르는 도중에 무기를 바꾸면 그 타격은 버린다
            if (_pending && (_inventory.VacuumEquipped || _inventory.Current != _pendingWeapon)) _pending = _hitRequested = false;

            // 이벤트가 오지 않는 클립이어도 다음 타격 전에는 내보낸다
            if (_pending && !hitPending && (_hitRequested || Time.unscaledTime >= _hitDeadline))
                SendHit(ref voxel, ray, strike);

            WeaponSkill skill = _inventory.VacuumEquipped ? null : _skills.Selected;
            bool takesPrimary = skill != null && skill.TakesPrimary; // 좌클릭을 직접 쓰는 기술 (충전)
            bool trigger = takesPrimary ? skill.PrimaryReady : PrimaryHeld || _skills.AutoAttack;
            if (canAct && !_inventory.VacuumEquipped && !hitPending && !_pending && trigger && _timer.Ready)
            {
                _timer.Swing(strike.Interval);
                _pending = true;
                _pendingWeapon = _inventory.Current;
                _hitRequested = false;
                _hitDeadline = Time.unscaledTime + strike.Interval;
                if (!StartSwing(strike.Interval, takesPrimary)) SendHit(ref voxel, ray, strike); // 동작이 없으면 바로
            }
            bool canFire = canAct && !_inventory.VacuumEquipped;
            if (_skills.AfterStrike(ray, _strikes.Strength, canFire)) StartSwing(strike.Interval, false); // 마무리 검기
            if (!hitPending && !_pending) _skills.ConsumeShots(); // 아직 보내지 않았거나 처리 중이면 값을 유지한다
        }

        /// <summary>지금 조준으로 타격을 내보낸다. 타격 값은 이미 명령에 써 있다.</summary>
        void SendHit(ref VoxelCommand voxel, Ray ray, in StrikeValues strike)
        {
            _pending = _hitRequested = false;
            _timer.PendingStop = strike.HitStop;
            _hitShake = strike.HitShake;
            _hitKick = strike.HitKick;
            _skills.OnSwing(new SwingInfo(ray, strike, _strikes.Strength)); // 허공에 휘둘러도 분노가 찬다
            voxel.Hit = true;
            voxel.RayOrigin = ray.origin;
            voxel.RayDirection = ray.direction;
        }

        void Write(ref VoxelCommand voxel, in StrikeValues strike)
        {
            voxel.Radius = strike.Radius;
            voxel.Depth = strike.Depth;
            voxel.Front = strike.FrontReach;
            voxel.Blocks = strike.Blocks;
            voxel.Layers = strike.Layers;
            voxel.Range = strike.Range;
            voxel.Split = strike.PieceSplit;
            voxel.Push = strike.Push;
            voxel.Spread = strike.Spread;
            voxel.Lift = strike.Lift;
            voxel.SpeedRange = new float2(Mathf.Min(strike.SpeedMin, strike.SpeedMax), Mathf.Max(strike.SpeedMin, strike.SpeedMax));
            voxel.Spin = new float2(Mathf.Min(strike.SpinMin, strike.SpinMax), Mathf.Max(strike.SpinMin, strike.SpinMax));
            voxel.SurfaceBias = strike.SurfaceBias;
            voxel.Collapse = strike.Collapse;
            voxel.Strength = _strikes.Strength;
            voxel.Power = _skills.Power;
        }

        bool StartSwing(float interval, bool released)
        {
            WeaponProfile weapon = _inventory.Current;
            if (weapon == null) return false;
            _fx.Swing(weapon.SwingSound);
            _castIndex = -1;
            return _views.PlayAttack(interval, released);
        }
    }
}
