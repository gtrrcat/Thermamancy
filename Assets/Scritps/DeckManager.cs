using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
public class DeckManager : MonoBehaviour
{
    
    
    [Header("Settings")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private List<CardData> masterDeck; 
    [SerializeField] private float spacing = 2.5f;
    [SerializeField] private float startY = -3f;
    
    private List<CardData> _drawPile = new List<CardData>();
    private List<GameObject> _hand = new List<GameObject>();
    private Dictionary<GameObject, Coroutine> _activeMoves  = new Dictionary<GameObject, Coroutine>();
    
    public int HandCount => _hand.Count;
    
    public List<CardData> cards;
    private Vector3 homePosition;
    
    void Start()
    {
        RefillDeck();
        DrawMultipleCards(4);
    }

    public void RefillDeck()
    {
        _drawPile = new List<CardData>(cards);
        for (int i = 0; i < _drawPile.Count; i++)
        {
            CardData temp = _drawPile[i];
            int randomIndex = Random.Range(i, _drawPile.Count);
            _drawPile[i] = _drawPile[randomIndex];
            _drawPile[randomIndex] = temp;
        }
        Debug.Log("Deck refilled, cards: "+_drawPile.Count);
    }
    public void DrawCard()
    {
        var bm = FindAnyObjectByType<BattleManager>();
        if (bm != null && bm.isPickingReward) return;
        if (_hand.Count>=5) return;
        if (_drawPile.Count == 0) RefillDeck();
        CardData data = _drawPile[0];
        _drawPile.RemoveAt(0);
        GameObject newCard = Instantiate(cardPrefab, Vector3.zero, Quaternion.identity);
        _hand.Add(newCard);
        CardDisplay display = newCard.GetComponent<CardDisplay>();
        display.cardData = data;
        display.ApplyData();
    }

    public void ArrangeHand()
    {
        for (int i = 0; i < _hand.Count; i++)
        {
            if (_hand[i] == null) continue;
            
            float xPos = (i - (_hand.Count - 1) / 2f) * spacing;
            Vector3 targetPos = new Vector3(xPos, startY, 0);
            if (_activeMoves.TryGetValue(_hand[i], out Coroutine active))
            {
                if (active != null) StopCoroutine(active);
                _activeMoves.Remove(_hand[i]);
            }
            Coroutine newMove = StartCoroutine(MoveCardSmoothly(_hand[i], targetPos));
            _activeMoves.Add(_hand[i], newMove);
           
        }
    }

    IEnumerator MoveCardSmoothly(GameObject card, Vector3 targetPos)
    {
        float duration = 0.2f;
        float elapsed = 0f;
        Vector3 startPos = card.transform.position;
        while (elapsed < duration)
        {
            if (card == null) yield break;

            card.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (card != null) 
        {
            card.transform.position = targetPos;
       
            _activeMoves.Remove(card);
        }
    }
    public void RemoveCardFromhand(GameObject card)
    {
        if (_activeMoves.ContainsKey(card)) _activeMoves.Remove(card);
        _hand.Remove(card);
        ArrangeHand();
    }

    public void DrawMultipleCards(int count)
    {
        for (int i = 0; i < count; i++) DrawCard();
        ArrangeHand();
    }

    public void DiscardHand()
    {
        foreach (GameObject card in _hand) if (card) Destroy(card);
        
        _hand.Clear();
        _activeMoves.Clear();
        
    }
    
}
