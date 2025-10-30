using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osu.Framework.Configuration;
using osu.Framework.Platform;

namespace Charlotte.Game.Graphics.WindowManager
{
    public static class WindowManager
    {
        private static FrameworkConfigManager config;

        public static void Initialize(FrameworkConfigManager cfg)
        {
            config = cfg;
        }

        public static void SetWindowSize(int width, int height)
        {
            if (config == null)
                throw new InvalidOperationException("WindowManager not initialized");

            config.SetValue(FrameworkSetting.WindowedSize, new Size(width, height));
        }

        public static void SetWindowed()
        {
            config?.SetValue(FrameworkSetting.WindowMode, WindowMode.Windowed);
        }

        public static void SetFullscreen()
        {
            config?.SetValue(FrameworkSetting.WindowMode, WindowMode.Fullscreen);
        }

        public static void SetBorderless()
        {
            config?.SetValue(FrameworkSetting.WindowMode, WindowMode.Borderless);
        }
    }


}
