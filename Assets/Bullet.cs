using UnityEngine;
using Unity.Netcode;

public class Bullet : NetworkBehaviour
{
    public GameObject owner;
    public float speed = 10f;
    public int damage = 10;

    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Update()
    {
        if (!IsServer) return;

        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        if (other.gameObject == owner) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
                health.TakeDamage(damage);

            GetComponent<NetworkObject>().Despawn();
        }
    }
}