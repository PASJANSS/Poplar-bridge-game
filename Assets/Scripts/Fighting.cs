using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Fighting : MonoBehaviour
{
    public GameObject bullet;
    public float fireRate = 1;
    float timeToShoot;
    public Transform gun;
    public int health = 100;
    public BulletDetector detector;
    public GameObject deathInfo;
    public AudioClip damageSound;
    public GameObject shield;
    public int monsterCount = 1;
    public int monsterHealth = 1;
    public TextMeshProUGUI monsterLabel;
    public Animator healthAnim;
    public Animator labelAnim;
    bool isShieldActive;
    public bool isDead;
    public bool canShoot = true;

    public bool didShield;

    private void Start()
    {
        monsterLabel.text = monsterCount.ToString();
    }

    private void Update()
    {
        if (isDead) return;
        if (timeToShoot < fireRate)
            timeToShoot += Time.deltaTime;


        if (Input.GetKeyDown(KeyCode.H))
        {
            if (health < 100 && monsterCount > 0)
            {
                GetDamage(-monsterHealth);
                SoundManager.Instance.CustomSfx(SoundManager.Instance.heal);
                monsterCount--;
                monsterLabel.text = monsterCount.ToString();
            }
            else if(monsterCount == 0)
            {
                SoundManager.Instance.CustomSfx(SoundManager.Instance.error);
                labelAnim.SetTrigger("blink");
            }
            else
            {
                SoundManager.Instance.CustomSfx(SoundManager.Instance.error);
                healthAnim.SetTrigger("blink");
            }
        }
 

        if (Input.GetKey(KeyBinds.Instance.shot) && !isShieldActive)
        {
            if(timeToShoot >= fireRate)
            {
                timeToShoot = 0;
                Shoot();
            }
        }

        if(Input.GetKeyDown(KeyBinds.Instance.shield))
        {
            didShield = true;
            shield.SetActive(true);
            Color x = gun.GetChild(0).GetComponent<SpriteRenderer>().color;
            x.a = 0;
            gun.GetChild(0).GetComponent<SpriteRenderer>().color = x;
            isShieldActive = true;
        }
        if(Input.GetKeyUp(KeyBinds.Instance.shield))
        {
            shield.SetActive(false);
            Color x = gun.GetChild(0).GetComponent<SpriteRenderer>().color;
            x.a = .5f;
            gun.GetChild(0).GetComponent<SpriteRenderer>().color = x;
            gun.gameObject.SetActive(true);
            isShieldActive = false;
        }
    }

    void Shoot()
    {
        if (!canShoot) return;
        Instantiate(bullet, new Vector3((gun.transform.GetChild(0).position.x + gun.position.x) / 2, (gun.transform.GetChild(0).position.y + gun.position.y) / 2, (gun.transform.GetChild(0).position.z + gun.position.z) / 2), gun.rotation);
        SoundManager.Instance.CustomSfx(SoundManager.Instance.shot);
    }

    public void GetDamage(int damage)
    {
        if (isDead) return;
        if(damage > 0)
            SoundManager.Instance.DamageSfx(GameObject.Find("Character").GetComponent<Character>().character.id);
        health -= damage;
        health = Mathf.Min(health, 100);
        health = Mathf.Max(health, 0);
        UI.Instance.ModifyBar("HealthBar", ((float)health) / 100f);
        if (health <= 0) Die();
    }

    public void Die()
    {
        if (isDead) return;
        Cursor.visible = true;
        isDead = true;
        SoundManager.Instance.CustomSfx(SoundManager.Instance.death);
        deathInfo.SetActive(true);
    }
}
