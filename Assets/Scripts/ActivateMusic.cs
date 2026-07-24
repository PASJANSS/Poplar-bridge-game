using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateMusic : MonoBehaviour
{
    public AudioClip clip;
    public bool casual;
    public bool stop;
    private void OnEnable()
    {
        if(stop)
        {
            StartCoroutine(tres());
            return;
        }

        if (!casual)
        {
            StartCoroutine(uno());
        }
        else
        {
            StartCoroutine(dos());
        }
    }

    IEnumerator uno()
    {
        Debug.Log("terazzzzzzz");
        yield return new WaitForSeconds(0.1f);
        Debug.Log("upa");
        SoundManager.Instance.PlayMusic(clip);
        Component[] components = GetComponents(typeof(Component));
        if (components.Length == 1 || GetComponent<ShowHackingWindow>() != null || GetComponent<MapInfo>() != null) gameObject.SetActive(false);
    }

    IEnumerator dos()
    {
        yield return new WaitForSeconds(0.1f);
        SoundManager.Instance.Casual();
        Component[] components = GetComponents(typeof(Component));
        if (components.Length == 1 || GetComponent<ShowHackingWindow>() != null || GetComponent<MapInfo>() != null) gameObject.SetActive(false);

    }

    IEnumerator tres()
    {
        yield return new WaitForSeconds(0.1f);
        SoundManager.Instance.Stop();
        Component[] components = GetComponents(typeof(Component));
        if (components.Length == 1 || GetComponent<ShowHackingWindow>() != null || GetComponent<MapInfo>() != null) gameObject.SetActive(false);
    }
}
