using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SerializableTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    [SerializeField] private Students _students = new Students();
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnGUI()
    {
        GUILayout.Label(_students.Say());
    }
}

[Serializable]
public class Students
{
    public string Name;
     public int Age;
    public Vector3 position;
    public string Say()
    {
        return $"my name is {Name},i'm {Age}age,my position is {position}";
    }
}