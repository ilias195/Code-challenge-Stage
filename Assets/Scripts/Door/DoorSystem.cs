using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    private bool isOpen;

    public void Interact()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            transform.localRotation = Quaternion.Euler(0, 90, 0);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
