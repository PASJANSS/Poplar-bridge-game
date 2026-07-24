using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeDestroyer : MonoBehaviour
{
    public float time;
    float t;
    private void Update()
    {
        t += Time.deltaTime;
        if (t >= time) Destroy(gameObject);
    }
}
