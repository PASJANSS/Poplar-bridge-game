using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuestArrow : MonoBehaviour
{
    public Transform player;
    public Transform arrow;
    public Vector3 right, left;
    bool miga = false;
    float time;
    public float timeToMig;
    public NPCManager npc;

    private void Start()
    {
        time = timeToMig;
    }

    void Right()
    {
        arrow.localPosition = right;
        arrow.rotation = Quaternion.Euler(0, 0, 0);
    }

    void Left()
    {
        arrow.localPosition = left;
        arrow.rotation = Quaternion.Euler(0, 180, 0);
    }

    IEnumerator miganie()
    {
        miga = true;
        arrow.GetComponent<Image>().enabled = false;
        yield return new WaitForSeconds(.3f);
        arrow.GetComponent<Image>().enabled = true;
        yield return new WaitForSeconds(.3f);
        arrow.GetComponent<Image>().enabled = false;
        yield return new WaitForSeconds(.3f);
        arrow.GetComponent<Image>().enabled = true;
        yield return new WaitForSeconds(.3f);
        arrow.GetComponent<Image>().enabled = false;
        miga = false;
    }

    private void Update()
    {
        if (Quests.Instance.quests[Quests.Instance.GetQuests()].nextQuestDest.x < player.position.x) Left();
        else Right();

        if (miga || !Quests.Instance.quests[Quests.Instance.GetQuests()].arr || npc.isSpeaking()) return;
        time -= Time.deltaTime;
        if (time <= 0)
        {
            time = timeToMig;
            StartCoroutine(miganie());
        }
    }
}
