using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flag : MonoBehaviour
{
    public GameObject winUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player") ;
        {
            Time.timeScale = 0f;
            winUI.SetActive(true);
        }
    }

public class FinishLine : MonoBehaviour
{
    public GameTimer timer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            timer.StopTimer();
        }
    }
}
}
