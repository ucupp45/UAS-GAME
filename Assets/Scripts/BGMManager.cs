using UnityEngine;

public class BGMManager : MonoBehaviour
{
    // Membuat variabel untuk mengecek keberadaan diri sendiri
    private static BGMManager instance;

    void Awake()
    {
        // Jika belum ada pemutar musik, jadikan ini yang utama dan buat kebal
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Ini mantra ajaibnya!
        }
        // Jika ternyata sudah ada pemutar musik lain yang hidup, hancurkan yang baru ini (biar lagu nggak dobel)
        else
        {
            Destroy(gameObject);
        }
    }
}