using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Data
{
    public class RelativeGridPosition : ScriptableObject
    {
        public int range;
        public List<Vector2> relativePositions;

        public void AddPosition(Vector2 pos)
        {
            relativePositions.Add(pos);
        }

        public void RemovePosition(Vector2 pos)
        {
            relativePositions.Remove(pos);
        }
        
        public List<Vector2> GetRelativePositions() => relativePositions;
    }
}