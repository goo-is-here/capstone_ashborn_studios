using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [Header("Player Controller Script")]
    public PlayerController controller;
    public InteractionHandler interactor;
    [Header("Journal Reference")]
    public Jounal journal;

    private InputAction moveAction, sprintAction, lookAction, jumpAction, digAction, journalAction, interactAction, altFireAction;
    Vector2 movementVector;
    // Gets the actions to look for
    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        lookAction = InputSystem.actions.FindAction("Look");
        jumpAction = InputSystem.actions.FindAction("Jump");
        digAction = InputSystem.actions.FindAction("Attack");
        journalAction = InputSystem.actions.FindAction("OpenJournal");
        interactAction = InputSystem.actions.FindAction("Interact");
        altFireAction = InputSystem.actions.FindAction("AltFire");
        //journal.CloseJournal();
    }
    void Start()
    {
        //assigns finds player object. It should ALWAYS be tagged with player. It should also be the only object tagged this way
        controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        interactor = GameObject.FindGameObjectWithTag("Player").GetComponent<InteractionHandler>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        //Checks edge cases or if in menu
        if(controller == null || !controller.canMove)
        {
            return;
        }
        
        if (controller == null)
        {
            print("fuck");
        }
        else
        {
            movementVector = moveAction.ReadValue<Vector2>();
            controller.Move(movementVector);
        }
        

        Vector2 lookVector = lookAction.ReadValue<Vector2>();
        controller.Rotate(lookVector);

    }
    //prevents the errors when changing scenes. Don't remove
    private void OnEnable()
    {
        digAction.performed += OnDigPerformed;
        jumpAction.performed += OnJumpPerformed;
        sprintAction.performed += OnSprintPerformed;
        sprintAction.canceled += OnSprintCancelled;
        journalAction.performed += OnOpenJournalPerformed;
        interactAction.performed += OnInteractionPerformed;
        altFireAction.performed += OnAltFirePerformed;
        //altFireAction.canceled += OnAltFireCanceled;

    }
    private void OnDisable()
    {
        digAction.performed -= OnDigPerformed;
        jumpAction.performed -= OnJumpPerformed;
        sprintAction.performed -= OnSprintPerformed;
        journalAction.performed -= OnOpenJournalPerformed;
        interactAction.performed -= OnInteractionPerformed;

        altFireAction.performed -= OnAltFirePerformed;
        //altFireAction.canceled -= OnAltFireCanceled;

    }
    public float getForward()
    {
        return movementVector.y;
    }
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (controller != null && controller.canMove)
        {
            controller.Jump();
        }
    }

    private void OnSprintPerformed(InputAction.CallbackContext context)
    {
        if (controller != null && controller.canMove)
        {
            controller.Sprint();
        }
    }

    private void OnSprintCancelled(InputAction.CallbackContext context)
    {
        if(!controller.holdToSprint) return;
        if (controller != null && controller.canMove && controller.isSprinting)
        {
            controller.Sprint();
        }
    }

    private void OnDigPerformed(InputAction.CallbackContext context)
    {
        if(controller.canMove) controller.Dig();
    }

    private void OnOpenJournalPerformed(InputAction.CallbackContext context)
    {
        if (!journal.isOpen)
        {
            journal.OpenJournal();
            controller.canMove = false;
        }
        else
        {
            journal.CloseJournal();
            controller.canMove = true;
        }
    }

    private void OnInteractionPerformed(InputAction.CallbackContext context)
    {
        if (interactor.canInteract) interactor.Interact();
    }

    private void OnAltFirePerformed(InputAction.CallbackContext context)
    {
        if (controller.lantern == null)
            return;

        if (controller.lantern.lanternUnlocked == false)
            return;

        if (controller.lantern.isActive)
            controller.UnequipLantern();
        else
            controller.EquipLantern();
    }

    private void OnAltFireCanceled(InputAction.CallbackContext context)
    {
        controller.UnequipLantern();

    }
}
