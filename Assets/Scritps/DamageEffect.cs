using UnityEngine;


[CreateAssetMenu(menuName = "Effects/DamageEffect")]
public class DamageEffect : CardEffect
{
    [SerializeField] private  int damageAmount;
    public override void Execute(GameObject target, TemperatureMananger player)
    {
        if (target != null)
        {
            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damageAmount);
                Debug.Log("Effect executed: Dealt "+damageAmount+ "damage");
            }
        }
    }
    
   
    
}
