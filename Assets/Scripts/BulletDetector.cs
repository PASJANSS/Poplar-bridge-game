using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDetector : MonoBehaviour
{
    Queue<GameObject> q = new Queue<GameObject>();
    public KeyCode destroyBullet;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "EnemyBullet")
        {
            q.Enqueue(collision.gameObject);
            //Debug.Log(collision.gameObject.name);
        }
    }

    public void Pop()
    {
        q.Dequeue();
    }

    private void Update()
    {
        while(q.Count > 0)
        {
            if (q.Peek() == null) Pop();
            else break;
        }

        if (q.Count > 0)
        {
            UI.Instance.ActivateBulletDestroyer(true);
            if(Input.GetKeyDown(destroyBullet))
            {
                Destroy(q.Peek());
                Pop();
            }
        }
        else
        {
            UI.Instance.ActivateBulletDestroyer(false);
        }
    }
}
