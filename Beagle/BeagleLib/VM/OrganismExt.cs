using BeagleLib.Agent;
using BeagleLib.Engine;
using BeagleLib.Engine.FitFunc;
using System.Runtime.CompilerServices;
using BeagleLib.Util;

namespace BeagleLib.VM;

public static class OrganismExt
{
    #region Comparision Methods
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsBetterThanMeByAccuracyRecalculatedMoreThanOnceAndLength(this Organism? me, Organism other)
    {
        return me == null || 
               me.Score < other.Score ||
               me.Score == other.Score && !me.IsRecalculatedMoreThanOnce && other.IsRecalculatedMoreThanOnce ||
               me.Score == other.Score && me.IsRecalculatedMoreThanOnce == other.IsRecalculatedMoreThanOnce && me.Commands.Length > other.Commands.Length;
    }
    
    public static void UpdateScoreByAveraging<TFitFunc>(this Organism me, float[][] inputsArray, float[] correctOutputs, TFitFunc fitFunc) where TFitFunc : struct, IFitFunc
    {
        MainKernel.UpdateOrganismScoreByAveraging(me, inputsArray, correctOutputs, fitFunc);
    }
    #endregion
}