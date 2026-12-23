using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private Launcher launcher;   // перетащить кнопку в инспекторе
    [SerializeField] private Renderer targetRenderer;
    private int _clickCount;

    private void Start()
    {
        if (launcher != null)
            launcher.OnButtonPressed += ChangeColor;
    }

    private void OnDestroy()
    {
        if (launcher != null)
            launcher.OnButtonPressed -= ChangeColor;
    }

    private void ChangeColor()
    {
        Color[] palette = { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan };
        targetRenderer.material.color = palette[_clickCount++ % palette.Length];
    }
}
