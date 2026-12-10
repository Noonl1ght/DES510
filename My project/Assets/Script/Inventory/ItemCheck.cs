using System.Collections.Generic;
using UnityEngine;

public class ItemCheck
{
    public List<ItemRequirement> requirements;
    public bool removeRequirementsOnPickup;

    private bool MeetsRequirments()
    {
        foreach (ItemRequirement requirement in requirements)
        {
            if (!requirement.HasRequirement()) { return false; }
        }
        return true;
    }

    private void RemoveRequirment()
    {
        foreach (ItemRequirement requirement in requirements)
        {
            for (int i = 0; i < requirement.amount; i++)
            {
                Inventory.current.Remove(requirement.itemData);
            }
        }
    }
}
