using UnityEngine;

[RequireComponent(typeof(HandInput))]
public class HandInteraction : MonoBehaviour
{
    [SerializeField] private float grabRadius = 0.15f;
    [SerializeField] private LayerMask interactableLayer;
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
        handInput.ModePressed += TryChangeMode;
    }

    private void OnDisable()
    {
        handInput.GrabPressed -= TryGrab;
        handInput.GrabReleased -= TryRelease;
        handInput.UsePressed -= TryUse;
        handInput.UseReleased -= TryStopUse;
        handInput.ModePressed -= TryChangeMode;
    }

    private Collider[] GetNearbyObjects()
    {
        return Physics.OverlapSphere(
            transform.position,
            grabRadius,
            interactableLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    private void TryGrab()
    {
        if (equipmentSlot.IsOccupied)
            return;

        EquipmentItem nearestItem = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider collider in GetNearbyObjects())
        {
            EquipmentItem item = collider.GetComponentInParent<EquipmentItem>();

            if (item == null || item.IsEquipped)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                collider.ClosestPoint(transform.position)
            );

            if (distance < nearestDistance)
            {
                nearestItem = item;
                nearestDistance = distance;
            }
        }

        if (nearestItem != null)
            equipmentSlot.TryEquip(nearestItem);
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
            return;
        }

        foreach (Collider collider in GetNearbyObjects())
        {
            DoorSystem door = collider.GetComponentInParent<DoorSystem>();

            if (door != null)
            {
                door.Interact();
                return;
            }
        }
    }

    private void TryStopUse()
    {
        if (equipmentSlot.IsOccupied)
            equipmentSlot.CurrentItem.StopUse();
    }

    private void TryChangeMode()
    {
        Gun gun = equipmentSlot.CurrentItem as Gun;

        if (gun != null)
            gun.ToggleFireMode();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grabRadius);
    }
}