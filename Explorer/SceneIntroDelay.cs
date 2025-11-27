using UnityEngine;

public class SceneIntroDelay : MonoBehaviour
{
    public float delay = 3f;

void Start()
{
    if (SceneFader.Instance != null)
    {
        SceneFader.Instance.shouldAutoFade = false;
        SceneFader.Instance.PlaySoundThenFadeIn(delay);
    }
}
}