using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BindButton : MonoBehaviour
{
    public string type;
    [HideInInspector] public bool hear = false;
    public TextMeshProUGUI text;
    public GameObject info;

    public void Click()
    {
        bool elo = hear;
        KeyBinds.Instance.turnOffAll();
        hear = !elo;
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        info.SetActive(hear);
    }

    private void Start()
    {
        if (type == "shield") text.text = KeyBinds.Instance.shield.ToString();
        if (type == "dash") text.text = KeyBinds.Instance.dash.ToString();
        if (type == "sprint") text.text = KeyBinds.Instance.sprint.ToString();
        if (type == "shot") text.text = KeyBinds.Instance.shot.ToString();
    }

    private void Update()
    {
        if (hear)
        {
            foreach (KeyCode code in System.Enum.GetValues(typeof(KeyCode)))
            {
                if(Input.GetKeyDown(code) && KeyBinds.Instance.canChange(code))
                {
                    text.text = code.ToString();
                    KeyBinds.Instance.ChangeKey(code, type);
                    hear = false;
                    info.SetActive(false);
                }
            }
        }
    }
}
