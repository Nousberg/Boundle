using Boundle.Core.Environment;
using Photon.Pun;
using System;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using R3;

namespace Boundle.Spawning
{
    [RequireComponent(typeof(SceneData))]
    public class Summonables : MonoBehaviour
    {
        [field: SerializeField] public List<Summonable> SummonableObjects { get; private set; } = new List<Summonable>();

        private readonly Subject<GameObject> onSummonedSubject = new Subject<GameObject>();
        public Observable<GameObject> OnSummoned => onSummonedSubject;
        private readonly Subject<int> onDestroyedSubject = new Subject<int>();
        public Observable<int> OnDestroyed => onDestroyedSubject;

        public List<GameObject> SummonedObjects { get; private set; } = new List<GameObject>();

        public GameObject Summon(int id, Vector3 pos, Vector3 scale, Quaternion rot, Transform parent = null, bool hasOwner = true)
        {
            Summonable findedObject = SummonableObjects.Find(n => n.ObjectId == id);

            if (findedObject != null)
            {
                GameObject obj = new GameObject();

                Destroy(obj);

                if (hasOwner)
                    obj = PhotonNetwork.Instantiate(findedObject.name, pos, rot);
                else
                    obj = PhotonNetwork.InstantiateRoomObject(findedObject.name, pos, rot);

                obj.transform.localScale = scale;
                obj.transform.parent = parent;
                obj.transform.localPosition += findedObject.SpawnOffset;

                Summonable data = obj.GetComponent<Summonable>();

                data.Initialize(gameObject);
                SummonedObjects.Add(obj);
                onSummonedSubject.OnNext();
                HandleObjDestroyAsync(obj, this.GetCancellationTokenOnDestroy()).Forget();
                return obj;
            }

            return null;
        }
        private async UniTask HandleObjDestroyAsync(GameObject obj, System.Threading.CancellationToken cancellationToken)
        {
            int objectId = obj.GetInstanceID();
            yield return new WaitUntil(() => obj == null);
            onDestroyedSubject.OnNext();
            SummonedObjects.Remove(obj);
        }
        private void OnDestroy()
        {
            onSummonedSubject.Dispose();
            onDestroyedSubject.Dispose();
        }
    }
}