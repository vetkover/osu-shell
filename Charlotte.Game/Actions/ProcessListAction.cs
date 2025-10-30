using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using osu.Framework.Graphics.Containers;

namespace Charlotte.Game.Actions
{
    public partial class ProcessListAction : CompositeDrawable
    {
        public event Action ProcessChanged;

        public ProcessListAction()
        {
            var startQuery = new WqlEventQuery("SELECT * FROM Win32_ProcessStartTrace");
            using var startWatcher = new ManagementEventWatcher(startQuery);
            startWatcher.EventArrived += (sender, e) =>
            {
                ProcessChanged.Invoke();
            };
            startWatcher.Start();

            // Слушаем завершение процессов
            var stopQuery = new WqlEventQuery("SELECT * FROM Win32_ProcessStopTrace");
            using var stopWatcher = new ManagementEventWatcher(stopQuery);
            stopWatcher.EventArrived += (sender, e) =>
            {
                ProcessChanged.Invoke();
            };
            stopWatcher.Start();
        }

        public void ProcessWasChanged()
        {
            ProcessChanged.Invoke();
        }
    }
}
