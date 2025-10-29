using Boundle.Ui.Multiplayer.Scriptables;
using System.Collections.Generic;
using UnityEngine;

namespace Boundle.Ui.Multiplayer
{
    public class SceneInfo : MonoBehaviour
    {
        [field: SerializeField] public List<UiSceneData> Scenes { get; private set; } = new List<UiSceneData>();
    }
}
