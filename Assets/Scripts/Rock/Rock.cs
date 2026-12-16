using UnityEngine;

public class Rock : EquipmentItem
{
    [SerializeField] private float throwForce = 8f;

    public override void Use()
    {
        EquipmentSlot slot = GetComponentInParent<EquipmentSlot>();

        if (slot == null)
            return;

        Vector3 direction = -slot.transform.forward + Vector3.down;

        slot.Unequip();

        Rigidbody rb = GetComponent<Rigidbody>();

        rb.AddForce(direction * throwForce, ForceMode.VelocityChange);
    }
}
