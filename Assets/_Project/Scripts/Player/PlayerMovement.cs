using System;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>플레이어의 이동, 시선, 충돌 몸체.</summary>
    public sealed class PlayerMovement : IDisposable, ISaveable
    {
        readonly PlayerBodyProxy _body;
        readonly FirstPersonMotor _motor;
        int _gridVersion;

        public PlayerMovement(DigEcs ecs, PlayerMoveSettings settings)
        {
            _body = new PlayerBodyProxy(ecs, settings);
            _motor = new FirstPersonMotor(settings, _body);
        }

        public float3 Feet => _motor.Feet;
        public float Yaw => _motor.Yaw;
        public Ray AimRay => _motor.AimRay;

        /// <summary>지형이 새로 만들어졌으면 시작 위치로 옮기고 true.</summary>
        public bool SpawnIfRebuilt(in VoxelGrid grid)
        {
            if (grid.Version == _gridVersion) return false;

            _gridVersion = grid.Version;
            _motor.Spawn(CaveLayout.Spawn);
            return true;
        }

        public void Look(Vector2 mouseDelta) => _motor.Look(mouseDelta);

        /// <summary>input은 x가 좌우, z가 앞뒤.</summary>
        public void Move(in VoxelGrid grid, Vector3 input, bool run, float speedMultiplier) =>
            _motor.Move(grid, input, run, speedMultiplier);

        /// <summary>카메라를 눈 위치와 시선에 맞춘다.</summary>
        public void ApplyTo(GameCamera camera) => camera.Place(_motor.EyePosition, _motor.Pitch, _motor.Yaw);

        /// <summary>조각과 부딪히는 몸체를 지금 위치로 옮긴다.</summary>
        public void SyncBody() => _body.Follow(_motor.Feet);

        public void Capture(SaveData data)
        {
            data.Feet = _motor.Feet;
            data.Yaw = _motor.Yaw;
            data.Pitch = _motor.Pitch;
        }

        public void Restore(SaveData data) => _motor.Restore(data.Feet, data.Yaw, data.Pitch);

        public void Dispose() => _body.Dispose();
    }
}
