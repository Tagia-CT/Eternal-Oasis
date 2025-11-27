// using UnityEngine;
// using UnityEngine.SceneManagement;

// public class SceneChanger : MonoBehaviour
// {
//     [Header("Nama Scene Tujuan")]
//     public string sceneToLoad;

//     public void LoadScene()
//     {
//         if (!string.IsNullOrEmpty(sceneToLoad))
//         {
//             Debug.Log($"🔁 Memuat scene: {sceneToLoad}");
//             SceneManager.LoadScene(sceneToLoad);
//         }
//         else
//         {
//             Debug.LogWarning("⚠ Nama scene belum diisi di Inspector!");
//         }
//     }
// }