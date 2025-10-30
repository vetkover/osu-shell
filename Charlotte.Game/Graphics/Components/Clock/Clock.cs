using System;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osuTK;
using osuTK.Graphics;

namespace Charlotte.Game.Graphics.Components.Clock
{
    public partial class Clock : FillFlowContainer
    {
        private ClockType variant;

        private FillFlowContainer symbolContainer;
        private Container analogContainer;

        private ClockCurrentTime currentTime;
        private ClockDate date;
        public Clock(ClockType clockType = ClockType.Full)
        {
            variant = clockType;
            Direction = FillDirection.Horizontal;
            RelativeSizeAxes = Axes.Both;
            Height = 1f;
            Width = 1f;
            Masking = true;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;

            AddInternal(analogContainer = new Container
            {
                RelativeSizeAxes = Axes.Y,
                Height = 1f
            });


            analogContainer.Add(new ClockAnalog());

            AddInternal(symbolContainer = new FillFlowContainer
            {
                RelativeSizeAxes = Axes.Y,
                AutoSizeAxes = Axes.X,
                Height = 1f,
                Direction = FillDirection.Vertical,
                Spacing = new Vector2(-2),
                Padding = new MarginPadding { Vertical = 3}
            });
            symbolContainer.Add(currentTime = new ClockCurrentTime());
            symbolContainer.Add(date = new ClockDate());
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            analogContainer.Width = analogContainer.DrawHeight;
            symbolContainer.ScaleTo(symbolContainer.DrawHeight / 33f);
        }
    }

    public partial class ClockAnalog : CompositeComponent
    {
        private LargeHand hours;
        private LargeHand minutes;
        private SecondHand seconds;

        private const float hand_thickness = 3.1f;
        [BackgroundDependencyLoader]
        private void load()
        {

            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
            RelativeSizeAxes = Axes.Y;
            Height = 0.8f;
            Masking = true;
            Padding = new MarginPadding
            {
                Top = 0
            };

            InternalChildren = new Drawable[]
            {

               new CircularContainer
                {
                    RelativeSizeAxes = Axes.Both,
                    Masking = true,
                    BorderThickness = 3.5f,
                    BorderColour = Color4.White,
                    Child = new Box
                    {
                        AlwaysPresent = true,
                        Alpha = 0,
                        RelativeSizeAxes = Axes.Both
                    },


                },
               hours = new LargeHand(0.45f),
               minutes = new LargeHand(0.35f),
               seconds = new SecondHand()

            };

        }
        protected override void Update()
        {
            base.Update();
            var now = DateTime.Now;
            float secondFractional = now.Second / 60f;
            float minuteFractional = (now.Minute + secondFractional) / 60f;
            float hourFractional = ((minuteFractional + now.Hour) % 12) / 12f;

            updateRotation(hours, hourFractional);
            updateRotation(minutes, minuteFractional);
            updateRotation(seconds, secondFractional);
        }
        private void updateRotation(Drawable hand, float fraction)
        {
            const float duration = 220;

            float rotation = fraction * 360 - 90;

            // The case where a hand is completing a rotation.
            // Animate and then move back one full rotation so we don't need to track outside of 0..360
            if (Math.Abs(hand.Rotation - rotation) > 180)
            {
                float animRotation = rotation;
                while (animRotation < hand.Rotation)
                    animRotation += 180;

                hand.RotateTo(animRotation, duration, Easing.OutElastic)
                    .Then()
                    .RotateTo(rotation);
            }
            else
                hand.FinishTransforms();
                hand.RotateTo(rotation, duration, Easing.OutElastic);
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            Width = DrawHeight;

        }

        private partial class LargeHand : CompositeDrawable
        {
            public LargeHand(float length)
            {
                Width = length;
            }

            [BackgroundDependencyLoader]
            private void load()
            {
                Anchor = Anchor.Centre;
                Origin = Anchor.Custom;

                OriginPosition = new Vector2(hand_thickness / 2f); // offset x also, to ensure the centre of the line is centered on the face.

                Height = hand_thickness;

                InternalChildren = new Drawable[]
                {
                    new Circle
                    {
                        Colour = Color4.White,
                        RelativeSizeAxes = Axes.Both,
                        BorderThickness = 1f,
                        BorderColour = Colour4.Gray,
                        
                    },
                };

                RelativeSizeAxes = Axes.X;
            }
        }

        private partial class SecondHand : CompositeDrawable
        {
            [BackgroundDependencyLoader]
            private void load()
            {
                RelativeSizeAxes = Axes.X;
                Width = 0.66f;

                Height = hand_thickness * 0.9f;
                Anchor = Anchor.Centre;
                Origin = Anchor.Custom;

                OriginPosition = new Vector2(Height * 2, Height / 2);

                InternalChildren = new Drawable[]
                {
                    new Circle
                    {
                        Colour = Colour4.Pink,
                        RelativeSizeAxes = Axes.Both,
                    },
                };
            }
        }
    }

    public partial class ClockDate : CompositeDrawable
    {
        private SpriteText date;
        public ClockDate()
        {
            AutoSizeAxes = Axes.Both;

            Anchor = Anchor.TopCentre;
            Origin = Anchor.Centre;

            AddInternal(date = new SpriteText {
                Font = FontUsage.Default.With(size: 13),
            });
            SetDisplayedData();
        }

        protected override void LoadComplete()
        {
            base.LoadComplete(); // важно: вызывает поведение фреймворка

            // Твой код: например, отложенная анимация или логика
        }

        private bool actionScheduled = false;
        protected override void Update()
        {
            base.Update();

            if (!actionScheduled)
            {
                actionScheduled = true;
                Scheduler.AddDelayed(() =>
                {
                    SetDisplayedData();
                    actionScheduled = false;
                }, 5000);
            }

        }

        private void SetDisplayedData()
        {
            string formatted = DateTime.Now.ToString("dd/MM/yy");
            date.Text = formatted;
        }


    }

    public partial class ClockCurrentTime : CompositeDrawable
    {
        private SpriteText time;

        public ClockCurrentTime()
        {
            AutoSizeAxes = Axes.Both;


            AddInternal(time = new SpriteText { Font = FontUsage.Default.With(size: 15) });

        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

        }

        protected override void Update()
        {
            base.Update();

            var now = DateTime.Now;
            string timeFormat = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern;
            string formattedTime = now.ToString(timeFormat);

            time.Text = formattedTime;

        }
    }

    public enum ClockType
    {
        Full,
        OnlyDigits,
        OnlyIco,

    }
}
