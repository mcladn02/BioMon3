using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class OranOver : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject oranPanel;

    public void OnPointerEnter(PointerEventData eventData)
    {
        oranPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        oranPanel.SetActive(false);
    }
}
