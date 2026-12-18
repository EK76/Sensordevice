namespace Sensordevice
{
    partial class FormWeatherData
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            fullVersionToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            panelTemp = new Panel();
            labelText1 = new Label();
            labelTemp = new Label();
            pictureBoxTemp = new PictureBox();
            panelHum = new Panel();
            labelText2 = new Label();
            labeHum = new Label();
            pictureBoxHum = new PictureBox();
            panel1 = new Panel();
            labelDate = new Label();
            pictureBoxDate = new PictureBox();
            menuStrip1.SuspendLayout();
            panelTemp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTemp).BeginInit();
            panelHum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHum).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDate).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(448, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { fullVersionToolStripMenuItem, exitToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(37, 20);
            toolStripMenuItem1.Text = "File";
            // 
            // fullVersionToolStripMenuItem
            // 
            fullVersionToolStripMenuItem.Name = "fullVersionToolStripMenuItem";
            fullVersionToolStripMenuItem.Size = new Size(134, 22);
            fullVersionToolStripMenuItem.Text = "Full Version";
            fullVersionToolStripMenuItem.Click += fullVersionToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(134, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // panelTemp
            // 
            panelTemp.BackColor = Color.AliceBlue;
            panelTemp.Controls.Add(labelText1);
            panelTemp.Controls.Add(labelTemp);
            panelTemp.Controls.Add(pictureBoxTemp);
            panelTemp.Location = new Point(12, 81);
            panelTemp.Name = "panelTemp";
            panelTemp.Size = new Size(209, 100);
            panelTemp.TabIndex = 2;
            // 
            // labelText1
            // 
            labelText1.AutoSize = true;
            labelText1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelText1.Location = new Point(71, 4);
            labelText1.Name = "labelText1";
            labelText1.Size = new Size(136, 30);
            labelText1.TabIndex = 2;
            labelText1.Text = "Temperature";
            // 
            // labelTemp
            // 
            labelTemp.AutoSize = true;
            labelTemp.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelTemp.Location = new Point(58, 51);
            labelTemp.Name = "labelTemp";
            labelTemp.Size = new Size(0, 32);
            labelTemp.TabIndex = 1;
            // 
            // pictureBoxTemp
            // 
            pictureBoxTemp.BackgroundImageLayout = ImageLayout.None;
            pictureBoxTemp.Location = new Point(3, 3);
            pictureBoxTemp.Name = "pictureBoxTemp";
            pictureBoxTemp.Size = new Size(62, 45);
            pictureBoxTemp.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxTemp.TabIndex = 0;
            pictureBoxTemp.TabStop = false;
            // 
            // panelHum
            // 
            panelHum.BackColor = Color.Honeydew;
            panelHum.Controls.Add(labelText2);
            panelHum.Controls.Add(labeHum);
            panelHum.Controls.Add(pictureBoxHum);
            panelHum.Location = new Point(227, 81);
            panelHum.Name = "panelHum";
            panelHum.Size = new Size(214, 100);
            panelHum.TabIndex = 3;
            // 
            // labelText2
            // 
            labelText2.AutoSize = true;
            labelText2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            labelText2.Location = new Point(82, 4);
            labelText2.Name = "labelText2";
            labelText2.Size = new Size(105, 30);
            labelText2.TabIndex = 2;
            labelText2.Text = "Humitidy";
            // 
            // labeHum
            // 
            labeHum.AutoSize = true;
            labeHum.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labeHum.Location = new Point(71, 45);
            labeHum.Name = "labeHum";
            labeHum.Size = new Size(0, 32);
            labeHum.TabIndex = 1;
            // 
            // pictureBoxHum
            // 
            pictureBoxHum.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxHum.Location = new Point(3, 3);
            pictureBoxHum.Name = "pictureBoxHum";
            pictureBoxHum.Size = new Size(62, 50);
            pictureBoxHum.TabIndex = 0;
            pictureBoxHum.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(labelDate);
            panel1.Controls.Add(pictureBoxDate);
            panel1.Location = new Point(14, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 35);
            panel1.TabIndex = 4;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDate.Location = new Point(56, 10);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(116, 20);
            labelDate.TabIndex = 1;
            labelDate.Text = "Loading data....";
            // 
            // pictureBoxDate
            // 
            pictureBoxDate.Location = new Point(3, 0);
            pictureBoxDate.Name = "pictureBoxDate";
            pictureBoxDate.Size = new Size(37, 29);
            pictureBoxDate.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDate.TabIndex = 0;
            pictureBoxDate.TabStop = false;
            // 
            // FormWeatherData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 193);
            Controls.Add(panel1);
            Controls.Add(panelHum);
            Controls.Add(panelTemp);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormWeatherData";
            ShowIcon = false;
            Text = "Sensor Device";
            Load += FormWeatherData_LoadAsync;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelTemp.ResumeLayout(false);
            panelTemp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTemp).EndInit();
            panelHum.ResumeLayout(false);
            panelHum.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxHum).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem fullVersionToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Panel panelTemp;
        private Panel panelHum;
        private Panel panel1;
        private Label labelTemp;
        private PictureBox pictureBoxTemp;
        private Label labeHum;
        private PictureBox pictureBoxHum;
        private Label labelDate;
        private PictureBox pictureBoxDate;
        private Label labelText1;
        private Label labelText2;
    }
}