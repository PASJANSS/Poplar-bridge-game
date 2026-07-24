using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapInfo : MonoBehaviour
{
    public string info;

    private void OnEnable()
    {
        UI.Instance.ShowHint(info);
    }
}
