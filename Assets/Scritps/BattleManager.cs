using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] enemyPrefabs;
    public GameObject bossPrefab; 
    public Transform spawnPoint;
    
    [Header("UI")]
    public TextMeshProUGUI killerCountText;
    public GameObject rewardPanel;
    
    private int waveCount = 0;
    
    public List<CardData> allPossibleCards;
    
    public GameObject cardPrefab;
    public Transform[] rewardPossitions;
    private List<GameObject> activeRewards= new List<GameObject>();

    public bool isPickingReward = false;

    public UnityEngine.UI.Button endTurnButton;
   
    public void ShowRewards()
    {
        
        isPickingReward = true;
        
        if (allPossibleCards.Count == 0)
        {
            Debug.LogError("All Possible cards list are empty!");
            return;
        }
        rewardPanel.SetActive(true);
        if(endTurnButton != null) endTurnButton.interactable = false;

        for (int i = 0; i < rewardPossitions.Length; i++)
        {
            GameObject rewardCard = Instantiate(cardPrefab, rewardPossitions[i].position, Quaternion.identity);
            
            CardDisplay display = rewardCard.GetComponent<CardDisplay>();
            CardData data = allPossibleCards[Random.Range(0, allPossibleCards.Count)];
            if (Random.value < 0.25f && data.UpgradedVersion != null)
            {
                data = data.UpgradedVersion;
                Debug.Log("Rare find! Upgraded card in rewards!");
            }
            display.cardData = data;
            display.isRewardCard = true;
            display.ApplyData();
            
           
            
            rewardCard.GetComponent<SpriteRenderer>().sortingOrder = 100;
            rewardCard.GetComponentInChildren<Canvas>().sortingOrder = 101;
            activeRewards.Add(rewardCard);
        }

        
    }

    public void PickReward(CardData selectedData)
    {
       
        UpdateKillUI();
        DeckManager deck = FindAnyObjectByType<DeckManager>();
        deck.cards.Add(selectedData);
        foreach(GameObject r in activeRewards) Destroy(r);
        activeRewards.Clear();
        rewardPanel.SetActive(false);
        
        if (endTurnButton != null) endTurnButton.interactable = true;
        isPickingReward = false;
        
        TemperatureMananger player = FindAnyObjectByType<TemperatureMananger>();
        player.ResetMana();
        player.IsEvading = false;
        player.UpdateEvadeUI();
        
        deck.DiscardHand();    
        deck.RefillDeck();
        deck.DrawMultipleCards(5);
        
        SpawnNewEnemy();
    }

    void UpdateKillUI()
    {
        if (killerCountText != null)
        {
            killerCountText.text = "Wave: " + waveCount;
        }
    }
    
    void Start()
    {
        Debug.Log("BattleManager started!");
        SpawnNewEnemy();
    }

    public void SpawnNewEnemy()
    {
        waveCount++;
        UpdateKillUI();
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;
        bool isBossWave = (waveCount % 5 == 0);
        GameObject prefabToSpawn;
        if (isBossWave)
        {
            prefabToSpawn = bossPrefab;
            Debug.Log("BOSS WAVE INCOMING!");
        }
        else
        {
            prefabToSpawn = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        }
        Vector3 pos = (spawnPoint != null) ? spawnPoint.position : new Vector3(0, 1.5f, 0);
        GameObject newEnemy = Instantiate(prefabToSpawn, pos, Quaternion.identity);

       

        Enemy e = newEnemy.GetComponent<Enemy>();
        if (e != null)
        {
            ScaleEnemyStats(e, isBossWave);
        }
    }
    private void ScaleEnemyStats(Enemy e, bool isBoss)
    {
        
        int hpBonus = (waveCount - 1) * 10;
        
        if (isBoss)
        {
            
            e.MaxHp = (Random.Range(100, 150) + hpBonus) ;
            e.powerLevel = waveCount; 
            
        }
        else
        {
            e.MaxHp = Random.Range(40, 60) + hpBonus;
            e.powerLevel = waveCount / 2; 
        }

        e.CurrentHp = e.MaxHp;
    }
    
}
