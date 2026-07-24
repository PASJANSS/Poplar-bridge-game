using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowHackingWindow : MonoBehaviour
{
    public GameObject window;

    private void OnEnable()
    {
        window.SetActive(true);
    }
}
