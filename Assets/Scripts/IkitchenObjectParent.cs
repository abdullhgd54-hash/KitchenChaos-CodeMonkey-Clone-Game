using UnityEngine;

public interface IKitchenObjectParent
{
    public Transform KitchenObjectSpawnPoint { get; }
    public KitchenObject KitchenObject { get; set; }
    public bool HasKitchenObject();
    public void ClearKitchenObject();
}
