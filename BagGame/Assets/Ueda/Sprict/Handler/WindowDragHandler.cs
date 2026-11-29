using UnityEngine;
using UnityEngine.EventSystems;

public class WindowDragHandler : MonoBehaviour, IDragHandler
{
    [SerializeField] private RectTransform targetWindow;
    // ウィンドウを画面外まで移動できる範囲
    [SerializeField] private float windowOutOfBoundsRatio = 0.25f;

    /// <summary>
    /// ドラッグでウィンドウの位置を調整する
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        // Canvasの倍率を取得
        Canvas canvas = targetWindow.GetComponentInParent<Canvas>();
        float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;

        // 移動後の位置を計算する
        Vector2 delta = eventData.delta / scaleFactor;
        Vector2 newPosition = targetWindow.anchoredPosition + delta;

        // 親オブジェクトのRectTransformを取得
        RectTransform parent = targetWindow.parent as RectTransform;

        // ウィンドウの半分のサイズを取得
        float halfWidth = targetWindow.rect.width * windowOutOfBoundsRatio;
        float halfHeight = targetWindow.rect.height * windowOutOfBoundsRatio;

        // 移動できる範囲を計算
        float minX = parent.rect.xMin - halfWidth;
        float maxX = parent.rect.xMax + halfWidth;
        float minY = parent.rect.yMin - halfHeight;
        float maxY = parent.rect.yMax + halfHeight;

        // 移動範囲内に制限
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
        newPosition.y = Mathf.Clamp(newPosition.y, minY, maxY);

        // ウィンドウの位置を更新
        targetWindow.anchoredPosition = newPosition;
    }
}
