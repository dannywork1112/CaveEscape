namespace CaveEscape
{
    /// <summary>타격 흔들림과 반동.</summary>
    public sealed class ShakeEffect : ICameraEffect
    {
        readonly ScreenShake _shake;

        public ShakeEffect(ScreenShake shake) => _shake = shake;

        public void Apply(ref CameraPose pose)
        {
            pose.Position += _shake.Offset;
            pose.Rotation += _shake.Rotation;
        }
    }
}
