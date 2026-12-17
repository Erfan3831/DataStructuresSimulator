using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataStructuresSimulator.PrintSystem;

namespace DataStructuresSimulator.GUI
{
    public partial class PrintManagementForm : Form
    {
        private readonly PrintManager _printManager;
        public PrintManagementForm(PrintManager printManager)
        {
            InitializeComponent();

            _printManager = printManager;

            nudPageCount.Minimum = 1;
            nudPageCount.Maximum = 1000;
            nudPageCount.Value = 1;

            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;

            cboPriority.Items.Clear();
            cboPriority.Items.Add("Low");
            cboPriority.Items.Add("Normal");
            cboPriority.Items.Add("High");

            cboPriority.SelectedIndex = 1;

            SetupGrid();
            RefreshPrintQueue();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string fileName = txtFileName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                MessageBox.Show("Please enter a file name.");
                return;
            }

            PrintPriority priority = (PrintPriority)Enum.Parse(
                typeof(PrintPriority),
                cboPriority.SelectedItem!.ToString()!
            );

            try
            {
                _printManager.AddPrintRequest(
                    fileName,
                    (int)nudPageCount.Value,
                    priority
                );

                MessageBox.Show("Print request added successfully!");

                txtFileName.Clear();
                nudPageCount.Value = 1;
                cboPriority.SelectedIndex = 1;

                RefreshPrintQueue();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cboPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvPrintQueue_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtFileName_TextChanged(object sender, EventArgs e)
        {

        }

        private void nudPageCount_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            PrintRequest? request =
                _printManager.ProcessNextPrintForGui();

            if (request == null)
            {
                MessageBox.Show("Print queue is empty.");
                return;
            }

            MessageBox.Show(
                $"Printing completed successfully!\n\n" +
                $"File: {request.FileName}\n" +
                $"Pages: {request.PageCount}\n" +
                $"Priority: {request.Priority}"
            );

            RefreshPrintQueue();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the print queue?",
                "Clear Queue",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                _printManager.ClearPrintQueueForGui();

                RefreshPrintQueue();

                MessageBox.Show("Print queue cleared successfully.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void SetupGrid()
        {
            dgvPrintQueue.AutoGenerateColumns = false;

            dgvPrintQueue.ReadOnly = true;
            dgvPrintQueue.AllowUserToAddRows = false;
            dgvPrintQueue.AllowUserToDeleteRows = false;

            dgvPrintQueue.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPrintQueue.MultiSelect = false;

            dgvPrintQueue.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPrintQueue.RowHeadersVisible = false;

            dgvPrintQueue.BackgroundColor = Color.White;
            dgvPrintQueue.BorderStyle = BorderStyle.Fixed3D;
            dgvPrintQueue.GridColor = Color.LightGray;

            dgvPrintQueue.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvPrintQueue.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvPrintQueue.RowTemplate.Height = 35;
        }
        private void RefreshPrintQueue()
        {
            dgvPrintQueue.DataSource = null;
            dgvPrintQueue.DataSource = _printManager.GetPrintRequests();

            lblPendingCount.Text =
                $"Pending Requests: {_printManager.GetPendingCount()}";
        }
    }
}
