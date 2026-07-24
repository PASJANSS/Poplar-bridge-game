using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image bar;
    Enemy me;
    int health;

    private void Start()
    {
        me = GetComponent<Enemy>();
    }

    private void Update()
    {
        health = me.health;
        bar.fillAmount = (float)health / me.healthBeg;
    }
}
