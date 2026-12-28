using UnityEngine;

public class CrosshairManager : MonoBehaviour
{
    [SerializeField] private GameObject normalCrosshair;
    [SerializeField] private GameObject canInteractCrosshair;

    public enum Crosshair
    {
        CanInteract,
        Normal
    }

    public void SetCrosshair(Crosshair crosshair)
    {
        if (crosshair == Crosshair.CanInteract)
        {
            normalCrosshair.SetActive(false);
            canInteractCrosshair.SetActive(true);
        }
        else
        {
            normalCrosshair.SetActive(true);
            canInteractCrosshair.SetActive(false);
        }
    }
}
