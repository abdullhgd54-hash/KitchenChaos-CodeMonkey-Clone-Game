using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO; public KitchenObjectSO KitchenObjectSO => kitchenObjectSO;
    private IKitchenObjectParent ikitchenObjectParent; public IKitchenObjectParent IkitchenObjectParent => ikitchenObjectParent;
    public void SetkitchenObjectParent(IKitchenObjectParent ikitchenObjectParent)
    {
        // clear from first parent
        if(this.ikitchenObjectParent != null)
            this.ikitchenObjectParent.ClearKitchenObject();

        // ref another Counter parent
        this.ikitchenObjectParent = ikitchenObjectParent;
        
        if(ikitchenObjectParent.HasKitchenObject())
            Debug.LogError($"the {ikitchenObjectParent.GetType().Name} already has kitchen object");

        ikitchenObjectParent.KitchenObject = this;

        // set the transform based on the another parent spawn point
        transform.parent = ikitchenObjectParent.KitchenObjectSpawnPoint;
        transform.localPosition = Vector3.zero;

    }

    public void DestroySelf()
    {
        ikitchenObjectParent.ClearKitchenObject();
        
        Destroy(gameObject);
    }

    public static KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSo,IKitchenObjectParent kitchenObjectParent)
    {
        Transform kitchenObjectSOTransform = Instantiate(kitchenObjectSo.prefab);

        KitchenObject kitchenObject = kitchenObjectSOTransform.GetComponent<KitchenObject>();
        
        kitchenObject.SetkitchenObjectParent(kitchenObjectParent);

        return null;
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if (this is PlateKitchenObject plateKitchenObject1)
        {
            plateKitchenObject = plateKitchenObject1;
            return true;
        }
        else 
        {
            plateKitchenObject = null;
            return false;
        };
    }
}
