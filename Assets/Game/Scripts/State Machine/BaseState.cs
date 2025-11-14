using UnityEngine;

namespace State_Machine
{
    public abstract class BaseState : MonoBehaviour
    {
        public bool isComplete { get; protected set; }
        public float time => Time.time - startTime;
        
        protected Core core;
        protected float startTime;
        
        protected Rigidbody body => core.body;
        protected Animator animator => core.animator;

        public StateMachine machine;
        public StateMachine parent;
        public BaseState state => machine.state;

        public virtual void Enter() {}
        public virtual void Do() {}
        public virtual void FixedDo() {}
        public virtual void Exit() {}

        public void DoBranch()
        {
            Do();
            if (state == null) return;
            
            state?.DoBranch();
        }
        
        public void FixedDoBranch()
        {
            FixedDo();
            if (state == null) return;
            
            state?.FixedDoBranch();
        }

        public void Set(BaseState newState, bool forceReset = false)
        {
            machine.Set(newState, forceReset);
        }
        
        public virtual void SetCore(Core _core)
        {
            machine = new StateMachine();
            core = _core;
        }

        public void Initialise(StateMachine _parent)
        {
            parent = _parent;
            isComplete = false;
            startTime = Time.time;
        }
    }
}