using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI : MonoBehaviour
{
    public static UI Instance { get; private set; }

    public int[] questCheckpoints;
    public NPC drugikolega, kolega, konfident;
    public NPC[] npcs;
    public Bujnowska bosik;
    public GameObject respawnObject;
    public GameObject bulletDestroy;
    public Fighting player;
    public Lever[] levers;
    public Levers l;
    public GameObject hintObject;
    public TextMeshProUGUI hintText;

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

    public void ActivateBulletDestroyer(bool activate)
    {
        bulletDestroy.SetActive(activate);
    }

    public void ModifyBar(string name, float val)
    {
        GameObject.Find(name).transform.GetChild(0).GetComponent<Image>().fillAmount = Mathf.Max(val, 0);
    }

    public void ModifyText(string name, string val)
    {
        GameObject.Find(name).GetComponent<TextMeshProUGUI>().text = val;
    }

    public void ModifyImage(string name, Sprite val)
    {
        GameObject.Find(name).GetComponent<Image>().sprite = val;
    }

    public void RespawnButtonClicked(GameObject button)
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        SoundManager.Instance.Casual();
        //questCheckpoint musi byc posortowana rosnaco
        int lastCheckpoint = questCheckpoints[0];
        for (int i = 1; i < questCheckpoints.Length; i++)
        {
            if (Quests.Instance.GetQuests() >= questCheckpoints[i]) lastCheckpoint = questCheckpoints[i];
            else break;
        }

        for(int i = 0; i < Quests.Instance.transform.childCount; i++)
            Quests.Instance.transform.GetChild(i).gameObject.SetActive(false);

        if (lastCheckpoint == 18)
            konfident.j = 0;

        foreach (Enemy obj in FindObjectsOfType<Enemy>())
            Destroy(obj.gameObject);

        player.isDead = false;
        player.monsterCount = 1;
        player.monsterLabel.text = "1";
        player.health = 100;
        player.GetDamage(0);

        for (int i = 0; i < npcs.Length; i++) npcs[i].SetTextArea(false);

        Cursor.visible = false;
        Quests.Instance.SetQuest(lastCheckpoint - 1);
        Quests.Instance.NextQuest();
        Debug.Log(lastCheckpoint);
        player.transform.position = new Vector2(0, -2.78f);
        player.GetComponent<PlayerController>().cameraPos = player.transform.position + new Vector3(0, 3.09f, -1);
        button.SetActive(false);
    }

    public void MenuButtonClicked()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
    }

    public void ShowHint(string text)
    {
        hintObject.SetActive(true);
        hintText.text = text;
        StartCoroutine(HideHint());
    }

    IEnumerator HideHint()
    {
        yield return new WaitForSeconds(5);
        hintObject.SetActive(false);
    }
}
