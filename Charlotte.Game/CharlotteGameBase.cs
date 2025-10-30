using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using Charlotte.Game.Graphics.InputVisualisation;
using Charlotte.Game.Graphics.Screens.VirtualDesktop;
using Charlotte.Game.Graphics.WindowManager;
using Charlotte.Game.Stores;
using Charlotte.Resources;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shaders;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.IO.Stores;
using osu.Framework.Platform;
using osuTK;

namespace Charlotte.Game
{

    public partial class CharlotteGameBase : osu.Framework.Game
    {
        private DependencyContainer dependencies;
        [Resolved]
        private FrameworkConfigManager config { get; set; } 

        [Resolved]
        private GameHost host { get; set; }

        
        // Anything in this class is shared between the test browser and the game implementation.
        // It allows for caching global dependencies that should be accessible to tests, or changing
        // the screen scaling for all components including the test browser and framework overlays.

        protected override Container<Drawable> Content { get; }

        protected CharlotteGameBase()
        {
           
            // Ensure game and tests scale with window size and screen DPI.
            base.Content.Add(Content = new Container
            {
                
            });
            
        }

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent) =>
    dependencies = new DependencyContainer(base.CreateChildDependencies(parent));

        [BackgroundDependencyLoader]
        private void load()
        {
            var largeStore = new LargeTextureStore(Host.Renderer, Host.CreateTextureLoaderStore(new NamespacedResourceStore<byte[]>(Resources, @"Textures")));
            largeStore.AddTextureSource(Host.CreateTextureLoaderStore(new AppIcoStore()));
            largeStore.AddTextureSource(Host.CreateTextureLoaderStore(new FileShellDeskIco()));
            dependencies.CacheAs<LargeTextureStore>(largeStore);

            WindowManager.Initialize(config);
            Resources.AddStore(new DllResourceStore(typeof(CharlotteResources).Assembly));

            var mouseHandler = host.AvailableInputHandlers.OfType<MouseHandler>().FirstOrDefault();
            mouseHandler.UseRelativeMode.Value = false;
        }
    }

}
