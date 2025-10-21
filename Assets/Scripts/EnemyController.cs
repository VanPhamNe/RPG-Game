using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private int health = 100;
    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
    }
}
