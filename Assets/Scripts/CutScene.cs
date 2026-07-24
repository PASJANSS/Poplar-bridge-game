using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutScene : MonoBehaviour
{
    bool isOn;
    GameObject im;
    public UnityEngine.Video.VideoClip clip;
    float time = 0;
    public float dur;

    private void OnEnable()
    {
        SoundManager.Instance.Stop();
        Invoke("elo", 1);
    }

    void elo()
    {
        isOn = true;
        im = transform.parent.GetComponent<Quests>().cutsceneImage;
        im.SetActive(true);
        im.GetComponent<UnityEngine.Video.VideoPlayer>().clip = clip;
        im.GetComponent<UnityEngine.Video.VideoPlayer>().Play();
        im.GetComponent<UnityEngine.Video.VideoPlayer>().SetDirectAudioVolume(0, 0.1f);
    }

    private void Update()
    {
        if(isOn)
        {
            time += Time.deltaTime;
            if (time >= dur)
            {
                time = 0;
                isOn = false;
                im.SetActive(false);
                Quests.Instance.NextQuest();
                gameObject.SetActive(false);
            }
        }
    }
}
