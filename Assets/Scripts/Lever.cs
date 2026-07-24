using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour
{
    Levers manager;
    public int leverNumber;

    public void anti()
    {
        if (transform.rotation.z == 0)
        {
            SoundManager.Instance.CustomSfx(SoundManager.Instance.lever1);
            transform.rotation = Quaternion.Euler(0, 0, 180);
            GetComponent<Collider2D>().offset = new Vector2(0, 1);
        }
        else
        {
            SoundManager.Instance.CustomSfx(SoundManager.Instance.lever2);
            transform.rotation = Quaternion.Euler(0, 0, 0);
            GetComponent<Collider2D>().offset = new Vector2(0, -1);
        }
    }

    private void Start()
    {
        manager = transform.parent.GetComponent<Levers>();
    }

    public bool Check()
    {
        if (!manager.canMove) return false;
        if (!Quests.Instance.KeyActivate("Quest17")) return false;
        return true;
    }

    public bool Clicked()
    {
        if (!manager.canMove) return false;
        if (!Quests.Instance.KeyActivate("Quest17")) return false;
        anti();
        manager.MoveLever(leverNumber);
        return true;
    }
}
