using UnityEngine;

public class Grid
{
    private int[,] _grid;
    private float _cellSize;
    private int _width;
    private int _height;
    
    public Grid(int width, int height, int cellSize)
    {
        _width = width;
        _height = height;
        _grid = new int[width, height];
        _cellSize = cellSize;
        
        var parent  = new GameObject("Grid");
        for (int i = 0; i < _grid.GetLength(0); i++)
        {
            for (int j = 0; j < _grid.GetLength(1); j++)
            {
                var obj = Utils.Utils.CreateWorldText(parent.transform, GetCellCenterWorldPosition(new Vector3(i,0,j)), 32f, $"{i},{j}", Color.black);
                obj.transform.eulerAngles = new Vector3(90, 0, 0);
                Debug.DrawLine(GetWorldPosition(new Vector3(i,0,j)),GetWorldPosition(new Vector3(i,0,j+1)),Color.blue, 100f);
                Debug.DrawLine(GetWorldPosition(new Vector3(i,0,j)),GetWorldPosition(new Vector3(i+1,0,j)),Color.blue, 100f);
            }
        }
        Debug.DrawLine(GetWorldPosition(new Vector3(0, 0, _height)), GetWorldPosition(new Vector3(_width, 0, _height)), Color.blue, 100f);
        Debug.DrawLine(GetWorldPosition(new Vector3(_width, 0, 0)), GetWorldPosition(new Vector3(_width, 0, _height)), Color.blue, 100f);
    }

    public Vector3 GetWorldPosition(Vector3 position)
    {
        return position * _cellSize;
    }

    public Vector3 GetCellCenterWorldPosition(Vector3 position)
    {
        return GetWorldPosition(position) + new Vector3(_cellSize, 0, _cellSize) * .5f;
    }
}
