using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PCSD_LHM;

namespace PCSD_ControlPanel
{
    public partial class Form1 : Form
    {
        private SensorManager sensorManager;
        private WsSender? wsSender;
        private CancellationTokenSource? cts;

        public Form1()
        {
            InitializeComponent();
            sensorManager = new SensorManager();
        }

        private bool TryConnectWebSocket(string url)
        {
            try
            {
                wsSender = new WsSender(url);
                wsSender.Connect();

                MessageBox.Show("WebSocket baðlantýsý baþarýlý!",
                                "Baðlandý",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("WebSocket baðlantý hatasý:\n\n" + ex.Message,
                                "Baðlantý Hatasý",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void StartLoop(string wsUrl, int updateMs)
        {
            bool ok = TryConnectWebSocket(wsUrl);
            if (!ok)
            {
                MessageBox.Show("ESP’ye baðlanýlamýyor. IP ve aða baðlandýðýndan emin olun.");
                return;
            }

            Task.Run(() =>
            {
                while (cts != null && !cts.Token.IsCancellationRequested)
                {
                    var snap = sensorManager.GetSnapshot();

                    BeginInvoke(new Action(() =>
                    {
                        labelCpuTemp.Text = $"CPU Sýcaklýk: {snap.cpuTemp}°C";
                        labelCpuLoad.Text = $"CPU Kullaným: {snap.cpuLoad}%";
                        labelGpuTemp.Text = $"GPU Sýcaklýk: {snap.gpuTemp}°C";
                        labelGpuLoad.Text = $"GPU Kullaným: {snap.gpuLoad}%";
                        labelRamLoad.Text = $"RAM Kullaným: {snap.ramLoad}%";
                        labelRamUsed.Text = $"Kullanýlan RAM: {snap.ramUsedMb} MB";
                    }));

                    var payload = new
                    {
                        cpu = new { temperature = snap.cpuTemp, usage = snap.cpuLoad },
                        gpu = new { temperature = snap.gpuTemp, usage = snap.gpuLoad },
                        ram = new { load = snap.ramLoad, usedMb = snap.ramUsedMb }
                    };

                    // Baðlantý düþtüyse tekrar baðlan
                    if (wsSender != null)
                    {
                        if (!wsSender.IsConnected)
                        {
                            try { wsSender.Connect(); } catch { }
                        }

                        if (wsSender.IsConnected)
                        {
                            wsSender.SendJson(payload); // <-- DOÐRU GÖNDERÝM
                        }
                    }

                    Thread.Sleep(updateMs);
                }
            });
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            string url = txtIp.Text.Trim();

            if (!url.StartsWith("ws://"))
            {
                MessageBox.Show("Lütfen WebSocket adresini doðru formatta girin. (Örnek: ws://192.168.1.50:81/)");
                return;
            }

            cts = new CancellationTokenSource();
            StartLoop(url, 1000);
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            wsSender?.Dispose();

            MessageBox.Show("Durduruldu.");
        }
    }
}
