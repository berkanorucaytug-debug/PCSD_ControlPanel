namespace PCSD_ControlPanel
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            labelCpuTemp = new Label();
            labelCpuLoad = new Label();
            labelGpuTemp = new Label();
            labelGpuLoad = new Label();
            labelRamLoad = new Label();
            labelRamUsed = new Label();
            txtIp = new TextBox();
            btnBaslat = new Button();
            btnDurdur = new Button();
            SuspendLayout();

            // labelCpuTemp
            labelCpuTemp.AutoSize = true;
            labelCpuTemp.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelCpuTemp.Location = new Point(20, 20);
            labelCpuTemp.Name = "labelCpuTemp";
            labelCpuTemp.Size = new Size(170, 20);
            labelCpuTemp.Text = "CPU Sıcaklık: --°C";

            // labelCpuLoad
            labelCpuLoad.AutoSize = true;
            labelCpuLoad.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelCpuLoad.Location = new Point(20, 60);
            labelCpuLoad.Name = "labelCpuLoad";
            labelCpuLoad.Size = new Size(170, 20);
            labelCpuLoad.Text = "CPU Kullanım: --%";

            // labelGpuTemp
            labelGpuTemp.AutoSize = true;
            labelGpuTemp.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelGpuTemp.Location = new Point(20, 100);
            labelGpuTemp.Name = "labelGpuTemp";
            labelGpuTemp.Size = new Size(170, 20);
            labelGpuTemp.Text = "GPU Sıcaklık: --°C";

            // labelGpuLoad
            labelGpuLoad.AutoSize = true;
            labelGpuLoad.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelGpuLoad.Location = new Point(20, 140);
            labelGpuLoad.Name = "labelGpuLoad";
            labelGpuLoad.Size = new Size(170, 20);
            labelGpuLoad.Text = "GPU Kullanım: --%";

            // labelRamLoad
            labelRamLoad.AutoSize = true;
            labelRamLoad.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelRamLoad.Location = new Point(20, 180);
            labelRamLoad.Name = "labelRamLoad";
            labelRamLoad.Size = new Size(170, 20);
            labelRamLoad.Text = "RAM Kullanım: --%";

            // labelRamUsed
            labelRamUsed.AutoSize = true;
            labelRamUsed.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            labelRamUsed.Location = new Point(20, 220);
            labelRamUsed.Name = "labelRamUsed";
            labelRamUsed.Size = new Size(200, 20);
            labelRamUsed.Text = "Kullanılan RAM: -- MB";

            // txtIp
            txtIp.Font = new Font("Segoe UI", 10F);
            txtIp.Location = new Point(20, 260);
            txtIp.Name = "txtIp";
            txtIp.PlaceholderText = "ws://192.168.1.50:81/";
            txtIp.Size = new Size(250, 25);

            // btnBaslat
            btnBaslat.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            btnBaslat.Location = new Point(20, 300);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(120, 40);
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            btnBaslat.Click += btnBaslat_Click;

            // btnDurdur
            btnDurdur.Font = new Font("Ink Free", 12F, FontStyle.Bold);
            btnDurdur.Location = new Point(150, 300);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(120, 40);
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            btnDurdur.Click += btnDurdur_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(350, 380);
            Controls.Add(labelCpuTemp);
            Controls.Add(labelCpuLoad);
            Controls.Add(labelGpuTemp);
            Controls.Add(labelGpuLoad);
            Controls.Add(labelRamLoad);
            Controls.Add(labelRamUsed);
            Controls.Add(txtIp);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Name = "Form1";
            Text = "PCSD Control Panel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCpuTemp;
        private Label labelCpuLoad;
        private Label labelGpuTemp;
        private Label labelGpuLoad;
        private Label labelRamLoad;
        private Label labelRamUsed;
        private TextBox txtIp;
        private Button btnBaslat;
        private Button btnDurdur;
    }
}
