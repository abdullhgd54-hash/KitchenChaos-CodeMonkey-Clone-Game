using UnityEngine;

[CreateAssetMenu]
public class FryingRecipeSo : ScriptableObject
{
    public KitchenObjectSO input;
    public KitchenObjectSO output;
    public float FryingTimer;
}
