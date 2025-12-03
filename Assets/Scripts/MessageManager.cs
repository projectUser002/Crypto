using UnityEngine;
using UnityEngine.UI;

public class MessageManager : MonoBehaviour
{
    [SerializeField] private Text messageText;
    [SerializeField] private float messageDuration = 3f;
    
    private Coroutine currentMessageCoroutine;
    
    public void ShowMessage(string message, Color? color = null)
    {
        if (currentMessageCoroutine != null)
        {
            StopCoroutine(currentMessageCoroutine);
        }
        
        messageText.text = message;
        messageText.color = color ?? Color.white;
        
        currentMessageCoroutine = StartCoroutine(ClearMessageAfterDelay());
    }
    
    private System.Collections.IEnumerator ClearMessageAfterDelay()
    {
        yield return new WaitForSeconds(messageDuration);
        messageText.text = "";
    }
}