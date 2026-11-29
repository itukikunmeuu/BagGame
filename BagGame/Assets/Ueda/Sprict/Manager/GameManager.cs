using UnityEngine;

public class GameManager : MonoBehaviour
{
    // ƒQ[ƒ€‚ª“®ì’†‚©
    public bool IsGameRunning { get; private set; }

    /// <summary>
    /// ƒQ[ƒ€ŠJn
    /// </summary>
    public void StartGame()
    {
        IsGameRunning = true;
    }

    /// <summary>
    /// ƒQ[ƒ€’â~
    /// </summary>
    public void StopGame()
    {
        IsGameRunning = false;
    }
}
