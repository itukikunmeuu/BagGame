using UnityEngine;
using UnityEngine.EventSystems;

public class AppWindow : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private GameManager gameManager;

    [Header("ウィンドウ設定")]
    // サイズ
    [SerializeField] private Vector2 minSize = new Vector2(300f, 200f);
    [SerializeField] private Vector2 maxSize = new Vector2(1920f, 1080f);
    // 最大化時の余白
    [SerializeField] private Vector2 maximizeMargin = new Vector2(0f, 0f);
    // ウィンドウの種類
    [SerializeField] private WindowType windowType;

    public Vector2 MinSize => minSize;
    public Vector2 MaxSize => maxSize;

    public WindowType WindowType => windowType;

    private RectTransform rectTransform;
    private RectTransform parentRect;

    // 最大化状態か
    private bool isMaximized = false;
    private bool hasRestoredOnce = false;

    // 初期サイズ・位置
    private Vector2 defaultSize;
    private Vector2 defaultPosition;

    // 最大化前のサイズ・位置
    private Vector2 previousSize;
    private Vector2 previousPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = transform.parent as RectTransform;

        // 初期サイズと位置を保存
        defaultSize = rectTransform.sizeDelta;
        defaultPosition = rectTransform.anchoredPosition;
        previousSize = Vector2.zero;
        previousPosition = Vector2.zero;

        gameObject.SetActive(false);
    }

    private void HideWindow()
    {
        if (windowType == WindowType.Game && gameManager != null)
        {
            gameManager.StopGame();
        }

        WindowManager manager = GetComponentInParent<WindowManager>();
        if (manager != null)
        {
            manager.OnWindowHidden(this);
        }

        gameObject.SetActive(false);
    }

    /// <summary>
    /// 最大化・元のサイズへの復元
    /// </summary>
    public void ToggleMaximize()
    {
        if (isMaximized)
        {
            // 初期サイズに設定
            if (!hasRestoredOnce)
            {
                rectTransform.sizeDelta = defaultSize - maximizeMargin;
                rectTransform.anchoredPosition = defaultPosition;
                hasRestoredOnce = true;
            }
            else
            {
                // 最大化前のサイズに復元
                rectTransform.sizeDelta = previousSize;
                rectTransform.anchoredPosition = previousPosition;
            }

            isMaximized = false;
        }
        else
        {
            // 現在のサイズと位置を保存
            previousSize = rectTransform.sizeDelta;
            previousPosition = rectTransform.anchoredPosition;

            // 親のサイズに合わせて最大化
            rectTransform.sizeDelta = parentRect.rect.size;
            rectTransform.anchoredPosition = Vector2.zero;

            isMaximized = true;
        }
    }

    /// <summary>
    /// 最大化状態を解除する
    /// </summary>
    public void RestoreFromMaximize()
    {
        if (!isMaximized)
        {
            return;
        }

        ToggleMaximize();
    }

    /// <summary>
    /// 開く
    /// </summary>
    public void Open()
    {
        gameObject.SetActive(true);

        if (windowType == WindowType.Game && gameManager != null)
        {
            gameManager.StartGame();
        }

        if (!isMaximized)
        {
            ToggleMaximize();
        }
    }

    /// <summary>
    /// 閉じる
    /// </summary>
    public void Close()
    {
        HideWindow();

        isMaximized = false;
        hasRestoredOnce = false;

        previousSize = Vector2.zero;
        previousPosition = Vector2.zero;

        rectTransform.sizeDelta = defaultSize;
        rectTransform.anchoredPosition = defaultPosition;
    }

    /// <summary>
    /// 最小化
    /// </summary>
    public void Minimize()
    {
        HideWindow();
    }

    /// <summary>
    /// ウィンドウがクリックされたとき
    /// </summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        BringToFront();
    }

    /// <summary>
    /// ウィンドウを最前面にする
    /// </summary>
    public void BringToFront()
    {
        transform.SetAsLastSibling();
    }
}
