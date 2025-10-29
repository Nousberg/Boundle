using UnityEngine;
using Boundle.Core.Input_System;
using Boundle.Core.Environment;
using Boundle.Entities.Abilities;
using Cysharp.Threading.Tasks;

namespace Boundle.Entities
{
    [RequireComponent(typeof(Entity))]
    [RequireComponent(typeof(FlyAbility))]
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerRespawnProvider : MonoBehaviour
    {
        [SerializeField] private float respawnDuration;

        private Entity player => GetComponent<Entity>();
        private Rigidbody rb => GetComponent<Rigidbody>();
        private FlyAbility fly => GetComponent<FlyAbility>();

        private InputMachine input;
        private SceneData sceneData;
        private bool respawning;

        public void Init(InputMachine input, SceneData sceneData)
        {
            this.input = input;
            this.sceneData = sceneData;

            player.OnDeath += () => { RespawnAsync(this.GetCancellationTokenOnDestroy()).Forget(); };
        }
        private async UniTask RespawnAsync(System.Threading.CancellationToken cancellationToken)
        {
            if (respawning)
                yield break;

            input.BlockInput(true);

            respawning = true;

            fly.Deactivate();

            rb.constraints = RigidbodyConstraints.None;
            
            await UniTask.Delay(TimeSpan.FromSeconds(respawnDuration), cancellationToken: cancellationToken);

            input.BlockInput(false);
            player.Heal(player.BaseHealth);

            transform.position = sceneData.PlayersSpawnPosition;
            transform.rotation = sceneData.PlayersSpawnRotation;

            respawning = false;

            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }
}
