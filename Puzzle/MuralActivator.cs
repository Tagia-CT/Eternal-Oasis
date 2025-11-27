using UnityEngine;

public class MuralActivator : InteractableObject
{
    [Header("Referensi Visual")]
    public GameObject tilemapNyala;

    [Header("Status Mural")]
    public bool isCorrect;
    public bool isPressed = false; 

    [Header("SFX Opsional")]
    public AudioClip sfxOn;
    public AudioClip sfxOff;

    private AudioSource audioSrc;

    void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public override void Interact()
    {
        // Toggle ON/OFF
        isPressed = !isPressed;

        tilemapNyala.SetActive(isPressed);

        if (audioSrc)
            audioSrc.PlayOneShot(isPressed ? sfxOn : sfxOff);
    }

    public void ForceReset()
    {
        isPressed = false;
        tilemapNyala.SetActive(false);
    }
}