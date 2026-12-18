using CameraDevice;
using Google.Protobuf;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using MySqlX.XDevAPI;
using Renci.SshNet;
using Renci.SshNet.Common;
using secInfo;
using Syncfusion.DataSource;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sensordevice
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private ListViewColumnSorter lvwColumnSorter;



        public static string firstItem, lastItem, checkString, connString;
        public static List<string> listTemp = new List<string>();
        public static List<string> listHum = new List<string>();
        public static List<string> listDate = new List<string>();
        public static bool confirmed;
        string newStartDate, newEndDate, passwordString, currentDate, setDate;
        string showStartDate, showEndDate, firstDate;
        DateTime startDate, endDate, setDate2;
        int countItems, counterItems, showNumbers, number, delayValue, rowsValue;
        bool checkFile = true, setDevice = true, checkOnce;
        string user = "sensoruser";
        string password;
        string host = "sensordevice";

        string[] inputPass = File.ReadAllLines("input.txt");


        private void updateDelay(int delayValue, string logMessage)
        {
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "update settings set delay = '" + delayValue + "' where id =1;";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            conn.Close();

            conn.Open();
            checkString = "insert into loginfo(logtext, infocode, comment) values('Settings were updated for delay value.', '0', '');";
            Clipboard.SetText(checkString);
            MySqlCommand command2 = new MySqlCommand(checkString, conn);
            MySqlDataReader reader2 = command2.ExecuteReader();
            reader2.Read();
            conn.Close();
            MessageBox.Show(logMessage, "Ken's Sensor Device", MessageBoxButtons.OK, MessageBoxIcon.Information);
            deleteLogs();
            restartDevice();
        }

        void deleteLogs()
        {
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "delete from loginfo where id not in (select id from(select id from loginfo order by id desc limit " + rowsValue + ")info);";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            conn.Close();
        }

        private void rowDeletions(int number)
        {

            int counterItems = 0;
            int countSelected = 0;
            int counterCheck = 0;
            int itemCheck;

            foreach (ListViewItem deleteValue in listViewData.Items)
            {
                if (countSelected < number && counterItems != 0)
                {
                    itemCheck = listViewData.Items.Count;
                    if (counterItems < itemCheck)
                    {
                        this.listViewData.Items.RemoveAt(counterItems);
                    }
                }
                else
                {
                    countSelected = 0;
                    counterCheck++;
                    counterItems = counterCheck;
                    listViewData.Update();
                }
                countSelected++;
            }
            toolStripStatusLabelRows.Text = "Numbers of rows: " + listViewData.Items.Count.ToString();
        }

        void restartDevice()
        {
            password = Properties.Settings.Default.sshpass;
            using (var client = new SshClient(host, user, password))
            {
                client.Connect();
                var output = client.RunCommand("sudo systemctl restart sensordevice");
                client.Disconnect();
            }
        }

        void controlDevice()
        {
            try
            {
                password = Properties.Settings.Default.sshpass;
                if (setDevice == true)
                {
                    using (var client = new SshClient(host, user, password))
                    {
                        client.Connect();
                        var output = client.RunCommand("sudo systemctl stop sensordevice");
                        client.Disconnect();
                    }
                    MessageBox.Show("Sensor Device is stopped!");
                }
                else
                {
                    using (var client = new SshClient(host, user, password))
                    {
                        client.Connect();
                        var output = client.RunCommand("sudo systemctl start sensordevice");
                        client.Disconnect();
                    }
                    MessageBox.Show("Sensor Device is started!");
                }

            }
            catch (Exception i)
            {
                MessageBox.Show(i.Message);
            }
        }


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout about = new FormAbout();
            about.ShowDialog();
        }

        private void deleteRowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete selected rows?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                counterItems = 0;
                foreach (ListViewItem deleteValue in listViewData.Items)
                {
                    if (deleteValue.Selected)
                    {
                        this.listViewData.Items.Remove(deleteValue);
                    }
                    else
                    {
                        counterItems++;
                    }
                }
            }
            saveToolStripMenuItem.Enabled = true;
            graphToolStripMenuItem.Enabled = listViewData.Items.Count > 1;
            saveToolStripMenuItem.Enabled = listViewData.Items.Count > 0;
            toolStripStatusLabelRows.Text = "Numbers of rows: " + counterItems.ToString();
        }


        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string line = "";
            countItems = -1;
            counterItems = 0;
            OpenFileDialog openContent = new OpenFileDialog();

            openContent.Title = "Open Data";
            openContent.Filter = "Sensor Device File (.sdf) | *.sdf";

            try
            {

                if (openContent.ShowDialog() == DialogResult.OK)
                {
                    listViewData.Items.Clear();
                    StreamReader fileName = new StreamReader(openContent.FileName.ToString());
                    if (openContent.SafeFileName.Contains(".sdf"))
                    {
                        while ((line = fileName.ReadLine()) != null)
                        {
                            counterItems++;
                            countItems++;
                            var itemAdd = new ListViewItem(new[] { line.ToString().Split(';')[0].ToString(), line.ToString().Split(';')[1].ToString(), line.ToString().Split(';')[2].ToString() });
                            listViewData.Items.Add(itemAdd);
                        }
                        fileName.Close();
                        MessageBox.Show("File " + openContent.FileName.ToString() + " is susccessfully imported!");

                        clearDataToolStripMenuItem.Enabled = true;
                        deleteRowsToolStripMenuItem.Enabled = false;
                        saveToolStripMenuItem.Enabled = true;
                        saveToolStripMenuItem.Enabled = true;
                        graphToolStripMenuItem.Enabled = listViewData.Items.Count > 1;
                        firstItem = listViewData.Items[0].SubItems[2].Text;
                        lastItem = listViewData.Items[countItems].SubItems[2].Text;
                        toolStripStatusLabelLocation.Text = "Data from local sdf file (" + openContent.FileName.ToString() + ").";
                        toolStripStatusLabelRows.Text = "Numbers of rows: " + counterItems.ToString();
                    }
                    else
                    {
                        MessageBox.Show(("This application supports only sdf files"));
                    }
                }
            }
            catch (Exception i)
            {
                MessageBox.Show("Error message:" + i.Message);
            }
            graphToolStripMenuItem.Enabled = listViewData.Items.Count > 1;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filename = "";
            SaveFileDialog saveContent = new SaveFileDialog();

            saveContent.Title = "Save Data";
            saveContent.Filter = "Sensor Device File (.sdf) | *.sdf";

            try
            {
                if (saveContent.ShowDialog() == DialogResult.OK)
                {
                    filename = saveContent.FileName.ToString();
                    if (filename != "")
                    {
                        using (StreamWriter sw = new StreamWriter(filename))
                        {
                            foreach (ListViewItem item in listViewData.Items)
                            {
                                sw.WriteLine("{0}{1}{2}", item.SubItems[0].Text + ";", item.SubItems[1].Text + ";", item.SubItems[2].Text + ";");
                            }
                        }
                        MessageBox.Show("File " + filename + " is susccessfully saved!");
                    }
                }
            }
            catch (Exception i)
            {
                MessageBox.Show(i.Message);
            }
        }

        private void dateTimePickerStartDate_ValueChanged(object sender, EventArgs e)
        {
            dateTimePickerEndDate.MinDate = dateTimePickerStartDate.Value;
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            int counterItems = 0, countItems = -1;
            startDate = dateTimePickerStartDate.Value;
            endDate = dateTimePickerEndDate.Value;
            endDate = endDate.AddDays(1);

            newStartDate = startDate.ToString("yyyy-MM-dd");
            newEndDate = endDate.ToString("yyyy-MM-dd");
            try
            {

                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();
                checkString = "select id, temp, hum, datecreated from sensorlog where datecreated between '" + newStartDate + "' and '" + newEndDate + "';";
                Clipboard.SetText(checkString);
                MySqlCommand command = new MySqlCommand(checkString, conn);
                MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    counterItems++;
                    if (counterItems == 1)
                    {
                        listViewData.Items.Clear();
                    }
                    countItems++;
                    listViewData.Items.Add(new ListViewItem(new string[] { reader.GetDecimal("temp").ToString() + " °C", reader.GetDecimal("hum").ToString() + " %", reader.GetDateTime("datecreated").ToString("dd-MM-yyyy HH:mm") }));
                }
                conn.Close();
            }
            catch (Exception i)
            {
                MessageBox.Show(i.Message);
            }

            if (counterItems == 0)
            {
                MessageBox.Show("The search was not result!");
            }
            else
            {
                clearDataToolStripMenuItem.Enabled = true;
                deleteRowsToolStripMenuItem.Enabled = false;
                deleteRows2ToolStripMenuItem.Enabled = listViewData.Items.Count > 6;
                saveToolStripMenuItem.Enabled = true;
                graphToolStripMenuItem.Enabled = listViewData.Items.Count > 1;
                firstItem = listViewData.Items[0].SubItems[2].Text;
                lastItem = listViewData.Items[countItems].SubItems[2].Text;
                toolStripStatusLabelLocation.Text = "Data from database.";
                toolStripStatusLabelRows.Text = "Numbers of rows: " + counterItems.ToString();
            }
        }

        private void clearDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Clear data?", "Ken's Sensor Device.", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                listViewData.Items.Clear();
                deleteRowsToolStripMenuItem.Enabled = false;
                deleteRows2ToolStripMenuItem.Enabled = false;
                saveToolStripMenuItem.Enabled = false;
                graphToolStripMenuItem.Enabled = false;
                clearDataToolStripMenuItem.Enabled = false;
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (!File.Exists("input.txt"))
            {
                File.AppendAllText("input.txt", "/I3fm5KQBMDtNRIFgmL6MoNItLySzzxg");
                checkFile = false;
            }


            if (checkFile == false)
            {
                MessageBox.Show("Application must restarted to fix configurations problem.");
                Close();
            }


            checkOnce = true;
            connString = "SERVER = sensordevice; DATABASE = sensorinfo; UID = loguser; PASSWORD =";
            passwordString = Security.decrypt(inputPass[0], "weather");
            connString = connString + passwordString + ";";
            currentDate = DateTime.Now.ToString("dd-MM-yyyy");
            DateTime currentDate2 = DateTime.ParseExact(currentDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            dateTimePickerStartDate.MaxDate = currentDate2;
            dateTimePickerEndDate.MaxDate = currentDate2;
            try
            {
                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();
                checkString = "select * from settings where id =1;";
                MySqlCommand command = new MySqlCommand(checkString, conn);
                MySqlDataReader reader = command.ExecuteReader();
                reader.Read();
                rowsValue = reader.GetInt32("numberofrows");
                delayValue = reader.GetInt32("delay");
                switch (delayValue)
                {
                    case 1800:
                        minutesToolStripMenuItem.Checked = true;
                        hourToolStripMenuItem.Checked = false;
                        hoursToolStripMenuItem.Checked = false;
                        break;
                    case 3600:
                        minutesToolStripMenuItem.Checked = false;
                        hourToolStripMenuItem.Checked = true;
                        hoursToolStripMenuItem.Checked = false;
                        break;
                    case 7200:
                        minutesToolStripMenuItem.Checked = false;
                        hourToolStripMenuItem.Checked = false;
                        hoursToolStripMenuItem.Checked = true;
                        break;
                }
                conn.Close();
                logNumberToolStripComboBox.Text = rowsValue.ToString();

                conn.Open();
                checkString = "select datecreated from sensorlog limit 1";
                MySqlCommand command2 = new MySqlCommand(checkString, conn);
                MySqlDataReader reader2 = command2.ExecuteReader();
                reader2.Read();
                firstDate = reader2.GetDateTime("datecreated").ToString("dd-MM-yyyy");
                dateTimePickerStartDate.MinDate = DateTime.ParseExact(firstDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("MySQL error, application will close, check MySQL!");
                Close();
            }
        }



        private void listViewData_SelectedIndexChanged(object sender, EventArgs e)
        {
            deleteRowsToolStripMenuItem.Enabled = listViewData.SelectedItems.Count > 0;

            if (listViewData.Items.Count < 0)
            {
                saveToolStripMenuItem.Enabled = false;
                graphToolStripMenuItem.Enabled = false;
            }
            else
            {
                clearDataToolStripMenuItem.Enabled = true;
            }
        }

        private void graphToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listTemp.Clear();
            listHum.Clear();
            listDate.Clear();

            foreach (ListViewItem item in listViewData.Items)
            {
                listTemp.Add(item.SubItems[0].Text);
                listHum.Add(item.SubItems[1].Text);
                listDate.Add(item.SubItems[2].Text);
            }
            FormGraph graph = new FormGraph();
            graph.ShowDialog();
        }

        private void smallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            smallToolStripMenuItem.Checked = true;
            mediumToolStripMenuItem.Checked = false;
            largeToolStripMenuItem.Checked = false;
            listViewData.Font = new System.Drawing.Font("Segoe UI", 12f);
        }

        private void mediumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            smallToolStripMenuItem.Checked = false;
            mediumToolStripMenuItem.Checked = true;
            largeToolStripMenuItem.Checked = false;
            listViewData.Font = new System.Drawing.Font("Segoe UI", 16f);
        }

        private void largeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            smallToolStripMenuItem.Checked = false;
            mediumToolStripMenuItem.Checked = false;
            largeToolStripMenuItem.Checked = true;
            listViewData.Font = new System.Drawing.Font("Segoe UI", 22f);
        }

        private void tableInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "select count(*) as 'number' from sensorlog;";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            number = reader.GetInt32("number");
            conn.Close();

            if (number > 0)
            {
                conn.Open();
                checkString = "select datecreated from sensorlog order by datecreated asc limit 1;";
                MySqlCommand command2 = new MySqlCommand(checkString, conn);
                MySqlDataReader reader2 = command2.ExecuteReader();
                reader2.Read();
                showStartDate = reader2.GetDateTime("datecreated").ToString("dd.MM.yyyy HH:mm");
                conn.Close();

                conn.Open();
                checkString = "select datecreated from sensorlog order by datecreated desc limit 1;";
                MySqlCommand command3 = new MySqlCommand(checkString, conn);
                MySqlDataReader reader3 = command3.ExecuteReader();
                reader3.Read();
                showEndDate = reader3.GetDateTime("datecreated").ToString("dd.MM.yyyy HH:mm");
                conn.Close();
                MessageBox.Show("First entry: " + showStartDate + "\nLast entry: " + showEndDate + "\nNumber of rows: " + number.ToString());
            }
            else
            {
                MessageBox.Show("Table sensorlog is empty.", "Ken's Sensor Device", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void deleteRowsNth2_Click(object sender, EventArgs e)
        {
            rowDeletions(2);
        }

        private void deleteRowsNth3_Click(object sender, EventArgs e)
        {
            rowDeletions(3);
        }

        private void deleteRowsNth4_Click(object sender, EventArgs e)
        {
            rowDeletions(4);
        }

        private void deleteRowsNth5_Click(object sender, EventArgs e)
        {
            rowDeletions(5);
        }

        private void restoreDatabaseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            string fileName = "";
            OpenFileDialog openContent = new OpenFileDialog();
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "select count(id) as numbers from sensorlog;";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            showNumbers = reader.GetInt32("numbers");
            conn.Close();

            openContent.Title = "Restore";
            openContent.Filter = "MysSQL Backup File (.sql) | *.sql";
            try
            {
                if (openContent.ShowDialog() == DialogResult.OK)
                {
                    fileName = openContent.FileName.ToString();
                    {
                        using (MySqlConnection conn2 = new MySqlConnection(connString))
                        {
                            using (MySqlCommand cmd = new MySqlCommand())
                            {
                                using (MySqlBackup mb = new MySqlBackup(cmd))
                                {
                                    cmd.Connection = conn2;
                                    conn2.Open();
                                    mb.ImportFromFile(fileName);
                                    conn2.Close();
                                }
                            }
                        }
                        MessageBox.Show("File " + fileName + " is susccessfully restored!");
                    }
                }
            }
            catch (Exception i)
            {
                MessageBox.Show(i.Message);
            }
        }

        private void backupDatabaseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            int number;
            string filename = "";
            SaveFileDialog saveContent = new SaveFileDialog();

            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "select count(*) as 'number' from sensorlog;";
            MySqlCommand command = new MySqlCommand(checkString, conn);
            MySqlDataReader reader = command.ExecuteReader();
            reader.Read();
            number = reader.GetInt32("number");
            conn.Close();

            if (number > 0)
            {
                saveContent.Title = "Backup";
                saveContent.Filter = "MysSQL Backup File (.sql) | *.sql";
                try
                {
                    if (saveContent.ShowDialog() == DialogResult.OK)
                    {
                        filename = saveContent.FileName.ToString();
                        if (filename != "")
                        {
                            using (MySqlConnection conn2 = new MySqlConnection(connString))
                            {
                                using (MySqlCommand cmd = new MySqlCommand())
                                {
                                    using (MySqlBackup mb = new MySqlBackup(cmd))
                                    {
                                        cmd.Connection = conn2;
                                        conn2.Open();
                                        mb.ExportToFile(filename);
                                        conn2.Close();
                                    }
                                }
                            }
                            MessageBox.Show("File " + filename + " is susccessfully backuped!");
                        }
                    }
                }
                catch (Exception i)
                {
                    MessageBox.Show(i.Message);
                }
            }
            else
            {
                MessageBox.Show("Sensor table is empty, none backup done!");
            }
        }

        private void clearDatabaseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FormConfirm confirm = new FormConfirm();
            confirm.ShowDialog();
        }
        private void FormMain_Activated(object sender, EventArgs e)
        {
            if (confirmed == true)
            {
                listViewData.Clear();
                deleteRowsToolStripMenuItem.Enabled = false;
                deleteRows2ToolStripMenuItem.Enabled = false;
                clearDataToolStripMenuItem.Enabled = false;
                saveToolStripMenuItem.Enabled = false;
                graphToolStripMenuItem.Enabled = false;
                buttonSearch.Enabled = false;
                confirmed = false;
            }
        }
        private void dateTimePickerEndDate_CloseUp(object sender, EventArgs e)
        {
            buttonSearch.Enabled = true;
        }

        private void shutdownDeviceToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void buttonSetDate_Click(object sender, EventArgs e)
        {
            counterItems = 0;
            countItems = -1;
            currentDate = DateTime.Now.ToString("yyyy-MM-dd");

            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            checkString = "select temp, hum, datecreated from sensorlog where datecreated like '" + currentDate + "%';";
            MySqlCommand command2 = new MySqlCommand(checkString, conn);
            MySqlDataReader reader2 = command2.ExecuteReader();
            while (reader2.Read())
            {
                counterItems++;
                countItems++;
                if (counterItems == 1)
                {
                    listViewData.Items.Clear();
                }
                listViewData.Items.Add(new ListViewItem(new string[] { reader2.GetDecimal("temp").ToString() + " °C", reader2.GetDecimal("hum").ToString() + " %", reader2.GetDateTime("datecreated").ToString("dd-MM-yyyy HH:mm") }));
            }
            if (counterItems == 0)
            {
                MessageBox.Show("The search gave no result!", "Ken's Sensor Devicecle.");
            }
            else
            {
                deleteRowsToolStripMenuItem.Enabled = false;
                saveToolStripMenuItem.Enabled = true;
                clearDataToolStripMenuItem.Enabled = true;
                graphToolStripMenuItem.Enabled = listViewData.Items.Count > 1;
                deleteRows2ToolStripMenuItem.Enabled = listViewData.Items.Count > 6;
                firstItem = listViewData.Items[0].SubItems[2].Text;
                lastItem = listViewData.Items[countItems].SubItems[2].Text;
                toolStripStatusLabelLocation.Text = "Data from database.";
                toolStripStatusLabelRows.Text = "Numbers of rows: " + counterItems.ToString();
                //buttonSearch.Enabled = false;
                //dateTimePickerEndDate.Enabled = false;
            }
            conn.Close();
        }


        private void logsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLogs logView = new FormLogs();
            logView.ShowDialog();
        }

        private void logNumberToolStripComboBox_TextChanged(object sender, EventArgs e)
        {
            if (checkOnce == false)
            {
                rowsValue = Convert.ToInt32(logNumberToolStripComboBox.Text);
                MySqlConnection conn = new MySqlConnection(connString);
                conn.Open();
                checkString = "update settings set numberofrows = '" + rowsValue + "' where id = 1;";
                MySqlCommand command = new MySqlCommand(checkString, conn);
                MySqlDataReader reader = command.ExecuteReader();
                reader.Read();
                conn.Close();

                conn.Open();
                checkString = "insert into loginfo(logtext) values('Settings were updated for the number of logs value.');";
                MySqlCommand command2 = new MySqlCommand(checkString, conn);
                MySqlDataReader reader2 = command2.ExecuteReader();
                reader2.Read();
                conn.Close();
                deleteLogs();
                restartDevice();
            }
        }

        private void minutesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateDelay(1800, "Sensor Device is updated with 30 minutes delay");
            minutesToolStripMenuItem.Checked = true;
            hourToolStripMenuItem.Checked = false;
            hoursToolStripMenuItem.Checked = false;

        }

        private void hourToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateDelay(3600, "Sensor Device is updated with 1 hour delay");
            minutesToolStripMenuItem.Checked = false;
            hourToolStripMenuItem.Checked = true;
            hoursToolStripMenuItem.Checked = false;
        }

        private void hoursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateDelay(7200, "Sensor Device is updated with 2 hours delay");
            minutesToolStripMenuItem.Checked = false;
            hourToolStripMenuItem.Checked = false;
            hoursToolStripMenuItem.Checked = true;
        }

        private void restartDeviceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            restartDevice();
        }

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            checkOnce = false;
        }

        private void shutdownDeviceToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                password = Properties.Settings.Default.sshpass;
                DialogResult dialogResult = MessageBox.Show("Are you sure to shutdown the device", "Sensor Device", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    using (var client = new SshClient(host, user, password))
                    {
                        client.Connect();
                        var output = client.RunCommand("sudo shutdown now");
                        client.Disconnect();
                    }
                    MessageBox.Show("Device is shutdown, wait a minute before disconnecting the power!");
                }
            }
            catch (Exception i)
            {
                MessageBox.Show("Device is shutdown, wait a minute before disconnecting the power!");
            }
        }

        private void modifyTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormModifyTable modifyTable = new FormModifyTable();
            modifyTable.ShowDialog();
        }

        private void listViewData_ColumnClick(object sender, ColumnClickEventArgs e)
        {

            if (lvwColumnSorter == null)
            {
                return;
            }
            if (e.Column == lvwColumnSorter.SortColumn)
            {
                if (lvwColumnSorter.Order == SortOrder.Ascending)
                    lvwColumnSorter.Order = SortOrder.Descending;
                else
                    lvwColumnSorter.Order = SortOrder.Ascending;
            }
            else
            {
                lvwColumnSorter.SortColumn = e.Column;
                lvwColumnSorter.Order = SortOrder.Ascending;
            }

            this.listViewData.Sort();
        }

        private void updateDeviceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUpdatedevice updatedevice = new FormUpdatedevice();
            updatedevice.ShowDialog();
        }

        private void statusModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormWeatherData weatherData = new FormWeatherData();
            weatherData.ShowDialog();
        }

        private void restartServiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure that you want to restart the Sensor Device service?", "Sensor Device", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo();
                    startInfo.FileName = "cmd.exe";
                    startInfo.Arguments = "/C ssh sensoruser@sensordevice sudo systemctl restart sensordevice.service";
                    startInfo.WindowStyle = ProcessWindowStyle.Hidden;

                    using (Process process = new Process())
                    {
                        process.StartInfo = startInfo;
                        process.Start();
                        process.WaitForExit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sensor Device is not working!");
            }
        }
    }
}
