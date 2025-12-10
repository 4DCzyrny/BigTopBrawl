using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class hpAndTimer : MonoBehaviour
{
    public TextMeshProUGUI timerEpic;
    public GameObject cdTimerHolder;
    public TextMeshProUGUI cdTimer;
    public victoryDetector vdet;
    public PlayerOneStats stats;
    public PlayerTwoStats stats2;
    public Image p1render;
    public Image p2render;
    public Sprite char1P1;
    public Sprite char1P2;
    public Sprite char2P1;
    public Sprite char2P2;
    public Sprite char3P1;
    public Sprite char3P2;
    public Slider p1slider;
    public Slider p2slider;
    public int timerInt;
    public string timerstring;
    public PlayerOneManager manager;
    public PlayerTwoManager manager2;
    public AudioSource startAudi;
    public AudioSource fightMusic;
    void Start()
    {
        fightMusic.mute = true;
        timerstring = vdet.timer.ToString();
        if (stats.id == 1)
        {
            p1render.sprite = char1P1;
        }
        else if (stats.id == 2)
        {
            p1render.sprite = char2P1;
        }
        else if (stats.id == 3)
        {
            p1render.sprite = char3P1;
        }
        if (stats2.id == 1)
        {
            p2render.sprite = char1P2;
        }
        else if (stats2.id == 2)
        {
            p2render.sprite = char2P2;
        }
        else if (stats2.id == 3)
        {
            p2render.sprite = char3P2;
        }
        StartCoroutine(StartGame());
    }

    // Update is called once per frame
    void Update()
    {
        p1slider.maxValue = stats.maxHealth;
        p2slider.maxValue = stats2.maxHealth;
        timerInt = (int)vdet.timer;
        timerstring = timerInt.ToString();
        timerEpic.text = timerstring;
        p1slider.value = stats.health;
        p2slider.value = stats2.health;
    }

    public IEnumerator StartGame()
    {
        manager.P1CanAttack = false;
        manager.canMove = false;
        manager2.P2CanAttack = false;
        manager2.canMove = false;
        vdet.gameRunning = false;
        cdTimerHolder.SetActive(true);
        cdTimer.text = "3";
        yield return new WaitForSeconds(1);
        cdTimer.text = "2";
        yield return new WaitForSeconds(1);
        cdTimer.text = "1";
        yield return new WaitForSeconds(1);
        cdTimer.text = "Go!";
        yield return new WaitForSeconds(1);
        cdTimerHolder.SetActive(false);
        startAudi.Play();
        manager.P1CanAttack = true;
        manager.canMove = true;
        manager2.P2CanAttack = true;
        manager2.canMove = true;
        vdet.gameRunning = true;
        fightMusic.mute = false;
        yield break;
    }
}
