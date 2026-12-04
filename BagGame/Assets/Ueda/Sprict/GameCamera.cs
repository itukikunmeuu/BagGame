using UnityEngine;
using UnityEngine.UI;

public class GameCamera : MonoBehaviour
{
    [Header("’Ç]‘ÎÛ")]
    [SerializeField] private Transform target;

    [Header("ƒJƒƒ‰İ’è")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -7f);
    [SerializeField] private float followSpeed = 5f;

    [SerializeField] private Camera gameCamera;
    [SerializeField] private RawImage rawImage;

    private RenderTexture renderTexture;

    private void Awake()
    {
        // 1920~1080‚ÌRenderTexture‚ğì¬
        renderTexture = new RenderTexture(1920, 1080, 24);

        renderTexture.Create();
        gameCamera.targetTexture = renderTexture;
        rawImage.texture = renderTexture;
    }

    private void OnDestroy()
    {
        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
        }
    }

    private void LateUpdate()
    {
        if (!target)
        {
            return;
        }

        Vector3 targetPosition = target.position + offset;

        // ‚È‚ß‚ç‚©‚É’Ç]
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);

        // ƒvƒŒƒCƒ„[‚Ì•ûŒü‚ğŒü‚­
        transform.LookAt(target);
    }
}
