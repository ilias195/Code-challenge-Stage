using System.Collections.Generic;
using UnityEngine;

public class AmmoClip : EquipmentItem
{

    [SerializeField] private List<Rigidbody> bullets;

    public override void Use()
    {
        EquipmentSlot handSlot = GetComponentInParent<EquipmentSlot>();

        if (handSlot == null)
            return;

        EquipmentSlot otherHand = handSlot.OtherHandSlot;

        if (otherHand == null)
            return;

        EquipmentItem item = otherHand.CurrentItem;

        Gun gun = item as Gun;

        if (gun == null)
            return;

        if (gun.Reload(bullets))
        {
            handSlot.Unequip();
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
