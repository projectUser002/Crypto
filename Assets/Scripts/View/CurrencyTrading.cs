using UnityEngine.UI;
using UnityEngine;

public class CurrencyTrading : CurrencyUIBase
{
    [SerializeField] private Button buyButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Text amountText;
    
    private Wallet wallet;
    private Wallet.CurrencyType currencyType;
    
    public void Initialize(CurrencyData data, float initialPrice, Wallet walletRef)
    {
        base.Initialize(data, initialPrice);
        wallet = walletRef;
        currencyType = data.latinName switch
        {
            "Krokens" => Wallet.CurrencyType.Krokens,
            "Dobbners" => Wallet.CurrencyType.Dobbners,
            "Ukhths" => Wallet.CurrencyType.Ukhths,
            _ => Wallet.CurrencyType.Krokens
        };
        buyButton.onClick.AddListener(BuyCurrency);
        sellButton.onClick.AddListener(SellCurrency);
        wallet.OnCurrencyChanged += UpdateCurrencyAmount;
        UpdateCurrencyAmount(currencyType, wallet.GetCurrencyAmount(currencyType));
    }
    
    protected override void UpdatePriceDisplay()
    {
        base.UpdatePriceDisplay();
        buyButton.GetComponentInChildren<Text>().text = $"Купить\n{currentPrice:F2} $";
        sellButton.GetComponentInChildren<Text>().text = $"Продать\n{currentPrice:F2} $";
    }
    
    private void BuyCurrency()
    {
        if (wallet.TryBuyCurrency(currencyType, currentPrice))
        {
            FindObjectOfType<MessageManager>().ShowMessage($"Куплена 1 {currencyData.latinName}");
        }
        else
        {
            FindObjectOfType<MessageManager>().ShowMessage(
                "Невозможно совершить покупку, недостаточно средств",
                Color.red
            );
        }
    }
    
    private void SellCurrency()
    {
        if (wallet.TrySellCurrency(currencyType, currentPrice))
        {
            FindObjectOfType<MessageManager>().ShowMessage($"Продана 1 {currencyData.latinName}");
        }
        else
        {
            FindObjectOfType<MessageManager>().ShowMessage(
                $"Нет {currencyData.latinName} для продажи",
                Color.yellow
            );
        }
    }
    
    private void UpdateCurrencyAmount(Wallet.CurrencyType type, int amount)
    {
        if (type == currencyType)
        {
            amountText.text = $"В наличии: {amount}";
        }
    }
    
    private void OnDestroy()
    {
        if (wallet != null)
        {
            wallet.OnCurrencyChanged -= UpdateCurrencyAmount;
        }
    }
}