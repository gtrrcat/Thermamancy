using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Thermamancy/Card")]
public class CardData : ScriptableObject
{
    [SerializeField] private string cardName;
    [SerializeField] private Sprite cardSprite;
    [SerializeField] private Sprite cardIcon;
    [SerializeField] private int manaCost;
    [SerializeField] private int temperatureChange;
    [SerializeField] private List<CardEffect> effects;
    [SerializeField] private CardData upgradedVersion;
    
    public bool isUpgraded = false;
    public string description;
    
    public string Name => cardName;
    public Sprite Sprite => cardSprite;
    public Sprite Icon => cardIcon;
    public int ManaCost => manaCost;
    public int TempChange => temperatureChange;
    public List<CardEffect> Effects => effects;
    public CardData UpgradedVersion => upgradedVersion;
    
}
