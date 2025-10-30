using System;
using System.Drawing;
using System.Reflection;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using Charlotte.Game.Graphics.Screens.VirtualDesktop;
using Charlotte.Game.Graphics.WindowManager;
using osu.Framework;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Platform;
using osu.Framework.Platform.SDL2;
using osu.Framework.Screens;
using osuTK;
using SixLabors.ImageSharp;



namespace Charlotte.Game
{
    public partial class CharlotteGame : CharlotteGameBase
    {
        private DependencyContainer dependencies;
        private ScreenStack screenStack;

        [Resolved]
        private FrameworkConfigManager config { get; set; }

        private VirtualDesktopHost vdh;

        [BackgroundDependencyLoader]
        private void load()
        {
            vdh = new VirtualDesktopHost(Host, config);

            Child = vdh;
            Scale = new osuTK.Vector2(1f, 1f);
        }
        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent) =>
        dependencies = new DependencyContainer(base.CreateChildDependencies(parent));
        protected override void Update()
        {
            base.Update();
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            Host.Window.Title = "Charlotte";
        }
    }
}
