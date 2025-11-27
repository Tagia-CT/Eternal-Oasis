using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Puzzle52 : MonoBehaviour
{
    public GameObject panelPuzzle;
    public string sceneToLoad = "6.1";
    public Button[] muralButtons;
    public Sprite[] muralSprites;
    private List<int> playerInput = new List<int>();
    private int[] correctOrder = { 0, 1, 2, 3 };
    
    void Update()
    {
        if (panelPuzzle.activeSelf && Input.GetMouseButtonDown(0))
        {
            // Cek apakah klik terkena tombol UI
            if (!IsPointerOverAnyButton())
            {
                Debug.Log("🧺 Klik di luar tombol. Menutup panel puzzle.");
                ClosePuzzle();
            }
        }
    }

    bool IsPointerOverAnyButton()
    {
        foreach (var btn in muralButtons)
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            {
                return true;
            }
        }
        return false;
    }

    void Start()
    {
        Debug.Log("⚙️ Puzzle52.cs aktif. Memasang listener tombol...");

        panelPuzzle.SetActive(false);
        for (int i = 0; i < muralButtons.Length; i++)
        {
            int index = i;
            muralButtons[i].onClick.AddListener(() => OnClickMural(index));
            Debug.Log($"🧩 Listener tombol {i} terpasang.");
        }
    }

    public void OpenPuzzle()
    {
        panelPuzzle.SetActive(true);
        Time.timeScale = 0f;
        playerInput.Clear();
        ResetAllVisuals();
    }

    public void OnClickMural(int index)
    {
        Debug.Log($"🔘 Tombol mural {index} diklik.");

        playerInput.Add(index);

        muralButtons[index].image.color = Color.gray;
        muralButtons[index].transform.localScale = Vector3.one * 0.9f;

        if (playerInput.Count == 4)
        {
            Debug.Log("🔁 Empat tombol telah ditekan. Mengecek jawaban...");
            StartCoroutine(DelayedCheckAnswer());   // pakai coroutine
        }
    }

    void CheckAnswer()
    {
        Debug.Log("📥 Memasuki CheckAnswer()");

        for (int i = 0; i < 4; i++)
        {
            if (playerInput[i] != correctOrder[i])
            {
                Debug.Log("❌ Urutan salah.");
                ResetPuzzle();
                return;
            }
        }

        Debug.Log("✅ Jawaban benar! Fade out & ganti scene...");
        Time.timeScale = 1f;
        SceneFader.Instance.FadeToScene(sceneToLoad);
    }

    void ResetPuzzle()
    {
        Debug.Log("🔁 ResetPuzzle dipanggil.");
        playerInput.Clear();
        ResetAllVisuals();
    }

    void ResetAllVisuals()
    {
        foreach (var btn in muralButtons)
        {
            btn.image.color = Color.white;
            btn.transform.localScale = Vector3.one;
        }
    }

    void ClosePuzzle()
    {
        panelPuzzle.SetActive(false);
        Time.timeScale = 1f; // Resume game
    }
    
    private System.Collections.IEnumerator DelayedCheckAnswer()
    {
        yield return new WaitForSecondsRealtime(0.4f);
        CheckAnswer(); 
    }
}
