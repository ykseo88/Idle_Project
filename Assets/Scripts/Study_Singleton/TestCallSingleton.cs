using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCallSingleton : MonoBehaviour
{
    private void Start()
    {
        NewBehaviourScript.Instance?.a();
    }
}
