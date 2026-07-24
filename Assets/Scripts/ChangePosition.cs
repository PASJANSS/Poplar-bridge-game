using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePosition : MonoBehaviour
{
    public Vector2 pos;
    public Transform player;

    private void OnEnable()
    {
        SoundManager.Instance.CustomSfx(SoundManager.Instance.doors);
        player.position = pos;
        player.GetComponent<PlayerController>().cameraPos = player.position + new Vector3(0, 3.09f, -1);
        if (GetComponent<CutScene>() == null)
            Invoke("TurnOff", 1);
    }

    void TurnOff()
    {
        gameObject.SetActive(false);
    }
}
