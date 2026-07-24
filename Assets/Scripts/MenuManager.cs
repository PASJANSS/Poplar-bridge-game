using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject secondPage;
    public GameObject firstPage;
    public GameObject credits;
    public GameObject binds;

    public void PlayButtonClicked()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        firstPage.SetActive(false);
        secondPage.SetActive(true);
    }

    public void Backk()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        firstPage.SetActive(true);
        secondPage.SetActive(false);
    }

    public void Credits()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        credits.SetActive(true);
        firstPage.SetActive(false);
    }

    public void Back()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        credits.SetActive(false);
        firstPage.SetActive(true);
    }

    public void Binds()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        firstPage.SetActive(false);
        binds.SetActive(true);
    }
    
    public void BindsBack()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        binds.SetActive(false);
        firstPage.SetActive(true);
    }

    public void ExitGame()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        Application.Quit();
    }
}
