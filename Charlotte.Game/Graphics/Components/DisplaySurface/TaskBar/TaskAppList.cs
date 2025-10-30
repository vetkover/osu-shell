using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Charlotte.Game.Actions;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osu.Framework.IO.Stores;
using static Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent.TaskbarApps;

namespace Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent
{
    public partial class TaskAppList : CompositeDrawable
    {
        private ProcessListAction processAction;
        private FillFlowContainer AppListContainer = null!;
        private Dictionary<string, CompositeDrawable> AppList = new Dictionary<string, CompositeDrawable>();
        public TaskAppList()
        {
            processAction = new ProcessListAction();
            processAction.ProcessChanged += ProcessActionChanged;

            RelativeSizeAxes = Axes.Both;
            Width = 0.7f;
            Height = 0.8f;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            InternalChildren = (new Drawable[]
            {

    AppListContainer = new FillFlowContainer
    {
        Spacing = new osuTK.Vector2(20, 0),
        Direction = FillDirection.Horizontal,
        RelativeSizeAxes = Axes.Both,
        Width = 1f,
        Height = 1f,
        Origin = Anchor.Centre,
        Anchor = Anchor.Centre
    },

            });
        }

        private void ProcessActionChanged()
        {
            Schedule(UpdateAppPosition);
        }

        [BackgroundDependencyLoader]
        private void Load()
        {
            UpdateAppPosition();
        }

        private void UpdateAppPosition()
        {

            var windows = TaskbarApps.GetVisibleWindows();
            int i = 0;
            int s = 0;

            string[] PIDL = new string[windows.Count + 1];

            foreach (var winL in windows)
            {
                PIDL[s++] = winL.ProcessId.ToString();
            }

            var NewProcess = PIDL.Except(AppList.Keys);
            var GoneProcess = AppList.Keys.Except(PIDL);

            foreach (var item in GoneProcess)
            {
                ((TaskAppInstance)AppList[item]).Destroy();

                AppList.Remove(item);
            }

            foreach (var item in windows)
            {
                string pidStr = item.ProcessId.ToString();

                if (!NewProcess.Contains(pidStr) || pidStr == Process.GetCurrentProcess().Id.ToString())
                    continue;

                var ico = new TaskAppInstance(item);
                AppList[pidStr] = ico;
                AppListContainer.Add(ico);
            }


        }
    }

    public partial class TaskAppInstance : CompositeDrawable
    {
        private WindowInfo _windowInfo;
        [Resolved]
        private LargeTextureStore textures { get; set; }

        public TaskAppInstance(WindowInfo winfo)
        {
            RelativeSizeAxes = Axes.Y;


            _windowInfo = winfo;

            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            InternalChildren = Array.Empty<Drawable>();
        }


        [BackgroundDependencyLoader]
        private void load()
        {

            var sprite = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Height = 1f,
                Width = 1f,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                FillMode = FillMode.Fit,
            };

            Texture ico = textures.Get("pid-" + _windowInfo.ProcessId);
            if (ico == null)
            {
                ico = textures.Get("logo.png");
            }
            sprite.Texture = ico;

            AddInternal(sprite);
        }

        public void Destroy()
        {
            this.FadeOut(300)
                .ResizeTo(0, 340, Easing.Out)
                .Then()
                .Expire();
        }
        private Colour4 myColor = Colour4.White;


            public double SpecialProperty { get; set; }
        

        protected override void LoadComplete()
        {
           
            base.LoadComplete();
            //Width = this.DrawHeight;
            float targetSize = this.DrawHeight;

            this.ResizeTo(0, 0).Then().ResizeTo(targetSize, 340, Easing.Out);

            Schedule(() =>
            {
                //this.MoveTo(new osuTK.Vector2(0, 110), 4000, Easing.In);
                //this.TransformTo(nameof(myOpacity), 0f, 10000, Easing.OutQuint);
                //this.FadeInFromZero(500).Then();
            });
            
        }


        protected override bool OnClick(ClickEvent e)
        {
            //this.Colour = Color4.Green;

            try
            {
                AppFocus.FocusProcessByPid((int)_windowInfo.ProcessId);
            }
            catch { }

            return true;
        }

    }


    

    public static class WindowFinder
    {
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

        /// <summary>
        /// Получает список видимых окон по PID.
        /// </summary>
        public static List<IntPtr> GetWindowsByPid(int pid)
        {
            var windows = new List<IntPtr>();

            EnumWindows((hWnd, lParam) =>
            {
                if (!IsWindowVisible(hWnd))
                    return true;

                GetWindowThreadProcessId(hWnd, out uint windowPid);

                if (windowPid == pid)
                    windows.Add(hWnd);

                return true;
            }, IntPtr.Zero);

            return windows;
        }

        /// <summary>
        /// Получает иконку процесса по PID в формате Bitmap.
        /// </summary>
        public static Bitmap GetProcessIconBitmap(int pid)
        {
            try
            {
                var process = Process.GetProcessById(pid);
                string exePath = process.MainModule.FileName;

                IntPtr hIcon = ExtractIcon(IntPtr.Zero, exePath, 0);

                if (hIcon != IntPtr.Zero)
                {
                    using (Icon icon = Icon.FromHandle(hIcon))
                    {
                        return icon.ToBitmap(); // Возвращает Bitmap
                    }
                }
            }
            catch
            {
                // Возможны ошибки доступа к MainModule
            }

            return null; // если не удалось получить
        }
    }

    public class AppFocus
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd); // Свернуто ли окно

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_RESTORE = 9;

        static public void FocusProcessByPid(int pid)
        {
            var process = Process.GetProcessById(pid);
            IntPtr mainWindowHandle = process.MainWindowHandle;

            if (mainWindowHandle == IntPtr.Zero) return;


            // Если окно свернуто — разворачиваем
            if (IsIconic(mainWindowHandle))
                ShowWindow(mainWindowHandle, SW_RESTORE);

            // Ставим окно в фокус
            SetForegroundWindow(mainWindowHandle);
        }
    }


    public class TaskbarApps
    {
        public class WindowInfo
        {
            public IntPtr Handle { get; set; }
            public string Title { get; set; }
            public uint ProcessId { get; set; }
            public string ProcessName { get; set; }
            public Bitmap Icon { get; set; }
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

        public static List<WindowInfo> GetVisibleWindows()
        {
            var windows = new List<WindowInfo>();

            EnumWindows((hWnd, lParam) =>
            {
                if (IsWindowVisible(hWnd))
                {
                    int length = GetWindowTextLength(hWnd);
                    if (length == 0) return true; // без заголовка не считаем

                    var builder = new StringBuilder(length + 1);
                    GetWindowText(hWnd, builder, builder.Capacity);
                    string title = builder.ToString();

                    GetWindowThreadProcessId(hWnd, out uint pid);
                    string processName = "unknown";
                    Bitmap iconBitmap = null;

                    try
                    {
                        var proc = Process.GetProcessById((int)pid);
                        processName = proc.ProcessName;

                        string exePath = proc.MainModule.FileName;
                        IntPtr hIcon = ExtractIcon(IntPtr.Zero, exePath, 0);

                        if (hIcon != IntPtr.Zero)
                        {
                            using (Icon ico = Icon.FromHandle(hIcon))
                            {
                                iconBitmap = ico.ToBitmap();
                            }
                        }
                    }
                    catch
                    {
                        // Ошибки игнорируем — нет доступа к процессу или иконке
                    }

                    windows.Add(new WindowInfo
                    {
                        Handle = hWnd,
                        Title = title,
                        ProcessId = pid,
                        ProcessName = processName,
                        Icon = iconBitmap
                    });
                }
                return true;
            }, IntPtr.Zero);

            return windows;
        }
    }

}
