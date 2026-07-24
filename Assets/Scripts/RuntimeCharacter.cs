using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RuntimeCharacter : MonoBehaviour
{
    public GameObject werduna, wojtek, lipski, wyszek, szydlo;

    private void Start()
    {
       GameObject.Find("Character").GetComponent<Character>().StartGame(wojtek, lipski, werduna, wyszek, szydlo);
    }
}
