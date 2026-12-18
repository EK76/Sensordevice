using MQTTnet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Sensordevice
{
    public partial class FormWeatherData : Form
    {

        private void RoundPanel(Panel panel, int radius)
        {
            if (panel.Width <= 0 || panel.Height <= 0)
                return;

            int diameter = Math.Min(radius * 2,
                Math.Min(panel.Width, panel.Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(panel.Width - diameter, 0,
                            diameter, diameter, 270, 90);
                path.AddArc(panel.Width - diameter,
                            panel.Height - diameter,
                            diameter, diameter, 0, 90);
                path.AddArc(0, panel.Height - diameter,
                            diameter, diameter, 90, 90);

                path.CloseFigure();

                Region oldRegion = panel.Region;
                panel.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }
        public static FormWeatherData Instance;

        public FormWeatherData()
        {
            InitializeComponent();
           /* SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = this.labelWeatherData.BackColor;
            this.menuStrip1.BackColor = this.menuStrip1.BackColor;
            this.TransparencyKey = this.labelWeatherData.BackColor;
            this.TransparencyKey = this.menuStrip1.BackColor;
            Instance = this;*/
            this.BackColor = Color.FromArgb(245, 247, 250);

            RoundPanel(panelTemp, 20);
            RoundPanel(panelHum, 20);

            panelTemp.Resize += (s, e) =>
                RoundPanel(panelTemp, 20);

            panelHum.Resize += (s, e) =>
                RoundPanel(panelHum, 20);
        }

        private MqttClient mqttClient;

        private async Task StartMqttAsync()
        {
            var factory = new MqttClientFactory();
            mqttClient = (MqttClient)factory.CreateMqttClient();

            mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                string topic = e.ApplicationMessage.Topic;
                string message = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

                BeginInvoke(() =>
                {
                    var pos = message.IndexOf('|');
                    var dateMessage = message.Substring(1, 15);
                    var tempMessage = message.Substring(16, pos-16);
                    var humMessage = message.Substring(pos + 1).Trim();
                    labelDate.Text = dateMessage;
                    labelTemp.Text = tempMessage;
                    labeHum.Text = humMessage;
                });

                return Task.CompletedTask;
            };

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer("Sensordevice", 1883)
                .Build();

            await mqttClient.ConnectAsync(options);

            await mqttClient.SubscribeAsync("weatherdata");
        }
 
      
        private async void FormWeatherData_LoadAsync(object sender, EventArgs e)
        {
            await StartMqttAsync();
            pictureBoxDate.Image = System.Drawing.Image.FromFile("Pictures\\calender.png");
            pictureBoxTemp.Image = System.Drawing.Image.FromFile("Pictures\\temp.png");
            pictureBoxHum.Image = System.Drawing.Image.FromFile("Pictures\\hum.png");
        }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void fullVersionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMain mainForm = new FormMain();
            mainForm.Show();
        }
    }
}
