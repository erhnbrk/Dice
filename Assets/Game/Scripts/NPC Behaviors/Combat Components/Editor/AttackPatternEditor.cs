#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Combat.Editor
{
    [CustomEditor(typeof(AttackPattern))]
    public class AttackPatternEditor : UnityEditor.Editor
    {
        private AttackPattern pattern;
        private GUIStyle centerStyle;
        private GUIStyle activeStyle;
        private GUIStyle inactiveStyle;
        
        private bool forceRepaint = false;

        private void OnEnable()
        {
            pattern = (AttackPattern)target;
            
            // SetupStyles() çağrısı buradan kaldırıldı.
            
            forceRepaint = true;
        }

        public override bool RequiresConstantRepaint()
        {
            if (forceRepaint)
            {
                forceRepaint = false;
                return true; 
            }
            return false;
        }

        // Bu fonksiyon artık sadece OnInspectorGUI içinden çağrılacak.
        private void SetupStyles()
        {
            // Bu satır artık hata vermeyecek çünkü OnInspectorGUI içindeyiz.
            centerStyle = new GUIStyle(GUI.skin.button); 
            centerStyle.normal.background = MakeTexture(Color.yellow);
            centerStyle.hover.background = MakeTexture(Color.yellow * 0.8f);
            centerStyle.fontStyle = FontStyle.Bold;
            
            activeStyle = new GUIStyle(GUI.skin.button);
            activeStyle.normal.background = MakeTexture(pattern.patternColor);
            activeStyle.hover.background = MakeTexture(pattern.patternColor * 0.8f);
            
            inactiveStyle = new GUIStyle(GUI.skin.button);
            inactiveStyle.normal.background = MakeTexture(Color.gray);
            inactiveStyle.hover.background = MakeTexture(Color.gray * 1.2f);
        }
        
        private Texture2D MakeTexture(Color color)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
        
        public override void OnInspectorGUI()
        {
            // EKLENDİ: Stilleri yalnızca null ise ve doğru zamanda oluştur.
            if (centerStyle == null)
            {
                SetupStyles();
            }

            serializedObject.Update();
            
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("patternName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("patternColor"));
            // Renk değiştiğinde stillerin anında güncellenmesi için
            if (EditorGUI.EndChangeCheck())
            {
                // Stilleri yeni renkle yeniden oluştur.
                SetupStyles(); 
            }

            EditorGUILayout.Space();
            
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("gridWidth"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("gridHeight"));
            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                pattern.Clear();
                forceRepaint = true;
            }
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Pattern Editor", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Cross")) { pattern.ApplyPreset(PatternPreset.Cross); EditorUtility.SetDirty(target); }
            if (GUILayout.Button("Line")) { pattern.ApplyPreset(PatternPreset.Line); EditorUtility.SetDirty(target); }
            if (GUILayout.Button("Square")) { pattern.ApplyPreset(PatternPreset.Square3x3); EditorUtility.SetDirty(target); }
            if (GUILayout.Button("Cone")) { pattern.ApplyPreset(PatternPreset.ForwardCone); EditorUtility.SetDirty(target); }
            EditorGUILayout.EndHorizontal();
            
            if (GUILayout.Button("Clear All")) { pattern.Clear(); EditorUtility.SetDirty(target); }
            
            EditorGUILayout.Space();
            
            float buttonSize = 40f;
            float spacing = 2f;
            float totalWidth = pattern.gridWidth * (buttonSize + spacing);
            float totalHeight = pattern.gridHeight * (buttonSize + spacing);
            
            Rect gridRect = GUILayoutUtility.GetRect(totalWidth, totalWidth, totalHeight, totalHeight);
            float startX = gridRect.x + (gridRect.width - totalWidth) / 2;
            float startY = gridRect.y;
            
            // Değişiklikleri kaydetmek için BeginChangeCheck
            EditorGUI.BeginChangeCheck();

            for (int z = pattern.gridHeight - 1; z >= 0; z--)
            {
                for (int x = 0; x < pattern.gridWidth; x++)
                {
                    Rect buttonRect = new Rect(
                        startX + x * (buttonSize + spacing),
                        startY + (pattern.gridHeight - 1 - z) * (buttonSize + spacing),
                        buttonSize,
                        buttonSize
                    );
                    
                    bool isCenter = (x == pattern.CenterX && z == pattern.CenterZ);
                    bool isActive = pattern.IsCellActive(x, z);
                    
                    GUIStyle style = isCenter ? centerStyle : (isActive ? activeStyle : inactiveStyle);
                    string label = isCenter ? "U" : "";
                    
                    if (GUI.Button(buttonRect, label, style))
                    {
                        if (!isCenter)
                        {
                            pattern.ToggleCell(x, z);
                        }
                    }
                }
            }
            
            // Eğer grid üzerinde bir değişiklik yapıldıysa asset'i "kirli" olarak işaretle
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(target);
            }

            // Grid'in altına boşluk ekleyerek diğer elementlerin üzerine binmesini engelle
            GUILayout.Space(totalHeight); 
            
            EditorGUILayout.HelpBox(
                "Click cells to toggle them. Yellow 'U' = Unit position.\n" +
                "Pattern cells rotate with unit facing.",
                MessageType.Info
            );
            
            EditorGUILayout.LabelField($"Active Cells: {pattern.cells.Count}");
            
            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif