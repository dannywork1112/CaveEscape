using UnityEngine;

namespace CaveEscape
{
    /// <summary>파편, 먼지, 불꽃, 흡입 줄기 입자를 뿜는다.</summary>
    public sealed class FxParticles
    {
        readonly ParticleSystem _chips, _dust, _sparks, _puff;

        /// <summary>청소기 흡입 줄기.</summary>
        public ParticleSystem Stream { get; }

        public FxParticles(Transform parent, RuntimeResources resources)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

            Material hard = resources.Own(new Material(shader) { mainTexture = resources.Own(ParticleFactory.SquareTexture()) });
            Material soft = resources.Own(new Material(shader) { mainTexture = resources.Own(ParticleFactory.SoftTexture()) });

            ParticleRules rules = GameData.Particles;
            _chips = ParticleFactory.Create(parent, "Fx Chips", hard, rules.Chips.Layer);      // 조각 파편
            _dust = ParticleFactory.Create(parent, "Fx Dust", soft, rules.Dust.Layer);    // 먼지
            _sparks = ParticleFactory.Create(parent, "Fx Sparks", hard, rules.Sparks.Layer);   // 불꽃
            Stream = ParticleFactory.Create(parent, "Fx Suck", hard, rules.Suck);        // 흡입 줄기
            _puff = ParticleFactory.Create(parent, "Fx Puff", soft, rules.Puff.Layer);         // 입구 주변 연기
        }

        static ParticleRules Rules => GameData.Particles;

        public void Chips(Vector3 point, Vector3 normal, int count, Color wall)
        {
            ParticleRules r = Rules;
            Color baseColor = Color.Lerp(wall, Color.white, r.Chips.Tint);
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = (normal * r.Chips.NormalWeight + Random.insideUnitSphere).normalized;
                var e = new ParticleSystem.EmitParams
                {
                    position = point + Random.insideUnitSphere * r.Chips.Scatter,
                    velocity = dir * Random.Range(r.Chips.Speed.x, r.Chips.Speed.y),
                    startLifetime = Random.Range(r.Chips.Life.x, r.Chips.Life.y),
                    startSize = Random.Range(r.Chips.Size.x, r.Chips.Size.y),
                    startColor = new Color(baseColor.r * Random.Range(r.Chips.Shade.x, r.Chips.Shade.y), baseColor.g * Random.Range(r.Chips.Shade.x, r.Chips.Shade.y), baseColor.b * Random.Range(r.Chips.Shade.x, r.Chips.Shade.y), 1f),
                    rotation = Random.Range(0f, 360f),
                    angularVelocity = Random.Range(-r.Chips.Spin, r.Chips.Spin),
                };
                _chips.Emit(e, 1);
            }
        }

        public void Dust(Vector3 point, Vector3 normal, int count, Color wall)
        {
            ParticleRules r = Rules;
            Color c = Color.Lerp(wall, r.Dust.Color, r.Dust.Blend);
            c.a = r.Dust.Alpha;
            for (int i = 0; i < count; i++)
                Puff(point + Random.insideUnitSphere * r.Dust.Scatter, (normal + Random.insideUnitSphere * r.Dust.Spread) * Random.Range(r.Dust.Speed.x, r.Dust.Speed.y), Random.Range(r.Dust.Size.x, r.Dust.Size.y), Random.Range(r.Dust.Life.x, r.Dust.Life.y), c, 1);
        }

        public void Spark(Vector3 point, Vector3 normal, int count, float speed)
        {
            ParticleRules r = Rules;
            for (int i = 0; i < count; i++)
            {
                Vector3 dir = (normal * r.Sparks.NormalWeight + Random.insideUnitSphere).normalized;
                var e = new ParticleSystem.EmitParams
                {
                    position = point,
                    velocity = dir * Random.Range(speed * r.Sparks.Speed.x, speed * r.Sparks.Speed.y),
                    startLifetime = Random.Range(r.Sparks.Life.x, r.Sparks.Life.y),
                    startSize = Random.Range(r.Sparks.Size.x, r.Sparks.Size.y),
                    startColor = Color.Lerp(r.Sparks.ColorFrom, r.Sparks.ColorTo, Random.value),
                };
                _sparks.Emit(e, 1);
            }
        }

        public void Puff(Vector3 position, Vector3 velocity, float size, float life, Color color, int count)
        {
            // 카메라에 너무 가까운 연기는 옅게 하거나 만들지 않는다 (먼지 구름이 화면을 덮는 것을 막는다)
            Camera cam = Camera.main;
            if (cam != null)
            {
                float d = Vector3.Distance(cam.transform.position, position);
                if (d < Rules.Puff.HideDistance) return;
                if (d < Rules.Puff.FadeDistance) color.a *= Mathf.Clamp01((d - Rules.Puff.HideDistance) / (Rules.Puff.FadeDistance - Rules.Puff.HideDistance));
            }
            for (int i = 0; i < count; i++)
            {
                var e = new ParticleSystem.EmitParams
                {
                    position = position,
                    velocity = velocity,
                    startLifetime = life,
                    startSize = size,
                    startColor = color,
                    rotation = Random.Range(0f, 360f),
                };
                _puff.Emit(e, 1);
            }
        }

        /// <summary>벽에서 떨어지는 돌가루 한 알.</summary>
        public void Rubble(Vector3 point, Vector3 normal, Color wall)
        {
            ParticleRules r = Rules;
            Vector3 p = point + normal * Random.Range(r.Rubble.Normal.x, r.Rubble.Normal.y) + Vector3.up * Random.Range(r.Rubble.Height.x, r.Rubble.Height.y) + Random.insideUnitSphere * r.Rubble.Scatter;
            if (Random.value < r.Rubble.ChipChance)
            {
                var e = new ParticleSystem.EmitParams
                {
                    position = p,
                    velocity = new Vector3(Random.Range(-r.Rubble.Drift, r.Rubble.Drift), Random.Range(r.Rubble.Fall.x, r.Rubble.Fall.y), Random.Range(-r.Rubble.Drift, r.Rubble.Drift)),
                    startLifetime = Random.Range(r.Rubble.ChipLife.x, r.Rubble.ChipLife.y),
                    startSize = Random.Range(r.Rubble.ChipSize.x, r.Rubble.ChipSize.y),
                    startColor = Color.Lerp(wall, Color.white, r.Rubble.Tint),
                    rotation = Random.Range(0f, 360f),
                    angularVelocity = Random.Range(-r.Rubble.Spin, r.Rubble.Spin),
                };
                _chips.Emit(e, 1);
            }
            else
            {
                Color c = Color.Lerp(wall, r.Dust.Color, r.Rubble.DustBlend);
                c.a = r.Rubble.DustAlpha;
                Puff(p, new Vector3(0f, Random.Range(r.Rubble.DustFall.x, r.Rubble.DustFall.y), 0f), Random.Range(r.Rubble.DustSize.x, r.Rubble.DustSize.y), Random.Range(r.Rubble.DustLife.x, r.Rubble.DustLife.y), c, 1);
            }
        }
    }
}
