using Charlotte.Game.Graphics.Components.DisplaySurface.Desktop.Icon;
using Charlotte.Game.Graphics.Components.DisplaySurface.DesktopComponent;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using Charlotte.Game.Graphics.Screens.VirtualDesktop;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;

namespace Charlotte.Game.Graphics.Components.DisplaySurface
{
    public partial class DisplaySurface : CompositeDrawable
    {
        public DisplaySurface(Display display, VirtualDisplay vDisplay)
        {
            RelativeSizeAxes = Axes.None;
            Size = new osuTK.Vector2(display.Bounds.Width, display.Bounds.Height);
            Position = new osuTK.Vector2(
                display.Bounds.X,
                display.Bounds.Y
            );

            BorderColour = Colour4.Gray;

            InternalChildren = new Drawable[]
            {

            new DesktopComponent.Desktop(display.Index),
            new TaskBar(),

            new SpriteText
            {
                Text = $"Display {display.Name}",
                Font = FontUsage.Default.With(size: 50),
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
                Margin = new MarginPadding { Top = 0 },
                Colour = Colour4.White,

               
            },

            new SpriteText
            {
                Text = $"Resolution {display.Bounds.Size.Width}x{display.Bounds.Size.Height} ",
                Font = FontUsage.Default.With(size: 40),
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
                Margin = new MarginPadding { Top = 50 },
                Colour = Colour4.White,

            },

            


        };


        }
    }

}
