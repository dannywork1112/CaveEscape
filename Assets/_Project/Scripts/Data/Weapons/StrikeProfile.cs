using System;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>공격 한 종류의 옵션 묶음. 주먹, 곡괭이, 폭발처럼 종류마다 에셋 하나를 만든다.</summary>
    [CreateAssetMenu(menuName = "CaveEscape/Strike Profile", fileName = "StrikeProfile")]
    public class StrikeProfile : ScriptableObject
    {
        [Header("모양")] public StrikeShapeSettings Shape = new StrikeShapeSettings();
        [Header("도달")] public StrikeReachSettings Reach = new StrikeReachSettings();
        [Header("파편")] public StrikeDebrisSettings Debris = new StrikeDebrisSettings();
        [Header("붕괴")] public StrikeCollapseSettings Collapse = new StrikeCollapseSettings();
        [Header("손맛")]
        [Tooltip("타격이 맞을 때 화면이 멈추는 시간 (초)")]
        public float HitStop = 0.03f;
        [Tooltip("타격이 맞을 때 더하는 화면 흔들림 (0~1). 이보다 센 연출이 있으면 그대로 둔다")]
        [Range(0f, 1f)] public float HitShake;
        [Tooltip("타격이 맞을 때 더하는 고개 반동")]
        [Range(0f, 3f)] public float HitKick;

        public StrikeValues ToValues()
        {
            return new StrikeValues
            {
                Shape = Shape.Type,
                Radius = Shape.Radius,
                Depth = Shape.Depth,
                FrontReach = Shape.FrontReach,
                Blocks = Shape.Blocks,
                Layers = Shape.Layers,
                Range = Reach.Range,
                Interval = Reach.Interval,
                PieceSplit = Debris.PieceSplit,
                Push = Debris.Push,
                Spread = Debris.Spread,
                Lift = Debris.Lift,
                SurfaceBias = Debris.SurfaceBias,
                SpeedMin = Debris.SpeedMin,
                SpeedMax = Debris.SpeedMax,
                SpinMin = Debris.SpinMin,
                SpinMax = Debris.SpinMax,
                Collapse = Collapse.Enabled,
                HitStop = HitStop,
                HitShake = HitShake,
                HitKick = HitKick,
            };
        }
    }
}
