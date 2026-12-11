using System;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;
namespace Jukebox.Modules.Components;

public class SpinningObject(IntPtr ptr) : MonoBehaviour(ptr)
{
    public Il2CppValueField<float> Speed;
    public void Update()
    {
        transform.localEulerAngles -= new Vector3(0, 0, Time.deltaTime * Speed.Value);
    }
}