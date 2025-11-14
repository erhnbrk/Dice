using System;
using TeamCrackin.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Grid_System
{
    public class GridTest : Singleton<GridTest>
    {
        public GridData gridData;
        public Grid<int> grid;
        public TilemapRules tileVisualizer;

        protected override void Awake()
        {
            base.Awake();
            var _origin = gridData.origin;
            var _width = gridData.width;
            var _height = gridData.height;
            var _cellSize = gridData.cellSize;

            var _grid = new Grid<int>(_width, _height, _cellSize, _origin.position, () => 1);
            tileVisualizer.SetGrid(_grid);
            grid = _grid;
        }
        
        private void Update()
        {
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            
            var _mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            grid.SetValue(_mousePos, grid.GetValue(_mousePos) + 1);
        }
    }

    [Serializable]
    public class GridData
    {
        public Transform origin;
        public int width;
        public int height;
        public float cellSize;
    }
}