using Boundle.Saving.Data;
using System;

namespace Boundle.Saving
{
    [Serializable]
    public class SavedGame
    {
        public SavedSettings settings;

        public SavedGame(SavedSettings settings)
        {
            this.settings = settings;
        }
    }
}
