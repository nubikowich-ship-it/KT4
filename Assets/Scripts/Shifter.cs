using System;
using UnityEngine;

public class Shifter : MonoBehaviour
{
    [SerializeField] private Launcher launcher;
    [SerializeField] private float step = 1f;

    private Action _handler;

    private void Start()
    {
        if (launcher == null) return;
        _handler = () => transform.position += new Vector3(step, 0f, 0f);
        launcher.OnButtonPressed += _handler;
    }

    private void OnDestroy()
    {
        if (launcher != null)
            launcher.OnButtonPressed -= _handler;
    }
}