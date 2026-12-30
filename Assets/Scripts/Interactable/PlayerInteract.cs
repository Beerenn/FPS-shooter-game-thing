using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    PlayerInput input;
    InputAction interactAction;
    bool lookingAtInteractable;

    [SerializeField] private LayerMask whatIsNotPlayer;

    [SerializeField] private float interactRange = 10f;
    [SerializeField] private float interactCooldown = 0.5f;

    private CrosshairManager crosshairManager;

    private float timer = 0.5f;
    private bool canInteract = true;

    private RaycastHit hit;

    void Start()
    {
        input = FindAnyObjectByType<PlayerInput>();
        interactAction = input.actions["Interact"];

        crosshairManager = FindAnyObjectByType<CrosshairManager>();
    }

    private void lookAtRay()
    {
        if(Utils.RaycastWithDebug(transform.position, transform.forward, out hit, interactRange, whatIsNotPlayer, QueryTriggerInteraction.Collide, duration: 0.2f))
        {
            lookingAtInteractable = hit.transform.GetComponent<InteractSubject>() != null;
        }
        else
        {
            lookingAtInteractable = false;
        }
    
    }

    private void Interact()
    {
        if (lookingAtInteractable && canInteract)
        {
            InteractSubject interactable = hit.transform.GetComponent<InteractSubject>();
            interactable.Interact();
            timer = interactCooldown;
            canInteract = false;
        }
    }

    void Update()
    {
        lookAtRay();
        
        if (interactAction.ReadValue<float>() == 1)
        {
            Interact();
        }

        if (timer > 0)
        {
            timer -= Time.deltaTime; 

            if (timer <= 0)
            {
                canInteract = true;
            }
        }
            if (input.currentActionMap.name == "Gameplay")
            {
            if (canInteract && lookingAtInteractable)
            {
                crosshairManager.SetCrosshair(CrosshairManager.Crosshair.CanInteract);
            }
            else
            {
                crosshairManager.SetCrosshair(CrosshairManager.Crosshair.Normal);
            }            
        }

    }
}
