using System.Collections.Generic;
using UnityEngine;

public class DelivaryManager : MonoBehaviour
{
    public static DelivaryManager Instance { get; private set; }
    [SerializeField] RecipeListSO recipeListSO;
    private List<RecipeSO> waitingRecipeSoList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private float waitingRecipesMax = 4f;


    private void Awake()
    {
        Instance = this;
        waitingRecipeSoList = new();

    }
    private void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if (spawnRecipeTimer < 0)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            if (waitingRecipeSoList.Count < waitingRecipesMax)
            {
                RecipeSO waitingRecipe = recipeListSO.recipeListSO[Random.Range(0, recipeListSO.recipeListSO.Count - 1)];
                waitingRecipeSoList.Add(waitingRecipe);
            }
        }
    }
    public void deliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        // plate contain list of kitchenObjectSO
        // list of recipes each recipe contain list of kitchenObjectSO

        // so the idea is to compare the kitchenObjectSOList in the plate with kitchenObjectSOList in each recipe
        bool ingredientFound;
        bool plateMatch = false;
        foreach (RecipeSO waitingRecipeSO in waitingRecipeSoList) // recipes
        {
            if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.KitchenObjectSOList.Count)
            {
                plateMatch = true;
                foreach (KitchenObjectSO waitingKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList) // recipe contents
                {
                    ingredientFound = false;
                    foreach (var plateKitchenObjectSO in plateKitchenObject.KitchenObjectSOList) // plate contents
                    {
                        if(waitingKitchenObjectSO == plateKitchenObjectSO)
                        {
                            ingredientFound = true; break;
                        }
                    }
                    if(!ingredientFound)
                    {
                        plateMatch = false; break;
                    }

                }

                if(plateMatch)
                {
                    waitingRecipeSoList.Remove(waitingRecipeSO);
                    break; 
                }
            }
        }

    }

}
