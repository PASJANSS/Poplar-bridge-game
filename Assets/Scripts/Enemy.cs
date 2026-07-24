using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    public float enemySpeed;
    Transform player;
    float dir;
    Rigidbody2D rb;
    public int health = 100;
    [HideInInspector] public int healthBeg;
    public int attacksCount = 1;
    public float fireRate = 1, walkingSpeed = .2f;
    float timeToAttack, walkTime;
    public GameObject bullet;
    public Transform enemyImage;
    public Sprite walk, stand;
    EnemyDamageInfo info;
    public bool nextQuestAfterDeath, isBoss;
    public Vector2 defPos;
    public Sprite bulletIcon;
    public string nick;
    public TextMeshProUGUI nameText;
    public GameObject source;
    public GameObject particle;


    Sprite anti(Sprite x)
    {
        if (x == walk) return stand;
        return walk;
    }

    private void Start()
    {
        nameText.text = nick;
        healthBeg = health;
        info = GetComponent<EnemyDamageInfo>();
        player = FindObjectOfType<PlayerController>().transform;
        rb = GetComponent<Rigidbody2D>();
        Physics2D.IgnoreCollision(player.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }

    private void OnEnable()
    {
        if(player != null)
            Physics2D.IgnoreCollision(player.GetComponent<Collider2D>(), GetComponent<Collider2D>());
    }

    private void Update()
    {
        if (Mathf.Abs(player.position.y - transform.position.y) > 7 || player.GetComponent<Fighting>().isDead) return;

        if (player.position.x < transform.position.x) dir = -1;
        else dir = 1;

        rb.velocity = new Vector2(dir * enemySpeed, rb.velocity.y);

        if (dir != 0)
        {
            walkTime += Time.deltaTime;
            if (walkTime >= walkingSpeed)
            {
                walkTime = 0;
                enemyImage.GetComponent<SpriteRenderer>().sprite = anti(enemyImage.GetComponent<SpriteRenderer>().sprite);
            }
        }

        if (dir > 0)
            enemyImage.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        else if (dir < 0)
            enemyImage.rotation = Quaternion.Euler(new Vector3(0, 180, 0));

        timeToAttack += Time.deltaTime;
        if (timeToAttack >= fireRate)
        {
            timeToAttack = 0;
            Attack();
        }
    }

    public void GetDamage(int damage)
    {
        info.Show(damage);
        health -= damage;
        if (health <= 0) Die();
    }

    void Die()
    {
        Instantiate(source, transform.position, transform.rotation);
        Instantiate(particle, transform.position, transform.rotation);
        if (nextQuestAfterDeath)
            Quests.Instance.NextQuest();
        Destroy(gameObject);
    }

    void Attack()
    {
        int attack = Random.Range(1, attacksCount);
        switch(attack)
        {
            case 1:
                BulletShoot();
                break;
        }
    }

    void BulletShoot()
    {
        Vector3 randPos = transform.position + new Vector3(0, Random.Range(-100, 100) / 100f, 0);
        GameObject a = Instantiate(bullet, randPos, enemyImage.rotation);
        a.tag = "EnemyBullet";
        a.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = bulletIcon;
    }
}
