using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Aim : MonoBehaviour
{
    public Sprite[] sprites;
    public Image image;
    private void Start()
    {
        image.sprite = sprites[Random.Range(0, sprites.Length)];
    }

    public void Clicked()
    {
        SoundManager.Instance.CustomArraySfx(SoundManager.Instance.rybki);
        GameObject.Find("Rybki").GetComponent<Rybki>().AddPoint();
        Destroy(gameObject);
    }
}
