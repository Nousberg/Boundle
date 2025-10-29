using Boundle.Core.InputSystem;
using UnityEngine;

namespace Boundle.Movement
{
    public class InputSourceSelector : MonoBehaviour
    {
        public bool touchInput;

        [SerializeField] private InputHandler input;

        private void Start()
        {
        }
    }
}