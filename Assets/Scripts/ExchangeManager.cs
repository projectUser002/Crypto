using System.Collections.Generic;
using UnityEngine;

public class ExchangeManager : MonoBehaviour
{
    [SerializeField] private List<CurrencyData> currencyDatas;
    [SerializeField] private CurrencyDisplay currencyDisplayPrefab;
    [SerializeField] private CurrencyTrading currencyTradingPrefab;
    [SerializeField] private Transform displayContainer;
    [SerializeField] private Transform tradingContainer;
    
    private List<CurrencyAggregator> aggregators = new List<CurrencyAggregator>();
    private Wallet wallet;
    
    private void Start()
    {
        wallet = FindObjectOfType<Wallet>();
        InitializeAggregators();
    }
    
    private void InitializeAggregators()
    {
        foreach (var currencyData in currencyDatas)
        {
            GameObject aggregatorObj = new GameObject($"Aggregator_{currencyData.latinName}");
            aggregatorObj.transform.SetParent(transform);
            var aggregator = aggregatorObj.AddComponent<CurrencyAggregator>();
            aggregator.SetCurrencyData(currencyData);
            
            var display = Instantiate(currencyDisplayPrefab, displayContainer);
            display.Initialize(currencyData, aggregator.CurrentPrice);
            
            var trading = Instantiate(currencyTradingPrefab, tradingContainer);
            trading.Initialize(currencyData, aggregator.CurrentPrice, wallet);

            aggregator.OnPriceUpdated += (price) =>
            {
                display.UpdatePrice(price);
                trading.UpdatePrice(price);
            };
            
            aggregators.Add(aggregator);
        }
    }
}

