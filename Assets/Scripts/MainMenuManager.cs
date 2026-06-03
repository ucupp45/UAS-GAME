using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Variabel untuk menyimpan Panel Tutorial
    public GameObject panelTutorial;

    public void Bermain()
    {
        SceneManager.LoadScene("SceneMap");
    }

    // Fungsi untuk tombol Tutorial di layar utama
    public void Tutorial()
    {
        // Memunculkan panel tutorial (menyalakan objek)
        panelTutorial.SetActive(true);
    }

    // Fungsi baru untuk tombol "Mengerti" di dalam pop-up
    public void TutupTutorial()
    {
        // Menyembunyikan panel tutorial (mematikan objek)
        panelTutorial.SetActive(false);
    }

    public void Pengaturan()
    {
        Debug.Log("Tombol Pengaturan Ditekan!");
    }
}