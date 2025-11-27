using UnityEngine;

public class ClueTrigger : InteractableObject
{
    public ClueUIManager clueUI;

    public override void Interact()
    {
        if (clueUI != null)
        {
            clueUI.ShowClue();
        }
        else
        {
            Debug.LogWarning("❗ ClueUIManager belum di-assign.");
        }
    }
}