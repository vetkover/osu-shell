using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using osu.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osuTK;

namespace Charlotte.Game.Graphics.InputVisualisation
{
    public partial class CursorComponent : CursorContainer
    {
        private osu.Framework.Graphics.Containers.Container cursor;
        public CursorComponent()
        {
            RelativeSizeAxes = Axes.None;
            Masking = false;
        }

        [BackgroundDependencyLoader]
        private void load(GameHost host)
        {
            host.Window.CursorState = CursorState.Hidden;
        }
        protected override Drawable CreateCursor() => cursor = new osu.Framework.Graphics.Containers.Container
        {

            Size = new Vector2(24),
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,


            Children = new Drawable[]
            {
                new osu.Framework.Graphics.Containers.BufferedContainer {
                    Padding = new MarginPadding(20),
                    BlurSigma = new Vector2(2),
                    AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,

                    Children = new Drawable[] {
                    new Circle{
                Size = new Vector2(20),
                Colour = Colour4.White,
            }

                } },
                new Circle{
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Size = new Vector2(15),
                Colour = Colour4.White,
            } }
        };


        protected override bool OnMouseDown(MouseDownEvent e)
        {
            return base.OnMouseDown(e);
        }

        protected override bool OnMouseMove(MouseMoveEvent e)
        {
            return base.OnMouseMove(e);
        }
    }
}
