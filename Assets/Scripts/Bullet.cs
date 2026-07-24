using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed, maxLifeTime = 10;
    float lifeTime;
    public int damage = 20;
    Rigidbody2D rb;
    public int playerDamageMult = 3;
    public Sprite player;
    public GameObject blood;
    public GameObject miss;
    public GameObject missSource;
    public GameObject[] hitSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (tag == "PlayerBullet")
        {
            transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = player;
            Vector3 dir = transform.position - GameObject.Find("Direction").transform.position;
            dir.Normalize();
            rb.velocity = (-dir) * bulletSpeed;
        }
        else
        {
            Vector3 dir = transform.position - GameObject.Find("Player").transform.position;
            dir.Normalize();
            rb.velocity = (-dir) * bulletSpeed;
            Vector3 diff = GameObject.Find("Player").transform.position - transform.position;
            diff.Normalize();
            float rot_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, rot_z);
        }
    }

    private void Update()
    {
        lifeTime += Time.deltaTime;
        if (lifeTime >= maxLifeTime) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.tag == "Player" && tag == "PlayerBullet") || collision.gameObject.tag == tag || (collision.gameObject.tag == "Enemy" && tag == "EnemyBullet") || collision.tag == "Interactive") return;
        if (collision.gameObject.tag == "BujnowskaCollision") return;

        if (collision.gameObject.tag == "Shield")
        {
            Instantiate(miss, transform.position, transform.rotation);
            SoundManager.Instance.CustomArraySfx(SoundManager.Instance.shield, 0.6f);
            Destroy(gameObject);
        }

        if (collision.gameObject.tag == "Enemy")
        {
            collision.gameObject.GetComponent<Enemy>().GetDamage(damage);
            Instantiate(blood, transform.position, transform.rotation);
            Instantiate(hitSource[Random.Range(0, hitSource.Length)], transform.position, transform.rotation);
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<Fighting>().GetDamage(damage * playerDamageMult);
            Instantiate(blood, transform.position, transform.rotation);
            Destroy(gameObject);
        }
        if (collision.gameObject.tag == "Floor")
        {
            Instantiate(miss, transform.position, transform.rotation);
            Instantiate(missSource, transform.position, transform.rotation);
            Destroy(gameObject);
        }

        //Destroy(gameObject);
    }
}
