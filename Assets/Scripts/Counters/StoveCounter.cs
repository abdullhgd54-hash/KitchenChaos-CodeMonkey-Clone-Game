using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class StoveCounter : BaseCounter,IHasProgress
{
    public event EventHandler<OnStateCHangedEventArgs> OnStateCHanged;
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged;
    public class OnStateCHangedEventArgs : EventArgs { public State state; }
    public enum State
    {
        Idle,
        Frying,
        Fried,
        Burned
    }

    [SerializeField] private FryingRecipeSo[] fryingRecipeSos;
    [SerializeField] private BurningRecipeSo[] burningRecipeSos;

    private State state;
    private float FryingTimer;
    private float BurningTimer;
    private FryingRecipeSo fryingRecipeSo;
    private BurningRecipeSo burningRecipeSo;

    private void Start()
    {
        state = State.Idle;
    }

    private void Update()
    {
        if(HasKitchenObject())
        {
            switch (state)
            {
                case State.Idle:
                    break;
                case State.Frying:
                    FryingTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new() { progressNormalized = FryingTimer / fryingRecipeSo.FryingTimer });
                    if (FryingTimer > fryingRecipeSo.FryingTimer)
                    {
                        KitchenObject.DestroySelf();
                        KitchenObject.SpawnKitchenObject(fryingRecipeSo.output, this);
                        state = State.Fried;
                        BurningTimer = 0;
                        burningRecipeSo = GetBurningRecipeSoWithInput(KitchenObject.KitchenObjectSO);
                        OnStateCHanged?.Invoke(this, new() { state = state });
                    }
                    break;
                case State.Fried:
                    BurningTimer += Time.deltaTime;
                    OnProgressChanged?.Invoke(this, new() { progressNormalized = BurningTimer / burningRecipeSo.BurningTimer });
                    burningRecipeSo = GetBurningRecipeSoWithInput(KitchenObject.KitchenObjectSO);
                    if (BurningTimer > burningRecipeSo.BurningTimer)
                    {
                        KitchenObject.DestroySelf();
                        KitchenObject.SpawnKitchenObject(burningRecipeSo.output, this);
                        state = State.Burned;
                        OnStateCHanged?.Invoke(this, new() { state = state });
                        OnProgressChanged?.Invoke(this, new() { progressNormalized = 0f });
                    }
                    break;
                case State.Burned:
                    break;

            }
        }
    }

    public override void Interact(Player player)
    {
        if (HasKitchenObject() && !player.HasKitchenObject())
        {
            KitchenObject.SetkitchenObjectParent(player);
            state = State.Idle;
            OnStateCHanged?.Invoke(this, new() { state = state });
            OnProgressChanged?.Invoke(this, new() { progressNormalized = 0f });
        }
        else if (!HasKitchenObject() && player.HasKitchenObject())
        {
            if (HasRecipeWithInput(player.KitchenObject.KitchenObjectSO))
            {
                player.KitchenObject.SetkitchenObjectParent(this);
                fryingRecipeSo = GetFryingRecipeSoWithInput(KitchenObject.KitchenObjectSO);
                FryingTimer = 0f;
                state = State.Frying;
                OnStateCHanged?.Invoke(this, new() { state = state });
                OnProgressChanged?.Invoke(this, new() { progressNormalized = FryingTimer / fryingRecipeSo.FryingTimer });
            }
        }
        else if (HasKitchenObject() && player.HasKitchenObject() && player.KitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject))
        {
            if (plateKitchenObject.TryAddIngriedient(KitchenObject.KitchenObjectSO))
                KitchenObject.DestroySelf();
            state = State.Idle;
            OnStateCHanged?.Invoke(this, new() { state = state });
            OnProgressChanged?.Invoke(this, new() { progressNormalized = 0f });
        }

    }
    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO) => GetFryingRecipeSoWithInput(inputKitchenObjectSO) != null;

    private FryingRecipeSo GetFryingRecipeSoWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (var FryingRecipeSo in fryingRecipeSos)
        {
            if (FryingRecipeSo.input == inputKitchenObjectSO)
                return FryingRecipeSo;
        }
        return null;
    }
    private BurningRecipeSo GetBurningRecipeSoWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        foreach (var burningRecipeSo in burningRecipeSos)
        {
            if (burningRecipeSo.input == inputKitchenObjectSO)
                return burningRecipeSo;
        }
        return null;
    }
}
