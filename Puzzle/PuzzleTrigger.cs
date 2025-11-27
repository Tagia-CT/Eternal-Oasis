using UnityEngine;

public class MuralPuzzleTrigger : InteractableObject
{
    public Puzzle52 muralManager;

    public override void Interact()
    {
        if (muralManager != null)
        {
            muralManager.OpenPuzzle();
        }
        else
        {
            Debug.LogWarning("❗ MuralPuzzleManager belum diassign.");
        }
    }
}