using System;
using TMPro;
using UnityEngine;

namespace Game.Scripts.Grid_System
{
    public class TextMeshVisualizer : MonoBehaviour
    {
        private Grid<int> grid;
        public TextMeshPro[,] texts;

        public void SetGrid(Grid<int> grid)
        {
            this.grid = grid;

            texts = new TextMeshPro[grid.Width, grid.Height];

            for (int _x = 0; _x < texts.GetLength(0); _x++)
            {
                for (int _y = 0; _y < texts.GetLength(1); _y++)
                {
                    var _pos = grid.GetWorldPositionCenter(_x, _y);
                    var _val = grid.GetValue(_x, _y);
                    var _textObj = CreateTextObject(_pos, new Vector2(0.5f, 0.5f), transform, _val.ToString());
                    texts[_x, _y] = _textObj;
                }
            }

            grid.onGridChanged += OnGridChanged;
        }

        private void OnDisable()
        {
            grid.onGridChanged -= OnGridChanged;
        }

        private void OnGridChanged(int x, int y, int newVal)
        {
            var _textComponent = texts[x, y];

            _textComponent.text = newVal.ToString();
        }

        public TextMeshPro CreateTextObject(Vector2 pos, Vector2 size, Transform parent, string text)
        {
            var _obj = new GameObject("Text Mesh");
            _obj.transform.position = pos;
            
            _obj.transform.SetParent(parent);

            var _textMeshComponent = _obj.AddComponent<TextMeshPro>();
            _textMeshComponent.GetComponent<RectTransform>().sizeDelta = size;
            _textMeshComponent.alignment = TextAlignmentOptions.Center;
            _textMeshComponent.fontSizeMin = 0;
            _textMeshComponent.fontSizeMax = 10;
            _textMeshComponent.enableAutoSizing = true;
            _textMeshComponent.text = text;

            return _textMeshComponent;
        }
    }
}