using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Hacking : MonoBehaviour
{
    public Image[] buttons;
    public int orderCount;
    List<int> order = new List<int>();
    public float countDownTime = 3;
    float sCountDownTime;
    public TextMeshProUGUI countDownText;
    bool isClicking = false;
    public float showingSpeed = .5f;
    public Color showColor, defColor;
    int j, k, count = 1;
    bool isCurrentlyShowingSomething = false;
    public Quests q;
    public int lives = 3;
    int sLives;
    public GameObject[] hearts;
    public Fighting player;

    private void Awake()
    {
        sLives = lives;
        sCountDownTime = countDownTime;
    }

    private void OnEnable()
    {
        Cursor.visible = true;
        order.Clear();
        isClicking = false;
        j = k = 0;
        lives = sLives;
        count = 1;
        isCurrentlyShowingSomething = false;
        countDownText.gameObject.SetActive(true);
        countDownText.text = countDownTime.ToString();
        countDownTime = sCountDownTime;
        foreach (GameObject v in hearts) v.SetActive(true);
        for (int i = 0; i < orderCount; i++)
        {
            int ind = Random.Range(0, buttons.Length - 1);
            order.Add(ind);
        }
    }

    private void Update()
    {
        if (countDownTime > 0)
        {
            countDownTime -= Time.deltaTime;
            countDownText.text = ((int)countDownTime).ToString();
            return;
        }
        countDownText.gameObject.SetActive(false);

        if (!isClicking)
        {
            if (isCurrentlyShowingSomething) return;
            SoundManager.Instance.CustomSfx(SoundManager.Instance.redHacking);
            StartCoroutine(showButton(order[j++]));
            if (j == count)
                isClicking = true;
        }
    }

    public void ButtonClicked(int buttonNumber)
    {
        if (!isClicking) return;
        if (isCurrentlyShowingSomething) return;
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        StartCoroutine(showButton(buttonNumber - 1));
        if (order[k] == buttonNumber-1) k++;
        else
        {
            count = 1;
            j = 0;
            k = 0;
            isClicking = false;
            SoundManager.Instance.CustomSfx(SoundManager.Instance.hackingError);
            lives--;
            hearts[lives].SetActive(false);
            if(lives == 0)
            {
                gameObject.SetActive(false);
                for (int i = 0; i < buttons.Length; i++) buttons[i].color = defColor;
                player.Die();
            }
        }
        if(k == count)
        {
            j = 0;
            k = 0;
            isClicking = false;
            count++;
            if(count > orderCount)
            {
                for (int i = 0; i < buttons.Length; i++) buttons[i].color = defColor;
                q.NextQuest();
                Cursor.visible = false;
                gameObject.SetActive(false);
            }
        }
    }

    IEnumerator showButton(int indx)
    {
        isCurrentlyShowingSomething = true;
        buttons[indx].color = showColor;
        yield return new WaitForSeconds(showingSpeed);
        buttons[indx].color = defColor;
        yield return new WaitForSeconds(showingSpeed / 2);
        isCurrentlyShowingSomething = false;
    }
}
