using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintController : MonoBehaviour
{
    public HintExecute h;
    public bool turnOn = true;
    private void OnEnable()
    {
        h.gameObject.SetActive(turnOn);
        h.ResetTime();
    }
}
