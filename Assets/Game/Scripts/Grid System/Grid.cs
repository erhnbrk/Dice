using System;
using UnityEngine;

public class Grid<T>
{
    private int width;
    public int Width => width;
    
    private int height;
    public int Height => height;
    
    private float cellSize;
    public float CellSize => cellSize;

    private Vector3 originPosition;

    private T[,] gridArray;

    public Action<int, int, T> onGridChanged;


    public Grid(int width, int height, float cellSize, Vector3 originPosition, Func<T> createGridObject)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPosition = originPosition;

        gridArray = new T[width, height];

        for (int _x = 0; _x < width; _x++)
        {
            for (int _z = 0; _z < height; _z++)
            {
                gridArray[_x, _z] = createGridObject();
            }
        }

        Draw();
    }

    public Vector3 GetWorldPosition(int x, int z)
    {
        return new Vector3(x, 0, z) * cellSize + originPosition;
    }
    
    public Vector3 GetWorldPositionCenter(int x, int z)
    {
        return new Vector3(x, 0, z) * cellSize + originPosition + new Vector3(cellSize / 2, 0, cellSize / 2);
    }

    public void GetXZ(Vector3 worldPosition, out int x, out int z)
    {
        x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
        z = Mathf.FloorToInt((worldPosition - originPosition).z / cellSize);
    }

    public void SetValue(int x, int z, T val)
    {
        if(!IsInBounds(x, z)) return;
        gridArray[x, z] = val;
        
        onGridChanged?.Invoke(x, z, val);
    }

    public void SetValue(Vector3 worldPosition, T val)
    {
        int _x, _z;
        GetXZ(worldPosition, out _x, out _z);
        SetValue(_x, _z, val);
    }

    public T GetValue(int x, int z)
    {
        if(!IsInBounds(x, z)) return default;

        return gridArray[x, z];
    }

    public T GetValue(Vector3 worldPosition)
    {
        int _x, _z;
        GetXZ(worldPosition, out _x, out _z);

        return GetValue(_x, _z);

    }

    private bool IsInBounds(int x, int z)
    {
        return x >= 0 && z >= 0 && x < width && z < height;
    }

    private void Draw()
    {
        for (int _x = 0; _x < gridArray.GetLength(0); _x++)
        {
            for (int _z = 0; _z < gridArray.GetLength(1); _z++)
            {
                var _pos = GetWorldPosition(_x, _z);
                var _posNextHorizontal = GetWorldPosition(_x + 1, _z);
                var _posNextVertical = GetWorldPosition(_x, _z + 1);
                Debug.DrawLine(_pos, _posNextHorizontal, Color.white, 99999f);
                Debug.DrawLine(_pos, _posNextVertical, Color.white, 99999f);
            }
        }
        
        Debug.DrawLine(GetWorldPosition(width, 0), GetWorldPosition(width, height), Color.white, 99999f);
        Debug.DrawLine(GetWorldPosition(0, height), GetWorldPosition(width, height), Color.white, 99999f);
    }
}


