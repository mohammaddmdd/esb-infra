namespace PatternFinder
{
    partial class CMSQueryStrings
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
            btnsend = new Button();
            txtsearch = new TextBox();
            btnsearch = new Button();
            dgvcmsquerystrings = new DataGridView();
            Method = new DataGridViewTextBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            txtduplicate = new TextBox();
            lblcount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvcmsquerystrings).BeginInit();
            SuspendLayout();
            // 
            // txtsend
            // 
            txtsend.Location = new Point(12, 12);
            txtsend.Name = "txtsend";
            txtsend.PlaceholderText = "C:\\GitRepo\\ESB\\....";
            txtsend.Size = new Size(632, 23);
            txtsend.TabIndex = 4;
            // 
            // btnsend
            // 
            btnsend.Location = new Point(650, 11);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(75, 23);
            btnsend.TabIndex = 8;
            btnsend.Text = "Send";
            btnsend.UseVisualStyleBackColor = true;
            btnsend.Click += btnsend_Click;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(731, 11);
            txtsearch.Name = "txtsearch";
            txtsearch.PlaceholderText = "\"servicename\",\"getcardaccountdetailinfo\"";
            txtsearch.Size = new Size(418, 23);
            txtsearch.TabIndex = 9;
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(1155, 10);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(75, 23);
            btnsearch.TabIndex = 10;
            btnsearch.Text = "Search";
            btnsearch.UseVisualStyleBackColor = true;
            btnsearch.Click += btnsearch_Click;
            // 
            // dgvcmsquerystrings
            // 
            dgvcmsquerystrings.AllowUserToAddRows = false;
            dgvcmsquerystrings.AllowUserToDeleteRows = false;
            dgvcmsquerystrings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvcmsquerystrings.Columns.AddRange(new DataGridViewColumn[] { Method, Name });
            dgvcmsquerystrings.Location = new Point(-2, 46);
            dgvcmsquerystrings.Name = "dgvcmsquerystrings";
            dgvcmsquerystrings.ReadOnly = true;
            dgvcmsquerystrings.RowTemplate.Height = 25;
            dgvcmsquerystrings.Size = new Size(1246, 363);
            dgvcmsquerystrings.TabIndex = 11;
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
            txtduplicate.Location = new Point(0, 455);
            txtduplicate.Multiline = true;
            txtduplicate.Name = "txtduplicate";
            txtduplicate.ReadOnly = true;
            txtduplicate.Size = new Size(1242, 206);
            txtduplicate.TabIndex = 12;
            // 
            // lblcount
            // 
            lblcount.AutoSize = true;
            lblcount.Location = new Point(12, 424);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(0, 15);
            lblcount.TabIndex = 13;
            // 
            // CMSQueryStrings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 661);
            Controls.Add(lblcount);
            Controls.Add(txtduplicate);
            Controls.Add(dgvcmsquerystrings);
            Controls.Add(btnsearch);
            Controls.Add(txtsearch);
            Controls.Add(btnsend);
            Controls.Add(txtsend);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            //Name = "CMSQueryStrings";
            Text = "CMSQueryStrings";
            ((System.ComponentModel.ISupportInitialize)dgvcmsquerystrings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtsend;
        private Button btnsend;
        private TextBox txtsearch;
        private Button btnsearch;
        private DataGridView dgvcmsquerystrings;
        private DataGridViewTextBoxColumn Method;
        private DataGridViewTextBoxColumn Name;
        private TextBox txtduplicate;
        private Label lblcount;
    }
}