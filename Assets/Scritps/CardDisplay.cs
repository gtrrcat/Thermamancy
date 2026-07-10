using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class CardDisplay : MonoBehaviour,IPointerClickHandler,IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI manaText;
    public CardData cardData;
    public AudioClip clickSound;
    public AudioClip chooseSound;
    public bool isRewardCard = false;
    public SpriteRenderer iconRenderer;
  
    void Start()
    {
        ApplyData();
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (FindAnyObjectByType<BattleManager>().isPickingReward && !isRewardCard) return;
        Enemy target = FindAnyObjectByType<Enemy>();
        TemperatureMananger temperatureMananger = FindAnyObjectByType<TemperatureMananger>();
        if (temperatureMananger != null && temperatureMananger.IsGameOver) return;
        if (temperatureMananger == null) return;
        if (isRewardCard)
        {
            FindAnyObjectByType<BattleManager>().PickReward(cardData);
            return;
        }
        if (temperatureMananger != null && target != null)
        {
            
            if (temperatureMananger.CurrentMana >= cardData.ManaCost)
            {
                
                
                
                AudioSource.PlayClipAtPoint(clickSound, transform.position);
                temperatureMananger.CurrentMana -= cardData.ManaCost;
                foreach (var effect in cardData.Effects)
                {
                    effect.Execute(target!= null? target.gameObject : null,temperatureMananger);
                }
                temperatureMananger.changeTemperature(cardData.TempChange);
                temperatureMananger.UpdateManaUI();
                
            
                Debug.Log("Player card: "+cardData.Name);
                FindAnyObjectByType<DeckManager>().RemoveCardFromhand(gameObject);
                transform.localScale = Vector3.one;
                Destroy(gameObject);
                
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        TemperatureMananger tempManager = FindAnyObjectByType<TemperatureMananger>();
        if (tempManager != null && tempManager.IsGameOver) return;
        string description = cardData.Name + "\n"+"Changes the temperature to: "+cardData.TempChange +"\n Description: "+ cardData.description;
        FindAnyObjectByType<ToolTipSystem>().Show(description);
        GetComponent<AudioSource>().PlayOneShot(chooseSound,0.5f);
        transform.localScale = new Vector3(1.1f, 1.1f, 1f);
        GetComponent<SpriteRenderer>().sortingOrder = 20;
        if (GetComponentInChildren<Canvas>() != null)
        {
            GetComponentInChildren<Canvas>().sortingOrder = 21;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        FindAnyObjectByType<ToolTipSystem>().Hide();
        
        transform.localScale = new Vector3(1f, 1f, 1f);
        GetComponent<SpriteRenderer>().sortingOrder = 10;
        if (GetComponentInChildren<Canvas>() != null)
        {
            GetComponentInChildren<Canvas>().sortingOrder = 11;
        }
    }

    public void ApplyData()
    {
        if (cardData == null) return;
        
        nameText.text = cardData.Name;
        manaText.text = cardData.ManaCost.ToString();
        GetComponent<SpriteRenderer>().sprite = cardData.Sprite;
       
   
        if (iconRenderer != null)
        {
            if (cardData.Icon != null)
            {
                iconRenderer.gameObject.SetActive(true);
                iconRenderer.sprite = cardData.Icon;
            }
            else
            {
                iconRenderer.gameObject.SetActive(false);
            }
        }
    }
}
