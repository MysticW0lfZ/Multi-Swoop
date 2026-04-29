using Unity.Netcode;
using UnityEngine;

public class NetworkUI : MonoBehaviour
{
    public GameObject uiPanel;

    public void Player1()
    {
        if (!NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.StartHost();

            if (uiPanel != null)
                uiPanel.SetActive(false);
        }
    }

    public void Player2()
    {
        if (!NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.StartClient();

            if (uiPanel != null)
                uiPanel.SetActive(false);
        }
    }
}