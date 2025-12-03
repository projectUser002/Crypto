using System;
using System.Collections;
using UnityEngine;

public class CurrencyAggregator : MonoBehaviour
{
    [SerializeField] private CurrencyData currencyData;
    
    private float currentPrice;
    private Coroutine updateCoroutine;
    
    public event Action<float> OnPriceUpdated;
    public event Action<string, float> OnPriceChangedWithName;
    
    public string CurrencyName => currencyData.latinName;
    public float CurrentPrice => currentPrice;
    
    private void Start()
    {
        currentPrice = (currencyData.minPriceInShirshi + currencyData.maxPriceInShirshi) / 2f;

        updateCoroutine = StartCoroutine(UpdatePriceRoutine());

        OnPriceUpdated?.Invoke(currentPrice);
        OnPriceChangedWithName?.Invoke(currencyData.latinName, currentPrice);
    }
    
    private IEnumerator UpdatePriceRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(currencyData.updateTime);

            float randomValue = UnityEngine.Random.Range(
                currencyData.minPriceInShirshi, 
                currencyData.maxPriceInShirshi
            );

            float difference = randomValue - currentPrice;

            float change = difference * currencyData.coefficient;

            currentPrice += change;

            currentPrice = Mathf.Clamp(
                currentPrice, 
                currencyData.minPriceInShirshi, 
                currencyData.maxPriceInShirshi
            );

            OnPriceUpdated?.Invoke(currentPrice);
            OnPriceChangedWithName?.Invoke(currencyData.latinName, currentPrice);
        }
    }
    
    private void OnDestroy()
    {
        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
        }
    }

    public void SetCurrencyData(CurrencyData data)
    {
        currencyData = data;
    }
}