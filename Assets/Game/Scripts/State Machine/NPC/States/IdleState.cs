using UnityEngine;
using UnityEngine.Serialization;

namespace State_Machine.NPC.States
{
    public class IdleState : BaseState
    {
        public AnimationClip animationClip;
        public float duration = -1;
        public override void Enter()
        {
            if(core.animator != null)
                core.animator.Play(animationClip.name);
        }

        public override void Do()
        {
            base.Do();

            if (Mathf.Approximately(duration, -1)) return;

            if (time > duration) isComplete = true;
        }
    }
}