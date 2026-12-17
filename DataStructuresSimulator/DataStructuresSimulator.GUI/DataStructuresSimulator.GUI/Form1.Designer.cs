namespace DataStructuresSimulator.GUI
{
    partial class MainForm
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
            lblTitle = new Label();
            btnPrintManagement = new Button();
            btnBrowserHistory = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(187, 96);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(619, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DATA STRUCTURES SIMULATOR";
            lblTitle.Click += label1_Click;
            // 
            // btnPrintManagement
            // 
            btnPrintManagement.Location = new Point(381, 221);
            btnPrintManagement.Name = "btnPrintManagement";
            btnPrintManagement.Size = new Size(250, 55);
            btnPrintManagement.TabIndex = 1;
            btnPrintManagement.Text = "Print Management";
            btnPrintManagement.UseVisualStyleBackColor = true;
            btnPrintManagement.Click += btnPrintManagement_Click;
            // 
            // btnBrowserHistory
            // 
            btnBrowserHistory.Location = new Point(381, 295);
            btnBrowserHistory.Name = "btnBrowserHistory";
            btnBrowserHistory.Size = new Size(250, 55);
            btnBrowserHistory.TabIndex = 2;
            btnBrowserHistory.Text = "Browser History";
            btnBrowserHistory.UseVisualStyleBackColor = true;
            btnBrowserHistory.Click += btnBrowserHistory_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(381, 375);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(250, 45);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 844);
            Controls.Add(btnExit);
            Controls.Add(btnBrowserHistory);
            Controls.Add(btnPrintManagement);
            Controls.Add(lblTitle);
            MinimumSize = new Size(900, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Data Structures Simulatore";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnPrintManagement;
        private Button btnBrowserHistory;
        private Button btnExit;
    }
}
