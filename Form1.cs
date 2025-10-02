using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MSSQL_Deomo
{
    public partial class Form1 : Form
    {
        private List<string> connectionStrings = new List<string>();
        private string configFilePath = "connections.config";

        public Form1()
        {
            InitializeComponent();
            LoadConnectionStrings();
            PopulateConnectionComboBox();
        }

        private void LoadConnectionStrings()
        {
            if (File.Exists(configFilePath))
            {
                connectionStrings = File.ReadAllLines(configFilePath).ToList();
            }
            else
            {
                connectionStrings.Add("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;");
                connectionStrings.Add("Data Source=:memory:;Version=3;New=True;");
                SaveConnectionStrings();
            }
        }

        private void SaveConnectionStrings()
        {
            File.WriteAllLines(configFilePath, connectionStrings);
        }

        private void PopulateConnectionComboBox()
        {
            try
            {
                if (cmbConnections != null)
                {
                    cmbConnections.BeginUpdate();
                    cmbConnections.Items.Clear();

                    if (connectionStrings != null)
                    {
                        foreach (var conn in connectionStrings)
                        {
                            if (!string.IsNullOrEmpty(conn))
                            {
                                cmbConnections.Items.Add(conn);
                            }
                        }
                    }

                    cmbConnections.EndUpdate();

                    if (cmbConnections.Items.Count > 0)
                    {
                        cmbConnections.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при заполнении списка подключений: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DBWorker worker = new DBWorker("Users", "SQLite");
            cmbChoiceDB.Items.Add(worker.Connection_str);
            worker.MakeQuery();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            cmbChoiceDB.Items.Add(cmbChoiceDB.Text);
        }

        private void btnAddConnection_Click(object sender, EventArgs e)
        {
            string newConnection = txtNewConnection.Text.Trim();
            if (!string.IsNullOrEmpty(newConnection) && !connectionStrings.Contains(newConnection))
            {
                connectionStrings.Add(newConnection);
                SaveConnectionStrings();
                PopulateConnectionComboBox();
                txtNewConnection.Clear();
            }
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            if (cmbConnections.SelectedItem == null)
            {
                MessageBox.Show("Please select a connection");
                return;
            }

            string selectedConnection = cmbConnections.SelectedItem.ToString();
            string query = txtQuery.Text;
            string database = txtDatabase.Text;

            try
            {
                DBWorker worker;
                if (selectedConnection.Contains("SQLite"))
                {
                    worker = new DBWorker(database, "SQLite");
                }
                else
                {
                    worker = new DBWorker(database, "MSSQL");
                }

                if (!string.IsNullOrEmpty(query))
                {
                    MessageBox.Show($"Would execute on {selectedConnection}:\n{query}", "Query Info");
                }
                else
                {
                    worker.MakeQuery();
                    MessageBox.Show("Default database operation completed", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}
