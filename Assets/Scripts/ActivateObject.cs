using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateObject : MonoBehaviour
{
    public GameObject obj;
    public List<GameObject> objs;
    public bool mnoga;

    public GameObject insObj;
    public List<GameObject> insObjs;
    private void OnEnable()
    {
        if (!mnoga)
        {
            if (obj == null)
                obj = Instantiate(insObj);
            obj.SetActive(true);
        }
        else
        {
            for (int i = 0; i < objs.Count; i++)
            {
                if (objs[i] == null)
                {
                    objs[i] = Instantiate(insObjs[i]);
                }
                objs[i].SetActive(true);
            }
        }
    }
}
