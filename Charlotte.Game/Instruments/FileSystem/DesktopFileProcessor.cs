using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using osuTK;

namespace Charlotte.Game.Instruments.FileSystem
{
    public class DesktopFileProcessor
    {
        private int monitorIndex;
        private string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        static private string recordPath;
        public static JArray RecordJson;

        public DesktopFileProcessor(int monitorIndex)
        {
            this.monitorIndex = monitorIndex;
            recordPath = Path.Combine(desktopPath, "CharlotteDesktop.json");
            RecordJson = ReadRecordFile();
        }

        public void ChangeFilePosition(string name, int monitor, Vector2 pos)
        {
            // пример изменения позиции в записи по имени
            var obj = RecordJson.Children<JObject>()
                        .FirstOrDefault(o => (string)o["name"] == name);
            if (obj != null)
            {
                // допустим, хотим обновить поле gridPos, можно форматировать как нужно
                obj["monitor"] = monitor;
                obj["gridPos"] = $"{pos.X}|{pos.Y}";
                SyncLocalStuctWithDisk();
            }
        }

        private static readonly object fileLock = new object();
        private static void SyncLocalStuctWithDisk()
        {
            lock (fileLock)
            {
                try
                {
                    if (File.Exists(recordPath))
                    {
                        File.SetAttributes(recordPath, FileAttributes.Normal);
                    }

                    File.WriteAllText(recordPath, RecordJson.ToString());
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка записи файла: {ex.Message}");
                    throw;
                }
            }
        }

        private JArray ReadRecordFile()
        {
            if (!File.Exists(recordPath))
            {
                File.WriteAllText(recordPath, "[]");
                File.SetAttributes(recordPath, FileAttributes.Hidden);
                return new JArray();
            }
            string jsonString = File.ReadAllText(recordPath);
            try
            {
                if (string.IsNullOrWhiteSpace(jsonString))
                    return new JArray();

                JArray json = JArray.Parse(jsonString);
                return json;
            }
            catch
            {
                return new JArray();
            }
        }

        public JObject FileFromRecordData(string name)
        {
            return RecordJson.Children<JObject>()
                .FirstOrDefault(o => (string)o["name"] == name);
        }

        public static void ChangePosition(Vector2 pos, int monitor, string name)
        {
            var obj = RecordJson.Children<JObject>()
                        .FirstOrDefault(o => (string)o["name"] == name);

            if (obj != null)
            {
                obj["monitor"] = monitor;
                obj["gridPos"] = $"{pos.X}|{pos.Y}";
                //SyncLocalStuctWithDisk();
            }
        }

        public void CreateRecord(string name, TargetIcoSurfaceType type, dynamic monitor = null)
        {
            bool exists = RecordJson.Children<JObject>().Any(obj => (string)obj["name"] == name);
            if (exists) return;

            JObject fileData = new JObject
            {
                ["name"] = name,
                ["type"] = (int)type,
                ["monitor"] = monitor == null ? 0 : (int)monitor,
                ["gridPos"] = "-1|-1"
            };
            RecordJson.Add(fileData);
            SyncLocalStuctWithDisk();
        }

        public Dictionary<string, JObject> TryGetFilesDesktopData()
        {
            Dictionary<string, JObject> files = new();
            foreach (var obj in RecordJson.Children<JObject>())
            {
                var name = (string)obj["name"];
                if (!string.IsNullOrEmpty(name))
                {
                    files[name] = obj;
                }
            }
            return files;
        }

        public static (int monitor, Vector2 gridPos)? GetPosViaName(string name)
        {
            var obj = RecordJson.Children<JObject>()
                                .FirstOrDefault(o => (string)o["name"] == name);

            if (obj == null)
                return null;

            int monitor = obj.Value<int>("monitor");

            string gridPosStr = obj.Value<string>("gridPos");
            Vector2 gridPos = new Vector2(0, 0);

            if (!string.IsNullOrEmpty(gridPosStr))
            {
                var parts = gridPosStr.Split('|');
                if (parts.Length == 2)
                {
                    if (float.TryParse(parts[0], out float x) && float.TryParse(parts[1], out float y))
                    {
                        gridPos = new Vector2(x, y);
                    }
                }
            }

            return (monitor, gridPos);
        }

        public Dictionary<string, TargetIcoSurfaceInfo> PrepareIcons()
        {
            Dictionary<string, TargetIcoSurfaceInfo> DesktopIcons = new();
            Dictionary<string, JObject> DesktopRecord = TryGetFilesDesktopData();

            string[] directories = Directory.GetDirectories(desktopPath);
            string[] files = Directory.GetFiles(desktopPath);

            string[] missedDirs = directories.Where(i => !DesktopRecord.ContainsKey(Path.GetFileName(i))).ToArray();
            string[] missedFiles = files.Where(i => !DesktopRecord.ContainsKey(Path.GetFileName(i)) && Path.GetFileName(i) != "CharlotteDesktop.json").ToArray();

            foreach (var item in missedDirs)
            {
                CreateRecord(Path.GetFileName(item), TargetIcoSurfaceType.folder);
            }

            foreach (var item in missedFiles)
            {
                CreateRecord(Path.GetFileName(item), TargetIcoSurfaceType.file);
            }

            foreach (var obj in RecordJson.Children<JObject>())
            {
                if (obj.Value<int>("monitor") == monitorIndex)
                {
                    DesktopIcons[obj.Value<string>("name")] = new TargetIcoSurfaceInfo(
                        obj.Value<string>("name"),
                        (TargetIcoSurfaceType)obj.Value<int>("type")
                    );
                }
            }

            return DesktopIcons;
        }
    }
}
