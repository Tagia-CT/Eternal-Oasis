using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoSceneTrigger : MonoBehaviour
{
    [Tooltip("Nama scene yang akan dimuat saat pemain menyentuh")]
    public string targetSceneName = "NextScene";

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"▶ Trigger masuk oleh: {other.name}");

        PlayerExplorer explorer = other.GetComponent<PlayerExplorer>();
        if (explorer != null)
        {
            Debug.Log($"✅ PlayerExplorer terdeteksi! Pindah ke scene: {targetSceneName}");
            SceneManager.LoadScene(targetSceneName);
        }
        else
        {
            Debug.Log($"❌ {other.name} bukan karakter pemain");
        }
    }
}