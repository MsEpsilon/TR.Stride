using Stride.Rendering;

namespace TR.Stride
{
    [EffectKeys]
    public static class AtmosphereMaterialKeys
    {
        public static readonly ValueParameterKey<bool> DisableAerialPerspective = ParameterKeys.NewValue<bool>(false, "TR.Stride.DisableAerialPerspective");
    }
}
