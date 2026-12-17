
using System;
using System.Windows.Forms;
using DataStructuresSimulator.BrowserSystem;
using System.Linq;

namespace DataStructuresSimulator.GUI
{
    public partial class BrowserManagementForm : Form
    {
        private BrowserManager? _browserManager;

        // Constructor used by the Visual Studio Designer
        public BrowserManagementForm()
        {
            InitializeComponent();
        }
        private void RefreshHistory()
        {
            dgvHistory.DataSource = null;

            dgvHistory.DataSource = _browserManager!.History.ToList();
        }
        // Constructor used when opening the form
        public BrowserManagementForm(BrowserManager browserManager)
               : this()
        {
            _browserManager = browserManager;

            dgvHistory.Visible = false;
        }



        private void btnOpenPage_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();
            string title = txtTitle.Text.Trim();

            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Please enter a URL.");
                return;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a page title.");
                return;
            }

            try
            {
                _browserManager!.OpenPage(url, title);

                lblCurrentPage.Text = $"Current Page: {title}";

                txtUrl.Clear();
                txtTitle.Clear();

                if (dgvHistory.Visible)
                {
                    RefreshHistory();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnGoBack_Click(object sender, EventArgs e)
        {
            bool success = _browserManager!.GoBack();

            if (!success)
            {
                MessageBox.Show(
                    "There is no previous page available.",
                    "Browser History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            BrowserPage currentPage = _browserManager.CurrentPage!;

            lblCurrentPage.Text =
                $"Current Page: {currentPage.Title} ({currentPage.Url})";
        }





        private void btnShowHistory_Click(object sender, EventArgs e)
        {
            try
            {
                if (_browserManager!.History.Count == 0)
                {
                    MessageBox.Show(
                        "Browser history is empty.",
                        "Browser History",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    return;
                }

                RefreshHistory();

                dgvHistory.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Show History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void BrowserManagementForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
