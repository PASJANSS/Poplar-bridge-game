using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SideQuestManager : MonoBehaviour
{
    public SideQuest[] quests;

    public bool isSpeaking()
    {
        for (int i = 0; i < quests.Length; i++)
            if (quests[i].gameObject.active && quests[i].isStarted)
                return true;
        return false;
    }
}
