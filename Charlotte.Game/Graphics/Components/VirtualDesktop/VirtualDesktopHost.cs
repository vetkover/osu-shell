using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using Charlotte.Game.Graphics.Components.DisplaySurface;
using Charlotte.Game.Graphics.Components.DisplaySurface.Desktop.Icon;
using Charlotte.Game.Graphics.InputVisualisation;
using NUnit.Framework.Internal;
using osu.Framework;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;

namespace Charlotte.Game.Graphics.Screens.VirtualDesktop
{

    public class VirtualDisplay
    {
        public (int X, int Y) Location { get; set; }
        public (int Width, int Height) Size { get; set; }
        public int Index { get; set; }
        public string Name;
        

    }

    public static class VirtualDisplayFrame
    {
        static public int WindowPosX;
        static public int WindowPosY;

        public static (int Width, int Height) Size { get; set; } = (0, 0);

        public static Dictionary<string, VirtualDisplay> Displays = new Dictionary<string, VirtualDisplay>();

        public static void UpdateVirtualDisplay(Display display)
        {
            if (Displays.TryGetValue(display.Name, out var virtualDisplay))
            {
                virtualDisplay.Size = (display.Bounds.Size.Width, display.Bounds.Size.Height);
                virtualDisplay.Location = (display.Bounds.Location.X, display.Bounds.Location.Y);
            }
            else
            {
                VirtualDisplay newDesk = new();

                newDesk.Size = (display.Bounds.Size.Width, display.Bounds.Size.Height);
                newDesk.Location = (display.Bounds.Location.X, display.Bounds.Location.Y);
                newDesk.Name = display.Name;
                newDesk.Index = display.Index;
                Displays[newDesk.Name] = newDesk;

            }

        }

    }

    public partial class VirtualDesktopHost : CompositeDrawable
    {
        private readonly FrameworkConfigManager config;
        private GameHost host { get; set; }

        public event Action? DisplaysChanged;

        public VirtualDesktopHost(GameHost host, FrameworkConfigManager config)
        {
            this.host = host;
            this.config = config;

            RelativeSizeAxes = Axes.None;
            
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            RelativeSizeAxes = Axes.Both;
            CalculateVirtualDesktopBounds();
            UpdateVirtualDesktop();
            //AddInternal(new CursorComponent());
            //AddInternal(VisualIconProxyContainer.GetContainer());

        }

        /// <summary>
        /// Вычисляет общий прямоугольник, покрывающий все дисплеи.
        /// </summary>
        public void CalculateVirtualDesktopBounds()
        {
            var displays = host.Window.Displays;
            if (displays == null || displays.Count() == 0) { }
            ;

            int left = displays.Min(d => d.Bounds.Left);
            int top = displays.Min(d => d.Bounds.Top);
            int right = displays.Max(d => d.Bounds.Right);
            int bottom = displays.Max(d => d.Bounds.Bottom);

            VirtualDisplayFrame.WindowPosX = left;
            VirtualDisplayFrame.WindowPosY = bottom;

            VirtualDisplayFrame.Size = ( right - left, bottom - top);

            foreach (var item in displays)
            {
                VirtualDisplayFrame.UpdateVirtualDisplay(item);
            }

        }

        /// <summary>
        /// Обновляет размер и позицию окна, и создаёт визуальные контейнеры по дисплеям.
        /// </summary>
        public void UpdateVirtualDesktop()
        {

            config.SetValue(FrameworkSetting.WindowMode, WindowMode.Windowed);
            config.SetValue(FrameworkSetting.WindowedSize, new Size(VirtualDisplayFrame.Size.Width, VirtualDisplayFrame.Size.Height));

            config.SetValue(FrameworkSetting.WindowedPositionX, (double)(VirtualDisplayFrame.WindowPosX));
            config.SetValue(FrameworkSetting.WindowedPositionY, (double)(VirtualDisplayFrame.WindowPosX));


            ClearInternal();

            foreach (var display in host.Window.Displays)
            {
                var vDisplay = VirtualDisplayFrame.Displays.GetValueOrDefault(display.Name);
                var surface = new DisplaySurface(display, vDisplay) { };
                AddInternal(surface);
                ChangeInternalChildDepth(surface, 0);
                
            }
        }

        /// <summary>
        /// Можно вызывать при изменении мониторов.
        /// </summary>
        public void OnDisplaysChanged()
        {
            UpdateVirtualDesktop();
            DisplaysChanged?.Invoke();
        }
    }


}
