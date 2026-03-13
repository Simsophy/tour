using System;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class TransportType : Form
    {
        private static TransportType instance;

        public static TransportType GetInstance()
        {
            if (instance == null || instance.IsDisposed)
                instance = new TransportType();
            return instance;
        }

        private TransportType()
        {
            InitializeComponent();
        }

     
        private void RefreshList()
        {
            listBox1.DataSource = null;
            listBox1.DataSource = DataManager.TransportTypes;
            lblCount.Text = $"Total types: {DataManager.TransportTypes.Count}";
        }

      

      

        private void Add_Click(object sender, EventArgs e)
        {

            string type = txtTransportType.Text.Trim();

            if (string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Please enter a transport type!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTransportType.Focus();
                return;
            }

            if (DataManager.TransportTypes.Any(t => t.Equals(type, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("This transport type already exists!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTransportType.Focus();
                txtTransportType.SelectAll();
                return;
            }

            DataManager.AddTransportType(type);
            RefreshList();
            txtTransportType.Clear();
            txtTransportType.Focus();

            MessageBox.Show("Transport type added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a transport type to delete!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string typeToDelete = listBox1.SelectedItem.ToString();

            if (DataManager.Transports.Any(t => t.Type == typeToDelete))
            {
                MessageBox.Show("Cannot delete this transport type because it's being used by existing transports!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete '{typeToDelete}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                DataManager.DeleteTransportType(typeToDelete);
                RefreshList();
                txtTransportType.Clear();

                MessageBox.Show("Transport type deleted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TransportTypeForm_Load_1(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtTransportType.Clear();
            txtTransportType.Focus();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                txtTransportType.Text = listBox1.SelectedItem.ToString();
            }
        }

        private void TransportTypeForm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void txtTransportType_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                Add.PerformClick();
            }
        }
    }
}