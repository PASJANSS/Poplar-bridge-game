using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public Animator view;

    private void OnEnable()
    {
        GameObject.Find("Player").GetComponent<Fighting>().isDead = true;
        view.SetTrigger("end");
        Invoke("Restart", 6);
    }

    void Restart()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
