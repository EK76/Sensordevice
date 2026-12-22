namespace Sensordevice
{
    partial class FormMain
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            deleteRowsToolStripMenuItem = new ToolStripMenuItem();
            deleteRows2ToolStripMenuItem = new ToolStripMenuItem();
            deleteRowsNth2 = new ToolStripMenuItem();
            deleteRowsNth3 = new ToolStripMenuItem();
            deleteRowsNth4 = new ToolStripMenuItem();
            deleteRowsNth5 = new ToolStripMenuItem();
            clearDataToolStripMenuItem = new ToolStripMenuItem();
            toolsToolStripMenuItem = new ToolStripMenuItem();
            restoreDatabaseToolStripMenuItem = new ToolStripMenuItem();
            backupDatabaseToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            setDelayToolStripMenuItem = new ToolStripMenuItem();
            minutesToolStripMenuItem = new ToolStripMenuItem();
            hourToolStripMenuItem = new ToolStripMenuItem();
            hoursToolStripMenuItem = new ToolStripMenuItem();
            logNumberToolStripMenuItem = new ToolStripMenuItem();
            logNumberToolStripComboBox = new ToolStripComboBox();
            clearDatabaseToolStripMenuItem = new ToolStripMenuItem();
            modifyTableToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripSeparator();
            controlDeviceToolStripMenuItem = new ToolStripMenuItem();
            updateDeviceToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            restartDeviceToolStripMenuItem = new ToolStripMenuItem();
            shutdownDeviceToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            restartServiceToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            graphToolStripMenuItem = new ToolStripMenuItem();
            fontSizeToolStripMenuItem = new ToolStripMenuItem();
            smallToolStripMenuItem = new ToolStripMenuItem();
            mediumToolStripMenuItem = new ToolStripMenuItem();
            largeToolStripMenuItem = new ToolStripMenuItem();
            logsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            listViewData = new ListView();
            columnHeaderTemp = new ColumnHeader();
            columnHeaderHum = new ColumnHeader();
            columnHeaderDate = new ColumnHeader();
            dateTimePickerStartDate = new DateTimePicker();
            dateTimePickerEndDate = new DateTimePicker();
            labelDateStart = new Label();
            labelEndDate = new Label();
            buttonSearch = new Button();
            fontDialog1 = new FontDialog();
            buttonSetDate = new Button();
            toolStripStatusLabelRows = new ToolStripStatusLabel();
            toolStripStatusLabelLocation = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            statusStrip1 = new StatusStrip();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, toolsToolStripMenuItem, viewToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(907, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(103, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Enabled = false;
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(103, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(103, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { deleteRowsToolStripMenuItem, deleteRows2ToolStripMenuItem, clearDataToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // deleteRowsToolStripMenuItem
            // 
            deleteRowsToolStripMenuItem.Enabled = false;
            deleteRowsToolStripMenuItem.Name = "deleteRowsToolStripMenuItem";
            deleteRowsToolStripMenuItem.Size = new Size(180, 22);
            deleteRowsToolStripMenuItem.Text = "Remove Rows";
            deleteRowsToolStripMenuItem.Click += deleteRowsToolStripMenuItem_Click;
            // 
            // deleteRows2ToolStripMenuItem
            // 
            deleteRows2ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { deleteRowsNth2, deleteRowsNth3, deleteRowsNth4, deleteRowsNth5 });
            deleteRows2ToolStripMenuItem.Enabled = false;
            deleteRows2ToolStripMenuItem.Name = "deleteRows2ToolStripMenuItem";
            deleteRows2ToolStripMenuItem.Size = new Size(180, 22);
            deleteRows2ToolStripMenuItem.Text = "Remove Nth Row";
            // 
            // deleteRowsNth2
            // 
            deleteRowsNth2.Name = "deleteRowsNth2";
            deleteRowsNth2.Size = new Size(180, 22);
            deleteRowsNth2.Text = "2";
            deleteRowsNth2.Click += deleteRowsNth2_Click;
            // 
            // deleteRowsNth3
            // 
            deleteRowsNth3.Name = "deleteRowsNth3";
            deleteRowsNth3.Size = new Size(180, 22);
            deleteRowsNth3.Text = "3";
            deleteRowsNth3.Click += deleteRowsNth3_Click;
            // 
            // deleteRowsNth4
            // 
            deleteRowsNth4.Name = "deleteRowsNth4";
            deleteRowsNth4.Size = new Size(180, 22);
            deleteRowsNth4.Text = "4";
            deleteRowsNth4.Click += deleteRowsNth4_Click;
            // 
            // deleteRowsNth5
            // 
            deleteRowsNth5.Name = "deleteRowsNth5";
            deleteRowsNth5.Size = new Size(180, 22);
            deleteRowsNth5.Text = "5";
            deleteRowsNth5.Click += deleteRowsNth5_Click;
            // 
            // clearDataToolStripMenuItem
            // 
            clearDataToolStripMenuItem.Enabled = false;
            clearDataToolStripMenuItem.Name = "clearDataToolStripMenuItem";
            clearDataToolStripMenuItem.Size = new Size(180, 22);
            clearDataToolStripMenuItem.Text = "Clear Data";
            clearDataToolStripMenuItem.Click += clearDataToolStripMenuItem_Click;
            // 
            // toolsToolStripMenuItem
            // 
            toolsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { restoreDatabaseToolStripMenuItem, backupDatabaseToolStripMenuItem, toolStripSeparator1, setDelayToolStripMenuItem, logNumberToolStripMenuItem, clearDatabaseToolStripMenuItem, modifyTableToolStripMenuItem, toolStripMenuItem3, controlDeviceToolStripMenuItem });
            toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            toolsToolStripMenuItem.Size = new Size(47, 20);
            toolsToolStripMenuItem.Text = "Tools";
            toolsToolStripMenuItem.Click += toolsToolStripMenuItem_Click;
            // 
            // restoreDatabaseToolStripMenuItem
            // 
            restoreDatabaseToolStripMenuItem.Name = "restoreDatabaseToolStripMenuItem";
            restoreDatabaseToolStripMenuItem.Size = new Size(164, 22);
            restoreDatabaseToolStripMenuItem.Text = "Restore Database";
            restoreDatabaseToolStripMenuItem.Click += restoreDatabaseToolStripMenuItem_Click_1;
            // 
            // backupDatabaseToolStripMenuItem
            // 
            backupDatabaseToolStripMenuItem.Name = "backupDatabaseToolStripMenuItem";
            backupDatabaseToolStripMenuItem.Size = new Size(164, 22);
            backupDatabaseToolStripMenuItem.Text = "Backup Database";
            backupDatabaseToolStripMenuItem.Click += backupDatabaseToolStripMenuItem_Click_1;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(161, 6);
            // 
            // setDelayToolStripMenuItem
            // 
            setDelayToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { minutesToolStripMenuItem, hourToolStripMenuItem, hoursToolStripMenuItem });
            setDelayToolStripMenuItem.Name = "setDelayToolStripMenuItem";
            setDelayToolStripMenuItem.Size = new Size(164, 22);
            setDelayToolStripMenuItem.Text = "Set Delay Time";
            // 
            // minutesToolStripMenuItem
            // 
            minutesToolStripMenuItem.Name = "minutesToolStripMenuItem";
            minutesToolStripMenuItem.Size = new Size(132, 22);
            minutesToolStripMenuItem.Text = "30 minutes";
            minutesToolStripMenuItem.Click += minutesToolStripMenuItem_Click;
            // 
            // hourToolStripMenuItem
            // 
            hourToolStripMenuItem.Name = "hourToolStripMenuItem";
            hourToolStripMenuItem.Size = new Size(132, 22);
            hourToolStripMenuItem.Text = "1 hour";
            hourToolStripMenuItem.Click += hourToolStripMenuItem_Click;
            // 
            // hoursToolStripMenuItem
            // 
            hoursToolStripMenuItem.Name = "hoursToolStripMenuItem";
            hoursToolStripMenuItem.Size = new Size(132, 22);
            hoursToolStripMenuItem.Text = "2 hours";
            hoursToolStripMenuItem.Click += hoursToolStripMenuItem_Click;
            // 
            // logNumberToolStripMenuItem
            // 
            logNumberToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logNumberToolStripComboBox });
            logNumberToolStripMenuItem.Name = "logNumberToolStripMenuItem";
            logNumberToolStripMenuItem.Size = new Size(164, 22);
            logNumberToolStripMenuItem.Text = "Set Log Number";
            // 
            // logNumberToolStripComboBox
            // 
            logNumberToolStripComboBox.Items.AddRange(new object[] { "50", "100", "150", "200" });
            logNumberToolStripComboBox.Name = "logNumberToolStripComboBox";
            logNumberToolStripComboBox.Size = new Size(121, 23);
            logNumberToolStripComboBox.TextChanged += logNumberToolStripComboBox_TextChanged;
            // 
            // clearDatabaseToolStripMenuItem
            // 
            clearDatabaseToolStripMenuItem.Name = "clearDatabaseToolStripMenuItem";
            clearDatabaseToolStripMenuItem.Size = new Size(164, 22);
            clearDatabaseToolStripMenuItem.Text = "ClearTable";
            clearDatabaseToolStripMenuItem.Click += clearDatabaseToolStripMenuItem_Click_1;
            // 
            // modifyTableToolStripMenuItem
            // 
            modifyTableToolStripMenuItem.Name = "modifyTableToolStripMenuItem";
            modifyTableToolStripMenuItem.Size = new Size(164, 22);
            modifyTableToolStripMenuItem.Text = "Modify Table";
            modifyTableToolStripMenuItem.Click += modifyTableToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(161, 6);
            // 
            // controlDeviceToolStripMenuItem
            // 
            controlDeviceToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { updateDeviceToolStripMenuItem, toolStripMenuItem2, restartDeviceToolStripMenuItem, shutdownDeviceToolStripMenuItem, toolStripMenuItem1, restartServiceToolStripMenuItem });
            controlDeviceToolStripMenuItem.Name = "controlDeviceToolStripMenuItem";
            controlDeviceToolStripMenuItem.Size = new Size(164, 22);
            controlDeviceToolStripMenuItem.Text = "Control Device";
            // 
            // updateDeviceToolStripMenuItem
            // 
            updateDeviceToolStripMenuItem.Name = "updateDeviceToolStripMenuItem";
            updateDeviceToolStripMenuItem.Size = new Size(166, 22);
            updateDeviceToolStripMenuItem.Text = "Update Device";
            updateDeviceToolStripMenuItem.Click += updateDeviceToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(163, 6);
            // 
            // restartDeviceToolStripMenuItem
            // 
            restartDeviceToolStripMenuItem.Name = "restartDeviceToolStripMenuItem";
            restartDeviceToolStripMenuItem.Size = new Size(166, 22);
            restartDeviceToolStripMenuItem.Text = "Restart Device";
            restartDeviceToolStripMenuItem.Click += restartDeviceToolStripMenuItem_Click;
            // 
            // shutdownDeviceToolStripMenuItem
            // 
            shutdownDeviceToolStripMenuItem.Name = "shutdownDeviceToolStripMenuItem";
            shutdownDeviceToolStripMenuItem.Size = new Size(166, 22);
            shutdownDeviceToolStripMenuItem.Text = "Shutdown Device";
            shutdownDeviceToolStripMenuItem.Click += shutdownDeviceToolStripMenuItem_Click_1;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(163, 6);
            // 
            // restartServiceToolStripMenuItem
            // 
            restartServiceToolStripMenuItem.Name = "restartServiceToolStripMenuItem";
            restartServiceToolStripMenuItem.Size = new Size(166, 22);
            restartServiceToolStripMenuItem.Text = "Restart Service";
            restartServiceToolStripMenuItem.Click += restartServiceToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { graphToolStripMenuItem, fontSizeToolStripMenuItem, logsToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // graphToolStripMenuItem
            // 
            graphToolStripMenuItem.Enabled = false;
            graphToolStripMenuItem.Name = "graphToolStripMenuItem";
            graphToolStripMenuItem.Size = new Size(180, 22);
            graphToolStripMenuItem.Text = "Graph";
            graphToolStripMenuItem.Click += graphToolStripMenuItem_Click;
            // 
            // fontSizeToolStripMenuItem
            // 
            fontSizeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { smallToolStripMenuItem, mediumToolStripMenuItem, largeToolStripMenuItem });
            fontSizeToolStripMenuItem.Name = "fontSizeToolStripMenuItem";
            fontSizeToolStripMenuItem.Size = new Size(180, 22);
            fontSizeToolStripMenuItem.Text = "Font Size";
            // 
            // smallToolStripMenuItem
            // 
            smallToolStripMenuItem.Name = "smallToolStripMenuItem";
            smallToolStripMenuItem.Size = new Size(119, 22);
            smallToolStripMenuItem.Text = "Small";
            smallToolStripMenuItem.Click += smallToolStripMenuItem_Click;
            // 
            // mediumToolStripMenuItem
            // 
            mediumToolStripMenuItem.Checked = true;
            mediumToolStripMenuItem.CheckState = CheckState.Checked;
            mediumToolStripMenuItem.Name = "mediumToolStripMenuItem";
            mediumToolStripMenuItem.Size = new Size(119, 22);
            mediumToolStripMenuItem.Text = "Medium";
            mediumToolStripMenuItem.Click += mediumToolStripMenuItem_Click;
            // 
            // largeToolStripMenuItem
            // 
            largeToolStripMenuItem.Name = "largeToolStripMenuItem";
            largeToolStripMenuItem.Size = new Size(119, 22);
            largeToolStripMenuItem.Text = "Large";
            largeToolStripMenuItem.Click += largeToolStripMenuItem_Click;
            // 
            // logsToolStripMenuItem
            // 
            logsToolStripMenuItem.Name = "logsToolStripMenuItem";
            logsToolStripMenuItem.Size = new Size(180, 22);
            logsToolStripMenuItem.Text = "Logs";
            logsToolStripMenuItem.Click += logsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // listViewData
            // 
            listViewData.Columns.AddRange(new ColumnHeader[] { columnHeaderTemp, columnHeaderHum, columnHeaderDate });
            listViewData.Font = new Font("Segoe UI", 16F);
            listViewData.Location = new Point(0, 76);
            listViewData.Name = "listViewData";
            listViewData.Size = new Size(907, 1010);
            listViewData.TabIndex = 1;
            listViewData.UseCompatibleStateImageBehavior = false;
            listViewData.View = View.Details;
            listViewData.ColumnClick += listViewData_ColumnClick;
            listViewData.SelectedIndexChanged += listViewData_SelectedIndexChanged;
            // 
            // columnHeaderTemp
            // 
            columnHeaderTemp.Text = "Temperature";
            columnHeaderTemp.Width = 340;
            // 
            // columnHeaderHum
            // 
            columnHeaderHum.Text = "Humidity";
            columnHeaderHum.Width = 300;
            // 
            // columnHeaderDate
            // 
            columnHeaderDate.Text = "Date created";
            columnHeaderDate.Width = 300;
            // 
            // dateTimePickerStartDate
            // 
            dateTimePickerStartDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dateTimePickerStartDate.Format = DateTimePickerFormat.Custom;
            dateTimePickerStartDate.Location = new Point(12, 47);
            dateTimePickerStartDate.Name = "dateTimePickerStartDate";
            dateTimePickerStartDate.Size = new Size(93, 25);
            dateTimePickerStartDate.TabIndex = 2;
            dateTimePickerStartDate.Value = new DateTime(2025, 12, 2, 0, 0, 0, 0);
            dateTimePickerStartDate.ValueChanged += dateTimePickerStartDate_ValueChanged;
            // 
            // dateTimePickerEndDate
            // 
            dateTimePickerEndDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dateTimePickerEndDate.Format = DateTimePickerFormat.Custom;
            dateTimePickerEndDate.Location = new Point(143, 47);
            dateTimePickerEndDate.Name = "dateTimePickerEndDate";
            dateTimePickerEndDate.Size = new Size(90, 25);
            dateTimePickerEndDate.TabIndex = 3;
            dateTimePickerEndDate.CloseUp += dateTimePickerEndDate_CloseUp;
            // 
            // labelDateStart
            // 
            labelDateStart.AutoSize = true;
            labelDateStart.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelDateStart.Location = new Point(12, 29);
            labelDateStart.Name = "labelDateStart";
            labelDateStart.Size = new Size(111, 17);
            labelDateStart.TabIndex = 4;
            labelDateStart.Text = "Select start date.";
            // 
            // labelEndDate
            // 
            labelEndDate.AutoSize = true;
            labelEndDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            labelEndDate.Location = new Point(143, 29);
            labelEndDate.Name = "labelEndDate";
            labelEndDate.Size = new Size(106, 17);
            labelEndDate.TabIndex = 5;
            labelEndDate.Text = "Select end date.";
            // 
            // buttonSearch
            // 
            buttonSearch.Enabled = false;
            buttonSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonSearch.Location = new Point(263, 47);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 7;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonSetDate
            // 
            buttonSetDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            buttonSetDate.Location = new Point(357, 47);
            buttonSetDate.Name = "buttonSetDate";
            buttonSetDate.Size = new Size(111, 23);
            buttonSetDate.TabIndex = 9;
            buttonSetDate.Text = "Today's date";
            buttonSetDate.UseVisualStyleBackColor = true;
            buttonSetDate.Click += buttonSetDate_Click;
            // 
            // toolStripStatusLabelRows
            // 
            toolStripStatusLabelRows.Name = "toolStripStatusLabelRows";
            toolStripStatusLabelRows.Size = new Size(0, 17);
            // 
            // toolStripStatusLabelLocation
            // 
            toolStripStatusLabelLocation.Name = "toolStripStatusLabelLocation";
            toolStripStatusLabelLocation.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(0, 17);
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelRows, toolStripStatusLabelLocation, toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 1089);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(907, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(907, 1111);
            Controls.Add(buttonSetDate);
            Controls.Add(buttonSearch);
            Controls.Add(statusStrip1);
            Controls.Add(labelEndDate);
            Controls.Add(labelDateStart);
            Controls.Add(dateTimePickerEndDate);
            Controls.Add(dateTimePickerStartDate);
            Controls.Add(listViewData);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMain";
            ShowIcon = false;
            Text = "Sensor Device";
            Activated += FormMain_Activated;
            Load += FormMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem toolsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private DateTimePicker dateTimePickerStartDate;
        private DateTimePicker dateTimePickerEndDate;
        private Label labelDateStart;
        private Label labelEndDate;
        private Button buttonSearch;
        private ColumnHeader columnHeaderTemp;
        private ColumnHeader columnHeaderHum;
        private ColumnHeader columnHeaderDate;
        private ToolStripMenuItem fontSizeToolStripMenuItem;
        private ToolStripMenuItem smallToolStripMenuItem;
        private ToolStripMenuItem mediumToolStripMenuItem;
        private ToolStripMenuItem largeToolStripMenuItem;
        private FontDialog fontDialog1;
        private ToolStripMenuItem restoreDatabaseToolStripMenuItem;
        private ToolStripMenuItem backupDatabaseToolStripMenuItem;
        private ToolStripMenuItem clearDatabaseToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem deleteRowsNth2;
        private ToolStripMenuItem deleteRowsNth3;
        private ToolStripMenuItem deleteRowsNth4;
        private ToolStripMenuItem deleteRowsNth5;
        public ListView listViewData;
        public ToolStripMenuItem saveToolStripMenuItem;
        public ToolStripMenuItem graphToolStripMenuItem;
        public ToolStripMenuItem deleteRowsToolStripMenuItem;
        public ToolStripMenuItem clearDataToolStripMenuItem;
        public ToolStripMenuItem deleteRows2ToolStripMenuItem;
        private Button buttonSetDate;
        private ToolStripMenuItem setDelayToolStripMenuItem;
        private ToolStripMenuItem logsToolStripMenuItem;
        private ToolStripMenuItem logNumberToolStripMenuItem;
        private ToolStripMenuItem minutesToolStripMenuItem;
        private ToolStripMenuItem hourToolStripMenuItem;
        private ToolStripMenuItem hoursToolStripMenuItem;
        private ToolStripComboBox logNumberToolStripComboBox;
        private ToolStripMenuItem controlDeviceToolStripMenuItem;
        private ToolStripMenuItem restartDeviceToolStripMenuItem;
        private ToolStripMenuItem shutdownDeviceToolStripMenuItem;
        private ToolStripMenuItem modifyTableToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabelRows;
        private ToolStripStatusLabel toolStripStatusLabelLocation;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private StatusStrip statusStrip1;
        private ToolStripMenuItem updateDeviceToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem restartServiceToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem3;
        private ToolStripSeparator toolStripMenuItem2;
    }
}
