using UnityEngine;

public class Hat : EquipmentItem
{
    [SerializeField] private EquipmentSlot headSlot;
    [SerializeField] private float equipDistance = 0.35f;

    public override void Use()
    {
        EquipmentSlot handSlot = GetComponentInParent<EquipmentSlot>();

        if (handSlot == null || headSlot == null)
            return;

        if (handSlot == headSlot || headSlot.IsOccupied)
            return;

        float distance = Vector3.Distance(
            transform.position,
            headSlot.transform.position
        );

        if (distance > equipDistance)
            return;

        handSlot.Unequip();

        headSlot.TryEquip(this);
    }
}
