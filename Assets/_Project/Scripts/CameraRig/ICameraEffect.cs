using UnityEngine;

namespace CaveEscape
{
    /// <summary>한 프레임의 카메라 자세. 효과는 여기에 값을 더한다.</summary>
    public struct CameraPose
    {
        public Vector3 Position;
        public Vector3 Rotation;  // 각도(도). x 고개, y 좌우, z 기울기
        public float FovOffset;   // 시야각에 더하는 값(도)
    }

    /// <summary>카메라 효과 하나. 새 효과는 이것을 구현해 <see cref="GameCamera.Add"/>로 등록한다.</summary>
    public interface ICameraEffect
    {
        void Apply(ref CameraPose pose);
    }
}
