using System.Collections.Generic;
using UnityEngine;

public enum WindowType
{
    Ticket,
    Game,
    Chat
}

/// <summary>
/// ウィンドウを管理する
/// </summary>
public class WindowManager : MonoBehaviour
{
    // 開いているウィンドウ
    private List<AppWindow> openWindows = new();
    // 選択中のウィンドウ
    private AppWindow currentWindow;

    [SerializeField] private List<AppWindow> windows = new();

    /// <summary>
    /// ウィンドウを開く
    /// </summary>
    /// <param name="type">ウィンドウの種類</param>
    public void OpenWindow(WindowType type)
    {
        foreach (AppWindow window in windows)
        {
            if (window.WindowType != type)
            {
                continue;
            }
            
            // すでに開いているなら最前面にする
            if (openWindows.Contains(window))
            {
                currentWindow = window;
                window.BringToFront();
                return;
            }

            openWindows.Add(window);
            currentWindow = window;

            window.Open();
            window.BringToFront();

            return;
        }
    }

    /// <summary>
    /// ウィンドウを閉じる
    /// </summary>
    /// <param name="type">ウィンドウの種類</param>
    public void CloseWindow(WindowType type)
    {
        foreach (AppWindow window in windows)
        {
            if (window.WindowType != type)
            {
                continue;
            }

            window.Close();
            openWindows.Remove(window);

            if (currentWindow == window)
            {
                currentWindow = null;
            }

            return;
        }
    }

    /// <summary>
    /// アイコンをクリックしたときの処理
    /// </summary>
    /// <param name="type">ウィンドウの種類</param>
    public void OnIconClicked(WindowType type)
    {
        foreach (AppWindow window in windows)
        {
            if (window.WindowType != type)
            {
                continue;
            }

            // ウィンドウが開いていない場合、最前面に表示する
            if (!openWindows.Contains(window))
            {
                openWindows.Add(window);
                currentWindow = window;
                window.Open();
                window.BringToFront();
                return;
            }

            // 最前面に表示されている場合、最小化する
            if (currentWindow == window)
            {
                window.Minimize();
                openWindows.Remove(window);
                currentWindow = null;
                return;
            }

            // 開いているが最前面ではない場合、最前面に表示する
            currentWindow = window;
            window.BringToFront();
            return;
        }
    }

    /// <summary>
    /// ウィンドウが最小化されたときの処理
    /// </summary>
    public void OnWindowHidden(AppWindow window)
    {
        // 開いているウィンドウのリストから削除
        openWindows.Remove(window);

        // 現在のウィンドウだった場合は解除
        if (currentWindow == window)
        {
            currentWindow = null;
        }
    }
}
