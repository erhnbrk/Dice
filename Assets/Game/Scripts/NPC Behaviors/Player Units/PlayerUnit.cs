using System;
using Game.Scripts.Grid_System;
using Game.Scripts.NPC_Behaviors.Common;
using State_Machine;
using State_Machine.NPC.States;
using UnityEngine.Serialization;


public class PlayerUnit : Core
{
    public IdleState idleState;
    [FormerlySerializedAs("attackState")] public CombatState combatStateState;
    public Death deathState;
    

    private void Start()
    {
        SetupInstances();
        Set(idleState);

        health.onDeath += OnDeath;
        vision.EnemiesDetected += EnemyDetected;
        vision.EnemiesLost += EnemyLost;
    }
    
    private void OnDeath(Health obj)
    {
        health.onDeath -= OnDeath;
        vision.EnemiesDetected -= EnemyDetected;
        vision.EnemiesLost -= EnemyLost;
        
        Set(deathState);
    }

    private void EnemyLost()
    {
        Set(idleState);
    }

    private void EnemyDetected()
    {
        Set(combatStateState, true);
    }
    
    private void Update()
    {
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