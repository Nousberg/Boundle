using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Boundle.Ui.Player
{
    public class SpawnableElement : MonoBehaviour
    {
        [field: SerializeField] public Image Icon { get; private set; }
        [field: SerializeField] public TextMeshProUGUI Name { get; private set; }
    }
}
