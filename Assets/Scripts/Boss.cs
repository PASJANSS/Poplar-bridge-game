using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bujnowska : MonoBehaviour
{
    public GameObject kula;
    public Transform player;
    public float fastAttackSpeed = 3f;

    public GameObject helper;
    float timeToAttack;
    public float minFireRate = 5;
    public Color freezeColor = new Color(0, 167, 255, 255);

    bool isAttacking;

    bool attack5;
    float time;
    Vector2 myPos, playerPos;

    private void Start()
    {
        player = GameObject.Find("Player").transform;
    }

    void Attack1() //kula
    {
        isAttacking = true;
        Instantiate(kula, player.transform.position + new Vector3(0, 6, 0), Quaternion.identity);
        isAttacking = false;
    }

    void Attack2()
    {
        isAttacking = true;
        int x = Random.Range(1, 3);
        for (int i = 0; i < x; i++)
        {
            GameObject a = Instantiate(helper, new Vector3(Random.Range(player.position.x - 15, player.position.x + 15), player.position.y, player.position.z), Quaternion.identity);
            a.name = "Helper";
            a.GetComponent<Helper>().isCreated = true;
        }
        isAttacking = false;
    }

    IEnumerator Attack3() //freeze
    {
        isAttacking = true;
        player.GetComponent<PlayerController>().playerimage.GetComponent<SpriteRenderer>().color = freezeColor;
        player.GetComponent<Rigidbody2D>().isKinematic = true;
        player.GetComponent<Fighting>().canShoot = false;
        player.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        player.GetComponent<PlayerController>().enabled = false;
        yield return new WaitForSeconds(4);
        player.GetComponent<Rigidbody2D>().isKinematic = false;
        player.GetComponent<Fighting>().canShoot = true;
        player.GetComponent<PlayerController>().enabled = true;
        player.GetComponent<PlayerController>().playerimage.GetComponent<SpriteRenderer>().color = Color.white;
        isAttacking = false;
    }
    
    void Attack5() //dash
    {
        isAttacking = true;
        attack5 = true;
        myPos = transform.position;
        playerPos = new Vector2(player.position.x, transform.position.y);
        time = 0;
    }


    private void Update()
    {
        if (player.GetComponent<Fighting>().isDead) return;
        if (attack5)
        {
            time += Time.deltaTime;
            transform.position = Vector2.Lerp(myPos, playerPos, time * fastAttackSpeed);
            if (time * fastAttackSpeed >= 1)
            {
                attack5 = false;
                isAttacking = false;
            }
        }


        if(!isAttacking && timeToAttack <= 0)
        {
            timeToAttack = Random.Range(minFireRate, minFireRate * 1.4f);
        }

        if (!isAttacking)
        {
            timeToAttack -= Time.deltaTime;
            if(timeToAttack <= 0)
            {
                isAttacking = true;
                int attackNum = Random.Range(1, 5);

                switch(attackNum)
                {
                    case 1:
                        Attack1();
                        break;
                    case 2:
                        Attack2();
                        break;
                    case 3:
                        StartCoroutine(Attack3());
                        break;
                    case 4:
                        Attack5();
                        break;
                }
            }
        }

    }
}
