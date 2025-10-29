using Boundle.Entities;
using UnityEngine;

namespace Boundle.Spawning
{
    [RequireComponent(typeof(Entity))]
    public class SummonableEnemy : Summonable
    {
        Entity e => GetComponent<Entity>();

        public override void Initialize(GameObject metaObject) => e.Init();
    }
}
