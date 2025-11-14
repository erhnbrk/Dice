using Game.Scripts.NPC_Behaviors.Combat_Components;
using UnityEngine;

namespace State_Machine.NPC.States
{
    public class CombatState : BaseState
    {
        public Attack attackState;
        public IdleState idleState;
        
        public override void Enter()
        {
            base.Enter();
            Set(attackState);
        }

        public override void Do()
        {
            base.Do();

            if (state.isComplete)
            {
                if(state == attackState) Set(idleState);
                else Set(attackState);
            }
        }
    }
}