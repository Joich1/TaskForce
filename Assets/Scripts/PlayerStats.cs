using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Level e xp")]
    [SerializeField] private int level = 1;
    [SerializeField] private int currentXP = 0;
    [SerializeField] private int xpToNextLevel = 100;
    [SerializeField] private float xpMultiplier = 1.25f;

    [Header("Atributos")]
    [SerializeField] private int attributePoints = 0;
    [SerializeField] private int vitality = 10;
    [SerializeField] private int strenght = 10;
    [SerializeField] private int dexterity = 10;

    public int Level => level;
    public int CurrentXP => currentXP;
    public int XPToNextLevel => xpToNextLevel;
    public int AttributePoints => attributePoints;
    public int Vitality => vitality;
    public int Strenght => strenght;
    public int Dexterity => dexterity;

    public event Action OnStatsChanged;

    public float GetAttackDamage(float baseDamage)
    {
        return baseDamage + (strenght - 10) * 2; // Cada ponto de força acima de 10 adiciona 2 de dano
    }

    public void AddXP(int amount)
    {
        if(amount < 0 ) return;

        currentXP += amount;

        while(currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }
        OnStatsChanged?.Invoke();
    }

    public void LevelUp()
    {
        level++;
        attributePoints += 3;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);
    }


    public bool SpendPointOnVitality()
    {
        if (attributePoints <= 0) return false;

        attributePoints--;
        vitality++;
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool SpendPointOnStrenght()
    {
        if(attributePoints <= 0) return false;

        attributePoints--;
        strenght++;
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool SpendPointOnDexterity()
    {
        if(attributePoints <= 0) return false;

        attributePoints--;
        dexterity++;
        OnStatsChanged?.Invoke();
        return true;
    }

}
