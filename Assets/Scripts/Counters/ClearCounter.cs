using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;
    public override void Interact(Player player)
    {
        if (HasKitchenObject() && !player.HasKitchenObject())
            KitchenObject.SetkitchenObjectParent(player);
        else if(!HasKitchenObject() && player.HasKitchenObject())
            player.KitchenObject.SetkitchenObjectParent(this);
        else if (HasKitchenObject() && player.HasKitchenObject())
        {
            if (player.KitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject) && plateKitchenObject.TryAddIngriedient(KitchenObject.KitchenObjectSO))
                KitchenObject.DestroySelf();
            else if(KitchenObject.TryGetPlate(out plateKitchenObject) && plateKitchenObject.TryAddIngriedient(player.KitchenObject.KitchenObjectSO))
                player.KitchenObject.DestroySelf();

        }
    }

}
