using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyDamageInfo : MonoBehaviour
{
    public float minFontSize = .3f, maxFontSize = .59f, minRot = -52f, maxRot = 52f, wychylX = 2, wychylY = 1.9f, height = 1, width = .7f, time = .7f;
    float t;
    public TextMeshProUGUI info;
    bool isShown;

    private void Start()
    {
        info.gameObject.SetActive(false);
    }

    public void Show(int damage)
    {
        info.gameObject.SetActive(true);
        isShown = true;
        info.fontSize = Random.Range(minFontSize, maxFontSize);
        info.text = "-" + damage;
        info.transform.rotation = Quaternion.Euler(0, 0, Random.Range(minRot, maxRot));
        t = 0;
        int a = Random.Range(1, 3);
        switch (a)
        {
            case 1:
                info.transform.localPosition = new Vector2(Random.Range(width, wychylX), Random.Range(-height, wychylY));
                break;
            case 2:
                info.transform.localPosition = new Vector2(Random.Range(-width, -wychylX), Random.Range(-height, wychylY));
                break;
            case 3:
                info.transform.localPosition = new Vector2(Random.Range(-width, width), Random.Range(height, wychylY));
                break;
        }
    }

    private void Update()
    {
        if(isShown)
        {
            t += Time.deltaTime;
            if(t >= time)
            {
                t = 0;
                isShown = false;
                info.gameObject.SetActive(false);
            }
        }
    }
}
