using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Charlotte.Game.Graphics.Components.DisplaySurface.TaskBarComponent;
using osu.Framework.IO.Stores;

namespace Charlotte.Game.Stores
{
    public class AppIcoStore : IResourceStore<byte[]>
    {
        public virtual byte[] Get(string name)
        {
            if (!name.StartsWith("pid-")) return null;

            int pid = Int32.Parse(name.Split('-')[1]);

            Bitmap iconB = WindowFinder.GetProcessIconBitmap(pid);

            if (iconB == null) return null;


            using (var ms = new MemoryStream())
            {
                iconB.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }

        }

        public async Task<byte[]> GetAsync(string url, CancellationToken cancellationToken = default) => null;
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
