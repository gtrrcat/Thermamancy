using UnityEngine;


[CreateAssetMenu(menuName = "Effects/ManaEffect")]
public class ManaEffect : CardEffect
{
    [SerializeField] private int manaAmount = 2;
    public override void Execute(GameObject target, TemperatureMananger player)
    {
        if (player != null)
        {
            int manaBefore = player.CurrentMana;
            
            player.CurrentMana += manaAmount;
            if (player.CurrentMana >= player.MaxMana) player.CurrentMana = player.MaxMana;
            player.UpdateManaUI();
            Debug.Log($"ManaEffect: was {manaBefore}, added {manaAmount}, become {player.CurrentMana}");
            
        }
    }
    
    

    
}