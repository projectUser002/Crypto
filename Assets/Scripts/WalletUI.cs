using UnityEngine;
using UnityEngine.UI;

public class WalletUI : MonoBehaviour
{
    [SerializeField] private Text balanceText;
    [SerializeField] private Text messageText;
    
    private Wallet wallet;
    private MessageManager messageManager;
    
    private void Start()
    {
        wallet = FindObjectOfType<Wallet>();
        messageManager = FindObjectOfType<MessageManager>();

        wallet.OnBalanceChanged += UpdateBalanceDisplay;
        UpdateBalanceDisplay(wallet.ShirshiBalance);
    }
    
    private void UpdateBalanceDisplay(float balance)
    {
            balanceText.text = $"Баланс: {balance:F2} $";
    }
    
    private void OnDestroy()
    {
        if (wallet != null)
        {
            wallet.OnBalanceChanged -= UpdateBalanceDisplay;
        }
    }
}

