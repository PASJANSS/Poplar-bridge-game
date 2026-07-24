using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterChoosing : MonoBehaviour
{
    public GameObject canv1;
    public Animator camAnimation;
    public Chara[] characters;

    public void ButtonClicked(int id)
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.button);
        GameObject.Find("Character").GetComponent<Character>().SetCharacter(characters[id]);
        canv1.SetActive(false);
        camAnimation.enabled = true;
        Invoke("Load", 3.5f);
    }

    void Load()
    {
        SceneManager.LoadScene("Loading 1"); //Loading 1
    }
}

