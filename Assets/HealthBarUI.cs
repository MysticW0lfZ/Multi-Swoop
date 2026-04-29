using UnityEngine;
using UnityEngine.UI;


public class HealthBarUI : MonoBehaviour
{
    public PlayerHealth player;
    public Image fill;

    void Update()
    {
        if (player == null) return;

        float percent = (float)player.GetHealth() / player.GetMaxHealth();
        fill.fillAmount = Mathf.Clamp01(percent);
    }
}