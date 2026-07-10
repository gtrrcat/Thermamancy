using UnityEngine;
using UnityEngine.EventSystems;
public class ThermometerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        TemperatureMananger tm = FindAnyObjectByType<TemperatureMananger>();
        if (tm != null)
        {
            
            string info = $"Current temperature: {tm.CurrentTemperature:F1}°C\nLimits: {tm.MinValue} ... {tm.MaxValue}";
            FindAnyObjectByType<ToolTipSystem>().Show(info);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        FindAnyObjectByType<ToolTipSystem>().Hide();
    }
}
