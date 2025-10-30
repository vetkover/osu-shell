using System;
using System.Collections.Generic;
using Charlotte.Game.Actions;
using Charlotte.Game.Graphics.Components.DisplaySurface.Desktop.Icon;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osuTK;

namespace Charlotte.Game.Graphics.Components.DisplaySurface.DesktopComponent
{
    public partial class Desktop : CompositeDrawable
    {

        private DesktopWallpaper wallpaper;
        private DesktopInkSpace inkSpace;
        public Desktop(int DisplayIndex)
        {
            RelativeSizeAxes = Axes.Both;
            Width = 1f;
            Height = 1f;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            InternalChildren = (new Drawable[]
            {
                wallpaper = new DesktopWallpaper(),
                inkSpace = new DesktopInkSpace(DisplayIndex),
                
                
            });
        }

    }
    public partial class DesktopInkSpace : CompositeDrawable
    {

        public static event Action<(Vector2 Start, Vector2 End)> SelectionWasUpdate;
        private int displayIndex;
        private ProcessSelectionComponent processSelectionComponent;
        private DesktopIconSurface iconSurface;

        public static Dictionary<int, DesktopIconSurface> DesktopMonitor = new();
        
        public DesktopInkSpace(int displayIndex)
        {
            this.displayIndex = displayIndex;

            RelativeSizeAxes = Axes.Both;
            Width = 1f;
            Height = 1f;
            AddInternal(processSelectionComponent = new ProcessSelectionComponent());
            AddInternal(iconSurface = new DesktopIconSurface(displayIndex));
            DesktopMonitor[displayIndex] = iconSurface;
        }


        protected partial class ProcessSelectionComponent : Container
        {
            private bool IsLMBHolding;
            private Vector2 MouseDownFirstPos;
            private Vector2 MouseDownLastPos;
            private Container selectionBox;

            private bool DragSelectLock = false;
            public ProcessSelectionComponent()
            {
                RelativeSizeAxes = Axes.Both;
                Width = 1f;
                Height = 1f;

                AddInternal(selectionBox = new Container
                {
                    RelativeSizeAxes = Axes.None,
                    Masking = true,
                    BorderThickness = 3.5f,
                    BorderColour = Colour4.AliceBlue,

                    Child = new Box
                    {
                        AlwaysPresent = true,
                        Alpha = 0,
                        RelativeSizeAxes = Axes.Both
                    },
                });

                DesktopIconDrag.AnyIconIsDragableNow.ValueChanged += IconGetDrug;
            }

            protected override void Update()
            {
                base.Update();
                if (IsLMBHolding)
                {
                    selectionBox.Width = MouseDownLastPos.X - MouseDownFirstPos.X;
                    selectionBox.Height = MouseDownLastPos.Y - MouseDownFirstPos.Y;

                    selectionBox.Position = MouseDownFirstPos;
                }
            }

            protected override bool OnMouseMove(MouseMoveEvent e)
            {
                if (IsLMBHolding) MouseDownLastPos = e.MousePosition;
                SelectionWasUpdate?.Invoke((MouseDownFirstPos, MouseDownLastPos));
                return base.OnMouseMove(e);
            }

            protected override bool OnMouseDown(MouseDownEvent e)
            {

                if (e.Button == osuTK.Input.MouseButton.Left && IsLMBHolding == false)
                {
                    IsLMBHolding = true;
                    MouseDownFirstPos = e.MouseDownPosition;
                    MouseDownLastPos = e.MouseDownPosition;
                    return true;
                }

                return false;
            }

            protected override void OnMouseUp(MouseUpEvent e)
            {
                if (e.Button == osuTK.Input.MouseButton.Left)
                {

                    MouseDownFirstPos = new Vector2(0);
                    MouseDownLastPos = new Vector2(0);
                    selectionBox.Position = new Vector2(0, 0);
                    selectionBox.Size = new Vector2(0, 0);
                    IsLMBHolding = false;
                }
            }

            private void IconGetDrug(ValueChangedEvent<bool> e)
            {
                DragSelectLock = e.NewValue;
                if (IsLMBHolding)
                {
                    MouseDownFirstPos = new Vector2(0);
                    MouseDownLastPos = new Vector2(0);
                    selectionBox.Position = new Vector2(0, 0);
                    selectionBox.Size = new Vector2(0, 0);
                    IsLMBHolding = false;
                }
            }

        }

    }


    public partial class DesktopWallpaper : Container
    {
        public DesktopWallpaper()
        {
            RelativeSizeAxes = Axes.Both;
            Width = 1f;
            Height = 1f;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
        }

        [BackgroundDependencyLoader]
        private void load(TextureStore textures)
        {
            var tex = textures.Get("Wallpaper.jpg"); // Resources/my_image.png

            AddInternal(new Sprite
            {
                Texture = tex,
                FillMode = FillMode.Fill,
                RelativeSizeAxes = Axes.Both,
                Width = 1f,
                Height = 1f,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre
            });
        }
    }
}
