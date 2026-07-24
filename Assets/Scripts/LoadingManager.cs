using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public string[] hintTexts;
    public TextMeshProUGUI label;
    public float time;
    float timee;
    public bool tutorial;

    private void Start()
    {
        label.text = hintTexts[Random.Range(0, hintTexts.Length)];
    }

    private void Update()
    {
        timee += Time.deltaTime;
        if(timee >= time)
        {
            if (tutorial) SceneManager.LoadScene("SampleScene 1");
            else SceneManager.LoadScene("SampleScene");
        }
    }
}
