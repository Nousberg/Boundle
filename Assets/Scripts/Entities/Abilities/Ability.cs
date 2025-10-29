using Boundle.Core.Input_System;
using Boundle.Core.InputSystem;
using Boundle.Entities.Abilities.Scriptables;
using Cysharp.Threading.Tasks;
using Photon.Pun;
using R3;
using System;
using UnityEngine;

namespace Boundle.Entities.Abilities
{
    public abstract class Ability : MonoBehaviour
    {
        [SerializeField] private AbilityData data;

        private PhotonView view => GetComponent<PhotonView>();

        private bool toggled;
        private InputState inputSource;
        private readonly CompositeDisposable disposables = new CompositeDisposable();
        private IDisposable activatorDisposable;

        private void IfToggled(InputHandler.InputBind bind)
        {
            if (bind == data.KeyBind)
            {
                toggled = !toggled;

                if (toggled)
                    AbilityActivatorAsync(this.GetCancellationTokenOnDestroy()).Forget();
                if (!toggled)
                    OnDeactivate();
            }

            if (toggled)
                SafeUpdate();
        }

        public void Init(InputState inputSource)
        {
            this.inputSource = inputSource;
            inputSource.InputReceived.Subscribe(IfToggled).AddTo(disposables);
            OnInit();
        }

        public void Activate()
        {
            toggled = true;
            AbilityActivatorAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        public void Deactivate()
        {
            toggled = false;
            activatorDisposable?.Dispose();
            OnDeactivate();
        }

        private async UniTask AbilityActivatorAsync(System.Threading.CancellationToken cancellationToken)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(data.StartDelay), cancellationToken: cancellationToken);
            ToggleAbility();

            if (data.Duration != float.PositiveInfinity)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(data.Duration), cancellationToken: cancellationToken);
                OnDeactivate();
            }
        }

        protected abstract void OnDeactivate();
        protected abstract void ToggleAbility();
        protected virtual void OnInit() { }
        protected virtual void SafeUpdate() { }

        private void OnDestroy()
        {
            disposables.Dispose();
            activatorDisposable?.Dispose();
        }
    }
}
