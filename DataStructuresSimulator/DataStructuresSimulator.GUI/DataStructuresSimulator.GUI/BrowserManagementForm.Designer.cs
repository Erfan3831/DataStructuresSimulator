namespace DataStructuresSimulator.GUI
{
    partial class BrowserManagementForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            lblCurrentPage = new Label();
            txtUrl = new TextBox();
            btnOpenPage = new Button();
            btnGoBack = new Button();
            btnShowHistory = new Button();
            btnBack = new Button();
            dgvHistory = new DataGridView();
            lblTitleInput = new Label();
            txtTitle = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(36, 47);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(141, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Browser History";
            // 
            // lblCurrentPage
            // 
            lblCurrentPage.Location = new Point(36, 194);
            lblCurrentPage.Name = "lblCurrentPage";
            lblCurrentPage.Size = new Size(297, 80);
            lblCurrentPage.TabIndex = 1;
            lblCurrentPage.Text = "Current Page: None";
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(183, 47);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(150, 31);
            txtUrl.TabIndex = 2;
            // 
            // btnOpenPage
            // 
            btnOpenPage.Location = new Point(58, 315);
            btnOpenPage.Name = "btnOpenPage";
            btnOpenPage.Size = new Size(199, 40);
            btnOpenPage.TabIndex = 3;
            btnOpenPage.Text = "Open New Page";
            btnOpenPage.UseVisualStyleBackColor = true;
            btnOpenPage.Click += btnOpenPage_Click;
            // 
            // btnGoBack
            // 
            btnGoBack.Location = new Point(579, 315);
            btnGoBack.Name = "btnGoBack";
            btnGoBack.Size = new Size(188, 40);
            btnGoBack.TabIndex = 4;
            btnGoBack.Text = "Go Back";
            btnGoBack.UseVisualStyleBackColor = true;
            btnGoBack.Click += btnGoBack_Click;
            // 
            // btnShowHistory
            // 
            btnShowHistory.Location = new Point(326, 315);
            btnShowHistory.Name = "btnShowHistory";
            btnShowHistory.Size = new Size(202, 40);
            btnShowHistory.TabIndex = 5;
            btnShowHistory.Text = "Show History";
            btnShowHistory.UseVisualStyleBackColor = true;
            btnShowHistory.Click += btnShowHistory_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(372, 372);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(112, 34);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 45, 65);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(45, 45, 45);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(220, 250, 235);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 50, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle2;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.MediumTurquoise;
            dgvHistory.Location = new Point(339, 44);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(428, 230);
            dgvHistory.TabIndex = 7;
            // 
            // lblTitleInput
            // 
            lblTitleInput.AutoSize = true;
            lblTitleInput.Location = new Point(66, 86);
            lblTitleInput.Name = "lblTitleInput";
            lblTitleInput.Size = new Size(91, 25);
            lblTitleInput.TabIndex = 8;
            lblTitleInput.Text = "Page Title:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(183, 86);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(150, 31);
            txtTitle.TabIndex = 9;
            // 
            // BrowserManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtTitle);
            Controls.Add(lblTitleInput);
            Controls.Add(dgvHistory);
            Controls.Add(btnBack);
            Controls.Add(btnShowHistory);
            Controls.Add(btnGoBack);
            Controls.Add(btnOpenPage);
            Controls.Add(txtUrl);
            Controls.Add(lblCurrentPage);
            Controls.Add(lblTitle);
            Name = "BrowserManagementForm";
            Text = "BrowserManagementForm";
            Load += BrowserManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCurrentPage;
        private TextBox txtUrl;
        private Button btnOpenPage;
        private Button btnGoBack;
        private Button btnShowHistory;
        private Button btnBack;
        private DataGridView dgvHistory;
        private Label lblTitleInput;
        private TextBox txtTitle;
    }
}