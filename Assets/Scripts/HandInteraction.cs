using UnityEngine;

[RequireComponent(typeof(HandInput))]
public class HandInteraction : MonoBehaviour
{
    [Header("Detection Settings")]
    [SerializeField] private float grabRadius = 0.15f;
    [SerializeField] private LayerMask interactableLayer;

    [Header("Equipment")]
    [SerializeField] private EquipmentSlot equipmentSlot;

    private HandInput handInput;

    private void Awake()
    {
        handInput = GetComponent<HandInput>();
    }

    private void OnEnable()
    {
        handInput.GrabPressed += TryGrab;
        handInput.GrabReleased += TryRelease;

        handInput.UsePressed += TryUse;
        handInput.UseReleased += TryStopUse;
    }

    private void OnDisable()
    {
        handInput.GrabPressed -= TryGrab;
        handInput.GrabReleased -= TryRelease;

        handInput.UsePressed -= TryUse;
        handInput.UseReleased -= TryStopUse;
    }

    private void TryGrab()
    {
        if (equipmentSlot.IsOccupied)
            return;

        EquipmentItem item = FindNearestObject();

        if (item != null)
        {
            equipmentSlot.TryEquip(item);
        }
    }

    private void TryRelease()
    {
        equipmentSlot.Unequip();
    }

    private void TryUse()
    {
        if (equipmentSlot.IsOccupied)
        {
            equipmentSlot.CurrentItem.Use();
        }
    }

    private void TryStopUse()
    {
        if (equipmentSlot.IsOccupied)
        {
            equipmentSlot.CurrentItem.StopUse();
        }
    }

    private EquipmentItem FindNearestObject()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(
            transform.position,
            grabRadius,
            interactableLayer,
            QueryTriggerInteraction.Ignore
        );

        EquipmentItem nearestItem = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider col in nearbyObjects)
        {
            EquipmentItem item =
                col.GetComponentInParent<EquipmentItem>();

            if (item == null || item.IsEquipped)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                col.ClosestPoint(transform.position)
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestItem = item;
            }
        }

        return nearestItem;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grabRadius);
    }
}
