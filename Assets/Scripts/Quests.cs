using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class quest
{
    public string nam;
    public bool cutScene, doesSth;
    public int duration;
    public Vector3 nextQuestDest;
    public GameObject obj;
    public bool arr;
}

public class Quests : MonoBehaviour
{
    public GameObject cutsceneImage;
    public GameObject player;
    public quest[] quests;
    [SerializeField] int q = 1;

    public static Quests Instance { get; private set; }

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
    }

    public int GetQuests()
    {
        return q;
    }

    public void SetQuest(int a)
    {
        q = a;
    }

    private void Start()
    {
        StartQuest();
    }

    void StartQuest()
    {
        if (quests[q].doesSth)
        {
            Debug.Log("odpalam" + quests[q].obj.name);
            quests[q].obj.SetActive(true);
        }
        if (quests[q].cutScene)
        {
            quests[q].obj.SetActive(true);
            CutSceneMode(true);
        }
        else
            UI.Instance.ModifyText("QuestHint", quests[q].nam);
    }

    public void NextQuest()
    {
        //SoundManager.Instance.NextQuestSfx();
        if (quests[q + 1].cutScene) CutSceneMode(true);
        else CutSceneMode(false);
        q++;
        Debug.Log("uwaga" + q);
        StartQuest();
    }

    public bool KeyActivate(string nam)
    {
        if (nam == "Quest" + q.ToString()) return true;
        return false;
    }

    void CutSceneMode(bool on)
    {
        if(on)
        {
            //cutsceneImage.gameObject.SetActive(true);
            player.GetComponent<PlayerController>().enabled = false;
            player.GetComponent<Fighting>().enabled = false;
        }
        else
        {
            //cutsceneImage.gameObject.SetActive(false);
            player.GetComponent<PlayerController>().enabled = true;
            player.GetComponent<Fighting>().enabled = true;
        }
    }
}
