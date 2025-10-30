using System;
using Charlotte.Game.Graphics.WindowManager;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osu.Framework.Platform;
using osuTK;
using osuTK.Graphics;

namespace Charlotte.Game
{
    public partial class SpinningBox : CompositeDrawable
    {
        private Container box;

        public SpinningBox()
        {
            AutoSizeAxes = Axes.Both;
            Origin = Anchor.Centre;
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            InternalChild = box = new Container
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                Children = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                    },
                    new Sprite
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        Texture = textures.Get("logo")
                    },
                }
            };
        }

        protected override bool OnHover(HoverEvent e)
        {
            box.Colour = Color4.Navy;
            return true;
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            box.Colour = Color4.Pink;
            
        }

        public override bool HandlePositionalInput => true;

        protected override void LoadComplete()
        {
            base.LoadComplete();
            box.Loop(b => b.RotateTo(0).RotateTo(360, 2500));
        }
    }

    public partial class MyButton : CompositeDrawable
{
    private Box background;
    private SpriteText label;

    public MyButton(string text)
    {
        AutoSizeAxes = Axes.Both;
            
        InternalChildren = new Drawable[]
        {
            background = new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = Color4.Gray
            },
            label = new SpriteText
            {
                Padding = new MarginPadding(20),
                Text = text,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            }
        };
    }

    protected override bool OnClick(ClickEvent e)
    {
        background.Colour = Color4.Green;
            background.FadeOut(500);
            label.FadeOut(100);
            WindowManager.SetWindowSize(1000, 1000);
            return true;
    }
}

    }


