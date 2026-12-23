using UnityEngine;
using System;

public class Launcher : MonoBehaviour

{
    public event Action OnButtonPressed;

    public void OnButtonClick()
    {
        OnButtonPressed?.Invoke();
    }
}