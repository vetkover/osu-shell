using System;
using System.Collections.Generic;
using System.IO;
using Charlotte.Game.Actions;
using Charlotte.Game.Graphics.Components.DisplaySurface.Desktop.Icon;
using Charlotte.Game.Graphics.Components.DisplaySurface.DesktopComponent;
using Charlotte.Game.Graphics.Screens.VirtualDesktop;
using Charlotte.Game.Instruments.FileSystem;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Primitives;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Events;
using osuTK;

namespace Charlotte.Game.Graphics.Components.DisplaySurface.Desktop.Icon
{
    public partial class DesktopIconSurface : CompositeDrawable
    {
        private int displayIndex;
        private DesktopFileProcessor dfp;
        private (int pVertical, int pHorizontal) potencialGrid;
        public int IconSize = 120;


        private Container iconContainer;

        private Dictionary<string, TargetIcoSurfaceInfo> DesktopIcons = new();

        public DesktopIconSurface(int displayIndex)
        {
            this.displayIndex = displayIndex;
            dfp = new DesktopFileProcessor(displayIndex);
            RelativeSizeAxes = Axes.Both;

            AddInternal(iconContainer = new Container
            {
                RelativeSizeAxes = Axes.Both
            });
        }

        public Vector2 GetGridPosition(Vector2 Target)
        {
            // Вычисляем позицию в клетках (float)
            float gridPosX = Target.X / IconSize;
            float gridPosY = Target.Y / IconSize;
            int maxCellX = potencialGrid.pVertical;
            int maxCellY = potencialGrid.pHorizontal;

            // Ограничиваем по границам, чтобы не выйти за сетку
            if (gridPosX < 0) gridPosX = 0;
            if (gridPosY < 0) gridPosY = 0;
            if (gridPosX > maxCellX - 0.0001f) gridPosX = maxCellX - 0.0001f;
            if (gridPosY > maxCellY - 0.0001f) gridPosY = maxCellY - 0.0001f;

            return new Vector2(gridPosX, gridPosY);
        }

        private void CalcPseudoGrid()
        {
            potencialGrid.pVertical = (int)Math.Round(this.DrawWidth / IconSize);
            potencialGrid.pHorizontal = (int)Math.Round(this.DrawHeight / IconSize);
        }

        protected override void LoadComplete()
        {

            base.LoadComplete();
            CalcPseudoGrid();

            Dictionary<string, TargetIcoSurfaceInfo> preparedIco = dfp.PrepareIcons();

            int i = 0;

            foreach (var item in preparedIco)
            {
                if (item.Value is TargetIcoSurfaceInfo icoCon)
                {
                    iconContainer.Add(icoCon);
                    updateIcoPosition(icoCon, new Vector2(i, 0));
                    icoCon.Size = new Vector2(IconSize);
                    i++;
                }
            }
        }

        private void updateIcoPosition(TargetIcoSurfaceInfo ico, Vector2 position)
        {
            int index = (int)position.X;

            int maxRows = potencialGrid.pHorizontal; // т.е. сколько иконок помещается по вертикали (вниз)
            int column = index / maxRows;
            int row = index % maxRows;

            // Учитываем локальные смещения (дробную часть position.X / Y):
            float offsetX = position.X - (int)position.X;
            float offsetY = position.Y;

            ico.Position = new Vector2(
                (column + offsetX) * IconSize,
                (row + offsetY) * IconSize
            );
        }


        protected virtual void OnDragEnd(DragEndEvent e)
        {
            base.OnDragEnd(e);
        }

        public static int GetDisplayIntargetPosition(Vector2 target)
        {
            
            var displays = VirtualDisplayFrame.Displays;

            int i;
            foreach (var item in displays)
            {
                var a = item.Value.Location;
                var p = item.Value.Size;

                RectangleF monitorBounds = new RectangleF(new Vector2(a.X,a.Y), new Vector2(p.Width, p.Height));
                if(monitorBounds.Contains(target)) return item.Value.Index;
            }
            return -1;
        }

        public static void FileDraged(DragEndEvent e, string name)
        {
            var displays = VirtualDisplayFrame.Displays;
            var s = e.ScreenSpaceMousePosition;
            var index = GetDisplayIntargetPosition(s);
            var DesktopAdr = DesktopInkSpace.DesktopMonitor[index];
            Vector2 newIcoPos = DesktopAdr.GetGridPosition(DesktopAdr.ToLocalSpace(s));
            var desProc = new DesktopFileProcessor(index);
            desProc.ChangeFilePosition(name, index, newIcoPos);
        }
    }
}

public partial class TargetIcoSurfaceInfo : CompositeDrawable
{
    private IconContainer iconContainer;
    private string name;
    private TargetIcoSurfaceType type;
    public Vector2 GridPosition = new Vector2(1f, 0);
    private bool UnlockHoverMov = false;

    public TargetIcoSurfaceInfo(string name = null, TargetIcoSurfaceType type = TargetIcoSurfaceType.file)
    {
        this.name = name;
        this.type = type;

        RelativeSizeAxes = Axes.None;

    }

    public void UpdateIconName(string name) => iconContainer.SetName(name);

    protected override void LoadComplete()
    {
        base.LoadComplete();
        if (type == TargetIcoSurfaceType.file) AddInternal(iconContainer = new FileIcoDesktop(this, name));
        if (type == TargetIcoSurfaceType.folder) AddInternal(iconContainer = new FileIcoDesktop(this, name));

    }

    protected override bool OnDragStart(DragStartEvent e)
    {
        if (e.Button == osuTK.Input.MouseButton.Left)
        {
            DesktopIconDrag.AnyIconIsDragableNow.Value = true;
            UnlockHoverMov = true;
            return true;
        }

        return false;
    }

    protected override void OnDragEnd(DragEndEvent e)
    {
        DesktopIconDrag.AnyIconIsDragableNow.Value = false;
        UnlockHoverMov = false;
        DesktopIconSurface.FileDraged(e, name);
        base.OnDragEnd(e);
    }

    protected override void Update()
    {
        base.Update();
        if (UnlockHoverMov)
        {
            Vector2 globalMousePos = GetContainingInputManager().CurrentState.Mouse.Position;
            Vector2 localMouse = this.ToLocalSpace(globalMousePos);
            this.Position = globalMousePos;
        }
    }
}

public partial class DirIcoDesktop : FileIcoDesktop
{

    public DirIcoDesktop(TargetIcoSurfaceInfo surface, string iconName = "", TargetIcoSurfaceType type = TargetIcoSurfaceType.folder) : base(surface, iconName, type)
    {

    }
}

public partial class FileIcoDesktop : IconContainer
{
    [Resolved]
    LargeTextureStore textures { get; set; }
    public FileIcoDesktop(TargetIcoSurfaceInfo surface, string iconName = "", TargetIcoSurfaceType type = TargetIcoSurfaceType.file) : base(surface, iconName, type)
    {

    }

    [BackgroundDependencyLoader]
    private void load()
    {
        var test = textures.Get("file_shell_ico_desk-" + IconName);
        base.IconSprite.Texture = test;
    }
}

public partial class IconContainer : CompositeDrawable
{
    protected FillFlowContainer WrapperFillContainer;
    protected TextFlowContainer Name;
    protected Container IconIco;
    protected Sprite IconSprite;
    protected TargetIcoSurfaceType Type;
    public string IconName;
    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);



    private osu.Framework.Graphics.Textures.Texture texture;
    private TargetIcoSurfaceInfo surface;

    private readonly Dictionary<TargetIcoSurfaceType, Action> OnClickActions;

    public IconContainer(TargetIcoSurfaceInfo surface, string iconName = "", TargetIcoSurfaceType type = TargetIcoSurfaceType.file)
    {
        RelativeSizeAxes = Axes.Both;

        var children = new Drawable[]{

            WrapperFillContainer = new FillFlowContainer{
                Direction = FillDirection.Vertical,
                RelativeSizeAxes = Axes.Both,

                Children = new Drawable[] {
                    IconIco = new Container
            {
               Size = surface.Size * 0.5f,
               Margin = new MarginPadding{ Left = surface.Size.X - surface.Size.X * 0.5f - surface.Size.X * 0.25f},
               Origin = Anchor.TopLeft,
               Masking = true,

               Child = IconSprite = new Sprite
               {

                FillMode = FillMode.Fill,
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                RelativeSizeAxes = Axes.Both,

               }

            },
                    Name = new TextFlowContainer
            {
                RelativeSizeAxes = Axes.X,
                Width = 1f,
                AutoSizeAxes = Axes.Y,
                TextAnchor = Anchor.Centre,
                Text = iconName,

            }
                    }
                }
            };

        AddRangeInternal(children);

        this.IconName = iconName;
        this.texture = texture;

        OnClickActions = new Dictionary<TargetIcoSurfaceType, Action>
        {
            { TargetIcoSurfaceType.file, OpenFile },
            { TargetIcoSurfaceType.folder, ()=>{ } },
            { TargetIcoSurfaceType.TrashBox, ()=>{ } }
        };
        this.Type = type;

    }

    [BackgroundDependencyLoader]
    private void load(TextureStore textures)
    {
        if (texture != null) IconSprite.Texture = texture;
        else IconSprite.Texture = textures.Get("logo.png");
    }

    private Drawable proxy;


    protected override void OnDrag(DragEvent e)
    {
        //this.Position = e.LastMousePosition;
        base.OnDrag(e);
    }


    protected override bool OnClick(ClickEvent e)
    {

        base.OnClick(e);
        return true;
    }

    protected override bool OnDoubleClick(DoubleClickEvent e)
    {
        if (e.Button == osuTK.Input.MouseButton.Left)
        {
            if (OnClickActions.TryGetValue(Type, out var action))
            {
                action.Invoke();
                return true;
            }
        }
        return false;
    }


}

public partial class IconContainer
{


    protected void OpenFile()
    {
        ExecuteTargetFile.OpenTargetFileAsync(path: Path.Combine(desktopPath, IconName), name: IconName);
    }

    public void SetName(string name)
    {
        Name.Text = name;
    }
}



public enum TargetIcoSurfaceType
{
    file,
    folder,
    TrashBox
}

