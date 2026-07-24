using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeActiver : MonoBehaviour
{
    public float time;
    float t;
    public bool czyplyta = false;

    private void OnEnable()
    {
        if (czyplyta && Quests.Instance.GetQuests() != 6) gameObject.SetActive(false);
    }

    private void Update()
    {
        t += Time.deltaTime;
        if(t >= time)
        {
            t = 0;
            gameObject.SetActive(false);
        }
    }
}
