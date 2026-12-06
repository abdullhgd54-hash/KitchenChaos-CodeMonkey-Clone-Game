using NUnit.Framework;
using System;
using UnityEngine;

public class CuttingCounter : BaseCounter
{
    public event EventHandler<OnProgressChangedEventArgs> OnProgressChanged; public class OnProgressChangedEventArgs : EventArgs{ public float progressNormalized; };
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
                OnProgressChanged?.Invoke(this, new OnProgressChangedEventArgs
                {
                    progressNormalized = (float)cuttingProgress / cuttingRecipeSo.cuttingProgressMax
                });
            }
        }
    }
    public override void InteractAlternate(Player player)
    {
        if (HasKitchenObject() && HasRecipeWithInput(KitchenObject.KitchenObjectSO))
        {
            cuttingProgress++;

            OnCut?.Invoke(this, EventArgs.Empty);
            CuttingRecipeSo cuttingRecipeSo = GetCuttingRecipeSoWithInput(KitchenObject.KitchenObjectSO);

            OnProgressChanged?.Invoke(this, new OnProgressChangedEventArgs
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
