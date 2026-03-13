using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp2
{
    public partial class TransportForm : Form
    {
        private List<Transport> transports = new List<Transport>();
        // tourTypes is now just a list of strings to match the Status style
        private List<string> tourTypeNames = new List<string>();
        private readonly string connectionString = "server=localhost;user=root;database=tour_db;port=3306;password=;";

        public TransportForm()
        {
            InitializeComponent();
            SetupGridProperties();
            SetupStatusComboBox();
            LoadTourTypes();
            LoadData();

            dgvTransports.SelectionChanged += DgvTransports_SelectionChanged;
        }

        private void SetupGridProperties()
        {
            dgvTransports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransports.MultiSelect = false;
            dgvTransports.ReadOnly = true;
            dgvTransports.AllowUserToAddRows = false;
            dgvTransports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransports.RowHeadersVisible = false;
        }

        private void SetupStatusComboBox()
        {
            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new string[] { "Available", "In Use", "Maintenance", "Out of Service" });
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.SelectedIndex = -1;
        }

        private void LoadTourTypes()
        {
            try
            {
                tourTypeNames = new List<string>();
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Just get the names to keep it simple like Status
                    var cmd = new MySqlCommand("SELECT name FROM tourtypes", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tourTypeNames.Add(reader["name"].ToString());
                        }
                    }
                }
                cbType.DataSource = null;
                cbType.DataSource = tourTypeNames; // Simple string list
                cbType.DropDownStyle = ComboBoxStyle.DropDownList;
                cbType.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Error loading types: " + ex.Message); }
        }

        private void LoadData()
        {
            try
            {
                transports = new List<Transport>();
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new MySqlCommand("SELECT * FROM transports", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transports.Add(new Transport
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Type = reader["type"].ToString(),
                                Company = reader["company"].ToString(),
                                Status = reader["status"].ToString(),
                                Capacity = Convert.ToInt32(reader["capacity"]),
                                RegistrationNumber = reader["registrationnumber"].ToString(),
                              
                            });
                        }
                    }
                }
                dgvTransports.DataSource = null;
                dgvTransports.DataSource = transports;
                FormatGridHeaders();
            }
            catch (Exception ex) { MessageBox.Show("Error loading data: " + ex.Message); }
        }

        private void FormatGridHeaders()
        {
            if (dgvTransports.Columns.Count > 0)
            {
                dgvTransports.Columns["Id"].Visible = false;
                dgvTransports.Columns["Type"].HeaderText = "Transport Type";
                dgvTransports.Columns["RegistrationNumber"].HeaderText = "Reg Number";
                dgvTransports.Columns["PricePerDay"].HeaderText = "Price/Day";
            }
        }

        private void FillFieldsFromSelectedRow()
        {
            if (dgvTransports.SelectedRows.Count == 0) return;
            var t = dgvTransports.SelectedRows[0].DataBoundItem as Transport;
            if (t == null) return;

            txtCompany.Text = t.Company;
            txtCapacity.Text = t.Capacity.ToString();
            txtRegNumber.Text = t.RegistrationNumber;
          

            // Match Status (Using simple string search)
            cbStatus.SelectedIndex = cbStatus.FindStringExact(t.Status);

            // Match Transport Type (Using simple string search just like Status)
            cbType.SelectedIndex = cbType.FindStringExact(t.Type);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbType.SelectedIndex == -1) { MessageBox.Show("Please select a Transport Type"); return; }
            if (cbStatus.SelectedIndex == -1) { MessageBox.Show("Please select a Status"); return; }

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO transports (type, company, status, capacity, registrationnumber, priceperday) " +
                                 "VALUES (@type, @com, @stat, @cap, @reg, @price)";
                    var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@type", cbType.Text); // Takes string from ComboBox
                    cmd.Parameters.AddWithValue("@com", txtCompany.Text);
                    cmd.Parameters.AddWithValue("@stat", cbStatus.Text); // Takes string from ComboBox
                    cmd.Parameters.AddWithValue("@cap", int.Parse(txtCapacity.Text));
                    cmd.Parameters.AddWithValue("@reg", txtRegNumber.Text);
                   

                    cmd.ExecuteNonQuery();
                }
                LoadData();
                ClearFields();
            }
            catch (Exception ex) { MessageBox.Show("Insert Error: " + ex.Message); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvTransports.SelectedRows.Count == 0) return;
            var selected = (Transport)dgvTransports.SelectedRows[0].DataBoundItem;

            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "UPDATE transports SET type=@type, company=@com, status=@stat, capacity=@cap, " +
                                 "registrationnumber=@reg, priceperday=@price WHERE id=@id";
                    var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@type", cbType.Text);
                    cmd.Parameters.AddWithValue("@com", txtCompany.Text);
                    cmd.Parameters.AddWithValue("@stat", cbStatus.Text);
                    cmd.Parameters.AddWithValue("@cap", txtCapacity.Text);
                    cmd.Parameters.AddWithValue("@reg", txtRegNumber.Text);
                  
                    cmd.Parameters.AddWithValue("@id", selected.Id);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
                MessageBox.Show("Updated Successfully!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtCompany.Clear();
            txtCapacity.Clear();
            txtRegNumber.Clear();
          
            cbStatus.SelectedIndex = -1;
            cbType.SelectedIndex = -1;
            dgvTransports.ClearSelection();
        }

        // Logic for Back/Next/Delete and Search remains the same as previous logic
        private void DgvTransports_SelectionChanged(object sender, EventArgs e) => FillFieldsFromSelectedRow();
    }
}