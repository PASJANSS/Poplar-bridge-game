using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Awake()
    {
        if (Instance is null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }

    public AudioSource au;
    public AudioSource music;

    public AudioClip button;
    public AudioClip[] stepGrassWalk;
    public AudioClip[] stepGrassRun;
    public AudioClip[] stepGrassJump;
    public AudioClip[] stepHallWalk;
    public AudioClip[] stepHallRun;
    public AudioClip[] stepHallJump;
    public AudioClip[] stepSwampWalk;

    public AudioClip shot;
    public AudioClip[] shield;
    public AudioClip nextquest;
    public AudioClip hover;
    public AudioClip collect;
    public AudioClip lever1;
    public AudioClip lever2;
    public AudioClip dash;
    public AudioClip hackingError;
    public AudioClip doors;
    public AudioClip error;
    public AudioClip bieganieShot;
    public AudioClip death;
    public AudioClip escape;
    public AudioClip heal;
    public AudioClip redHacking;
    public AudioClip[] rybki;

    public AudioClip[] amelka;
    public AudioClip[] natalka;
    public AudioClip[] kacper;
    public AudioClip[] lipski;
    public AudioClip[] wyszek;
    public AudioClip[] oliwka;
    public AudioClip[] hania;

    public AudioClip hackingM;
    public AudioClip battleM;
    public AudioClip bosikBattleM;
    public AudioClip[] casualM;
    public AudioClip fishM;
    public AudioClip runningM;
    public AudioClip tutorialM;
    public AudioClip menuM;
    int actMus = 0;

    public void CustomSfx(AudioClip clip)
    {
        au.PlayOneShot(clip);
    }

    public void CustomArraySfx(AudioClip[] arr, float volume = -1)
    {
        if (volume == -1) volume = au.volume;
        au.PlayOneShot(arr[Random.Range(0, arr.Length)], volume);
    }

    public void StepSfx(string floorType, string type)
    {
        if (floorType == "Swamp")
        {
            au.PlayOneShot(stepSwampWalk[Random.Range(0, stepSwampWalk.Length)]);
            return;
        }
        if (type == "Jump")
        {
            if (floorType == "Grass")
                au.PlayOneShot(stepGrassJump[Random.Range(0, stepGrassJump.Length)]);
            else
                au.PlayOneShot(stepHallJump[Random.Range(0, stepHallJump.Length)]);
        }
        else if (type == "Run")
        {
            if (floorType == "Grass")
                au.PlayOneShot(stepGrassRun[Random.Range(0, stepGrassRun.Length)]);
            else
                au.PlayOneShot(stepHallRun[Random.Range(0, stepHallRun.Length)]);
        }
        else
        {
            if (floorType == "Grass")
                au.PlayOneShot(stepGrassWalk[Random.Range(0, stepGrassWalk.Length)]);
            else
                au.PlayOneShot(stepHallWalk[Random.Range(0, stepHallWalk.Length)]);
        }
    }

    public void DamageSfx(int characterId)
    {
        if(characterId == 0)
            au.PlayOneShot(amelka[Random.Range(0, amelka.Length)]);
        if (characterId == 1)
            au.PlayOneShot(hania[Random.Range(0, hania.Length)]);
        if (characterId == 2)
            au.PlayOneShot(lipski[Random.Range(0, lipski.Length)]);
        if (characterId == 3)
            au.PlayOneShot(kacper[Random.Range(0, kacper.Length)]);
        if (characterId == 4)
            au.PlayOneShot(natalka[Random.Range(0, natalka.Length)]);
        if (characterId == 7)
            au.PlayOneShot(oliwka[Random.Range(0, oliwka.Length)]);
        if (characterId == 6)
            au.PlayOneShot(wyszek[Random.Range(0, wyszek.Length)]);
    }

    bool isGoing = false;
    public float speedProgr;
    public float maxMusicVolume;
    float time = 0;
    bool up;
    bool stop = false;
    bool isCasualGoing = false;
    AudioClip zmiana;
    public void PlayMusic(AudioClip clip)
    {
        stop = false;
        zmiana = clip;
        up = false;
        time = 0;
        isGoing = true;
        czyOdwrot = false;
        if (!music.isPlaying) music.volume = 0;
    }

    public void Casual()
    {
        if (isCasualGoing) return;
        isCasualGoing = true;
        actMus = (actMus + 1) % 2;
        PlayMusic(casualM[actMus]);
    }

    public void Stop()
    {
        if (!music.isPlaying) return;
        stop = true;
        up = false;
        time = 0;
        isGoing = true;
        czyOdwrot = false;
    }

    float beforeSample = 1;
    bool czyOdwrot = false;

    private void Update()
    {
        if (isGoing)
        {
            time += Time.deltaTime;
            if (time >= speedProgr)
            {
                time = 0;
                if (!up)
                    music.volume -= maxMusicVolume / 100f;
                else
                    music.volume += maxMusicVolume / 100f;
            }
            if (music.volume == 0 && !czyOdwrot)
            {
                czyOdwrot = true;
                if (stop)
                {
                    isGoing = false;
                    music.Stop();
                }
                else
                {
                    Debug.Log("siiigma");
                    beforeSample = music.timeSamples - 1;
                    up = true;
                    music.clip = zmiana;
                    music.Play();
                }
            }
            if (music.volume >= maxMusicVolume && up)
            {
                isGoing = false;
                isCasualGoing = false;
                music.volume = maxMusicVolume;
            }
        }
    }
}
