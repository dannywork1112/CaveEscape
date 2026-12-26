using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>1인칭 시점 회전, 이동, 블록 충돌.</summary>
    public sealed class FirstPersonMotor
    {
        // 계산 안정용 상수
        const float MaxStep = 0.05f, CollisionStep = 0.2f, Skin = 0.001f;

        static PlayerTuning Body => GameData.Player;

        readonly PlayerMoveSettings _settings;
        readonly PlayerBodyProxy _body;
        float3 _feet;
        float _verticalSpeed, _pitch;

        public FirstPersonMotor(PlayerMoveSettings settings, PlayerBodyProxy body)
        {
            _settings = settings;
            _body = body;
        }

        public float3 Feet => _feet;
        public float Yaw { get; private set; }
        public float Pitch => _pitch;
        public Vector3 EyePosition => (Vector3)_feet + Vector3.up * Body.EyeHeight;

        /// <summary>눈에서 화면 가운데로 향하는 조준선. 화면 흔들림은 섞지 않는다.</summary>
        public Ray AimRay => new Ray((Vector3)_feet + Vector3.up * Body.EyeHeight, Quaternion.Euler(_pitch, Yaw, 0f) * Vector3.forward);

        public void Teleport(float3 feet)
        {
            _feet = feet;
            _verticalSpeed = 0f;
        }

        /// <summary>위치를 옮기고 시점을 정면으로 되돌린다.</summary>
        public void Spawn(float3 feet)
        {
            Teleport(feet);
            Yaw = _pitch = 0f;
        }

        /// <summary>저장한 위치와 시선을 되돌린다.</summary>
        public void Restore(float3 feet, float yaw, float pitch)
        {
            Teleport(feet);
            Yaw = yaw;
            _pitch = pitch;
        }

        public void Look(Vector2 mouseDelta)
        {
            Vector2 look = mouseDelta * _settings.Sensitivity;
            Yaw += look.x;
            _pitch = Mathf.Clamp(_pitch - look.y, -Body.PitchLimit, Body.PitchLimit);
        }

        /// <summary>input은 x가 좌우, z가 앞뒤.</summary>
        public void Move(in VoxelGrid grid, Vector3 input, bool run, float speedMultiplier)
        {
            float dt = Mathf.Min(Time.deltaTime, MaxStep);
            float speed = (run ? _settings.RunSpeed : _settings.WalkSpeed) * speedMultiplier;
            float3 move = Quaternion.Euler(0f, Yaw, 0f) * Vector3.ClampMagnitude(input, 1f) * speed * dt;

            _verticalSpeed = Mathf.Max(_verticalSpeed - _settings.Gravity * dt, -Body.MaxFallSpeed);
            move.y = _verticalSpeed * dt;

            float halfWidth = Body.HalfWidth, height = Body.Height;
            _body.RememberOverlaps(_feet, halfWidth, height);

            // 축마다 따로 움직여서 벽을 따라 미끄러지게 한다. 블록을 뚫지 않도록 잘게 나눈다.
            int steps = (int)math.ceil(math.cmax(math.abs(move)) / CollisionStep);
            float3 part = steps > 0 ? move / steps : float3.zero;
            for (int i = 0; i < steps; i++)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    float3 next = _feet;
                    next[axis] += part[axis];
                    if (!HitsTerrain(grid, next) && !_body.Blocked(next, halfWidth, height)) _feet = next;
                    else if (axis == 1)
                    {
                        _verticalSpeed = 0f;
                        part.y = 0f;
                    }
                }
            }
        }

        static bool HitsTerrain(in VoxelGrid grid, float3 feet)
        {
            if (feet.y < 0f) return true;
            float halfWidth = Body.HalfWidth, height = Body.Height;

            float3 min = (feet - new float3(halfWidth, 0f, halfWidth) - grid.Origin) / grid.Cell;
            float3 max = (feet + new float3(halfWidth, height, halfWidth) - grid.Origin) / grid.Cell;
            int3 from = (int3)math.floor(min + Skin);
            int3 to = (int3)math.floor(max - Skin);

            for (int y = from.y; y <= to.y; y++)
            for (int z = from.z; z <= to.z; z++)
            for (int x = from.x; x <= to.x; x++)
                if (grid.IsSolid(new int3(x, y, z))) return true;

            return false;
        }
    }
}
