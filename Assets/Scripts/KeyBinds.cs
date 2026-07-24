using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyBinds : MonoBehaviour
{
    public KeyCode shield, sprint, dash, shot;

    public static KeyBinds Instance { get; private set; }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Awake()
    {
        if (Instance is null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public void turnOffAll()
    {
        foreach(BindButton button in FindObjectsOfType<BindButton>())
        {
            button.hear = false;
            button.info.SetActive(false);
        }
    }

    public bool canChange(KeyCode x)
    {
        if (x == shield || x == sprint || x == dash)
        {
            SoundManager.Instance.CustomSfx(SoundManager.Instance.error);
            return false;
        }
            return true;
    }

    public void ChangeKey(KeyCode x, string s)
    {
        if (s == "shield") shield = x;
        else if (s == "sprint") sprint = x;
        else if (s == "dash") dash = x;
        else shot = x;
    }
}
