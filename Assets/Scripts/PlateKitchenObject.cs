using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObject
{
    public event EventHandler<OnIngredientAddedEventArgs> OnIngredientAdded;
    public class OnIngredientAddedEventArgs : EventArgs { public KitchenObjectSO kitchenObjectSO; }

    [SerializeField] private List<KitchenObjectSO> validKitchenObjectSOList;

    private List<KitchenObjectSO> kitchenObjectSOList; public List<KitchenObjectSO> KitchenObjectSOList => kitchenObjectSOList;


    private void Awake()
    {
        kitchenObjectSOList = new();
    }

    public bool TryAddIngriedient(KitchenObjectSO kitchenObjectSO)
    {
        if (!validKitchenObjectSOList.Contains(kitchenObjectSO))
            return false;

        if (!kitchenObjectSOList.Contains(kitchenObjectSO))
        {
            kitchenObjectSOList.Add(kitchenObjectSO);
            OnIngredientAdded?.Invoke(this, new() { kitchenObjectSO = kitchenObjectSO });
            return true;
        }
        else return false;
    }

}
