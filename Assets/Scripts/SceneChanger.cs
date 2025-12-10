using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering.Universal.ShaderGUI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public GameObject controlsMenu;
    public GameObject charMenu;
    public GameObject pauseMenu;
    public GameObject sureMenu;
    public victoryDetector vdet;
    public PlayerOneStats p1st;
    public PlayerTwoStats p2st;
    bool isPaused = false;

    // Audio
    public AudioSource backSound;
    public AudioSource playSound;
    public AudioSource selectSound;
    public AudioSource fightMusic;
    public AudioSource pauseMusic;
    public AudioSource charMusic;
    public AudioSource startMusic;

    void Start()
    {
        charMenu.SetActive(false);
        controlsMenu.SetActive(false);
        pauseMenu.SetActive(false);
        sureMenu.SetActive(false);
        isPaused = false;
        pauseMusic.mute = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ClosePauseMenu();
            }
            else
            {
                OpenPauseMenu();
            }
        }
    }

    public void PlayButton()
    {
        if (p1st.id != 0 && p2st.id != 0)
        {
            playSound.Play();
            StartCoroutine(startsoundwaiter());
        }
    }

    public void OpenCharSelect()
    {
        charMenu.SetActive(true);
        selectSound.Play();
        startMusic.mute = true;
        charMusic.mute = false;
    }

    public void closeCharSelect()
    {
        charMenu.SetActive(false);
        backSound.Play();
        startMusic.mute = false;
        charMusic.mute = true;
    }

    public void ControlsButton()
    {
        controlsMenu.SetActive(true);
        selectSound.Play();
        startMusic.mute = true;
        pauseMusic.mute = false;
    }

    public void CloseControls()
    {
        controlsMenu.SetActive(false);
        backSound.Play();
        startMusic.mute = false;
        pauseMusic.mute = true;
    }

    public void QuitButton()
    {
        Application.Quit();
    }

    public void OpenPauseMenu()
    {
        selectSound.Play();
        pauseMenu.SetActive(true);
        isPaused = true;
        vdet.gameRunning = false;
        pauseMusic.mute = false;
        fightMusic.mute = true;
    }

    public void ClosePauseMenu()
    {
        backSound.Play();
        pauseMenu.SetActive(false);
        isPaused = false;
        vdet.gameRunning = true;
        pauseMusic.mute = true;
        fightMusic.mute = false;
    }

    public void ToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void NoButton()
    {
        backSound.Play();
        sureMenu.SetActive(false);
    }

    public void OpenSure()
    {
        selectSound.Play();
        sureMenu.SetActive(true);
    }

    public IEnumerator startsoundwaiter()
    {
        while (playSound.isPlaying)
        {
            yield return null;
        }
        SceneManager.LoadScene("Arena");
    }
}
