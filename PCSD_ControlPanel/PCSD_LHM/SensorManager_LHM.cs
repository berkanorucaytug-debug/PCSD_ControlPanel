using LibreHardwareMonitor.Hardware;

namespace PCSD_LHM
{
    public class SensorManager
    {
        private readonly Computer comp;

        private ISensor? cpuTemp;
        private ISensor? cpuLoad;
        private ISensor? gpuTemp;
        private ISensor? gpuLoad;
        private ISensor? ramLoad;
        private ISensor? ramUsed;

        public SensorManager()
        {
            comp = new Computer
            {
                IsCpuEnabled = true,
                IsGpuEnabled = true,
                IsMemoryEnabled = true
            };

            comp.Open();

            foreach (var hardware in comp.Hardware)
            {
                hardware.Update();
                AssignSensors(hardware);

                foreach (var sub in hardware.SubHardware)
                {
                    sub.Update();
                    AssignSensors(sub);
                }
            }
        }

        private void AssignSensors(IHardware hw)
        {
            foreach (var s in hw.Sensors)
            {
                string name = s.Name.ToLowerInvariant();

                // CPU TEMP
                if (s.SensorType == SensorType.Temperature &&
                   (name.Contains("package") || name.Contains("cpu") || name.Contains("core")))
                    cpuTemp ??= s;

                // CPU LOAD
                if (s.SensorType == SensorType.Load &&
                    (name.Contains("total") || name.Contains("cpu")))
                    cpuLoad ??= s;

                // GPU TEMP (Nvidia / AMD)
                if (s.SensorType == SensorType.Temperature &&
                    (name.Contains("gpu core") ||
                     name.Contains("hot spot") ||
                     name.Contains("edge") ||
                     name.Contains("gpu")))
                    gpuTemp ??= s;

                // GPU LOAD (Nvidia: Core Load / AMD: GPU Busy)
                if (s.SensorType == SensorType.Load &&
                    (name.Contains("gpu core") ||
                     name.Contains("gpu busy") ||
                     name.Contains("gpu")))
                    gpuLoad ??= s;

                // RAM LOAD
                if (s.SensorType == SensorType.Load &&
                    (name.Contains("memory") || name.Contains("ram")))
                    ramLoad ??= s;

                // RAM USED
                if (s.SensorType == SensorType.Data &&
                    (name.Contains("used") || name.Contains("memory used")))
                    ramUsed ??= s;
            }
        }

        public (int cpuTemp, int cpuLoad, int gpuTemp, int gpuLoad, int ramLoad, int ramUsedMb) GetSnapshot()
        {
            foreach (var hardware in comp.Hardware)
            {
                hardware.Update();
                foreach (var sub in hardware.SubHardware)
                    sub.Update();
            }

            int rtCpuTemp = (int)(cpuTemp?.Value ?? 0);
            int rtCpuLoad = (int)(cpuLoad?.Value ?? 0);
            int rtGpuTemp = (int)(gpuTemp?.Value ?? 0);
            int rtGpuLoad = (int)(gpuLoad?.Value ?? 0);
            int rtRamLoad = (int)(ramLoad?.Value ?? 0);
            int rtRamUsed = (int)(ramUsed?.Value ?? 0);

            return (rtCpuTemp, rtCpuLoad, rtGpuTemp, rtGpuLoad, rtRamLoad, rtRamUsed);
        }
    }
}
