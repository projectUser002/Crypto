using UnityEngine;

[CreateAssetMenu(fileName = "NewCurrency", menuName = "Cryptocurrency/Currency Data")]
public class CurrencyData : ScriptableObject
{
    public string latinName;
    public float minPriceInShirshi;
    public float maxPriceInShirshi;
    public Sprite icon;
    [Range(0f, 1f)] public float coefficient;
    public float updateTime;
}