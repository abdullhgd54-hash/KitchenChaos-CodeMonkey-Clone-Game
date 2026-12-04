using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjectParent
{
    [SerializeField] private Transform kitchenObjectSpawnPoint; public Transform KitchenObjectSpawnPoint => kitchenObjectSpawnPoint;
    private KitchenObject kitchenObject; public KitchenObject KitchenObject { get => kitchenObject; set => kitchenObject = value;}
    public virtual void Interact(Player player){}
    public virtual void InteractAlternate(Player player){}
    public bool HasKitchenObject() => kitchenObject != null;
    public void ClearKitchenObject() => kitchenObject = null;
}
