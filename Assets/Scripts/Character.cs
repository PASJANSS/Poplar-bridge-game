using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Chara
{
    /*
     * 0        1       2        3        4       5        6       7
     * amelia, hania, lispki, pasjans, werduna, wojtek, wyszek, zelkowa
     */

    public int id;
    public string name;
    public Sprite stand, walk, jump;
    public AudioClip damage;
}

public class Character : MonoBehaviour
{
    static Character Instance;
    public Chara character;


    public void SetCharacter(Chara charac)
    {
        character = charac;
    }

    private void Awake()
    {
        DontDestroyOnLoad(this);
        if (Instance is null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void StartGame(GameObject wojtek, GameObject lipski, GameObject werduna, GameObject wyszek, GameObject szydlo)
    {
        GameObject.Find("Player").GetComponent<PlayerController>().stand = character.stand;
        GameObject.Find("Player").GetComponent<PlayerController>().walk = character.walk;
        GameObject.Find("Player").GetComponent<PlayerController>().jump = character.jump;
        GameObject.Find("Player").GetComponent<Fighting>().damageSound = character.damage;

        if (wojtek == null) return;
        if (character.id == 4)
        {
            Quests.Instance.quests[1].nam = "Porozmawiaj z Oliwk¹";
            Quests.Instance.quests[5].nam = "Wróæ do Szczawia";
            werduna.SetActive(false);
            wojtek.SetActive(true);
        }
        else if (character.id == 6)
        {
            Quests.Instance.quests[6].nam = "Porozmawiaj z Lipskim";
            Quests.Instance.quests[14].nam = "Wróæ do Lipskiego";
            wyszek.SetActive(false);
            lipski.SetActive(true);
        }

        if(character.id == 2 || character.id == 3 || character.id == 5 || character.id == 6) //chlop
        {
            if (character.id != 4 && character.id != 6)
            {
                werduna.GetComponent<NPC>().dialogue[1] = "Jejciu, dziêkuje ci bardzo. Dos³ownie uratowa³eœ ca³¹ imprezê. A i jak bêdziesz mia³ chwilê to skocz do Wyszka bo tam ma jak¹œ sprawê czy coœ.";
            }
            else if(character.id != 4)
            {
                werduna.GetComponent<NPC>().dialogue[1] = "Jejciu, dziêkuje ci bardzo. Dos³ownie uratowa³eœ ca³¹ imprezê. A i jak bêdziesz mia³ chwilê to skocz do Lipskiego bo tam ma jak¹œ sprawê czy coœ.";
            }

            if(character.id != 2)
            {
                wyszek.GetComponent<NPC>().dialogue[1] = "No i wyœmienicie. Trochê mokra ale chuj. WeŸ se j¹ teraz bo sie przyda potem. A i drugi kolega mowi³, ¿e jak nie przyjdziesz do niego to jesteœ bity, wiêc ja bym nie ryzykowa³.Pomykaj, ¿e chy¿o. Czyœ czyœ.";
            }

            szydlo.GetComponent<NPC>().dialogue[0] = "Siemano. S³ysza³em, ¿e imprezkê robicie i ja te¿ pewnie wbijê, tylko ¿e mamy pewnego konfidenta i jest zagro¿enie rozpierdolenia siê do kadry.Ja na waszym miejscu ¿eby unikn¹æ ognia piekielnego to bym usadzi³ kole¿kê najpierw. Chyba ¿e wam srogiego wpierdolu brakuje to róbcie se co chcecie.Masz tu jak¹œ binarkê ";
        }
    }
}
