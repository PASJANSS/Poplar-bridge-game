using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Heal : MonoBehaviour
{
    bool isIn;
    public Fighting player;
    public float time;
    float t;
    public int count;
    public Image healthBar;
    public Color red, green;

    private void Start()
    {
        t = time;
    }

    private void Update()
    {
        if (isIn && player.health < 100)
        {
            t -= Time.deltaTime;
            if (t <= 0)
            {
                SoundManager.Instance.CustomSfx(SoundManager.Instance.heal);
                t = time;
                player.GetDamage(-count);
            }
        }
        else t = time;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag != "Player") return;
        isIn = true;
        healthBar.color = green;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag != "Player") return;
        isIn = false;
        healthBar.color = red;
    }
}