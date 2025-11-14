using System;
using State_Machine.NPC.States;

namespace State_Machine.NPC
{
    public class NPC : Core
    {
        public Patrol patrol;

        private void Awake()
        {
            SetupInstances();
            
            if(patrol)
                Set(patrol);
        }

        private void Update()
        {
            if (!state) return;
            if (state.isComplete)
            {
                
            }

            state?.DoBranch();
        }

        private void FixedUpdate()
        {
            state?.FixedDoBranch();
        }
    }
}