using UnityEngine;


[CreateAssetMenu(menuName = "Effects/EvadeEffect")]
public class EvadeEffect : CardEffect
{
    public bool isEvade = true;
    public override void Execute(GameObject target, TemperatureMananger player)
    {
        if (player != null)
        {
            
            player.IsEvading = isEvade;
            player.UpdateEvadeUI();
            Debug.Log("Player evasion set to: " + isEvade);
           
        }
    }
    
   
    
}