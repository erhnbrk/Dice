using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Scripts.Grid_System
{
    public class TilemapRules : MonoBehaviour
    {
        public enum TileMode
        {
            Shader,
            Object,
            Both
        }

        public TileMode tileMode;
        public GameObject tile;
        public Material gridMaterial;
        
        
        private Grid<int> grid;
        
        public void SetGrid(Grid<int> grid)
        {
            this.grid = grid;

            if(tileMode is TileMode.Object or TileMode.Both)
            {
                StartCoroutine(CreateTiles());
            }
            else if(tileMode is TileMode.Shader or TileMode.Both)
            {
                gridMaterial.SetVector("_GridSize", new Vector4(grid.Width + 1, grid.Height + 1));
            }
        }

        public IEnumerator CreateTiles()
        {
            for (int _x = 0; _x < grid.Width; _x++)
            {
                for (int _z = 0; _z < grid.Height; _z++)
                {
                    var _pos = grid.GetWorldPositionCenter(_x, _z);
                    CreateTileObject(_pos);
                    yield return new WaitForSeconds(.05f);
                }
            }
        }
        
        public void CreateTileObject(Vector3 pos)
        {
            GameObject _objToCreate = tile;

            pos.y = 1f;
            var _tileObj = Instantiate(_objToCreate, pos, Quaternion.identity);
            _tileObj.transform.SetParent(transform);
            
            var _targetPos = new Vector3(_tileObj.transform.position.x, -0.05f, _tileObj.transform.position.z);

            _tileObj.transform.position = _targetPos;
            // StartCoroutine(PlaceTileInPlace(tileObj.transform));
        }

        public AnimationCurve tileAnimationCurve;
        public IEnumerator PlaceTileInPlace(Transform obj)
        {
            var _startPos = obj.transform.position;
            var _targetPos = new Vector3(_startPos.x, -0.05f, _startPos.z);
            
            var _duration = .25f;
            var _elapsedTime = 0f;

            while (_elapsedTime < _duration)
            {
                var _t = tileAnimationCurve.Evaluate(_elapsedTime / _duration);
                obj.position = Vector3.Lerp(_startPos, _targetPos, _t);
                _elapsedTime += Time.deltaTime;
                yield return null;
            }

        }

    }
}