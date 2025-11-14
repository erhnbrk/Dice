using UnityEngine;
using System.Collections.Generic;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Game.Scripts.Combat
{
    [System.Serializable]
    public struct PatternCell
    {
        public int x;
        public int z;
        
        public PatternCell(int x, int z)
        {
            this.x = x;
            this.z = z;
        }
    }
    
    [CreateAssetMenu(fileName = "AttackPattern", menuName = "Combat/Attack Pattern")]
    public class AttackPattern : ScriptableObject
    {
        [Header("Pattern Settings")]
        public string patternName = "New Pattern";
        public Color patternColor = Color.red;
        
        [Header("Grid Size")]
        [Range(1, 9)]
        public int gridWidth = 5;
        [Range(1, 9)]
        public int gridHeight = 5;
        
        [HideInInspector]
        public List<PatternCell> cells = new List<PatternCell>();
        
        // Center position (where the unit stands)
        public int CenterX => gridWidth / 2;
        public int CenterZ => gridHeight / 2;
        
        // Get world positions relative to a unit's position and facing direction
        public List<Vector3> GetWorldPositions(Vector3 unitPosition, int facingDirection)
        {
            List<Vector3> positions = new List<Vector3>();
            
            foreach (var cell in cells)
            {
                // Get offset from center
                int offsetX = cell.x - CenterX;
                int offsetZ = cell.z - CenterZ;
                
                // Apply facing direction rotation
                Vector3 rotatedOffset = RotateOffset(offsetX, offsetZ, facingDirection);
                
                // Add to unit position
                positions.Add(unitPosition + rotatedOffset);
            }
            
            return positions;
        }
        
        private Vector3 RotateOffset(int x, int z, int facingDirection)
        {
            // facingDirection: 1 = right (+X), -1 = left (-X)
            // For 2D rotation on XZ plane
            if (facingDirection == 1)
            {
                return new Vector3(x, 0, z);
            }
            else // facingDirection == -1
            {
                return new Vector3(-x, 0, z);
            }
        }
        
        // Check if a cell is part of the pattern
        public bool IsCellActive(int x, int z)
        {
            return cells.Any(c => c.x == x && c.z == z);
        }
        
        // Toggle a cell in the pattern
        public void ToggleCell(int x, int z)
        {
            var cell = new PatternCell(x, z);
            
            // Don't allow toggling the center cell (unit position)
            if (x == CenterX && z == CenterZ)
                return;
            
            int index = cells.FindIndex(c => c.x == x && c.z == z);
            if (index >= 0)
            {
                cells.RemoveAt(index);
            }
            else
            {
                cells.Add(cell);
            }
            
            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            #endif
        }
        
        // Clear all cells
        public void Clear()
        {
            cells.Clear();
            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            #endif
        }
        
        // Preset patterns
        public void ApplyPreset(PatternPreset preset)
        {
            cells.Clear();
            
            switch (preset)
            {
                case PatternPreset.Cross:
                    // + shape
                    for (int i = 0; i < gridWidth; i++)
                    {
                        if (i != CenterX) cells.Add(new PatternCell(i, CenterZ));
                    }
                    for (int i = 0; i < gridHeight; i++)
                    {
                        if (i != CenterZ) cells.Add(new PatternCell(CenterX, i));
                    }
                    break;
                    
                case PatternPreset.Line:
                    // Horizontal line
                    for (int i = 0; i < gridWidth; i++)
                    {
                        if (i != CenterX) cells.Add(new PatternCell(i, CenterZ));
                    }
                    break;
                    
                case PatternPreset.Square3x3:
                    // 3x3 square around center
                    for (int x = CenterX - 1; x <= CenterX + 1; x++)
                    {
                        for (int z = CenterZ - 1; z <= CenterZ + 1; z++)
                        {
                            if ((x != CenterX || z != CenterZ) && 
                                x >= 0 && x < gridWidth && z >= 0 && z < gridHeight)
                            {
                                cells.Add(new PatternCell(x, z));
                            }
                        }
                    }
                    break;
                    
                case PatternPreset.ForwardCone:
                    // Triangle/cone shape forward
                    cells.Add(new PatternCell(CenterX + 1, CenterZ));
                    cells.Add(new PatternCell(CenterX + 2, CenterZ));
                    cells.Add(new PatternCell(CenterX + 2, CenterZ - 1));
                    cells.Add(new PatternCell(CenterX + 2, CenterZ + 1));
                    break;
            }
            
            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif
        }
    }
    
    public enum PatternPreset
    {
        Cross,
        Line,
        Square3x3,
        ForwardCone
    }
}