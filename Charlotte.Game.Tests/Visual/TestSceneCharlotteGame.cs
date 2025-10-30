using System.Numerics;
using Charlotte.Game.Graphics.Components.Clock;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using Charlotte.Game.Graphics.InputVisualisation;
using JetBrains.Annotations;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Testing;

namespace Charlotte.Game.Tests.Visual
{

    [TestFixture]
    public partial class TestSceneCursor : CharlotteTestScene
    {
        // Add visual tests to ensure correct behaviour of your game: https://github.com/ppy/osu-framework/wiki/Development-and-Testing
        // You can make changes to classes associated with the tests and they will recompile and update immediately.

        [BackgroundDependencyLoader]
        private void load()
        {
            //AddGame(new CharlotteGame());
            Add(new CursorComponent());
        }
    }

    [TestFixture]
    
    public partial class TestSceneClock : CharlotteTestScene
    {
        FillFlowContainer wrapper;
        // Add visual tests to ensure correct behaviour of your game: https://github.com/ppy/osu-framework/wiki/Development-and-Testing
        // You can make changes to classes associated with the tests and they will recompile and update immediately.

        [BackgroundDependencyLoader]
        private void load()
        {
            Add(wrapper = new FillFlowContainer
            {
                Size = new osuTK.Vector2(250, 40)
            });

            wrapper.Add(new Clock());

        }
    }
    [TestFixture]
    public partial class TestSceneTaskBar : CharlotteTestScene
    {
        // Add visual tests to ensure correct behaviour of your game: https://github.com/ppy/osu-framework/wiki/Development-and-Testing
        // You can make changes to classes associated with the tests and they will recompile and update immediately.

        [BackgroundDependencyLoader]
        private void load()
        {
            //AddGame(new CharlotteGame());
            Add(new TaskBar());
            
        }
    }



}
