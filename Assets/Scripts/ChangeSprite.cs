using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpriteChange
{
    public Sprite sprite, defaultSprite;
    public SpriteRenderer renderer;
    public int quest;
}

public class ChangeSprite : MonoBehaviour
{
    public SpriteChange[] sprites;

    private void OnEnable()
    {
        for(int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i].quest == Quests.Instance.GetQuests())
            {
                sprites[i].renderer.sprite = sprites[i].sprite;
            }
            else
            {
                sprites[i].renderer.sprite = sprites[i].defaultSprite;
            }
        }
    }
}
