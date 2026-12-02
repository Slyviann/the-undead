using UnityEngine;

/// <summary>
/// Data satu item yang bisa dibeli (Troop atau Tool).
/// Buat asset lewat: klik kanan di Project > Create > Game > Placeable Data.
/// </summary>
[CreateAssetMenu(menuName = "Game/Placeable Data", fileName = "NewPlaceable")]
public class PlaceableData : ScriptableObject
{
    public string displayName;
    public int cost = 15;
    public Sprite icon;          // gambar yang tampil di tombol
    public GameObject prefab;
}
