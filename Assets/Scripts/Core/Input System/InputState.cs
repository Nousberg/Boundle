using Boundle.Core.InputSystem;
using R3;
using System.Collections.Generic;
using UnityEngine;

namespace Boundle.Core.Input_System
{
    public abstract class InputState
    {
        public Dictionary<InputHandler.InputBind, bool> ActiveBinds = new Dictionary<InputHandler.InputBind, bool>();
        public Dictionary<InputHandler.InputBind, bool> BoolBinds = new Dictionary<InputHandler.InputBind, bool>();
        public Dictionary<InputHandler.InputBind, Vector2> VectorBinds = new Dictionary<InputHandler.InputBind, Vector2>();

        private readonly Subject<InputHandler.InputBind> inputReceived = new Subject<InputHandler.InputBind>();
        private readonly Subject<InputHandler.InputBind> inputCanceled = new Subject<InputHandler.InputBind>();

        public Observable<InputHandler.InputBind> InputReceived => inputReceived;
        public Observable<InputHandler.InputBind> InputCanceled => inputCanceled;

        public void ToggleInputCancelEvent(InputHandler.InputBind type) => inputCanceled.OnNext(type);
        public void ToggleInputEvent(InputHandler.InputBind type) => inputReceived.OnNext(type);

        public virtual void Dispose()
        {
            inputReceived.Dispose();
            inputCanceled.Dispose();
        }
    }
}
