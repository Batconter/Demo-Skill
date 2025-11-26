using UnityEngine;

/// <summary>
/// Простой враг для демонстрации area-атаки: принимает урон и уничтожается.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Enemy : MonoBehaviour
{
    public int maxHP = 1;
    int hp;
    SpriteRenderer sr;
    Color original;

    void Awake()
    {
        hp = maxHP;
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) original = sr.color;
    }

    public void ReceiveDamage(int damage)
    {
        hp -= damage;
        StartCoroutine(Flash());
        if (hp <= 0) Die();
    }

    System.Collections.IEnumerator Flash()
    {
        if (sr != null)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.08f);
            sr.color = original;
        }
        else yield break;
    }

    void Die()
    {
        // можно добавить анимацию/частицы
        Destroy(gameObject);
    }
}
