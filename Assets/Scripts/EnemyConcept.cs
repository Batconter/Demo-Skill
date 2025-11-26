using UnityEngine;

public class EnemyConcept : MonoBehaviour
{
    public void TakeHit()
    {
        Debug.Log($"{name} получил урон!");
        Destroy(gameObject);
    }
}
