using UnityEngine;
using UnityEngine.SceneManagement;

public class MuralPuzzleChecker : InteractableObject
{
    public string sceneToLoad = "NextScene";
    public AudioClip sfxFail;

    private AudioSource audioSrc;

    void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public override void Interact()
    {
        var murals = Object.FindObjectsByType<MuralActivator>(FindObjectsSortMode.None);

        bool semuaBenarAktif = true;
        bool adaTipuanAktif  = false;

        foreach (var m in murals)
        {
            if (m.isCorrect && !m.isPressed)
                semuaBenarAktif = false;

            if (!m.isCorrect && m.isPressed)
                adaTipuanAktif = true;
        }

        if (semuaBenarAktif && !adaTipuanAktif)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            if (audioSrc && sfxFail) audioSrc.PlayOneShot(sfxFail);

            foreach (var m in murals)
                m.ForceReset();
        }
    }
}
