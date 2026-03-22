using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneRoot : MonoBehaviour
{
    public void Awake()
    {
        Game.root_activeScene = this;
    }
}
