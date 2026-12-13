using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

#pragma warning disable 0414

public class Transparent_Screen : MonoBehaviour
{
    [Header("창 크기 및 클릭 판정 관련")]
    [SerializeField] int windowHeight = 500;
    [SerializeField] int windowWidth = 500;
    [SerializeField] Camera cam;
    [SerializeField] LayerMask clickableLayers = ~0;


    [Header("옵션")]
    [SerializeField] bool hideTaskBar = false;
    [SerializeField] int frameRate = 60;
    [SerializeField] int backgroundFrame = 30;

    public bool IsClickThrough { get; private set; }

    readonly List<RaycastResult> uiHits = new List<RaycastResult>(); 
    PointerEventData pointerData;

    private void Awake()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = frameRate;

    }
    void Start()
    {
#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
    hWnd =GetActiveWindow();
    if(hWnd == IntPtr.Zero)
        hWnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;

        ApplyWindowStyle();
        PlaceAtBottomOfWorkArea();
        SetClickThrough(true);
#endif
    }

    // Update is called once per frame
    void Update()
    {
#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
        if(!GetCursorPos(out POINT p)) return;
        ScreenToClient(hWnd, ref p);

        var unityPos = new Vector2(p.x, Screen.height -p.y);
        bool overSomething = IsOverWorldObject(unityPos) || IsOverUI(unityPos);

        if(overSomething==IsClickThrough) SetClickThrough(!overSomething);
#endif
    }

    private void OnApplicationFocus(bool focus)
    {
        Application.targetFrameRate = focus ? frameRate : backgroundFrame;
    }

    public void Quit()
    {
        Application.Quit();
    }

    bool IsOverWorldObject(Vector2 screenPos)
    {
        if (cam == null) return false;
        Vector2 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        return Physics2D.OverlapPoint(world, clickableLayers) != null;
    }

    bool IsOverUI(Vector2 screenPos)
    {
        var es = EventSystem.current;
        if (es == null) return false;

        if (pointerData == null) pointerData = new PointerEventData(es);
        pointerData.position = screenPos;
        uiHits.Clear();
        es.RaycastAll(pointerData, uiHits);
        return uiHits.Count > 0;
    }


#if !UNITY_EDITOR && UNITY_STANDALONE_WIN
        IntPtr hWnd;

    void ApplyWindowStyle()
    {
        SetLong(hWnd,GWL_STYLE, WS_POPUP |WS_VISIBLE);
        var margins = new MARGINS {cxLeftWidth = -1};
        DwmExtendFrameIntoClientArea(hWnd, ref margins);
    }

    void PlaceAtBottomOfWorkArea()
    {
        var work = new RECT();
        SystemParametersInfo(SPI_GETWORKAREA,0, ref work, 0);

        int width = windowWidth;
        int x = work.right - windowWidth;
        int y = work.bottom - windowHeight;

        SetWindowPos(hWnd, HWND_TOPMOST , x, y, width, windowHeight, SWP_SHOWWINDOW | SWP_FRAMECHANGED);
    }

    void SetClickThrough(bool clickThrough)
    {
        long ex = WS_EX_LAYERED;
        if(clickThrough) ex |= WS_EX_TRANSPARENT;
        if(hideTaskBar) ex |=WS_EX_TOOLWINDOW;
        SetLong(hWnd, GWL_EXSTYLE, ex);
        IsClickThrough = clickThrough;
    
    }
     static void SetLong(IntPtr h, int index, long value)
        {
            if (IntPtr.Size == 8) SetWindowLongPtr64(h, index, new IntPtr(value));
            else SetWindowLong32(h, index, unchecked((int)value));
        }

        const int GWL_STYLE = -16;
        const int GWL_EXSTYLE = -20;
        const long WS_POPUP = 0x80000000L;
        const long WS_VISIBLE = 0x10000000L;
        const long WS_EX_TRANSPARENT = 0x00000020L;
        const long WS_EX_TOOLWINDOW = 0x00000080L;
        const long WS_EX_LAYERED = 0x00080000L;
        const uint SPI_GETWORKAREA = 0x0030;
        const uint SWP_FRAMECHANGED = 0x0020;
        const uint SWP_SHOWWINDOW = 0x0040;
        static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);

        [StructLayout(LayoutKind.Sequential)]
        struct MARGINS { public int cxLeftWidth, cxRightWidth, cyTopHeight, cyBottomHeight; }

        [StructLayout(LayoutKind.Sequential)]
        struct RECT { public int left, top, right, bottom; }

        [StructLayout(LayoutKind.Sequential)]
        struct POINT { public int x, y; }

        [DllImport("user32.dll")] static extern IntPtr GetActiveWindow();
        [DllImport("user32.dll", EntryPoint = "SetWindowLong")] static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")] static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref RECT pvParam, uint fWinIni);
        [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT lpPoint);
        [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr hWnd, ref POINT lpPoint);
        [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);
#endif
}
