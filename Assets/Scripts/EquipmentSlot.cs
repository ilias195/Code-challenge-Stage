using UnityEngine;

public class EquipmentSlot : MonoBehaviour
{
    public EquipmentItem CurrentItem { get; private set; }

    public bool IsOccupied => CurrentItem != null;

    public bool TryEquip(EquipmentItem item)
    {
        if (item == null || IsOccupied || item.IsEquipped)
        {
            return false;
        }

        CurrentItem = item;
        CurrentItem.Equip(transform);

        return true;
    }

    public void Unequip()
    {
        if (!IsOccupied)
        {
            return;
        }

        CurrentItem.StopUse();
        CurrentItem.Unequip();

        CurrentItem = null;
    }
}
