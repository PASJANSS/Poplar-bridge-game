using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SideQuest : MonoBehaviour
{
    public bool isKolega;
    public GameObject janekRun, rybki;
    [HideInInspector] public bool isStarted;
    private void OnEnable()
    {
        isStarted = true;
        if (isKolega)
            janekRun.SetActive(true);
        else
            rybki.SetActive(true);
    }

    public void EndRun(string points)
    {
        isStarted = false;
        if (isKolega)
            GetComponent<NPC>().dialogue[1] = "Masz " + points + " pkt";
        else
            GetComponent<NPC>().dialogue[3] = "Masz " + points + " pkt";
        GetComponent<NPC>().StartDialogue(false);
        enabled = false;
    }
}
