using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; 

public class GameProgressTracker : MonoBehaviour
{
    public static GameProgressTracker Instance;
    public string nextSceneName = "NamaSceneBerikutnya"; 

    private List<DialogTrigger> requiredObjects = new();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        FindRequiredObjectsInScene();
    }

    public void ReportInteraction(DialogTrigger trigger)
    {
        if (requiredObjects.Contains(trigger))
        {
            Debug.Log("✅ Selesai interaksi wajib: " + trigger.name);
            CheckAllDone();
        }
    }

    void FindRequiredObjectsInScene()
    {
        requiredObjects.Clear();

        foreach (DialogTrigger trigger in FindObjectsByType<DialogTrigger>(FindObjectsSortMode.None))
        {
            if (trigger.IsRequired())
                requiredObjects.Add(trigger);
        }

        Debug.Log("🔍 Total objek wajib: " + requiredObjects.Count);
    }

    void CheckAllDone()
    {
        foreach (DialogTrigger trigger in requiredObjects)
        {
            if (!trigger.HasInteracted())
                return; // Masih ada yang belum selesai
        }

        Debug.Log("🎉 Semua interaksi wajib selesai! Memulai transisi scene...");
        StartCoroutine(DelayBeforeNextScene());
    }  
    
    IEnumerator DelayBeforeNextScene()
    {
        float delayDuration = 2f; // 🕒 jeda 2 detik (ubah sesuai kebutuhan)
        yield return new WaitForSeconds(delayDuration);

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindRequiredObjectsInScene();
    }
}