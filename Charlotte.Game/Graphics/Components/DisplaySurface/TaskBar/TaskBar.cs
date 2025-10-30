using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Charlotte.Game.Graphics.Components;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osuTK;
using osuTK.Graphics;

namespace Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent
{
    public partial class TaskBar : CompositeDrawable
    {
        private Box background;
        private TaskAppList appList;
        private Container widgets;
        public TaskBar() {
            RelativeSizeAxes = Axes.Both;
            Height = 0.035f;
            Anchor = Anchor.BottomCentre;
            Origin = Anchor.BottomCentre;
            Masking = true;

            InternalChildren = new Drawable[]
            {

                background = new Box
                {
                    Width = 1f,
                    Height = 1f,
                    RelativeSizeAxes = Axes.Both,
                    Alpha = 0.9f,
                    Colour = new Colour4(0.1f, 0.1f, 0.1f, 1f)
                },
                appList = new TaskAppList(),

                widgets = new Container
                {
                    Padding = new MarginPadding{ Horizontal = 0.5f },
                    RelativeSizeAxes = Axes.Y,
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Height = 1f,

                },

            };

            widgets.Add(new Components.Clock.Clock());

        }
        protected override void LoadComplete()
        {
            base.LoadComplete();
            widgets.Width = widgets.DrawHeight * 3.5f;
        }

    }

 
}
