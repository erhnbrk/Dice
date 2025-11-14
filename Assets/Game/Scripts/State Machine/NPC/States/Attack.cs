using Game.Scripts.NPC_Behaviors.Combat_Components;
using UnityEngine;

namespace State_Machine.NPC.States
{
    public class Attack : BaseState
    {
        public AnimationClip animationClip;
        private AttackStrategy _attackStrategy;
        private Core target;
        private float animationTime;
        
        public override void Enter()
        {
            base.Enter();
            core.body.linearVelocity = Vector3.zero;
            core.animator.Play(animationClip.name);
        }

        public override void Do()
        {
            base.Do();

            if (time > animationTime) isComplete = true;
        }

        public void SetTarget(Core target)
        {
            this.target = target;
        }

        public override void SetCore(Core _core)
        {
            base.SetCore(_core);
            animationTime = animationClip.length;
        }
    }
}