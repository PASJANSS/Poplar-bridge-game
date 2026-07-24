using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JanekMinigame : MonoBehaviour
{
    public GameObject back1;
    RectTransform bg1, bg2;
    public Vector2 bgPos1, bgPos2;
    public float border;
    public float speed;

    float time = 0;
    int clicks;
    float points;
    public float mult, duration;
    public float eventTimeGl, clickTimeGl;
    float timeToEvent, eventTime;
    public float punishment, gift, defScale, minScale;
    KeyCode key;
    public KeyCode[] keys;
    bool isEventOn, canClick;
    public GameObject eventObj, obrecz;
    public Color defColor, clickColor;
    public TextMeshProUGUI pointsText;
    public Image player;
    public Image janek;
    Sprite stand, run;
    public Sprite standJanek, runJanek;
    public float runSpeed;
    float runTime;
    public SideQuest jan;
    public Animator pButton;


    Sprite anti(Sprite x)
    {
        if (x == stand) return run;
        return stand;
    }

    Sprite anti1(Sprite x)
    {
        if (x == standJanek) return runJanek;
        return standJanek;
    }

    private void OnEnable()
    {
        SoundManager.Instance.PlayMusic(SoundManager.Instance.runningM);
        bg1 = Instantiate(back1, transform).GetComponent<RectTransform>();
        bg1.localPosition = bgPos1;
        bg2 = Instantiate(back1, transform).GetComponent<RectTransform>();
        bg2.localPosition = bgPos2;
        bg1.transform.SetAsFirstSibling();
        bg2.transform.SetAsFirstSibling();

        timeToEvent = Random.Range(2, 7);
        time = 0;
        clicks = 0;
        points = 0;
        eventTime = 0;
        isEventOn = false;
        canClick = false;
        timeToEvent = 0;
        runTime = runSpeed;

        stand = GameObject.Find("Character").GetComponent<Character>().character.stand;
        run = GameObject.Find("Character").GetComponent<Character>().character.walk;

        player.sprite = stand;
    }

    private void Update()
    {
        if(time >= duration)
        {
            jan.EndRun(pointsText.text);
            SoundManager.Instance.Casual();
            gameObject.SetActive(false);
        }

        bg1.position = new Vector2(bg1.position.x - speed, bg1.position.y);
        bg2.position = new Vector2(bg2.position.x - speed, bg2.position.y);
        if (bg1.localPosition.x <= border)
        {
            Destroy(bg1.gameObject);
            bg1 = bg2;
            bg2 = Instantiate(back1, transform).GetComponent<RectTransform>();
            bg2.localPosition = bgPos2;
            bg1.transform.SetAsFirstSibling();
            bg2.transform.SetAsFirstSibling();
        }


        if (Input.GetKeyDown(KeyCode.P))
        {
            clicks++;
            pButton.SetTrigger("click");
        }

        time += Time.deltaTime;
        points += (clicks / (time * 2)) * mult;

        speed = Mathf.Min(5, Mathf.Max(0.6f, clicks / (time * 2)));

        if (timeToEvent <= 0)
        {
            SoundManager.Instance.CustomSfx(SoundManager.Instance.bieganieShot);
            key = keys[Random.Range(0, keys.Length)];
            eventTime = eventTimeGl;
            isEventOn = true;
            timeToEvent = Random.Range(2, 7);
            eventObj.SetActive(true);
            obrecz.SetActive(true);
            eventObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = key.ToString();
            obrecz.transform.SetAsLastSibling();
            eventObj.transform.SetAsLastSibling();
            RandomizePos(eventObj);
            obrecz.transform.localPosition = eventObj.transform.localPosition;
            obrecz.transform.localScale = new Vector2(defScale, defScale);
            obrecz.GetComponent<Image>().color = defColor;
        }

        if (!isEventOn)
            timeToEvent -= Time.deltaTime;
        else
            eventTime -= Time.deltaTime;

        if (eventTime <= clickTimeGl)
        {
            obrecz.GetComponent<Image>().color = clickColor;
            canClick = true;
        }

        if(eventTime <= 0)
        {
            eventTime = 1;
            isEventOn = false;
            points -= punishment;
            eventObj.SetActive(false);
            obrecz.SetActive(false);
            canClick = false;
        }

        if(isEventOn)
        {
            obrecz.transform.localScale = new Vector2(Vector2.Lerp(new Vector2(minScale, 0), new Vector2(defScale, 0), eventTime / eventTimeGl).x, 
                Vector2.Lerp(new Vector2(minScale, 0), new Vector2(defScale, 0), eventTime / eventTimeGl).x);
        }

        if(Input.GetKeyDown(key) && isEventOn)
        {
            if (canClick)
                points += gift;
            else
                points += punishment;

            isEventOn = false;
            eventTime = 1;
            eventObj.SetActive(false);
            obrecz.SetActive(false);
            canClick = false;
        }

        pointsText.text = ((((float)((int)(points * 100))) / 100).ToString());

        runTime -= Time.deltaTime;
        if(runTime <= 0)
        {
            runTime = runSpeed;
            player.sprite = anti(player.sprite);
            janek.sprite = anti1(janek.sprite);
        }
        
    }

    void RandomizePos(GameObject obj)
    {
        obj.transform.localPosition = new Vector2(Random.Range(-500, 500), Random.Range(-200, 200));
    }
}

