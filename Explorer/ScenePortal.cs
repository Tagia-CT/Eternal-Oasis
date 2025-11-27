using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : InteractableObject
{
    [Tooltip("Nama scene yang dituju (harus ditambahkan ke Build Settings)")]
    public string targetScene;

    public override void Interact()
    {
        Debug.Log("➡️ Pindah ke scene: " + targetScene);
        SceneManager.LoadScene(targetScene);
    }
}