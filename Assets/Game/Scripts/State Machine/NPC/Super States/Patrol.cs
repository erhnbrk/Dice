using UnityEngine;

namespace State_Machine.NPC.States
{
    public class Patrol : BaseState
    {
        public Navigate navigate;
        public IdleState idle;
        
        public Transform anchor1;
        public Transform anchor2;
        
        private void GoToNextDestination()
        {
            float randomSpot = Random.Range(anchor1.position.x, anchor2.position.x);
            navigate.destination = new Vector2(randomSpot, core.transform.position.y);
            Set(navigate, true);
        }
        public override void Enter()
        {
            GoToNextDestination();
        }

        public override void Do()
        {
            if (machine.state == navigate)
            { // Idle
                if(navigate.isComplete)
                {
                    Set(idle, true);
                    body.linearVelocity = new Vector3(0, 0, 0);
                }
            }
            else
            { // Navigate
                if(machine.state.time > 1f)
                {
                    GoToNextDestination();
                }
            }
        }
    }
}