using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Map : MonoBehaviour
{
    public GameObject map;
    bool act = false;
    public KeyCode key = KeyCode.M;
    public GameObject[] maps;
    GameObject actMap;
    int actindx;
    public Transform pointer;
    public Transform player;
    public float[] maxLeft;
    public float[] maxLeftMap;
    public float odl = 11.88f;
    public float odlMap = 9.63f;

    private void Start()
    {
        actMap = maps[0];
        actindx = 0;
    }

    float f(float x)
    {
        //zrownanie x-ow wszystkich pozycji playera
        x -= maxLeft[actindx] - maxLeft[0];

        return (x - maxLeft[0]) * odl / odlMap + maxLeftMap[0];
    }

    public void SetMap(int indx)
    {
        actMap.SetActive(false);
        actMap = maps[indx];
        actMap.SetActive(true);
        actindx = indx;
    }

    private void Update()
    {
        if(Input.GetKeyDown(key))
        {
            act = !act;
            map.SetActive(act);
        }

        if (actindx == 2) pointer.gameObject.SetActive(false);
        else pointer.gameObject.SetActive(true);

        if (act && actindx != 2)
        {
            pointer.localPosition = new Vector3(f(player.position.x), pointer.localPosition.y, pointer.localPosition.z);
        }
    }
}
