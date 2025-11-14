using UnityEngine;

namespace Game.Scripts.Data
{
    [CreateAssetMenu(menuName = "Team Crackin'/New Unit", fileName = "New Unit")]
    public class Entity : ScriptableObject
    {
        public string unitName;
        public Sprite sprite;
        public GameObject prefab;
    }
}