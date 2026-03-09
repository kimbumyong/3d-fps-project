using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitscanObjectPool : MonoBehaviour
{
    [SerializeField]
    public GameObject prefab;

    [SerializeField]
    int initialCount = 10;

    Queue<GameObject> q = new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < initialCount; i++)
        {
            var obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            q.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        if (q.Count == 0)
            q.Enqueue(Instantiate(prefab, transform));
        var obj = q.Dequeue();
        obj.SetActive(true);
        return obj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
        q.Enqueue(obj);
    }
}
