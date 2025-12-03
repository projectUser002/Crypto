using UnityEngine;
using UnityEngine.UI;

public abstract class CurrencyUIBase : MonoBehaviour
{
    [SerializeField] protected Image iconImage;
    [SerializeField] protected Text nameText;
    [SerializeField] protected Text priceText;
    
    protected CurrencyData currencyData;
    protected float currentPrice;
    
    public virtual void Initialize(CurrencyData data, float initialPrice)
    {
        currencyData = data;
        currentPrice = initialPrice;
        
        iconImage.sprite = data.icon;
        nameText.text = data.latinName;
        UpdatePriceDisplay();
    }
    
    public void UpdatePrice(float newPrice)
    {
        currentPrice = newPrice;
        UpdatePriceDisplay();
    }
    
    protected virtual void UpdatePriceDisplay()
    {
        priceText.text = $"{currentPrice:F2} $";
    }
}