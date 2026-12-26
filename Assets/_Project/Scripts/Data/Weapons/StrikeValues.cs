using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>한 번 타격에 쓰는 값 전체. 컨트롤러가 이 값을 VoxelCommand로 옮긴다.</summary>
    public struct StrikeValues
    {
        public StrikeShape Shape;
        public float Radius, Depth, FrontReach;
        public int Blocks, Layers; // Blocks가 0보다 크면 개수로 깬다
        public float Range, Interval;
        public int PieceSplit;
        public float Push, Spread, Lift, SurfaceBias;
        public float SpeedMin, SpeedMax, SpinMin, SpinMax;
        public bool Collapse;
        public float HitStop;
        public float HitShake, HitKick;
    }
}
