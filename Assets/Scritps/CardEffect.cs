using UnityEngine;


public abstract class CardEffect : ScriptableObject
{
    public abstract void Execute(GameObject target, TemperatureMananger player);
}