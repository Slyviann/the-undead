using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Tombol beli untuk satu Troop/Tool. Tinggal isi Data, tidak perlu set OnClick manual.
/// - Menampilkan gambar (icon), nama, dan harga dari PlaceableData
/// - Klik tombol = pilih item (lalu klik petak untuk menaruhnya)
/// - Tombol dan gambar otomatis redup kalau Meat kurang
/// </summary>
[RequireComponent(typeof(Button))]
public class PlaceableButton : MonoBehaviour
{
    public PlaceableData data;

    [Header("Elemen UI (semua opsional)")]
    public Image iconImage;           // gambar unit
    public TMP_Text label;            // nama unit
    public TMP_Text costText;         // harga; kalau kosong, harga digabung ke label
    public Image selectedHighlight;   // penanda tombol sedang dipilih

    Button button;
    PlacementManager placement;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    void Start()
    {
        placement = FindAnyObjectByType<PlacementManager>();

        if (data != null)
        {
            if (iconImage != null)
            {
                iconImage.sprite = data.icon;
                iconImage.enabled = data.icon != null;
            }

            if (costText != null)
            {
                if (label != null) label.text = data.displayName;
                costText.text = data.cost + " Meat";
            }
            else if (label != null)
            {
                label.text = data.displayName + "\n" + data.cost;
            }
        }

        CurrencyManager.Instance.OnMeatChanged += Refresh;
        Refresh(CurrencyManager.Instance.Meat);
    }

    void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
            CurrencyManager.Instance.OnMeatChanged -= Refresh;
    }

    void Update()
    {
        if (selectedHighlight != null && placement != null)
            selectedHighlight.enabled = (placement.selected == data);
    }

    void OnClick()
    {
        if (placement != null) placement.SelectPlaceable(data);
    }

    void Refresh(int meat)
    {
        bool canBuy = data != null && meat >= data.cost;
        button.interactable = canBuy;

        if (iconImage != null)
            iconImage.color = canBuy ? Color.white : new Color(0.4f, 0.4f, 0.4f, 1f);
    }
}