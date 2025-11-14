using UnityEngine;

namespace State_Machine.NPC.States
{
    public class Navigate : BaseState
    {
        public Vector3 destination;
        public float speed = 2f;
        public float threshold = 0.1f;
        public AnimationClip animationClip;

        public override void Enter()
        {
            if(core.animator != null)
                core.animator.Play(animationClip.name);

            core.FaceDirection(destination);
        }

        public override void Do()
        {
            if(Vector3.Distance(core.transform.position, destination) < threshold)
            {
                isComplete = true;
            }
        }
        
        public override void FixedDo()
        {
            if (isComplete)
            {
                return;
            }
            var direction = (destination - core.transform.position).normalized;
            direction.y = 0;
            var velocity = new Vector3(direction.x * speed, 0, 0);
            body.linearVelocity = velocity;
        }

        public void SetDestination(Vector2 destination)
        {
            this.destination = destination;
        }
    }
}