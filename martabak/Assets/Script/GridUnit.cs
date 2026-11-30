using UnityEngine;

/// <summary>Menyimpan posisi petak sebuah unit dan membebaskan petak saat unit hancur.</summary>
public class GridUnit : MonoBehaviour
{
    public int row;
    public int col;

    public void Init(int r, int c)
    {
        row = r;
        col = c;
    }

    void OnDestroy()
    {
        if (GridManager.Instance != null)
            GridManager.Instance.Free(row, col, gameObject);
    }
}
