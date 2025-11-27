using UnityEngine;

public class PillarActivator15 : InteractableObject   // mewarisi Interact()
{
    public AudioClip sfxActivate;
    private AudioSource audioSrc;
    private bool isActivated = false;

    void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    [Tooltip("Tilemap visual aktif yang dimiliki pilar ini")]
    public GameObject tilemapAktif;
    [Tooltip("Urutan index pilar (0=NW, 1=N, 2=NE, 3=W, 4=E, 5=SW, 6=S, 7=SE)")]
    public int pillarIndex;
    public PillarPuzzle15 puzzleChecker;   // kita isi via Inspector

    public override void Interact()
    {
        if (isActivated) return;

        tilemapAktif.SetActive(true);
        isActivated = true;

        // 🔊 Mainkan suara aktif
        if (sfxActivate != null && audioSrc != null)
            audioSrc.PlayOneShot(sfxActivate);

        puzzleChecker.SetPillarState(pillarIndex, true);

        GetComponent<Collider2D>().enabled = false;
    }

    public void ResetPillar()
    {
        tilemapAktif.SetActive(false);
        isActivated = false;

        // Aktifkan kembali collider supaya bisa ditekan lagi
        GetComponent<Collider2D>().enabled = true;
    }
}
