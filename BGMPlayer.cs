using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    private static BGMPlayer instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); // hapus BGM ganda
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // biar tetap hidup saat ganti scene
    }
}