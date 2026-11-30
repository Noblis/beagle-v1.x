using BeagleLib.Engine;
using BeagleLib.VM;

namespace Run.Feynman100;

public abstract class FeynmanMLSetup : MLSetup
{
    #region Overrides
    //use point-to-point fit func
    //public sealed override int TargetColonySize(int generation)
    //{
    //    if (generation % 1500 < 20) return 10_000_000;
    //    return 1_000_000;
    //}

    //public sealed override int TargetColonySize(int generation)
    //{
    //    var remainder = generation % 525;
    //    if (remainder < 25) return 5_000_000;
    //    return 250_000;
    //}
    public sealed override int TargetColonySize(int generation)
    {
        if (generation < 5000)
        {
            if (generation % 2000 < 20) return 5_000_000;
        }
        else
        {
            if (generation % 1000 < 50) return 25_000_000;
        }

        return 300_000;
    }

    public sealed override long TotalBirthsToResetColonyIfNoProgress => 1_000_000_000;
    public sealed override OpEnum[] GetAllowedOperations() => base.GetAllowedOperations().Where(x => x != OpEnum.Cbrt && x != OpEnum.Cube && x != OpEnum.Pow).ToArray();
    #endregion
}