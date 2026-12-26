using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 날아가는 검기들: 움직이고, 모양을 갱신하고, 지나간 자리의 칸을 <see cref="WaveHit"/> 버퍼에 모은다.
    /// 언제 몇 발을 쏠지는 <see cref="SwordWaveSkill"/>이 정한다.
    /// </summary>
    public sealed class SwordWaveFlight
    {
        const float SampleRatio = 0.5f; // 칸 크기에 대한 훑는 간격. 1보다 작아야 빠지는 칸이 없다

        /// <summary>날아가는 검기 하나의 상태.</summary>
        sealed class Flying
        {
            public SwordWaveData Profile;
            public WaveShape Shape;
            public float3 Origin, Forward, Right, Up;
            public float Traveled, Strength;
            public int Count;                  // 지금까지 맞힌 칸 수
            public int MaxCells;
            public HashSet<int3> Touched;      // 같이 나간 획끼리 공유해 같은 칸을 두 번 때리지 않는다
            public GameObject Model;
        }

        readonly ISkillTerrain _terrain;
        readonly SwordWaveVisual _visual = new();
        readonly List<Flying> _flying = new();

        public SwordWaveFlight(ISkillTerrain terrain) => _terrain = terrain;

        public void Launch(SwordWaveData profile, in WaveShape shape, Vector3 origin, Quaternion rotation,
            float strength, HashSet<int3> touched, int maxCells)
        {
            var wave = new Flying
            {
                Profile = profile,
                Shape = shape,
                Origin = origin,
                Forward = rotation * Vector3.forward,
                Right = rotation * Vector3.right,
                Up = rotation * Vector3.up,
                Traveled = profile.StartDistance,
                Strength = strength,
                Touched = touched,
                MaxCells = maxCells,
                Model = _visual.Create(shape, profile.Look),
            };
            wave.Model.transform.SetPositionAndRotation(origin + rotation * Vector3.forward * wave.Traveled, rotation);
            Animate(wave);
            _flying.Add(wave);
        }

        public void Advance(float dt)
        {
            if (_flying.Count == 0 || !_terrain.HasBridge || !_terrain.TryGetGrid(out VoxelGrid grid)) return;
            DynamicBuffer<WaveHit> hits = _terrain.WaveHits;

            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                Flying wave = _flying[i];
                float end = Mathf.Min(wave.Shape.Range, wave.Traveled + wave.Shape.Speed * dt);
                int before = hits.Length;
                Sweep(grid, hits, wave, wave.Traveled, end);
                if (hits.Length > before) _terrain.SetWaveDirection(wave.Forward);
                wave.Traveled = end;
                wave.Model.transform.position = (Vector3)(wave.Origin + wave.Forward * end);
                Animate(wave);
                if (end < wave.Shape.Range) continue;

                _visual.Remove(wave.Model);
                _flying.RemoveAt(i);
            }
        }

        public void Clear()
        {
            foreach (Flying wave in _flying) _visual.Remove(wave.Model);
            _flying.Clear();
            if (_terrain.HasBridge) _terrain.WaveHits.Clear();
        }

        void Animate(Flying wave) =>
            _visual.Animate(wave.Model, wave.Profile.Look, wave.Shape.Color.a,
                            Mathf.InverseLerp(wave.Profile.StartDistance, wave.Shape.Range, wave.Traveled));

        // from에서 to까지 지나간 자리의 벽을 한 번씩만 모은다.
        void Sweep(in VoxelGrid grid, DynamicBuffer<WaveHit> hits, Flying wave, float from, float to)
        {
            float step = grid.Cell * SampleRatio;
            float half = wave.Shape.Width * 0.5f, thick = wave.Shape.Thickness * 0.5f;
            for (float d = from; d <= to; d += step)
            for (float side = -half; side <= half; side += step)
            for (float height = -thick; height <= thick; height += step)
            {
                bool overLimit = wave.Count >= wave.MaxCells;
                if (overLimit && !wave.Shape.Pierce) return;

                float back = wave.Shape.Curve * (side / half) * (side / half);
                int3 cell = grid.ToCell(wave.Origin + wave.Forward * (d - back) + wave.Right * side + wave.Up * height);
                if (!grid.IsSolid(cell) || !wave.Touched.Add(cell)) continue;

                wave.Count++;
                hits.Add(new WaveHit { Cell = cell, Power = wave.Shape.Power, Strength = wave.Strength, NoDebris = overLimit });
            }
        }
    }
}
