namespace CaveEscape
{
    /// <summary>타격, 충전, 난타에 따른 시야각 변화.</summary>
    public sealed class FovEffect : ICameraEffect
    {
        readonly GameFx _fx;

        public FovEffect(GameFx fx) => _fx = fx;

        public void Apply(ref CameraPose pose) => pose.FovOffset += _fx.FovOffset;
    }
}
