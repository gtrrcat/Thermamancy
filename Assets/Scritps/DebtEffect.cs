using UnityEngine;

[CreateAssetMenu(menuName = "Effects/DebtEffect")]
public class DebtEffect : CardEffect
{
    [SerializeField] private int debtAmount;

    public override void Execute(GameObject target,TemperatureMananger player)
    {
        player.ManaDebt += debtAmount;
        Debug.Log("Mana debt increased by: " + debtAmount);
    }

}
