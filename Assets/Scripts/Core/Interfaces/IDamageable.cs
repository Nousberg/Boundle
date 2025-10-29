using Boundle.Entities;

namespace Boundle.Core.Interfaces
{
    public interface IDamageable
    {
        void TakeDamage(float amount, Entity attacker, DamageData.DamageType type);
    }
}
