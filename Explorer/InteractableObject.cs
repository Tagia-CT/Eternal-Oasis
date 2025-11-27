using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [TextArea]
    public string interactionMessage = "Tekan [E] untuk berinteraksi.";

    public virtual void Interact()
    {
        Debug.Log("⚡ Interaksi dengan " + gameObject.name);
    }

    public virtual bool CanInteract()
    {
        return true;
    }
}