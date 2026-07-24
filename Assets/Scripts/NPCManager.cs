using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public NPC[] npc;

    public bool isSpeaking()
    {
        for(int i = 0; i < npc.Length; i++)
            if (npc[i].gameObject.active && npc[i].isStarted) 
                return true;
        return false;
    }
}
