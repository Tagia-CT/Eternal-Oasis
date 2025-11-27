using System.Collections.Generic;
using UnityEngine;

public class AutoDialogTrigger : MonoBehaviour
{
    public List<DialogLine> dialogLines = new List<DialogLine>();
    private bool hasTriggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;

        // Pastikan hanya bereaksi jika yang menyentuh adalah PlayerExplorer
        if (other.GetComponent<PlayerExplorer>() != null)
        {
            hasTriggered = true;
            if (dialogLines.Count > 0)
            {
                DialogUIManager.Instance.StartDialog(dialogLines, false); 
            }
        }
    }
}