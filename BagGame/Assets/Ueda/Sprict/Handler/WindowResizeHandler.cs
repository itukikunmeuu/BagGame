using UnityEngine;
using UnityEngine.EventSystems;

public enum ResizeDirection
{
    Left,
    Right,
    Top,
    Bottom,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

public class WindowResizeHandler : MonoBehaviour, IDragHandler
{
    [Header("ウィンドウのドラッグ方向")]
    [SerializeField] private ResizeDirection direction;

    [SerializeField] private RectTransform targetWindow;
    [SerializeField] private AppWindow appWindow;

    public void OnDrag(PointerEventData eventData)
    {
        // Canvasの倍率を取得
        Canvas canvas = targetWindow.GetComponentInParent<Canvas>();
        float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;

        // マウスの移動量
        Vector2 delta = eventData.delta / scaleFactor;
        Vector2 currentSize = targetWindow.sizeDelta;
        Vector2 newSize = currentSize;

        switch (direction)
        {
            case ResizeDirection.Left:
                newSize.x -= delta.x;
                break;

            case ResizeDirection.Right:
                newSize.x += delta.x;
                break;

            case ResizeDirection.Top:
                newSize.y += delta.y;
                break;

            case ResizeDirection.Bottom:
                newSize.y -= delta.y;
                break;

            case ResizeDirection.TopLeft:
                newSize.x -= delta.x;
                newSize.y += delta.y;
                break;

            case ResizeDirection.TopRight:
                newSize.x += delta.x;
                newSize.y += delta.y;
                break;

            case ResizeDirection.BottomLeft:
                newSize.x -= delta.x;
                newSize.y -= delta.y;
                break;

            case ResizeDirection.BottomRight:
                newSize.x += delta.x;
                newSize.y -= delta.y;
                break;
        }

        Vector2 minSize = appWindow.MinSize;
        Vector2 maxSize = appWindow.MaxSize;

        newSize.x = Mathf.Clamp(newSize.x, minSize.x, maxSize.x);
        newSize.y = Mathf.Clamp(newSize.y, minSize.y, maxSize.y);

        Vector2 position = targetWindow.anchoredPosition;

        // 横方向
        if (direction == ResizeDirection.Left ||
            direction == ResizeDirection.TopLeft ||
            direction == ResizeDirection.BottomLeft)
        {
            // 左端を固定する
            position.x += (currentSize.x - newSize.x) * 0.5f;
        }
        else if (direction == ResizeDirection.Right ||
                 direction == ResizeDirection.TopRight ||
                 direction == ResizeDirection.BottomRight)
        {
            // 右端を固定する
            position.x += (newSize.x - currentSize.x) * 0.5f;
        }

        // 縦方向
        if (direction == ResizeDirection.Top ||
            direction == ResizeDirection.TopLeft ||
            direction == ResizeDirection.TopRight)
        {
            // 上端を固定する
            position.y += (newSize.y - currentSize.y) * 0.5f;
        }
        else if (direction == ResizeDirection.Bottom ||
                 direction == ResizeDirection.BottomLeft ||
                 direction == ResizeDirection.BottomRight)
        {
            // 下端を固定する
            position.y += (currentSize.y - newSize.y) * 0.5f;
        }

        RectTransform parent = targetWindow.parent as RectTransform;
        if (!parent)
        {
            return;
        }

        float halfWidth = newSize.x * 0.5f;
        float halfHeight = newSize.y * 0.5f;

        float minX = parent.rect.xMin + halfWidth;
        float maxX = parent.rect.xMax - halfWidth;
        float minY = parent.rect.yMin + halfHeight;
        float maxY = parent.rect.yMax - halfHeight;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        targetWindow.sizeDelta = newSize;
        targetWindow.anchoredPosition = position;

        appWindow.RestoreFromMaximize();
    }
}
