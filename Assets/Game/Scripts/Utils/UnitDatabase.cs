using System.Collections.Generic;
using Game.Scripts.Data;
using UnityEditor;
using UnityEngine;

namespace TeamCrackin.Utils
{
    [CreateAssetMenu(menuName = "Team Crackin'/Unit Database", fileName = "Unit Database")]
    [FilePath("Assets/Game/Data/Units/Unit Database.asset", FilePathAttribute.Location.PreferencesFolder)]
    public class UnitDatabase : ScriptableObject
    {
        private const string DatabasePath = "Data/Unit Database"; 
        private static UnitDatabase _instance;

        public static UnitDatabase Instance
        {
            get
            {
                if (_instance == null)
                {
                    // Try to load the instance from Resources
                    _instance = Resources.Load<UnitDatabase>(DatabasePath);

                    // If it's still null, it means the asset doesn't exist at the specified path.
                    // In a production game, you'd typically want to ensure this asset exists.
                    // For development, you might create it programmatically, but it's not ideal
                    // for assets that are meant to be configured in the editor.
                    if (_instance == null)
                    {
                        Debug.LogError($"UnitDatabase not found at path: Resources/{DatabasePath}.asset");
                    }
                }
                return _instance;
            }
        }

        [SerializeField] private List<Entity> allPlayerUnits;
        [SerializeField] private List<Entity> allEnemyUnits;
        
        public Entity GetRandomPlayerUnit()
        {
            var randomIndex = Random.Range(0, allPlayerUnits.Count);
            Debug.Log($"random index: {randomIndex}");
            return allPlayerUnits[randomIndex];
        }
        
        public Entity GetPlayerUnit(int index)
        {
            if(index >= 0 && index < allPlayerUnits.Count)
                return allPlayerUnits[index];

            return null;
        }
        
        public Entity GetRandomEnemyUnit()
        {
            var randomIndex = Random.Range(0, allEnemyUnits.Count);
            Debug.Log($"randomIndex: {randomIndex}");
            return allEnemyUnits[randomIndex];
        }

    }
}