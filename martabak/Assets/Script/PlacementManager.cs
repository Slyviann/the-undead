using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Pilih item dari tombol UI (SelectPlaceable), lalu klik petak untuk menaruhnya.
/// Klik kanan = batal.
/// </summary>
public class PlacementManager : MonoBehaviour
{
    public PlaceableData selected;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    /// <summary>Dipanggil dari OnClick tombol UI (drag asset PlaceableData ke parameternya).</summary>
    public void SelectPlaceable(PlaceableData data)
    {
        selected = data;
    }

    public void Cancel()
    {
        selected = null;
    }

[SerializeField] private AudioClip placeClip;
    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (selected == null) return;

        if (RightClicked())
        {
            Cancel();
            return;
        }

        if (!LeftClicked(out Vector2 screenPos)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        GridManager grid = GridManager.Instance;
        Vector2 world = cam.ScreenToWorldPoint(screenPos);

        if (!grid.TryWorldToCell(world, out int row, out int col)) return;
        if (!grid.IsFree(row, col)) return;

        if (!CurrencyManager.Instance.TrySpend(selected.cost))
        {
            Debug.Log("Meat tidak cukup untuk " + selected.displayName);
            return;
        }

        GameObject go = Instantiate(selected.prefab, grid.CellToWorld(row, col), Quaternion.identity);
        SFXPlayer.Play(placeClip); 
        
        GridUnit unit = go.GetComponent<GridUnit>();
        if (unit == null) unit = go.AddComponent<GridUnit>();
        unit.Init(row, col);
        grid.Occupy(row, col, go);

        selected = null; // seperti PvZ: satu klik = satu penempatan
    }

    static bool LeftClicked(out Vector2 pos)
    {
#if ENABLE_INPUT_SYSTEM
        Mouse m = Mouse.current;
        if (m != null && m.leftButton.wasPressedThisFrame)
        {
            pos = m.position.ReadValue();
            return true;
        }
        pos = default;
        return false;
#else
        pos = Input.mousePosition;
        return Input.GetMouseButtonDown(0);
#endif
    }

    static bool RightClicked()
    {
#if ENABLE_INPUT_SYSTEM
        Mouse m = Mouse.current;
        return m != null && m.rightButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(1);
#endif
    }
}
