using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NPC : MonoBehaviour
{
    public string[] dialogue;
    public int[] dialogueQuestIndex;
    public int j = 1;
    public float speed;
    float time;
    public TextMeshProUGUI text;
    public GameObject textArea;
    [HideInInspector] public bool isStarted = false;
    public int maxChars = 144;
    int chars;
    public bool isDrugiKolega, isDialogueOptions;
    public string szydloSeq = "";
    [SerializeField] Levers levers;
    public AudioClip[] voicelines;
    string startDialoguee;
    public bool isSideQuest = false;
    public bool isKonfident = false;
    public bool isZimnoch = false;
    public bool isTutorial = false;
    public Tutorial tut;

    private void Start()
    {
        textArea.SetActive(false);
        startDialoguee = dialogue[0];
    }

    void GenerateSzydloSequence()
    {
        for (int i = 0; i < 7; i++)
            szydloSeq += Random.Range(0, 2).ToString();
    }

    public void SetTextArea(bool set)
    {
        textArea.SetActive(set);
    }

    /*public bool Check()
    {
        Debug.Log("elo");
        if (!isSideQuest)
            if (j > dialogue.Length - 1 || !Quests.Instance.KeyActivate("Quest" + dialogueQuestIndex[j].ToString()) || (isKonfident && j != 0)) return false;
        return true;
    }*/

    public bool StartDialogue(bool eButton)
    {
        if(isTutorial)
        {
            if (!tut.Click()) 
                return false;
        }
        if (!isTutorial)
        {
            if (j == 4 && !isKonfident) j = 2;
            else if (isSideQuest && j > dialogue.Length - 1) j = 0;
            if (j == 2 && isZimnoch) isSideQuest = true;
            if (!isSideQuest)
            {
                if (isKonfident && j != 0 && eButton) return false;
                if (j > dialogue.Length - 1) return false;
                if (Quests.Instance.GetQuests() < dialogueQuestIndex[j])
                {
                    if (j == 0 || Quests.Instance.GetQuests() - 1 != dialogueQuestIndex[j - 1]) return false;
                    j--;
                }
                else if (Quests.Instance.GetQuests() > dialogueQuestIndex[j]) return false;

                //zamiast tego wszystkiego if(!Quests.Instance.KeyActivate("Quest" + dialogueQuestIndex[j].ToString())) return false gdy chcemy wywalic
            }
        }
        SetTextArea(true);
        GetComponent<AudioSource>().clip = voicelines[j];
        GetComponent<AudioSource>().Play();
        text.text = "";
        isStarted = true;
        chars = 0;
        if (j > 0) return true;
        if (isDrugiKolega)
        {
            szydloSeq = "";
            dialogue[0] = startDialoguee;
            GenerateSzydloSequence();
            if (j == 0)
            {
                int id = FindObjectOfType<Character>().character.id;
                if(id == 2 || id == 3 || id == 5 || id == 6) 
                    dialogue[0] += " " + szydloSeq + " podobno potrzebna jest ¿eby sie dostaæ do niego. bosik go ukrywa jako œwiadka koronnego, wiêc siedzi gdzieœ zaszyty. Nie wygl¹dasz na mocno upoœledzonego to coœ wykminisz. No idŸ ju¿ bo ktoœ nas zobaczy jeszcze.";
                else
                    dialogue[0] += " " + szydloSeq + " podobno potrzebna jest ¿eby sie dostaæ do niego. bosik go ukrywa jako œwiadka koronnego, wiêc siedzi gdzieœ zaszyty. Nie wygl¹dasz na mocno upoœledzon¹ to coœ wykminisz. No idŸ ju¿ bo ktoœ nas zobaczy jeszcze.";
            }
            levers.SetReqSum(szydloSeq);
        }
        return true;
    }

    private void Update()
    {
        if(isStarted)
        {
            time += Time.deltaTime;
            if(time >= speed)
            {
                time = 0;
                text.text += dialogue[j][chars];
                chars++;
                if (chars == dialogue[j].Length)
                {
                    if (!isTutorial)
                    {
                        if (!isDialogueOptions || j == 0)
                        {
                            if (!isSideQuest)
                                Quests.Instance.NextQuest();
                            else if ((GetComponent<SideQuest>().isKolega && j == 0) || (!GetComponent<SideQuest>().isKolega && j == 2))
                                GetComponent<SideQuest>().enabled = true;
                        }
                        j++;
                    }
                    isStarted = false;
                    GetComponent<AudioSource>().Stop();
                }
                else if (text.text.Length >= maxChars && dialogue[j][chars - 1] == ' ')
                {
                    text.text = "";
                }
            }
        }
    }
}
