using UnityEngine;

public class Rock : EquipmentItem
{
    [SerializeField] private float throwForce = 5f;

    public override void Use()
    {
        EquipmentSlot slot = GetComponentInParent<EquipmentSlot>();

        if (slot == null)
            return;

        Vector3 direction = slot.transform.forward;

        slot.Unequip();

        Rigidbody rb = GetComponent<Rigidbody>();

        rb.AddForce(direction * throwForce, ForceMode.VelocityChange);
    }
}
