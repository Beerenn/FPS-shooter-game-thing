using UnityEditor.Search;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    Grid grid;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;

    void Start()
    {
       grid = new Grid(transform, width, height, cellSize);
    }

    void Update()
    {
        grid.VisualizeGrid();
    }
}
