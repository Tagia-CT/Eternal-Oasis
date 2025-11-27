using UnityEngine;
using UnityEngine.SceneManagement;

public class PillarPuzzle15 : InteractableObject
{
    [Tooltip("Nama scene tujuan saat puzzle selesai")]
    public string sceneToLoad = "NamaSceneBerikutnya";
    public AudioClip sfxWrong;
    private AudioSource audioSrc;
    private bool isActivated = false; 
    private bool[] aktif = new bool[8];

    void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public void SetPillarState(int index, bool state)
    {
        aktif[index] = state;
    }

    public override void Interact()
    {

        bool adaYangAktif = false;
        for (int i = 0; i < aktif.Length; i++)
        {
            if (aktif[i]) { adaYangAktif = true; break; }
        }

        if (!adaYangAktif)
        {
            Debug.Log("⛔ Belum ada pilar yang aktif. Tidak bisa diperiksa.");
            return;
        }

        // Cek hanya Utara(1) Barat(3) Timur(4) true
        bool benar =
            aktif[1] && aktif[3] && aktif[4] &&
            !aktif[0] && !aktif[2] && !aktif[5] && !aktif[6] && !aktif[7];

        if (benar)
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            ResetAll();
        }
    }

    private void ResetAll()
    {
        if (sfxWrong != null && audioSrc != null)
            audioSrc.PlayOneShot(sfxWrong);

        var all = Object.FindObjectsByType<PillarActivator15>(FindObjectsSortMode.None);
        foreach (var p in all)
        {
            p.ResetPillar(); // Pakai fungsi reset baru
            aktif[p.pillarIndex] = false;
        }
    }
}
