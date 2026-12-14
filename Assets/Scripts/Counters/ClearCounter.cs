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
    }

}
