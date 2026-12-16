using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EquipmentItem : MonoBehaviour
{
    private Rigidbody rb;

    public bool IsEquipped { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public virtual void Equip(Transform slot)
    {
        IsEquipped = true;
        rb.isKinematic = true;

        transform.SetParent(slot);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public virtual void Unequip()
    {
        IsEquipped = false;
        rb.isKinematic = false;

        transform.SetParent(null);
    }

    public virtual void Use()
    {
    }

    public virtual void StopUse()
    {
    }
}
