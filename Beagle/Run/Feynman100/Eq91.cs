using BeagleLib.Util;

namespace Run.Feynman100;

public class Eq91 : FeynmanMLSetup
{
    #region Overrides
    public override (float[], float) GetNextInputsAndCorrectOutput(float[] inputs)
    {
        var u = Rnd.Random.NextSingle() * 10 - 5;
        var bx = Rnd.Random.NextSingle() * 10 - 5;
        var by = Rnd.Random.NextSingle() * 10 - 5;
        var bz = Rnd.Random.NextSingle() * 10 - 5;
        
        inputs[0] = u;
        inputs[1] = bx;
        inputs[2] = by;
        inputs[3] = bz;

        var result = u * MathF.Sqrt(bx*bx + by*by + bz*bz);
        return (inputs, result);
    }
    public override string[] GetInputLabels()
    {
        return ["u", "Bx", "By", "Bz"];
    }
    #endregion
}