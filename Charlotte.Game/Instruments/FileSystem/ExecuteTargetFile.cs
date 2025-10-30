using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Charlotte.Game.Instruments.FileSystem
{
    public static class ExecuteTargetFile
    {
        [DllImport("Shlwapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern uint AssocQueryString(
            AssocF flags,
            AssocStr str,
            string pszAssoc,
            string pszExtra,
            [Out] StringBuilder pszOut,
            ref uint pcchOut);

        [Flags]
        enum AssocF
        {
            None = 0
        }

        enum AssocStr
        {
            Executable = 2
        }

        private static string GetAssociatedExecutable(string fileExtension)
        {
            uint length = 0;
            uint ret = AssocQueryString(AssocF.None, AssocStr.Executable, fileExtension, null, null, ref length);

            if (ret != 1 && ret != 0)
                return null;

            if (length == 0)
                return null;

            var sb = new StringBuilder((int)length);
            ret = AssocQueryString(AssocF.None, AssocStr.Executable, fileExtension, null, sb, ref length);

            return ret == 0 ? sb.ToString() : null;
        }

        public static async Task OpenTargetFileAsync(string path, string name, int timeoutMs = 4500)
        {
            string extension = Path.GetExtension(path);
            string executablePath = GetAssociatedExecutable(extension);

            using CancellationTokenSource cts = new CancellationTokenSource(timeoutMs);

            try
            {
                await Task.Run(() =>
                {
                    if (!string.IsNullOrWhiteSpace(executablePath))
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = executablePath,
                                Arguments = $"\"{path}\"",
                                UseShellExecute = false
                            });
                            return;
                        }
                        catch {}
                    }

                    try
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = path,
                            UseShellExecute = true
                        });
                    }
                    catch { }

                }, cts.Token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {

            }
        }
    }
}
