using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] private float initialShirshi = 1000f;

    private int krokens = 0;
    private int dobbners = 0;
    private int ukhths = 0;
    
    private float shirshiBalance;
    public float ShirshiBalance => shirshiBalance;
    
    public event Action<float> OnBalanceChanged;
    public event Action<CurrencyType, int> OnCurrencyChanged;
    
    public enum CurrencyType
    {
        Krokens,
        Dobbners,
        Ukhths
    }
    
    private void Start()
    {
        shirshiBalance = initialShirshi;
        OnBalanceChanged?.Invoke(shirshiBalance);
    }
    
    public bool TryBuyCurrency(CurrencyType type, float price)
    {
        if (shirshiBalance >= price)
        {
            shirshiBalance -= price;
            
            switch (type)
            {
                case CurrencyType.Krokens:
                    krokens++;
                    OnCurrencyChanged?.Invoke(type, krokens);
                    break;
                case CurrencyType.Dobbners:
                    dobbners++;
                    OnCurrencyChanged?.Invoke(type, dobbners);
                    break;
                case CurrencyType.Ukhths:
                    ukhths++;
                    OnCurrencyChanged?.Invoke(type, ukhths);
                    break;
            }
            
            OnBalanceChanged?.Invoke(shirshiBalance);
            return true;
        }
        return false;
    }
    
    public bool TrySellCurrency(CurrencyType type, float price)
    {
        bool hasCurrency = false;
        
        switch (type)
        {
            case CurrencyType.Krokens:
                hasCurrency = krokens > 0;
                if (hasCurrency)
                {
                    krokens--;
                    OnCurrencyChanged?.Invoke(type, krokens);
                }
                break;
            case CurrencyType.Dobbners:
                hasCurrency = dobbners > 0;
                if (hasCurrency)
                {
                    dobbners--;
                    OnCurrencyChanged?.Invoke(type, dobbners);
                }
                break;
            case CurrencyType.Ukhths:
                hasCurrency = ukhths > 0;
                if (hasCurrency)
                {
                    ukhths--;
                    OnCurrencyChanged?.Invoke(type, ukhths);
                }
                break;
        }
        
        if (hasCurrency)
        {
            shirshiBalance += price;
            OnBalanceChanged?.Invoke(shirshiBalance);
            return true;
        }
        return false;
    }
    
    public int GetCurrencyAmount(CurrencyType type)
    {
        return type switch
        {
            CurrencyType.Krokens => krokens,
            CurrencyType.Dobbners => dobbners,
            CurrencyType.Ukhths => ukhths,
            _ => 0
        };
    }
}