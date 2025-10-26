using UnityEngine;

public class HideCanvas : MonoBehaviour
{
    public Canvas canvasToHide;

    public void Hide()
    {
        canvasToHide.gameObject.SetActive(false);
    }
}
