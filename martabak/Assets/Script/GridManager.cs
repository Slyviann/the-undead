using UnityEngine;

/// <summary>
/// Grid 5 baris x 9 kolom. Posisi GameObject ini = titik tengah petak
/// kiri-bawah (baris 0, kolom 0).
/// </summary>
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Ukuran Grid")]
    public int rows = 5;
    public int cols = 9;
    public float cellSize = 1.2f;

    [Header("Opsional")]
    [Tooltip("Prefab sprite petak (kotak tipis) untuk visual grid. Boleh kosong.")]
    public GameObject cellVisualPrefab;

    GameObject[,] occupants;

    /// <summary>Zombie yang melewati garis ini = kalah.</summary>
    public float LoseX => transform.position.x - cellSize;

    /// <summary>Posisi X tempat zombie muncul (di kanan kolom terakhir).</summary>
    public float SpawnX => transform.position.x + (cols - 1) * cellSize + cellSize * 2f;

    void Awake()
    {
        Instance = this;
        occupants = new GameObject[rows, cols];

        if (cellVisualPrefab != null)
        {
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    Instantiate(cellVisualPrefab, CellToWorld(r, c), Quaternion.identity, transform);
        }
    }

    public Vector3 CellToWorld(int row, int col)
    {
        Vector3 origin = transform.position;
        return new Vector3(origin.x + col * cellSize, origin.y + row * cellSize, 0f);
    }

    public bool TryWorldToCell(Vector2 world, out int row, out int col)
    {
        Vector2 local = world - (Vector2)transform.position;
        col = Mathf.RoundToInt(local.x / cellSize);
        row = Mathf.RoundToInt(local.y / cellSize);
        return row >= 0 && row < rows && col >= 0 && col < cols;
    }

    public bool IsFree(int row, int col)
    {
        return occupants[row, col] == null;
    }

    public void Occupy(int row, int col, GameObject obj)
    {
        occupants[row, col] = obj;
    }

    public void Free(int row, int col, GameObject obj)
    {
        if (row < 0 || row >= rows || col < 0 || col >= cols) return;
        if (occupants[row, col] == obj) occupants[row, col] = null;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 center = transform.position + new Vector3(c * cellSize, r * cellSize, 0f);
                Gizmos.DrawWireCube(center, new Vector3(cellSize, cellSize, 0f));
            }
        }

        // garis kalah (merah) dan titik spawn (hijau)
        Gizmos.color = Color.red;
        float top = transform.position.y + rows * cellSize;
        float bottom = transform.position.y - cellSize;
        Gizmos.DrawLine(new Vector3(LoseX, bottom, 0), new Vector3(LoseX, top, 0));
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(SpawnX, bottom, 0), new Vector3(SpawnX, top, 0));
    }
}
