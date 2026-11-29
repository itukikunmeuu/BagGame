using UnityEngine;

public class AppIcon : MonoBehaviour
{
    [SerializeField] private WindowType windowType;
    [SerializeField] private WindowManager windowManager;

    public void OnClick()
    {
        windowManager.OnIconClicked(windowType);
    }
}
