namespace ConvertAppSettingFileToDB
{
    partial class ConvertJsonFileToDb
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
            components = new System.ComponentModel.Container();
            openFileDialog1 = new OpenFileDialog();
            label3 = new Label();
            drpAppName = new ComboBox();
            label4 = new Label();
            txtVersion = new TextBox();
            txtPath = new TextBox();
            label5 = new Label();
            btmUpload = new Button();
            button1 = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 122);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 4;
            label3.Text = "AppName";
            // 
            // drpAppName
            // 
            drpAppName.FormattingEnabled = true;
            drpAppName.Items.AddRange(new object[] { "ESB", "Proxy", "BTM", "BTS", "DashboardApi", "DashboardUi" });
            drpAppName.Location = new Point(158, 119);
            drpAppName.Name = "drpAppName";
            drpAppName.Size = new Size(191, 23);
            drpAppName.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 192);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 6;
            label4.Text = "Version";
            // 
            // txtVersion
            // 
            txtVersion.Location = new Point(158, 189);
            txtVersion.Name = "txtVersion";
            txtVersion.Size = new Size(191, 23);
            txtVersion.TabIndex = 7;
            // 
            // txtPath
            // 
            txtPath.Location = new Point(158, 51);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(466, 23);
            txtPath.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 59);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 9;
            label5.Text = "Path";
            // 
            // btmUpload
            // 
            btmUpload.Location = new Point(640, 51);
            btmUpload.Name = "btmUpload";
            btmUpload.Size = new Size(101, 23);
            btmUpload.TabIndex = 10;
            btmUpload.Text = "Upload";
            btmUpload.UseVisualStyleBackColor = true;
            btmUpload.Click += btmUpload_Click;
            // 
            // button1
            // 
            button1.Location = new Point(292, 278);
            button1.Name = "button1";
            button1.Size = new Size(221, 23);
            button1.TabIndex = 11;
            button1.Text = "Convert To DB";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ConvertJsonFileToDb
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 374);
            Controls.Add(button1);
            Controls.Add(btmUpload);
            Controls.Add(label5);
            Controls.Add(txtPath);
            Controls.Add(txtVersion);
            Controls.Add(label4);
            Controls.Add(drpAppName);
            Controls.Add(label3);
            Name = "ConvertJsonFileToDb";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private Label label3;
        private ComboBox drpAppName;
        private Label label4;
        private TextBox txtVersion;
        private TextBox txtPath;
        private Label label5;
        private Button btmUpload;
        private Button button1;
        private ErrorProvider errorProvider1;
    }
}