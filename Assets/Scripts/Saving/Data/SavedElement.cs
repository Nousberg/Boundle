using System;

namespace Boundle.Saving.Data
{
    [Serializable]
    public class SavedElement
    {
        public int networkId;

        public SavedElement(int networkId)
        {
            this.networkId = networkId;
        }
    }
}
