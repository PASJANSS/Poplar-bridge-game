using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerInteraction : MonoBehaviour
{
    public GameObject intButton;
    bool isin;
    public KeyCode intKey = KeyCode.E;
    NPC npc;
    GameObject teleport;
    Lever lever;
    public Quests quests;

    private void Start()
    {
        intButton.SetActive(false);
    }

    void buttonNod()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.error);
        intButton.GetComponent<Animator>().SetTrigger("Nod");
    }

    void buttonYes()
    {
        intButton.GetComponent<Animator>().SetTrigger("Click");
    }

    private void Update()
    {
        if(isin)
        {
            if(Input.GetKeyDown(intKey))
            {
                if (npc != null)
                {
                    if (!npc.StartDialogue(true))
                        buttonNod();
                    else
                        buttonYes();
                }

                if (teleport.GetComponent<Teleport>() != null)
                {
                    if (!teleport.GetComponent<Teleport>().Tel())
                        buttonNod();
                    else
                        buttonYes();
                }

                if (lever != null)
                {
                    if (!lever.Clicked())
                        buttonNod();
                    else
                        buttonYes();
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Interactive")
        {
            npc = collision.gameObject.GetComponent<NPC>();
            lever = collision.gameObject.GetComponent<Lever>();
            teleport = collision.gameObject;
            intButton.SetActive(true);
            isin = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Interactive")
        {
            lever = null;
            teleport = null;
            npc = null;
            intButton.SetActive(false);
            isin = false;
        }
    }
}
