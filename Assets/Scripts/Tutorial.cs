using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    public string[] todo;
    public PlayerController player;
    public GameObject aim;
    public NPC npc;
    int j = 0;
    bool czy = false;
    //dash sprint double jump shot tarcza

    void ActivateAim()
    {
        aim.SetActive(true);
    }

    private void Start()
    {
        npc.dialogue[0] = todo[j] + KeyBinds.Instance.dash.ToString();
        aim.SetActive(false);
    }

    IEnumerator StartGame()
    {
        yield return new WaitForSeconds(21);
        SceneManager.LoadScene("Loading");
    }

    public bool Click()
    {
        if (j == 5) return false;
        if (j == 0)
        {
            if (player.didDash)
            {
                player.didDoubleJump = false;
                player.didSprint = false;
                j++;

                npc.dialogue[0] = todo[j] + KeyBinds.Instance.sprint.ToString();
            }
        }
        else if (j == 1)
        {
            if (player.didSprint)
            {
                player.didDoubleJump = false;
                j++;
                npc.dialogue[0] = todo[j];
            }
        }
        else if (j == 2)
        {
            if (player.didDoubleJump)
            {
                j++;
                ActivateAim();
                npc.dialogue[0] = todo[j] + KeyBinds.Instance.shot.ToString();
            }
        }
        else if (j == 3)
        {
            if (aim == null)
            {
                j++;
                player.GetComponent<Fighting>().didShield = false;
                npc.dialogue[0] = todo[j] + KeyBinds.Instance.shield.ToString();
            }
        }
        else if (j == 4)
        {
            if (player.GetComponent<Fighting>().didShield)
            {
                j++;
                npc.dialogue[0] = todo[j];
            }
        }
        return true;
    }

    private void Update()
    {
        if (j == 5 && !czy)
        {
            czy = true;
            StartCoroutine(StartGame());
        }
    }
}
