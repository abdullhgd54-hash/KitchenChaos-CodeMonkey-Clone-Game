using NUnit.Framework;
using UnityEngine;

public class CuttingCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;
    public override void Interact(Player player)
    {
         if (HasKitchenObject() && !player.HasKitchenObject())
            KitchenObject.SetkitchenObjectParent(player);
        else if(!HasKitchenObject() && player.HasKitchenObject())
            player.KitchenObject.SetkitchenObjectParent(this);
    }
    public override void InteractAlternate(Player player)
    {
        if(HasKitchenObject())
        {
            KitchenObject.DestroySelf();

            KitchenObject.SpawnKitchenObject(kitchenObjectSO, this);
        }
    }
}
