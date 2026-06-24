public static class PlayerStats
{
    public static int coins = 0;
    public static int health = 100;
    public static int maxHealth = 100;
    public static float moveSpeed = 3.5f;

    public static int speedUpgradeCost = 5;
    public static int healthUpgradeCost = 5;

    // Optional: jump force if you want upgrades to affect it
    public static float jumpForce() => 5.3f;
}