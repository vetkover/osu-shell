using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Charlotte.Game;
using osu.Framework;
using osu.Framework.Platform;

namespace Charlotte.Desktop
{
    public static class Program
    {
        public static void Main()
        {
            using (GameHost host = Host.GetSuitableDesktopHost(@"Charlotte"))
            {
                using (osu.Framework.Game game = new CharlotteGame())
                {

                    host.Run(game);
                }
            }
        }

        
    }

    public static class OpenFile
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
            None = 0,
            Init_NoRemapCLSID = 0x1,
            Init_ByExeName = 0x2,
            Open_ByExeName = 0x2,
            Init_DefaultToStar = 0x4,
            Init_DefaultToFolder = 0x8,
            NoUserSettings = 0x10,
            NoTruncate = 0x20,
            Verify = 0x40,
            RemapRunDll = 0x80,
            NoFixUps = 0x100,
            IgnoreBaseClass = 0x200
        }

        enum AssocStr
        {
            Command = 1,
            Executable,
            FriendlyDocName,
            FriendlyAppName,
            NoOpen,
            ShellNewValue,
            DDECommand,
            DDEIfExec,
            DDEApplication,
            DDETopic,
            InfoTip,
            QuickTip,
            TileInfo,
            ContentType,
            DefaultIcon,
            ShellExtension,
            DropTarget,
            DelegateExecute,
            SupportedUriProtocols,
            ProgID,
            AppID,
            AppPublisher,
            AppIconReference,
            Max
        }

        static string GetAssociatedExecutable(string fileExtension)
        {
            uint length = 0;
            AssocQueryString(AssocF.None, AssocStr.Executable, fileExtension, null, null, ref length);
            StringBuilder sb = new StringBuilder((int)length);

            uint ret = AssocQueryString(AssocF.None, AssocStr.Executable, fileExtension, null, sb, ref length);
            if (ret != 0)
                throw new System.ComponentModel.Win32Exception();

            return sb.ToString();
        }
    }
}
