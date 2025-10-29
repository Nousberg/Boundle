using System;
using Boundle.Core.Environment.Scriptables;

namespace Boundle.Core.Environment
{
    [Serializable]
    public class EnterableLiquidEffect
    {
        public EnterableLiquidData.Effect effectType;
        public bool infinite;
        public float amplifier;
        public int duration;
    }
}
