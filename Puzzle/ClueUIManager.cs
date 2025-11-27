using UnityEngine;
using UnityEngine.EventSystems;

public class ClueUIManager : MonoBehaviour, IPointerClickHandler
{
    public GameObject cluePanel;

    public void ShowClue()
    {
        cluePanel.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Jika klik area panel → tutup panel
        cluePanel.SetActive(false);
    }
}