using UnityEngine;

namespace Boundle.Ui.Effects.Sciptables
{

    [CreateAssetMenu(fileName = "EffectUiData", menuName = "ScriptableObjects/Ui/EffectUiData")]
    public class EffectUiData : ScriptableObject
    {
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}
