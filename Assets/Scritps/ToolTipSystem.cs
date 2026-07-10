using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToolTipSystem : MonoBehaviour
{
    public RectTransform tooltipRect;
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;
    public void Show(string content)
    {
        tooltipPanel.SetActive(true);
        tooltipText.text = content;
        Debug.Log("Showing ToolTip: " + content);
    }

    public void Hide()
    {
        tooltipPanel.SetActive(false);
    }

    public void Update()
    {
        if (!tooltipRect.gameObject.activeSelf) return;
        if (tooltipPanel.activeSelf)
            
        {
           // Vector2 mousePos = Mouse.current.position.ReadValue();
            //tooltipRect.position = mousePos + offset;
            //Vector2 mousePos = Mouse.current.position.ReadValue();
           // tooltipPanel.transform.position =  new Vector3(mousePos.x,mousePos.y,0) + offset;
        }

    }

    public void Start()
    {
        Hide();
    }
}
