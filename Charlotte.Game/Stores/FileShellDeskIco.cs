using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using Charlotte.Game.Instruments.FileSystem;
using osu.Framework.IO.Stores;

namespace Charlotte.Game.Stores
{
    public class FileShellDeskIco : IResourceStore<byte[]>
    {
        public virtual byte[] Get(string name)
        {
            if (!name.StartsWith("file_shell_ico_desk-")) return null;

            string file = name.Substring("file_shell_ico_desk-".Length);
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            Bitmap iconB = DefaultTargetFileIco.GetHighResIcon(Path.Combine(desktopPath,file));

            if (iconB == null) return null;


            using (var ms = new MemoryStream())
            {
                iconB.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }

        }

        public async Task<byte[]> GetAsync(string name, CancellationToken cancellationToken = default)
        {
            if (!name.StartsWith("file_shell_ico_desk-"))
                return null;

            string file = name.Substring("file_shell_ico_desk-".Length);
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fullPath = Path.Combine(desktopPath, file);

            return await Task.Run(() =>
            {
                Bitmap iconB = DefaultTargetFileIco.GetHighResIcon(fullPath);

                if (iconB == null)
                    return null;

                using (var ms = new MemoryStream())
                {
                    iconB.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    return ms.ToArray();
                }
            }, cancellationToken);
        }

        public Stream GetStream(string name)
        {
            byte[] ret = Get(name);

            if (ret == null) return null;

            return new MemoryStream(ret);
        }

        public IEnumerable<string> GetAvailableResources()
            => Enumerable.Empty<string>();
        public void Dispose()
        {
        }
    }
}
