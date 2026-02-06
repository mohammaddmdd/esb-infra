namespace PatternFinder
{
    partial class AcceptVersion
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
            dgvpatternfinder = new DataGridView();
            ClassName = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvpatternfinder).BeginInit();
            SuspendLayout();
            // 
            // txtsend
            // 
            txtsend.Location = new Point(12, 13);
            txtsend.Margin = new Padding(3, 4, 3, 4);
            txtsend.Name = "txtsend";
            txtsend.PlaceholderText = "C:\\GitRepo\\ESB\\....";
            txtsend.Size = new Size(722, 27);
            txtsend.TabIndex = 3;
            // 
            // btnsend
            // 
            btnsend.Location = new Point(740, 13);
            btnsend.Margin = new Padding(3, 4, 3, 4);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(86, 31);
            btnsend.TabIndex = 4;
            btnsend.Text = "Send";
            btnsend.UseVisualStyleBackColor = true;
            btnsend.Click += btnsend_Click;
            // 
            // dgvpatternfinder
            // 
            dgvpatternfinder.AllowUserToAddRows = false;
            dgvpatternfinder.AllowUserToDeleteRows = false;
            dgvpatternfinder.ColumnHeadersHeight = 29;
            dgvpatternfinder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvpatternfinder.Columns.AddRange(new DataGridViewColumn[] { ClassName });
            dgvpatternfinder.Location = new Point(12, 64);
            dgvpatternfinder.Margin = new Padding(3, 4, 3, 4);
            dgvpatternfinder.Name = "dgvpatternfinder";
            dgvpatternfinder.ReadOnly = true;
            dgvpatternfinder.RowHeadersWidth = 51;
            dgvpatternfinder.RowTemplate.Height = 25;
            dgvpatternfinder.Size = new Size(811, 456);
            dgvpatternfinder.TabIndex = 5;
            // 
            // ClassName
            // 
            ClassName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ClassName.HeaderText = "Class Name";
            ClassName.MinimumWidth = 6;
            ClassName.Name = "ClassName";
            ClassName.ReadOnly = true;
            // 
            // AcceptVersion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(835, 533);
            Controls.Add(dgvpatternfinder);
            Controls.Add(btnsend);
            Controls.Add(txtsend);
            Name = "AcceptVersion";
            Text = "AcceptVersion";
            ((System.ComponentModel.ISupportInitialize)dgvpatternfinder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtsend;
        private Button btnsend;
        private DataGridView dgvpatternfinder;
        private DataGridViewTextBoxColumn ClassName;
    }
}