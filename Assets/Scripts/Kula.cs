using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kula : MonoBehaviour
{
    public int damage = 30;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Fighting>().GetDamage(damage);
            StartCoroutine(destroy(.07f));
        }
        else
        {
            StartCoroutine(destroy(2.5f));
        }
    }

    IEnumerator destroy(float secs)
    {
        yield return new WaitForSeconds(secs);

        Destroy(gameObject);
    }
}
