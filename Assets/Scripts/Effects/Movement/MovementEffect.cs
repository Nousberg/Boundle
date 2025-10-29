using Boundle.Movement;
using Boundle.Movement.Scriptables;

namespace Boundle.Effects.Movement
{
    public abstract class MovementEffect : Effect
    {
        protected readonly MovementController target;

        public MovementEffect(MovementController target, int duration, float amplifier, bool infinite = false) : base(duration, amplifier, infinite)
        {
            this.target = target;
            target.OnMove += ModifyMovement;
        }

        public abstract void ModifyMovement(MovementData data, ref float speed, ref float flySpeed, ref float runSpeedBoost, ref float jumpPower);
    }
}
