using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Action")]
public class EnemyAction : ScriptableObject
{
    public string actionName;
    public Sprite intentIcon;
    public int value;
    public bool isAttack;

    public void Perform(Enemy self, TemperatureMananger player)
    {
        int finalValue = value;
        if (value > 0) finalValue += self.powerLevel;
        else if (value < 0) finalValue -= self.powerLevel;
        if (isAttack)
            
        {
            player.changeTemperature(finalValue);
            Debug.Log($"{self.name} attacked on {finalValue} (base {value} + bonus {self.powerLevel})");
        }
        else
        {
            self.Armor += finalValue;
            Debug.Log($"{self.name} gain shield on {finalValue}");
        }
    }
}
