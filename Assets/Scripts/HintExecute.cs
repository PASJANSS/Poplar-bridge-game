using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintExecute : MonoBehaviour
{
    float time;
    public float timeToShow;
    public NPC szydlo;

    public void ResetTime()
    {
        time = 0;
    }

    private void Update()
    {
        if (Quests.Instance.GetQuests() != 17) return;
        time += Time.deltaTime;
        if (time >= timeToShow)
        {
            UI.Instance.ShowHint(szydlo.szydloSeq);
            ResetTime();
        }
    }
}
