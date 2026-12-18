using UnityEngine;
using UnityEngine.UI;

public class MenuMusic : MonoBehaviour
{
    public GameObject[] menus;
    public AudioSource gameMusic;
    public Slider volumeSlider;
    public AudioClip mainSong;
    public AudioClip altSong;

    private AudioSource menuSource;
    private float volume;
    private bool wasInMenu;

    private void Start()
    {
        menuSource = gameObject.AddComponent<AudioSource>();
        menuSource.playOnAwake = false;
        menuSource.loop = true;
        volume = PlayerPrefs.GetFloat("PREFS-VOLUME", 1f);
    }

    private void LateUpdate()
    {
        bool inMenu = false;
                foreach (GameObject menu in menus)
        {
            if (menu != null && menu.activeInHierarchy) inMenu = true;
        }

        if (volumeSlider.gameObject.activeInHierarchy) volume = volumeSlider.value;
        menuSource.volume = volume;

        if (inMenu)
        {
            bool useAlt = PlayerPrefs.GetString("PREFS-ALTMENUSONG", "") == "L";
            AudioClip wanted = (useAlt && altSong != null) ? altSong : mainSong;

            if (menuSource.clip != wanted) menuSource.clip = wanted;
            if (!menuSource.isPlaying) menuSource.Play();
            gameMusic.mute = true;
        }
        else if (wasInMenu)
        {
            menuSource.Stop();
            gameMusic.mute = false;
        }

        wasInMenu = inMenu;
    }
}