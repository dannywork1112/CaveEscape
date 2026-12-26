using UnityEngine;

namespace CaveEscape
{
    /// <summary>조각 물리에 적용하는 값.</summary>
    [System.Serializable]
    public class PhysicsTuning
    {
        [Range(1f, 40f)] public float Gravity;
        [Range(1, 4)] public int Substeps;
        [Range(1, 8)] public int SolverIterations;
        [Range(0.5f, 10f)] public float MaxPushOut;
    }
}
