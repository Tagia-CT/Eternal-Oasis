using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    public Image fadeImage;
    public float fadeDuration = 1.5f;
    public AudioSource Sound;
    public CanvasGroup fadeGroup;
    public bool shouldAutoFade = true;

    private void Awake()
    {
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 1;
            fadeGroup.blocksRaycasts = true;
            fadeGroup.interactable = true;
        }

        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (shouldAutoFade)
        {
            if (fadeGroup != null && fadeGroup.alpha >= 1f)
                StartCoroutine(Fade(1, 0));
        }
    }

    public void FadeToScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        yield return Fade(0, 1);
        SceneManager.LoadScene(sceneName);
    }

    IEnumerator Fade(float from, float to)
    {
        float time = 0f;
        while (time < fadeDuration)
        {
            float alpha = Mathf.Lerp(from, to, time / fadeDuration);
            SetAlpha(alpha);
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        SetAlpha(to);
    }

    public void ShowSceneAfterDelay(float delay)
    {
        StartCoroutine(DelayThenFadeIn(delay));
    }

    IEnumerator DelayThenFadeIn(float delay)
    {
        SetAlpha(1);

        yield return new WaitForSecondsRealtime(delay);

        if (Sound != null)
            Sound.Play();

        yield return Fade(1, 0);

        if (Sound != null && Sound.isPlaying)
            Sound.Stop();
    }
    
    public void PlaySoundThenFadeIn(float delay)
    {
        if (Sound != null)
            Sound.Play();

        StartCoroutine(FadeInAfterDelay(delay));
    }

    IEnumerator FadeInAfterDelay(float delay)
    {
        // Tetap hitam dulu
        SetAlpha(1);

        yield return new WaitForSecondsRealtime(delay);

        yield return Fade(1, 0);

        // Setelah fade-in selesai, hentikan suara
        if (Sound != null && Sound.isPlaying)
            Sound.Stop();
    }

    void SetAlpha(float alpha)
    {
        fadeGroup.alpha = alpha;
        fadeGroup.blocksRaycasts = alpha > 0.01f;
        fadeGroup.interactable = alpha > 0.01f;
    }
}
