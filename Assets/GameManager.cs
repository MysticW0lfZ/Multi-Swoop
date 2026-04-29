using UnityEngine;
using TMPro;
using Unity.Netcode;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject winScreen;
    public TextMeshProUGUI winText;

    [Header("Audio")]
    public AudioClip winSound;

    private AudioSource audioSource;

    void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();

        if (winScreen != null)
            winScreen.SetActive(false);
    }

    public void PlayerDied(PlayerHealth deadPlayer)
    {
        //  Determine winner using OWNER
        NetworkObject netObj = deadPlayer.GetComponent<NetworkObject>();

        if (netObj != null && netObj.IsOwner)
        {
            // If YOU died --> other player wins
            ShowWin("OTHER PLAYER WINS!");
        }
        else
        {
            ShowWin("YOU WIN!");
        }
    }

    void ShowWin(string message)
    {
        if (winScreen != null)
            winScreen.SetActive(true);

        if (winText != null)
            winText.text = message;

        if (winSound != null)
            audioSource.PlayOneShot(winSound);

        Time.timeScale = 0f;
    }
}