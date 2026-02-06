namespace PatternFinder
{
    partial class CoreUseCase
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
            dgvpatternfinder = new DataGridView();
            UseCaseName = new DataGridViewTextBoxColumn();
            ClassName = new DataGridViewTextBoxColumn();
            btnsend = new Button();
            txtsend = new TextBox();
            lblcount = new Label();
            txtduplicate = new TextBox();
            txtsearch = new TextBox();
            btnsearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvpatternfinder).BeginInit();
            SuspendLayout();
            // 
            // dgvpatternfinder
            // 
            dgvpatternfinder.AllowUserToAddRows = false;
            dgvpatternfinder.AllowUserToDeleteRows = false;
            dgvpatternfinder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvpatternfinder.Columns.AddRange(new DataGridViewColumn[] { UseCaseName, ClassName });
            dgvpatternfinder.Location = new Point(0, 52);
            dgvpatternfinder.Name = "dgvpatternfinder";
            dgvpatternfinder.ReadOnly = true;
            dgvpatternfinder.RowTemplate.Height = 25;
            dgvpatternfinder.Size = new Size(1256, 413);
            dgvpatternfinder.TabIndex = 0;
            dgvpatternfinder.CellContentClick += dgvpatternfinder_CellContentClick;
            // 
            // UseCaseName
            // 
            UseCaseName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            UseCaseName.HeaderText = "UseCase Name";
            UseCaseName.Name = "UseCaseName";
            UseCaseName.ReadOnly = true;
            // 
            // ClassName
            // 
            ClassName.HeaderText = "Class Name";
            ClassName.Name = "ClassName";
            ClassName.ReadOnly = true;
            ClassName.Width = 800;
            // 
            // btnsend
            // 
            btnsend.Location = new Point(650, 13);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(75, 23);
            btnsend.TabIndex = 1;
            btnsend.Text = "Send";
            btnsend.UseVisualStyleBackColor = true;
            btnsend.Click += btnsend_Click;
            // 
            // txtsend
            // 
            txtsend.Location = new Point(12, 12);
            txtsend.Name = "txtsend";
            txtsend.PlaceholderText = "C:\\GitRepo\\ESB\\....";
            txtsend.Size = new Size(632, 23);
            txtsend.TabIndex = 2;
            // 
            // lblcount
            // 
            lblcount.AutoSize = true;
            lblcount.Location = new Point(12, 482);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(0, 15);
            lblcount.TabIndex = 3;
            // 
            // txtduplicate
            // 
            txtduplicate.Cursor = Cursors.IBeam;
            txtduplicate.Dock = DockStyle.Bottom;
            txtduplicate.Location = new Point(0, 515);
            txtduplicate.Multiline = true;
            txtduplicate.Name = "txtduplicate";
            txtduplicate.ReadOnly = true;
            txtduplicate.Size = new Size(1255, 228);
            txtduplicate.TabIndex = 4;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(731, 13);
            txtsearch.Name = "txtsearch";
            txtsearch.PlaceholderText = "name=\"\"search-customer-by-number-for-service\"\"";
            txtsearch.Size = new Size(418, 23);
            txtsearch.TabIndex = 5;
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(1155, 13);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(75, 23);
            btnsearch.TabIndex = 6;
            btnsearch.Text = "Search";
            btnsearch.UseVisualStyleBackColor = true;
            btnsearch.Click += btnsearch_Click;
            // 
            // CoreUseCase
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1255, 743);
            Controls.Add(btnsearch);
            Controls.Add(txtsearch);
            Controls.Add(txtduplicate);
            Controls.Add(lblcount);
            Controls.Add(txtsend);
            Controls.Add(btnsend);
            Controls.Add(dgvpatternfinder);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CoreUseCase";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PatternFinder";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvpatternfinder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvpatternfinder;
        private Button btnsend;
        private TextBox txtsend;
        private Label lblcount;
        private TextBox txtduplicate;
        private TextBox txtsearch;
        private Button btnsearch;
        private DataGridViewTextBoxColumn UseCaseName;
        private DataGridViewTextBoxColumn ClassName;
    }
}