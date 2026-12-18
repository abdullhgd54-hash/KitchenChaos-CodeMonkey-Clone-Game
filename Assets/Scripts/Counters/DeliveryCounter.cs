using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Interact(Player player)
    {
        if(player.HasKitchenObject() && player.KitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject))
        {
            DelivaryManager.Instance.deliverRecipe(plateKitchenObject);
            player.KitchenObject.DestroySelf();
        }
    }
}
