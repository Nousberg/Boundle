using UnityEngine;
using Boundle.Ui.Player;
using Boundle.Ui.Crosshair;

namespace Boundle.Inventory.Scriptables
{
    [CreateAssetMenu(fileName = "BaseItemData", menuName = "ScriptableObjects/Inventory/BaseItemData")]
    public class BaseItemData : ScriptableObject
    {
        [field: SerializeField] public bool Dropable { get; private set; }
        [field: SerializeField] public int Id { get; private set; }
        [field: SerializeField] public float Weight { get; private set; }
        [field: SerializeField] public Vector3 ColliderScale { get; private set; }
        [field: SerializeField] public CrosshairController.Crosshair Crosshair { get; private set; }
        [field: SerializeField] public CrosshairController.Crosshair ActionCrosshair { get; private set; }
        [field: SerializeField] public string prefab { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}
