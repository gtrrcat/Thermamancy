using System;
using System.Collections;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class TemperatureMananger : MonoBehaviour
{
    [Header("Resources")]
    [SerializeField] private int maxMana = 6;
    [SerializeField] private float temperature = 36.6f;
    [SerializeField] private int manaDebt = 0;
    
    [Header("UI References")]
    [SerializeField] private Slider termometer;
    [SerializeField] private TextMeshProUGUI manaUI;
    [SerializeField] private Image manaCircle;
    [SerializeField] private Image screenTintImage;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private GameObject evasionIcon;
    [SerializeField] private int maxValue = 140;
    [SerializeField] private int minValue = -100;
    public int CurrentMana { get; set; }
    public int MaxMana => maxMana;
    public float CurrentTemperature => temperature;
    public bool IsGameOver { get; private set; }
    public bool IsEvading { get; set; }
    public int ManaDebt { get => manaDebt; set => manaDebt = value; }
    
    public int MinValue { get => minValue; set => minValue = value; }
    public int MaxValue { get => maxValue; set => maxValue = value; }
    
    public Camera mainCam;
    private Coroutine manaCoroutine;

    public void Awake()
    {
        Time.timeScale = 1;
        CurrentMana = maxMana;
        IsGameOver = false;
    }
    void Start()
    {
        if (mainCam == null) mainCam = Camera.main;
        UpdateManaUI();
        UpdateEvadeUI();
        if (gameOverText != null) gameOverText.text = "";
        if (termometer != null) termometer.value = temperature;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void UpdateManaUI()
    {
        if(manaUI != null) manaUI.text = CurrentMana  + "/" + maxMana;
        if (manaCircle != null)
        {
            float fillGoal = (float)CurrentMana  / maxMana;
            if (manaCoroutine != null) StopCoroutine(manaCoroutine);
            manaCoroutine = StartCoroutine(UpdateManaVisualSmoothly(fillGoal));
        }
    }

    public void UpdateEvadeUI()
    {
        if (evasionIcon != null)
        {
            evasionIcon.SetActive(IsEvading);
        }
    }
    public void ResetMana()
    {
        CurrentMana = maxMana - manaDebt;
        if (CurrentMana < 0) CurrentMana = 0;
        manaDebt = 0;
        UpdateManaUI();
    }
    public void changeTemperature(int amount)
    {
        StartCoroutine(ShakeCamera());
        temperature += amount;
       
        
        if (termometer != null) termometer.value = temperature;
        

        if (temperature >= maxValue ||  temperature <= minValue)
        {
            
            ExecuteGameOver();
        }
        UpdateScreenEffects();
    }
    private void ExecuteGameOver()
    {
        IsGameOver = true;
        if (gameOverText != null) gameOverText.text = "GAME OVER";
        if (endTurnButton != null) endTurnButton.interactable = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        FindAnyObjectByType<DeckManager>().DiscardHand();
        Time.timeScale = 0;
        StartCoroutine(PulseGameOverText());
    }
    
    IEnumerator UpdateManaVisualSmoothly(float targetFill)
    {
        float duration = 0.4f;
        float elapsed = 0f;
        float startFill = manaCircle.fillAmount;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            manaCircle.fillAmount = Mathf.Lerp(startFill, targetFill, elapsed / duration);
            yield return null;
        }
        manaCircle.fillAmount = targetFill;
    }

    
    public void EndTurn()
    {
        if (IsGameOver) return;
        Enemy enemy = FindAnyObjectByType<Enemy>();
        if (enemy != null)
            
        {
            if (IsEvading)
            {
                IsEvading = false;
                UpdateEvadeUI();
                Debug.Log("Enemy Missed");
                enemy.PlanNextAction();
                
                
            }
            else enemy.ExecutePlannedAction();
        }
        if (IsGameOver) return;
        
        DeckManager deck = FindAnyObjectByType<DeckManager>();
        if (deck != null)
        {
            deck.DiscardHand();
            deck.DrawMultipleCards(5);
        }
        
        ResetMana();
        Debug.Log("Turn ended. Mana Refilled");
    }

    

   

    IEnumerator PulseGameOverText()
    {
        Vector3 originalScale = new Vector3(1, 1, 1); 
        
        while (true)
        {
            float wave = 1f + Mathf.Sin(Time.unscaledTime * 3f) * 0.1f;
            gameOverText.transform.localScale = originalScale + new Vector3(wave, wave, 0);
            yield return new WaitForSecondsRealtime(0.02f);
        }
    }

    IEnumerator ShakeCamera()
    {
        Debug.Log("Shaking Camera");
       
        Vector3 startPos = mainCam.transform.localPosition;
        float duration = 0.2f;
        float elapsed = 0f;
        float magnitude = 0.2f;

        
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f)*magnitude;
            float y = Random.Range(-1f, 1f)*magnitude;
            
            mainCam.transform.position = new Vector3(startPos.x + x, startPos.y + y, startPos.z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        mainCam.transform.position = startPos;
    }

    void UpdateScreenEffects()
    {
        if (screenTintImage == null) return;
        float alpha = 0;
        Color targetColor = Color.white;
        if (temperature > 36.6f)
        {
            targetColor = new Color(1, 0.5f, 0);
            alpha = Mathf.InverseLerp(36.6f, 100f, temperature) * 0.5f;
            

        }
        else if (temperature < 36.6f)
        {
            targetColor = new Color(0, 0.5f, 1);
            alpha = Mathf.InverseLerp(36.6f, -50f, temperature) * 0.5f;
        }
    
        targetColor.a = alpha;
        screenTintImage.color = targetColor;
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }
    
    
}
