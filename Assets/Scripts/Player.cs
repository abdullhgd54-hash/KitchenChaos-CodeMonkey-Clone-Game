using System;
using UnityEngine;

public class Player : MonoBehaviour, IKitchenObjectParent
{
    public static Player Instance { get; private set; }
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask CountersLayerMask;
    [SerializeField] private Transform kitchenObjectSpawnPoint; public Transform KitchenObjectSpawnPoint => kitchenObjectSpawnPoint;
    private KitchenObject kitchenObject; public KitchenObject KitchenObject { get => kitchenObject; set => kitchenObject = value;}
    private Vector3 inputDir;
    private Vector3 lastInteractionDir;
    private Vector3 moveDirX => new Vector3(inputDir.x,0,0).normalized;
    private Vector3 moveDirZ => new Vector3(0,0,inputDir.z).normalized; 
    private bool isWalking => inputDir != Vector3.zero; public bool IsWalking => isWalking;
    private float moveDistance => moveSpeed * Time.deltaTime;
    private float radius = .7f;
    private float height = 2f;
    private float interactionDistance = 2f;
    private BaseCounter selectedCounter;
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;
    public class OnSelectedCounterChangedEventArgs{ public BaseCounter selectedCounter; }
    
    private void Awake()
    {
        if(Instance != null)
            Debug.LogError("There is more than one Player instance");

        Instance = this;
    }
    private void Start()
    {
        gameInput.OnInteraction += GameInput_OnInteraction; 
        gameInput.OnInteractionAlternate += GameInput_OnInteractionAlternate; 
    }

    private void GameInput_OnInteraction(object sender, EventArgs e)
    {
        if (selectedCounter != null)
            selectedCounter.Interact(this);
    }
    private void GameInput_OnInteractionAlternate(object sender, EventArgs e)
    {
        if (selectedCounter != null)
            selectedCounter.InteractAlternate(this);
    }

    private void Update()
    {
        HandleMovement();
        HandleInteraction();
    }

    private void HandleMovement()
    {
        inputDir = gameInput.GetMovementVectorNormalized();

        if(CanMove(inputDir))
            transform.position += inputDir  * moveDistance;
        else
        {
            if(CanMove(moveDirX))
                transform.position += moveDirX  * moveDistance;
            else if(CanMove(moveDirZ))
                transform.position += moveDirZ  * moveDistance;
        }

        transform.forward = Vector3.Slerp(transform.forward, inputDir,  rotationSpeed * Time.deltaTime);
    }

    private void HandleInteraction()
    {
        if(inputDir != Vector3.zero)
            lastInteractionDir = inputDir;


        if(Physics.Raycast(transform.position, lastInteractionDir , out RaycastHit raycastHit, interactionDistance, CountersLayerMask))
        {
            if(raycastHit.transform.TryGetComponent(out BaseCounter baseCounter))
                SetSelectedCounter(baseCounter);
            else 
                SetSelectedCounter(null);
        }
        else  SetSelectedCounter(null);
    }

    private void SetSelectedCounter(BaseCounter baseCounter)
    {
        selectedCounter = baseCounter;

        OnSelectedCounterChanged?.Invoke(this, new(){ selectedCounter = selectedCounter});
    }

    private bool CanMove(Vector3 diraction) => !Physics.CapsuleCast(transform.position, transform.position + (Vector3.up * height), radius, diraction, moveDistance);
    
    public bool HasKitchenObject() => kitchenObject != null;
    public void ClearKitchenObject() => kitchenObject = null;
}
