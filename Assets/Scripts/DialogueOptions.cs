using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class dialogueOptions
{
    public string a, b, c;
}

public class DialogueOptions : MonoBehaviour
{
    public NPC npc;
    public TextMeshProUGUI one, two, three;
    public dialogueOptions[] options;
    List<List<string>> answers = new List<List<string>>();
    public string[] ans1;
    public string[] ans2;
    public string[] ans3;
    public int[] corrOptions;
    int j, inc;
    bool isAnswering = false;
    public string corrAnsws, wrongAwnsws;
    public Fighting player;
    public int[] talkDur, badTalkDur;


    private void Start()
    {
        //List<List<string>> answers = new List<List<string>>();
        Activate(true);

        answers.Add(new List<string>());
        answers.Add(new List<string>());
        answers.Add(new List<string>());
        answers.Add(new List<string>());
        answers.Add(new List<string>());
        for (int i = 0; i < ans1.Length; i++) answers[1].Add(ans1[i]);
        for (int i = 0; i < ans2.Length; i++) answers[2].Add(ans2[i]);
        for (int i = 0; i < ans3.Length; i++) answers[3].Add(ans3[i]);

        //Debug.Log(answers.Count);
    }

    private void OnEnable()
    {
        j = inc = 0;
        isAnswering = false;
        Activate(true);
        Set();
    }

    void Activate(bool act)
    {
        one.gameObject.SetActive(act);
        two.gameObject.SetActive(act);
        three.gameObject.SetActive(act);
    }

    void Set()
    {
        one.text = options[j].a;
        two.text = options[j].b;
        three.text = options[j].c;
    }

    IEnumerator Choose(int k)
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        bool bad = false;
        if (k != corrOptions[j])
        {
            bad = true;
            inc++;
        }
        j++;

        isAnswering = true;
        Activate(false);
        npc.dialogue[npc.j] = answers[j][k - 1];
        npc.StartDialogue(false);
        if (!bad)
            yield return new WaitForSeconds(talkDur[j - 1]);
        else
            yield return new WaitForSeconds(badTalkDur[j - 1]);
        Activate(true);
        isAnswering = false;

        if(j == 3)
        {
            Activate(false);
            isAnswering = true;
            if(inc >= 2)
            {
                npc.dialogue[npc.j] = wrongAwnsws;
                npc.StartDialogue(false);
                yield return new WaitForSeconds(badTalkDur[j]);
                player.Die();
                gameObject.SetActive(false);
                yield break;
            }
            else
            {
                Debug.Log(corrAnsws);
                npc.dialogue[npc.j] = corrAnsws;
                npc.StartDialogue(false);
                yield return new WaitForSeconds(talkDur[j]);
                Quests.Instance.NextQuest();    
                gameObject.SetActive(false);
                yield break;
            }
        }

        Set();
    }

    private void Update()
    {
        if (isAnswering) return;
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            StartCoroutine(Choose(1));
        }
        else if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            StartCoroutine(Choose(2));
        }
        else if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            StartCoroutine(Choose(3));
        }
    }
}
