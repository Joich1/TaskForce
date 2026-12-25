using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class InventoryItem
{
    public string itemName;     // Name of the item
    public int quantity;        // Quantity of the item
    public bool isConsumable;   // Se gasta 1 quando usado
}
public class InventorySystem : MonoBehaviour
{
    //lista de itens do inventario, aparece direto no inspector do unity
    public List<InventoryItem> items = new List<InventoryItem>();

    private PlayerStats stats;// Referência para o componente PlayerStats

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    //coloca na mochila, se não existir, crie um novo, se existe soma 1
    public void AddItem(string itemName, int amount, bool isConsumable = true)
    {
        if (amount <= 0) return;// Evita adicionar itens com quantidade negativa ou zero

        // Verifica se o item já existe no inventário
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].itemName == itemName)
            {
                items[i].quantity += amount; // Adiciona a quantidade ao item existente
                return;
            }
        }

        // se o item não existe, cria um novo item e adiciona à lista
        InventoryItem novoItem = new InventoryItem();
        novoItem.itemName = itemName;
        novoItem.quantity = amount;
        novoItem.isConsumable = isConsumable;
        items.Add(novoItem);
    }

    public void useItem(string itemName)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].itemName == itemName && items[i].quantity > 0)
            {

                if(itemName == "XP" && stats != null)
                {
                    stats.AddXP(50);
                }

                if(items[i].isConsumable)
                {
                    items[i].quantity--;
                    if(items[i].quantity <=0)
                    {
                        items.RemoveAt(i);;;;;;;
                    }
                }



                /*
                // Aqui você pode adicionar a lógica para aplicar os efeitos do item ao jogador
                // Por exemplo, se for uma poção de cura, você poderia aumentar a vida do jogador
                if (itemName == "HealthPotion")
                {
                    stats.Heal(20); // Supondo que o método Heal aumenta a vida do jogador
                }
                else if (itemName == "ManaPotion")
                {
                    stats.RestoreMana(15); // Supondo que o método RestoreMana aumenta o mana do jogador
                }

                // Reduz a quantidade do item usado
                items[i].quantity--;

                // Se a quantidade chegar a zero, remove o item da lista
                if (items[i].quantity <= 0)
                {
                    items.RemoveAt(i);
                }
                return;*/
            }
        }
    }
}
