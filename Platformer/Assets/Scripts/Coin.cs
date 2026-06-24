using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    public AudioClip coinClip;
    private TextMeshProUGUI coinText;

    private void Start()
    {
        coinText = GameObject.FindWithTag("CoinText").GetComponent<TextMeshProUGUI>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag== "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            PlayerStats.coins += 1;
            player.PlaySFX(coinClip,0.4f);
            coinText.text = PlayerStats.coins.ToString();
            Destroy(gameObject);
        }
    }
}
