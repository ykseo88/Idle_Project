using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> : MonoBehaviour where T : MonoBehaviour
{
    protected readonly Queue<T> poolQueue = new Queue<T>();
    protected readonly T poolPrefab;
    protected readonly Transform parent;

    public ObjectPool(T prefab, int initializeCount, Transform parent)
    {
        poolPrefab = prefab;
        this.parent = parent;

        for (int i = 0; i < initializeCount; i++)
        {
            var obj = Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            poolQueue.Enqueue(obj);
        }
    }

    public T Get()
    {
        if (poolQueue.Count > 0)
            return poolQueue.Dequeue();
        
        var obj = Instantiate(poolPrefab, parent);
        obj.gameObject.SetActive(true);
        return obj;
    }

    public void Return(T obj)
    {
        obj.gameObject.SetActive(false);
        poolQueue.Enqueue(obj);
    }
}
