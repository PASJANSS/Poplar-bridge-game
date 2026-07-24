using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeManager : MonoBehaviour
{
    public GameObject escapeWindow;
    public GameObject bindsWindow;
    bool isEscapeOn;
    bool isBindOn;

    List<AudioSource> npcsTalking = new List<AudioSource>();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isEscapeOn && !isBindOn)
        {
            if (GameObject.Find("Player") != null && GameObject.Find("Player").GetComponent<Fighting>().isDead) return;
            Cursor.visible = true;
            npcsTalking.Clear();
            foreach(NPC g in FindObjectsOfType<NPC>())
            {
                if(g.GetComponent<AudioSource>().isPlaying)
                {
                    npcsTalking.Add(g.GetComponent<AudioSource>());
                    g.GetComponent<AudioSource>().Stop();
                }
            }
            isEscapeOn = true;
            escapeWindow.SetActive(true);
            SoundManager.Instance.CustomSfx(SoundManager.Instance.escape);
            Time.timeScale = 0;
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && isEscapeOn && !isBindOn)
        {
            Time.timeScale = 1;
            foreach(AudioSource g in npcsTalking)
                g.Play();

            escapeWindow.SetActive(false);
            Cursor.visible = false;
            isEscapeOn = false;
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && isEscapeOn && isBindOn)
        {
            bindsWindow.SetActive(false);
            isBindOn = false;
        }
    }

    public void ShowEscape(bool does)
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        escapeWindow.SetActive(does);
        isEscapeOn = does;
        if(does)
            ShowBinds(false);
    }

    public void ShowEscapeResume()
    {
        Time.timeScale = 1;
        foreach (AudioSource g in npcsTalking)
            g.Play();
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        Cursor.visible = false;
        escapeWindow.SetActive(false);
        isEscapeOn = false;
    }

    public void ShowBinds(bool does)
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        bindsWindow.SetActive(does);
        isBindOn = does;
    }

    public void MainMenu()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        Cursor.visible = true;
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
