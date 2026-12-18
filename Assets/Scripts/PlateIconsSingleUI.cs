using System;
using UnityEngine;
using UnityEngine.UI;

public class PlateIconsSingleUI : MonoBehaviour
{
   [SerializeField] private Image image;

    public void SetKitchenObjectSo(KitchenObjectSO kitchenObjectSO) => image.sprite = kitchenObjectSO.sprite;
   
}
