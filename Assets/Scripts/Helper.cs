using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Helper : MonoBehaviour
{
    public bool isCreated = false;

    private void Update()
    {
        if (!isCreated) return;
        if(GameObject.Find("Player").transform.position.y < 20) Destroy(gameObject);
    }
}
