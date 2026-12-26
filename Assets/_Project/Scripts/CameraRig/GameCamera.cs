using System.Collections.Generic;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>게임 카메라의 위치, 방향, 시야각을 정하는 유일한 곳. 효과를 합쳐서 적용한다.</summary>
    public sealed class GameCamera
    {
        readonly Camera _camera;
        readonly List<ICameraEffect> _effects = new();
        float _baseFov;

        public GameCamera(Camera camera) => _camera = camera;

        public bool IsAlive => _camera != null;
        public Camera Component => _camera;
        public Transform Transform => _camera.transform;
        public Vector3 Position => _camera.transform.position;

        public void Add(ICameraEffect effect) => _effects.Add(effect);

        /// <summary>눈 위치와 시선에 효과의 흔들림을 더해 놓는다.</summary>
        public void Place(Vector3 eye, float pitch, float yaw)
        {
            CameraPose pose = Combine(new CameraPose { Position = eye, Rotation = new Vector3(pitch, yaw, 0f) });
            _camera.transform.SetPositionAndRotation(pose.Position, Quaternion.Euler(pose.Rotation));
        }

        /// <summary>시야각 효과를 적용한다. LateUpdate에서 부른다.</summary>
        public void ApplyFov()
        {
            if (_camera == null) return;

            float offset = Combine(default).FovOffset;
            // 시야 변화가 없을 때만 카메라의 현재 값을 기준으로 삼는다. 효과 중에 읽으면 효과가 쌓이기 때문이다.
            if (Mathf.Abs(offset) < 0.05f || _baseFov <= 0f) _baseFov = _camera.fieldOfView;
            Vector2 range = GameData.ScreenFx.FovRange;
            _camera.fieldOfView = Mathf.Clamp(_baseFov + offset, range.x, range.y);
        }

        CameraPose Combine(CameraPose pose)
        {
            foreach (ICameraEffect effect in _effects) effect.Apply(ref pose);
            return pose;
        }
    }
}
