using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Rybki : MonoBehaviour
{
    public GameObject aim;
    GameObject ins;
    bool isSpawned = false;
    public float timeSp, timeDes;
    int points;
    float spawnTime, destroyTime;
    public TextMeshProUGUI pointsText;
    public float duration = 30;
    float time;
    public SideQuest janek;
    public Texture2D cursorIcon;

    private void OnEnable()
    {
        SoundManager.Instance.PlayMusic(SoundManager.Instance.fishM);
        Cursor.visible = true;
        Cursor.SetCursor(cursorIcon, Vector2.zero, CursorMode.Auto);
        time = 0;
        points = 0;
        isSpawned = false;
        spawnTime = timeSp;
        destroyTime = timeDes;
    }

    private void Update()
    {
        time += Time.deltaTime;
        if(time >= duration)
        {
            if (ins != null) Destroy(ins);
            janek.EndRun(pointsText.text);
            SoundManager.Instance.Casual();
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            Cursor.visible = false;
            gameObject.SetActive(false);
        }
        if(!isSpawned)
        {
            spawnTime -= Time.deltaTime;
            if (spawnTime <= 0)
            {
                ins = Instantiate(aim, transform);
                RandomizePos(ins.transform);
                isSpawned = true;
                destroyTime = timeDes;
            }
        }
        else
        {
            destroyTime -= Time.deltaTime;
            if(destroyTime <= 0)
            {
                Destroy(ins);
                isSpawned = false;
                spawnTime = timeSp;
            }
        }

        pointsText.text = points.ToString();
    }

    public void AddPoint()
    {
        points++;
        destroyTime = 0;
    }

    void RandomizePos(Transform obj)
    {
        obj.localPosition = new Vector2(Random.Range(-500, 500), Random.Range(-200, 200));
    }
}
