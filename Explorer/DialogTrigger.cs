using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogTrigger : InteractableObject
{
    public List<DialogLine> dialogLines = new List<DialogLine>();

    [Header("Progress Tracking")]
    public bool isRequiredToProceed = false;   // centang kalau WAJIB
    private bool hasInteracted = false;

    // ⏩ NEW: batasi interaksi jika sudah selesai & wajib
    public override bool CanInteract() =>
        !(isRequiredToProceed && hasInteracted);

    public override void Interact()
    {
        if (!CanInteract()) return;            // keluar kalau tak boleh

        if (dialogLines.Count > 0)
        {
            DialogUIManager.Instance.StartDialog(dialogLines);
            StartCoroutine(WaitUntilDialogEnds());
        }
    }

    private IEnumerator WaitUntilDialogEnds()
    {
        yield return new WaitUntil(() => !DialogUIManager.isInDialog);

        hasInteracted = true;

        // ⏩ NEW: lapor progres
        if (isRequiredToProceed && GameProgressTracker.Instance != null)
            GameProgressTracker.Instance.ReportInteraction(this);

        // ⏩ NEW: matikan collider agar prompt [E] & UI hilang
        if (isRequiredToProceed)
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col) col.enabled = false;
        }
    }

    public bool HasInteracted() => hasInteracted;
    public bool IsRequired()    => isRequiredToProceed;
}