using UnityEngine;

namespace CaveEscape
{
    /// <summary>1인칭 이동과 시점 값.</summary>
    [System.Serializable]
    public class PlayerMoveSettings
    {
        public float WalkSpeed;
        public float RunSpeed;
        public float Gravity;
        [Tooltip("떨어진 조각에 캐릭터가 막힌다. 조각과 캐릭터는 서로 밀지 않는다. 이미 겹쳐 있는 조각은 무시하고 빠져나올 수 있다")]
        public bool CollideDebris;
        [Range(0.02f, 0.5f)] public float Sensitivity;
    }
}
