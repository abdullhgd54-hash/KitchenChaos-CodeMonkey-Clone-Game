using UnityEngine;
using UnityEngine.UI;

public class ProgressUIBar : MonoBehaviour
{
    [SerializeField] private GameObject hasProgressGameObject; 
    [SerializeField] private Image barimage;

    private IHasProgress hasProgress; 
    private void Start()
    {
        hasProgress = hasProgressGameObject.GetComponent<IHasProgress>();

        if(hasProgress == null)
            Debug.LogError($"Game object {hasProgressGameObject} does not have IHadProgress interface");

        hasProgress.OnProgressChanged += HasProgress_OnProgressChanged;
        barimage.fillAmount = 0f;
        Hide();
    }

    private void HasProgress_OnProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        barimage.fillAmount = e.progressNormalized;

        if (e.progressNormalized == 0f || e.progressNormalized == 1f)
        {
            Hide();
        }
        else Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
