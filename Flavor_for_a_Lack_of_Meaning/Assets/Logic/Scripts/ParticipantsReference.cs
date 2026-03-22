using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticipantsReference : MonoBehaviour
{
    public static ParticipantsReference self;
    public static GameObject obj_threat;
    public static GameObject obj_player;
    void Awake()
    {
        self = self == null ? this : self;
        if (self != this)
        {
            Destroy(self);
            self = this;
        }
    }
}
