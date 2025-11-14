using System;
using Game.Scripts.Combat;
using Game.Scripts.NPC_Behaviors.Common;
using State_Machine;
using UnityEngine;

namespace Game.Scripts.NPC_Behaviors.Combat_Components
{
    public class AttackStrategy : ScriptableObject
    {
        public float damage;
        public virtual void Execute(AttackExecutor executor, Core attacker, AttackPattern pattern) { }
    }
}