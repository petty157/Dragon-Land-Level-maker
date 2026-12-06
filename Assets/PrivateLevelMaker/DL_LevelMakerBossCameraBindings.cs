using System;
using System.Collections.Generic;
using UnityEngine;

// A placed boss uses the existing gameplay camera for its native cinematic events.
// The source camera and level bootstrap are never duplicated into the boss prefab.
[DefaultExecutionOrder(-1000)]
public sealed class DL_LevelMakerBossCameraBindings : MonoBehaviour
{
    [Serializable] public sealed class Binding
    {
        public CinematicEventController controller;
        public GameObject placeholder;
    }
    public List<Binding> bindings=new List<Binding>();
    void Awake(){Bind();}
    void Start(){Bind();}
    void Update(){Bind();}
    void Bind()
    {
        if(CameraController.Instance==null)return;
        GameObject camera=CameraController.Instance.gameObject;
        foreach(Binding binding in bindings)
            if(binding.controller!=null)
                foreach(CinematicEvent action in binding.controller.CinematicEvents)
                    if(action.Target==binding.placeholder)action.Target=camera;
        enabled=false;
    }
}
