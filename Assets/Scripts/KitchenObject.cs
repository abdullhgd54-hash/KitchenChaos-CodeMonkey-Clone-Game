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

        Debug.Log(ikitchenObjectParent);
        
        if(ikitchenObjectParent.HasKitchenObject())
            Debug.LogError($"the {ikitchenObjectParent.GetType().Name} already has kitchen object");

        ikitchenObjectParent.KitchenObject = this;

        // set the transform based on the another parent CounterTopPoint
        transform.parent = ikitchenObjectParent.KitchenObjectSpawnPoint;
        transform.localPosition = Vector3.zero;

    }
}
