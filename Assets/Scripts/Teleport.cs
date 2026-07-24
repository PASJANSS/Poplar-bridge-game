using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public int questNumber;
    public bool nextQuest, tel, checkQuest;
    public Vector2 telPos;
    public Transform player;
    public Quests quests;
    float animDur = .5f;
    public ParticleSystem twinkle;
    public Map map;
    public int mapindx;

    public bool Check()
    {
        if (questNumber == 24 && !quests.KeyActivate("Quest24"))
            return false;
        if (questNumber == 10 && !quests.KeyActivate("Quest" + questNumber))
            return false;
        if (checkQuest && !quests.KeyActivate("Quest" + questNumber))
            return false;
        return true;
    }

    public bool Tel()
    {
        if (questNumber == 24 && !quests.KeyActivate("Quest24"))
            return false;
        if (questNumber == 18 && !quests.KeyActivate("Quest18"))
            return false;

        map.SetMap(mapindx);
        if (nextQuest && quests.KeyActivate("Quest" + questNumber)) quests.NextQuest();
        else if (checkQuest && nextQuest && !quests.KeyActivate("Quest" + questNumber)) return false;

        if (questNumber == 10)
        {
            if (quests.GetQuests() - 1 == questNumber)
            {
                twinkle.Play();
                SoundManager.Instance.CustomSfx(SoundManager.Instance.collect);
                Destroy(gameObject);
                return true;
            }
            else
                return false;
        }
        else if (tel && (!checkQuest || quests.KeyActivate("Quest" + questNumber)))
        {
            GameObject.Find("Player").GetComponent<Animator>().SetTrigger("doors");
            GameObject.Find("Player").GetComponent<PlayerController>().canWalk = false;
            GameObject.Find("Player").GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            Invoke("changePos", animDur);
        }
        else if (!tel) return true;
        else return false;
        return true;
    }

    void changePos()
    {
        player.position = telPos;
        player.GetComponent<PlayerController>().cameraPos = player.position + new Vector3(0, 3.09f, -1);
        GameObject.Find("Player").GetComponent<PlayerController>().canWalk = true;
        SoundManager.Instance.CustomSfx(SoundManager.Instance.doors);
    }
}
