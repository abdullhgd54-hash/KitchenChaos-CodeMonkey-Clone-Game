using NUnit.Framework;
using System;
using UnityEngine;

public class CuttingCounter : BaseCounter, IHasProgress
{
    public event EventHandler<IHasProgress.OnProgressChangedEventArgs> OnProgressChanged; 
    public event EventHandler OnCut;

    [SerializeField] private CuttingRecipeSo[] cuttingRecipeSos;
    private int cuttingProgress;
    public override void Interact(Player player)
    {
         if (HasKitchenObject() && !player.HasKitchenObject())
            KitchenObject.SetkitchenObjectParent(player);
        else if(!HasKitchenObject() && player.HasKitchenObject())
        {
            if(HasRecipeWithInput(player.KitchenObject.KitchenObjectSO))
            {
                player.KitchenObject.SetkitchenObjectParent(this);
                cuttingProgress = 0;


                CuttingRecipeSo cuttingRecipeSo = GetCuttingRecipeSoWithInput(KitchenObject.KitchenObjectSO);
                OnProgressChanged?.Invoke(this, new IHasProgress.OnProgressChangedEventArgs
                {
                    progressNormalized = (float)cuttingProgress / cuttingRecipeSo.cuttingProgressMax
                });
            }
        }
        else if (HasKitchenObject() && player.HasKitchenObject() && player.KitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject))
        {
            if (plateKitchenObject.TryAddIngriedient(KitchenObject.KitchenObjectSO))
                KitchenObject.DestroySelf();
        }
    }
    public override void InteractAlternate(Player player)
    {
        if (HasKitchenObject() && HasRecipeWithInput(KitchenObject.KitchenObjectSO))
        {
            cuttingProgress++;

            OnCut?.Invoke(this, EventArgs.Empty);
            CuttingRecipeSo cuttingRecipeSo = GetCuttingRecipeSoWithInput(KitchenObject.KitchenObjectSO);

            OnProgressChanged?.Invoke(this, new IHasProgress.   OnProgressChangedEventArgs
            {
                progressNormalized = (float)cuttingProgress / cuttingRecipeSo.cuttingProgressMax
            });

            if (cuttingProgress >= cuttingRecipeSo.cuttingProgressMax)
            {
                KitchenObject.DestroySelf();

                KitchenObject.SpawnKitchenObject(cuttingRecipeSo.output, this);
            }
        }
    }

    private bool HasRecipeWithInput(KitchenObjectSO inputKitchenObjectSO)
    {
        CuttingRecipeSo cuttingRecipeSo = GetCuttingRecipeSoWithInput(inputKitchenObjectSO);

        return cuttingRecipeSo != null;
    }
    private CuttingRecipeSo GetCuttingRecipeSoWithInput(KitchenObjectSO inputKitchenObjectSO) 
    {
        foreach (var cuttingRecipeSo in cuttingRecipeSos)
        {
            if (cuttingRecipeSo.input == inputKitchenObjectSO)
                return cuttingRecipeSo;
        }
        return null;
    }
}
