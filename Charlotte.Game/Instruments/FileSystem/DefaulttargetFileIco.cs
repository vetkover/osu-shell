using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Charlotte.Game.Instruments.FileSystem
{


    internal class DefaultTargetFileIco
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void SHCreateItemFromParsingName(
    [In][MarshalAs(UnmanagedType.LPWStr)] string pszPath,
    IBindCtx pbc,
    [In] ref Guid riid,
    [Out][MarshalAs(UnmanagedType.Interface)] out IShellItem shellItem);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [ComImport]
        [Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItem
        {
            // Методы не нужны — используем только для получения IShellItemImageFactory
        }

        [ComImport]
        [Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IShellItemImageFactory
        {
            void GetImage(SIZE size, SIIGBF flags, out IntPtr phbm);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SIZE
        {
            public int Cx;
            public int Cy;

            public SIZE(int width, int height)
            {
                Cx = width;
                Cy = height;
            }
        }

        [Flags]
        public enum SIIGBF
        {
            SIIGBF_RESIZETOFIT = 0x00,
            SIIGBF_BIGGERSIZEOK = 0x01,
            SIIGBF_MEMORYONLY = 0x02,
            SIIGBF_ICONONLY = 0x04,
            SIIGBF_THUMBNAILONLY = 0x08,
            SIIGBF_INCACHEONLY = 0x10,
            SIIGBF_CROPTOSQUARE = 0x20,
            SIIGBF_WANTCOLOR = 0x40,
            SIIGBF_ALPHA = 0x80,          // Иногда используют этот, зависит от определения
            SIIGBF_SCALEUP = 0x100,
            SIIGBF_ICONBACKGROUND = 0x128,
            SIIGBF_WANTALPHA = 0x200      // Важно — именно этот для альфа
        }

        /// <summary>
        /// Получает иконку файла в виде Bitmap с высоким разрешением (до 256x256).
        /// </summary>
        /// <param name="filePath">Полный путь к файлу (например, .iso, .exe, .mp4)</param>
        /// <param name="size">Желаемый размер иконки (например, 256)</param>
        /// <returns>Bitmap с иконкой или null, если не удалось</returns>
        public static Bitmap? GetHighResIcon(string filePath, int size = 120)
        {
            Guid iid = typeof(IShellItemImageFactory).GUID;

            try
            {
                SHCreateItemFromParsingName(filePath, null, ref iid, out IShellItem shellItem);
                var factory = (IShellItemImageFactory)shellItem;

                factory.GetImage(new SIZE(size, size), SIIGBF.SIIGBF_WANTALPHA, out IntPtr hBitmap);

                if (hBitmap == IntPtr.Zero)
                    return null;

                using (var tmp = Image.FromHbitmap(hBitmap))
                {
                    DeleteObject(hBitmap);

                    Bitmap bmp = new Bitmap(tmp.Width, tmp.Height, PixelFormat.Format32bppArgb);
                    using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
                        g.DrawImage(tmp, 0, 0);

                    Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                    BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);

                    unsafe
                    {
                        byte* ptr = (byte*)data.Scan0;

                        for (int y = 0; y < data.Height; y++)
                        {
                            for (int x = 0; x < data.Width; x++)
                            {
                                byte* pixel = ptr + y * data.Stride + x * 4;

                                byte b = pixel[0];
                                byte g = pixel[1];
                                byte r = pixel[2];
                                byte a = pixel[3];


                                if (r == 0 && g == 0 && b == 0)
                                {
                                    pixel[3] = 0;
                                }
                            }
                        }
                    }

                    bmp.UnlockBits(data);
                    return bmp;
                }
            }
            catch
            {
                return null;
            }
        }


    }
}
