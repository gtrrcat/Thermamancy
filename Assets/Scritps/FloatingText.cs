using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public TextMeshProUGUI textElement; 
    void Start()
    {
        if (textElement == null) textElement = GetComponentInChildren<TextMeshProUGUI>();
        
        Destroy(gameObject, 0.8f); 
    }

   
    void Update()
    {
        transform.position += Vector3.up * (Time.deltaTime * 2f);
        if (textElement != null)
        {
            Color c = textElement.color;
            c.a -= Time.deltaTime / 0.8f;
            textElement.color = c;
        }
        
    }
}
