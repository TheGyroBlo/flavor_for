using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;


// Would've been named "Checkpoint.cs", but Unity is tripping
public class Marker : MonoBehaviour
{
    public Marker previous;
    public const int COMMANDS_LENGTH = 6;
    public enum THREAT_COMMAND { FORWARD, RIGHT, UP, BACK, LEFT, DOWN }
    public static THREAT_COMMAND Opposite(THREAT_COMMAND a)
    {
        int index = (int)a;
        for (int i = COMMANDS_LENGTH / 2; i > 0; i--)
        {
            index++; // Step right
            if (index >= COMMANDS_LENGTH)
                index = 0;
        }

        return (THREAT_COMMAND)index;
    }
    public int index = 0;
    public THREAT_COMMAND command;

    public void Start()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb = rb == null ? gameObject.AddComponent<Rigidbody>() : rb;
        rb.isKinematic = true;

        Collider col = GetComponent<Collider>();
        if (!col) enabled = false;
        col.isTrigger = true;
    }

    public THREAT_COMMAND Command_Undo()
    {
        THREAT_COMMAND result = Opposite(previous.command);
        return result;        
    }
}
