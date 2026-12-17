namespace DataStructuresSimulator.GUI
{
    partial class PrintManagementForm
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
            lblFileName = new Label();
            lblPendingCount = new Label();
            lblPriority = new Label();
            txtFileName = new TextBox();
            nudPageCount = new NumericUpDown();
            cboPriority = new ComboBox();
            btnAdd = new Button();
            btnProcess = new Button();
            btnClear = new Button();
            dgvPrintQueue = new DataGridView();
            colFileName = new DataGridViewTextBoxColumn();
            colPages = new DataGridViewTextBoxColumn();
            colPriority = new DataGridViewTextBoxColumn();
            colSubmittedAt = new DataGridViewTextBoxColumn();
            btnBack = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPageCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrintQueue).BeginInit();
            SuspendLayout();
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Location = new Point(49, 71);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(94, 25);
            lblFileName.TabIndex = 0;
            lblFileName.Text = "File Name:";
            // 
            // lblPendingCount
            // 
            lblPendingCount.AutoSize = true;
            lblPendingCount.Location = new Point(573, 330);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(168, 25);
            lblPendingCount.TabIndex = 1;
            lblPendingCount.Text = "Pending Request : 0";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(49, 253);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(72, 25);
            lblPriority.TabIndex = 2;
            lblPriority.Text = "Priority:";
            // 
            // txtFileName
            // 
            txtFileName.Location = new Point(166, 71);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new Size(180, 31);
            txtFileName.TabIndex = 3;
            txtFileName.TextChanged += txtFileName_TextChanged;
            // 
            // nudPageCount
            // 
            nudPageCount.Location = new Point(166, 157);
            nudPageCount.Name = "nudPageCount";
            nudPageCount.Size = new Size(180, 31);
            nudPageCount.TabIndex = 4;
            nudPageCount.ValueChanged += nudPageCount_ValueChanged;
            // 
            // cboPriority
            // 
            cboPriority.FormattingEnabled = true;
            cboPriority.Location = new Point(166, 253);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(180, 33);
            cboPriority.TabIndex = 5;
            cboPriority.SelectedIndexChanged += cboPriority_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(152, 385);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(194, 34);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Print Request";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(432, 385);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(167, 34);
            btnProcess.TabIndex = 7;
            btnProcess.Text = "Process Next Print";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += btnProcess_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(699, 385);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(195, 34);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear Queue";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvPrintQueue
            // 
            dgvPrintQueue.AllowUserToAddRows = false;
            dgvPrintQueue.AllowUserToDeleteRows = false;
            dgvPrintQueue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrintQueue.BackgroundColor = Color.White;
            dgvPrintQueue.BorderStyle = BorderStyle.Fixed3D;
            dgvPrintQueue.ColumnHeadersHeight = 40;
            dgvPrintQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPrintQueue.Columns.AddRange(new DataGridViewColumn[] { colFileName, colPages, colPriority, colSubmittedAt });
            dgvPrintQueue.GridColor = Color.LightGray;
            dgvPrintQueue.Location = new Point(399, 27);
            dgvPrintQueue.MultiSelect = false;
            dgvPrintQueue.Name = "dgvPrintQueue";
            dgvPrintQueue.RowHeadersVisible = false;
            dgvPrintQueue.RowHeadersWidth = 35;
            dgvPrintQueue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrintQueue.Size = new Size(480, 300);
            dgvPrintQueue.TabIndex = 9;
            dgvPrintQueue.CellContentClick += dgvPrintQueue_CellContentClick;
            // 
            // colFileName
            // 
            colFileName.DataPropertyName = "FileName";
            colFileName.HeaderText = "File Name";
            colFileName.MinimumWidth = 8;
            colFileName.Name = "colFileName";
            // 
            // colPages
            // 
            colPages.DataPropertyName = "PageCount";
            colPages.HeaderText = "Pages";
            colPages.MinimumWidth = 8;
            colPages.Name = "colPages";
            // 
            // colPriority
            // 
            colPriority.DataPropertyName = "Priority";
            colPriority.HeaderText = "Priority";
            colPriority.MinimumWidth = 8;
            colPriority.Name = "colPriority";
            // 
            // colSubmittedAt
            // 
            colSubmittedAt.DataPropertyName = "SubmittedAt";
            colSubmittedAt.HeaderText = "Submitted At";
            colSubmittedAt.MinimumWidth = 8;
            colSubmittedAt.Name = "colSubmittedAt";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(376, 486);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(247, 34);
            btnBack.TabIndex = 10;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 159);
            label1.Name = "label1";
            label1.Size = new Size(107, 25);
            label1.TabIndex = 11;
            label1.Text = "Page Count:";
            // 
            // PrintManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 615);
            Controls.Add(label1);
            Controls.Add(btnBack);
            Controls.Add(dgvPrintQueue);
            Controls.Add(btnClear);
            Controls.Add(btnProcess);
            Controls.Add(btnAdd);
            Controls.Add(cboPriority);
            Controls.Add(nudPageCount);
            Controls.Add(txtFileName);
            Controls.Add(lblPriority);
            Controls.Add(lblPendingCount);
            Controls.Add(lblFileName);
            Name = "PrintManagementForm";
            Text = "PrintManagementForm";
            ((System.ComponentModel.ISupportInitialize)nudPageCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrintQueue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFileName;
        private Label lblPendingCount;
        private Label lblPriority;
        private TextBox txtFileName;
        private NumericUpDown nudPageCount;
        private ComboBox cboPriority;
        private Button btnAdd;
        private Button btnProcess;
        private Button btnClear;
        private DataGridView dgvPrintQueue;
        private Button btnBack;
        private Label label1;
        private DataGridViewTextBoxColumn colFileName;
        private DataGridViewTextBoxColumn colPages;
        private DataGridViewTextBoxColumn colPriority;
        private DataGridViewTextBoxColumn colSubmittedAt;
    }

}