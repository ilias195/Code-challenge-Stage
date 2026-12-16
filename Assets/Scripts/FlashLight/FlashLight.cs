using UnityEngine;

public class FlashLight : EquipmentItem
{
    [SerializeField] private Light flashlight;

    public override void Use()
    {
        flashlight.enabled = !flashlight.enabled;
    }
}
