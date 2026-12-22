using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject prefabA;
    [SerializeField] private GameObject prefabB;
    [SerializeField] private float interval = 1.5f;
    [SerializeField] private float yRange = 1.5f;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < interval) return;

        timer = 0f;
        GameObject chosen = (Random.value < 0.7f || prefabB == null) ? prefabA : prefabB;
        if (chosen == null) return;

        Vector3 pos = transform.position + new Vector3(0f, Random.Range(-yRange, yRange), 0f);
        Instantiate(chosen, pos, Quaternion.identity);
    }
}