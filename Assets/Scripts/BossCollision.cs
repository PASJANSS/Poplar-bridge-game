using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BujnowskaCollision : MonoBehaviour
{
    bool canDamage = true;
    public int damage;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(canDamage)
            {
                collision.gameObject.GetComponent<Fighting>().GetDamage(damage);
                StartCoroutine(count());
            }
        }
    }

    IEnumerator count()
    {
        canDamage = false;
        yield return new WaitForSeconds(1);
        canDamage = true;
    }
}
