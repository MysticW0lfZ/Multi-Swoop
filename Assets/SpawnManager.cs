using UnityEngine;
using Unity.Netcode;

public class SpawnManager : MonoBehaviour
{
    public Transform spawn1;
    public Transform spawn2;
    public GameObject playerPrefab;

    public void SpawnPlayers()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            Spawn(0, spawn1.position);
            Spawn(1, spawn2.position);
        }
    }

    void Spawn(ulong clientId, Vector3 pos)
    {
        GameObject player = Instantiate(playerPrefab, pos, Quaternion.identity);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId, true);
    }
}