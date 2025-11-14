using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectGenerator : MonoBehaviour
{
    [Header("Objects Settings")]
    [SerializeField] private CubeObject prefab;
    [SerializeField] private int initializeCount;
    
    private ObjectPool<CubeObject> objectPool;
    
    private Hashtable hashtable;
    private void Awake()
    {
        objectPool = new ObjectPool<CubeObject>(prefab, initializeCount, transform);
    }

    private void Start()
    {
        StartCoroutine(GeneratorCoroutine());
        
        hashtable.Add("A", objectPool);
        hashtable.Add(2, objectPool);
        hashtable.Add(objectPool, 2);
    }

    private IEnumerator GeneratorCoroutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.5f);
        
        while (true)
        {
            CubeObject cubeObject = objectPool.Get();
            cubeObject.gameObject.SetActive(true);
            yield return wait;
            objectPool.Return(cubeObject);
        }
    }
}
