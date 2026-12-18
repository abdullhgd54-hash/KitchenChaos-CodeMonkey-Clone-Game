using System;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    public event EventHandler OnPlateSpawn;
    public event EventHandler OnPlateRemoved;

    [SerializeField] private KitchenObjectSO plateKitchenObjectSO;

    private float spawnPlateTImer;
    private float spawnPlateTImerMax = 4f;
    private float PlatesSpawendAmount;
    private float PlatesSpawendAmountMax = 4f;

    private void Update()
    {
        spawnPlateTImer += Time.deltaTime;
        if(spawnPlateTImer > spawnPlateTImerMax)
        {
            spawnPlateTImer = 0;
            if(PlatesSpawendAmount < PlatesSpawendAmountMax)
            {
                PlatesSpawendAmount++;

                OnPlateSpawn?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public override void Interact(Player player)
    {
        if(!player.HasKitchenObject() && PlatesSpawendAmount > 0)
        {
            PlatesSpawendAmount--;

            KitchenObject.SpawnKitchenObject(plateKitchenObjectSO, player);
            OnPlateRemoved?.Invoke(this, EventArgs.Empty);
        }
    }
}
