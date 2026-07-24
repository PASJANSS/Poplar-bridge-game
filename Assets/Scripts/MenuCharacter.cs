using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuCharacter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public bool isButton;
    public void OnPointerEnter(PointerEventData eventData)
    {
        //Debug.Log("wejscie");
        SoundManager.Instance.CustomSfx(SoundManager.Instance.hover);
        if(!isButton)
            GetComponent<Animator>().enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //Debug.Log("wyjscie");
        if(!isButton)
            GetComponent<Animator>().enabled = false;
    }
}
