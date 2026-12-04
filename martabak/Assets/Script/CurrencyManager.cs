using System;
using UnityEngine;
using TMPro;

/// <summary>Menyimpan saldo Meat dan memproses pembelian.</summary>
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    public int startingMeat = 50;     // belum ditentukan di GDD, atur sambil testing
    public TMP_Text meatText;         // opsional

    public int Meat { get; private set; }
    public event Action<int> OnMeatChanged;

    void Awake()
    {
        Instance = this;
        Meat = startingMeat;
    }

    void Start()
    {
        Refresh();
    }

    public bool CanAfford(int cost)
    {
        return Meat >= cost;
    }

    public bool TrySpend(int cost)
    {
        if (!CanAfford(cost)) return false;
        Meat -= cost;
        Refresh();
        return true;
    }

    public void Add(int amount)
    {
        Meat += amount;
        Refresh();
    }

    void Refresh()
    {
        if (meatText != null) meatText.text = Meat.ToString();
        OnMeatChanged?.Invoke(Meat);
    }
}
