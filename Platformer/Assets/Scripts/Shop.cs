using UnityEngine;

public class Shop : MonoBehaviour
{
    [Header("UI")]
    public GameObject shopPanel;

    [Header("Player")]
    public Player player;

    [Header("Shop Settings")]
    public int maxShopVisits = 2;
    private int currentVisits = 0;

    public static bool isShopOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isShopOpen && currentVisits >= maxShopVisits) return;
            ToggleShop();
        }
    }

    void ToggleShop()
    {
        bool isActive = shopPanel.activeSelf;
        shopPanel.SetActive(!isActive);
        Time.timeScale = isActive ? 1f : 0f;
        AudioListener.pause = !isActive;
        isShopOpen = !isActive;

        if (!isActive) currentVisits++;
    }

    public void BuySpeed()
    {
        player.UpgradeSpeed();
    }

    public void BuyHealth()
    {
        player.UpgradeHealth();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        isShopOpen = false;
    }
}