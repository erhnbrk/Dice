using UnityEngine;

namespace State_Machine.NPC.States
{
    public class Death : BaseState
    {
        [SerializeField] private AnimationClip animationClip;
        private float duration;

        public override void Enter()
        {
            base.Enter();
            
            core.animator.Play(animationClip.name);
            body.isKinematic = true;
            core.gameObject.layer = LayerMask.NameToLayer("Dead Unit");
        }

        public override void Do()
        {
            base.Do();

            if (time > duration + 2)
            {
                Destroy(core.gameObject);
            }
        }

        public override void SetCore(Core _core)
        {
            base.SetCore(_core);

            duration = animationClip.length;
        }
    }
}