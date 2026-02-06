namespace PatternFinder
{
    partial class CMSQueueRequest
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
            txtsend = new TextBox();
            btnsearch = new Button();
            txtsearch = new TextBox();
            btnsend = new Button();
            dgvcmsqueuerquest = new DataGridView();
            Method = new DataGridViewTextBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            txtduplicate = new TextBox();
            lblcount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvcmsqueuerquest).BeginInit();
            SuspendLayout();
            // 
            // txtsend
            // 
            txtsend.Location = new Point(12, 12);
            txtsend.Name = "txtsend";
            txtsend.PlaceholderText = "C:\\GitRepo\\ESB\\....";
            txtsend.Size = new Size(632, 23);
            txtsend.TabIndex = 3;
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(1159, 12);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(75, 23);
            btnsearch.TabIndex = 9;
            btnsearch.Text = "Search";
            btnsearch.UseVisualStyleBackColor = true;
            btnsearch.Click += btnsearch_Click;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(735, 12);
            txtsearch.Name = "txtsearch";
            txtsearch.PlaceholderText = "method\",constvariables.servicename";
            txtsearch.Size = new Size(418, 23);
            txtsearch.TabIndex = 8;
            // 
            // btnsend
            // 
            btnsend.Location = new Point(650, 12);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(75, 23);
            btnsend.TabIndex = 7;
            btnsend.Text = "Send";
            btnsend.UseVisualStyleBackColor = true;
            btnsend.Click += btnsend_Click;
            // 
            // dgvcmsqueuerquest
            // 
            dgvcmsqueuerquest.AllowUserToAddRows = false;
            dgvcmsqueuerquest.AllowUserToDeleteRows = false;
            dgvcmsqueuerquest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvcmsqueuerquest.Columns.AddRange(new DataGridViewColumn[] { Method, Name });
            dgvcmsqueuerquest.Location = new Point(1, 41);
            dgvcmsqueuerquest.Name = "dgvcmsqueuerquest";
            dgvcmsqueuerquest.ReadOnly = true;
            dgvcmsqueuerquest.RowTemplate.Height = 25;
            dgvcmsqueuerquest.Size = new Size(1246, 359);
            dgvcmsqueuerquest.TabIndex = 10;
            // 
            // Method
            // 
            Method.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Method.HeaderText = "Method";
            Method.Name = "Method";
            Method.ReadOnly = true;
            // 
            // Name
            // 
            Name.HeaderText = "Name";
            Name.Name = "Name";
            Name.ReadOnly = true;
            Name.Width = 800;
            // 
            // txtduplicate
            // 
            txtduplicate.Cursor = Cursors.IBeam;
            txtduplicate.Dock = DockStyle.Bottom;
            txtduplicate.Location = new Point(0, 452);
            txtduplicate.Multiline = true;
            txtduplicate.Name = "txtduplicate";
            txtduplicate.ReadOnly = true;
            txtduplicate.Size = new Size(1247, 225);
            txtduplicate.TabIndex = 11;
            // 
            // lblcount
            // 
            lblcount.AutoSize = true;
            lblcount.Location = new Point(12, 416);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(0, 15);
            lblcount.TabIndex = 12;
            // 
            // CMSQueueRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1247, 677);
            Controls.Add(lblcount);
            Controls.Add(txtduplicate);
            Controls.Add(dgvcmsqueuerquest);
            Controls.Add(btnsearch);
            Controls.Add(txtsearch);
            Controls.Add(btnsend);
            Controls.Add(txtsend);
            //Name = "CMSQueueRequest";
            Text = "CMSQueueRequest";
            Load += CMSQueueRequest_Load;
            ((System.ComponentModel.ISupportInitialize)dgvcmsqueuerquest).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtsend;
        private Button btnsearch;
        private TextBox txtsearch;
        private Button btnsend;
        private DataGridView dgvcmsqueuerquest;
        private TextBox txtduplicate;
        private Label lblcount;
        private DataGridViewTextBoxColumn Method;
        private DataGridViewTextBoxColumn Name;
    }
}