using UnityEngine;
using System;

public class GravitySwitch : MonoBehaviour
{
    [SerializeField] private Launcher launcher;
    [SerializeField] private Rigidbody rb;
    private bool _gravityEnabled;
    private Action _handler;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;
    }

    private void Start()
    {
        if (launcher == null) return;
        _handler = delegate
        {
            _gravityEnabled = !_gravityEnabled;
            rb.isKinematic = !_gravityEnabled;
            rb.useGravity = _gravityEnabled;
        };
        launcher.OnButtonPressed += _handler;
    }

    private void OnDestroy()
    {
        if (launcher != null)
            launcher.OnButtonPressed -= _handler;
    }
}