using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour,IPointerClickHandler,IPointerEnterHandler, IPointerExitHandler
{
    
    [SerializeField] private string enemyName = "Ice elemental";
    [SerializeField] private int maxHp = 60;
    [SerializeField] private int hp = 20;
    [SerializeField] private List<EnemyAction> possibleActions;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private SpriteRenderer intentRenderer;
    [SerializeField] private GameObject damageTextPrefab;
    
    [Header("Scaling")]
    public int powerLevel = 0;
    public string Name => enemyName;

   

    public int Armor { get; set; }

    public int CurrentHp
    {
        get=>hp;
        set { hp = value; UpdateVisuals(); }
    }

    public int MaxHp
    {
        get => maxHp;
        set {maxHp = value;
            UpdateVisuals();
        }
    }
    public Slider HpSlider => hpSlider;

    private EnemyAction _plannedAction;
    private Vector3 _homePosition;
    private bool _isAnimating = false;
    void Start()
    {
        _homePosition = transform.position;
        UpdateVisuals();
        PlanNextAction();
    }

    public void UpdateVisuals()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHp;
            hpSlider.value = hp;
        }
    }
    public void PlanNextAction()
    {
        if (possibleActions == null || possibleActions.Count == 0) return;
        _plannedAction = possibleActions[Random.Range(0, possibleActions.Count)];
        if (intentRenderer != null) intentRenderer.sprite = _plannedAction.intentIcon;
        
        Debug.Log($"Enemy {enemyName} planned: {_plannedAction.actionName}");
    }
    public void ExecutePlannedAction()
    {
        if (_plannedAction == null) return;
        TemperatureMananger player = FindAnyObjectByType<TemperatureMananger>();
        _plannedAction.Perform(this,player);
        PlanNextAction();
    }
    public void TakeDamage(int damage)
    {
        if (damageTextPrefab != null)
        {
            Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), 0.5f, 0);
            GameObject popup = Instantiate(damageTextPrefab, transform.position + randomOffset, Quaternion.identity);
            popup.GetComponentInChildren<TextMeshProUGUI>().text = "-" + damage;
        }

        int damageAfterArmor = damage;
        if (Armor > 0)
        {
            int blocked = Math.Min(Armor, damage);
            Armor -= blocked;
            damageAfterArmor -= blocked;
            Debug.Log($"Armor blocked {blocked} damage");
        }

        hp -= damageAfterArmor;
        UpdateVisuals();


        if (hp <= 0) Die();
        else StartCoroutine(HitShake());
    }

    private IEnumerator HitShake()
    {
        transform.position = _homePosition + new Vector3(0.1f,0,0);
        yield return new WaitForSeconds(0.05f);
        transform.position = _homePosition + new Vector3(-0.1f,0,0);
        yield return new WaitForSeconds(0.05f);
        transform.position = _homePosition;
    }
    void Die()
    {
        FindAnyObjectByType<BattleManager>()?.ShowRewards();
        Destroy(gameObject);
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_plannedAction == null) return;
        string info = $"{enemyName}\nHP: {hp}/{maxHp}\nArmor: {Armor}\nIntent: {_plannedAction.actionName}";
        FindAnyObjectByType<ToolTipSystem>()?.Show(info);
    }

    public void OnPointerExit(PointerEventData eventData) => FindAnyObjectByType<ToolTipSystem>()?.Hide();
    
    public void OnPointerClick(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
    
    void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * 2f) * 0.03f;
        transform.localScale = new Vector3(pulse, pulse, 1);
    }
}
