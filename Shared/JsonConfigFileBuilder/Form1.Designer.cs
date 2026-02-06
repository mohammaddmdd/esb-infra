namespace JsonConfigFileBuilder
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLiveFilePath = new System.Windows.Forms.TextBox();
            this.txtGeneratedFilePath = new System.Windows.Forms.TextBox();
            this.txtNewFilePath = new System.Windows.Forms.TextBox();
            this.btnGenerateFile = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.liveFileOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialogForGeneratedFile = new System.Windows.Forms.FolderBrowserDialog();
            this.LiveFileOpenDialogBtn = new System.Windows.Forms.Button();
            this.NewFileOpenDialogBtn = new System.Windows.Forms.Button();
            this.newFileOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.GeneratedFilePath = new System.Windows.Forms.Button();
            this.txtGeneratedFileName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(104, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(553, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Please copy live and new json files in paths that you specify here:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(154, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "New File Path";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(159, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Live File Path";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(104, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(177, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "Generated File Path";
            // 
            // txtLiveFilePath
            // 
            this.txtLiveFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLiveFilePath.Location = new System.Drawing.Point(287, 106);
            this.txtLiveFilePath.Name = "txtLiveFilePath";
            this.txtLiveFilePath.Size = new System.Drawing.Size(494, 24);
            this.txtLiveFilePath.TabIndex = 4;
            this.txtLiveFilePath.Text = "D:\\ServerConfigs\\appsettingsLive.json";
            // 
            // txtGeneratedFilePath
            // 
            this.txtGeneratedFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGeneratedFilePath.Location = new System.Drawing.Point(287, 216);
            this.txtGeneratedFilePath.Name = "txtGeneratedFilePath";
            this.txtGeneratedFilePath.Size = new System.Drawing.Size(494, 24);
            this.txtGeneratedFilePath.TabIndex = 5;
            this.txtGeneratedFilePath.Text = "D:\\ServerConfigs";
            // 
            // txtNewFilePath
            // 
            this.txtNewFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewFilePath.Location = new System.Drawing.Point(287, 163);
            this.txtNewFilePath.Name = "txtNewFilePath";
            this.txtNewFilePath.Size = new System.Drawing.Size(494, 24);
            this.txtNewFilePath.TabIndex = 6;
            this.txtNewFilePath.Text = "D:\\ServerConfigs\\appsettings.json";
            // 
            // btnGenerateFile
            // 
            this.btnGenerateFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateFile.Location = new System.Drawing.Point(286, 311);
            this.btnGenerateFile.Name = "btnGenerateFile";
            this.btnGenerateFile.Size = new System.Drawing.Size(493, 35);
            this.btnGenerateFile.TabIndex = 7;
            this.btnGenerateFile.Text = "Generate";
            this.btnGenerateFile.UseVisualStyleBackColor = true;
            this.btnGenerateFile.Click += new System.EventHandler(this.btnGenerateFile_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(283, 364);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(218, 20);
            this.lblMessage.TabIndex = 8;
            this.lblMessage.Text = "File paths not specify properly";
            this.lblMessage.Visible = false;
            // 
            // liveFileOpenFileDialog
            // 
            this.liveFileOpenFileDialog.FileOk += new System.ComponentModel.CancelEventHandler(this.liveFileOpenFileDialog_FileOk);
            // 
            // LiveFileOpenDialogBtn
            // 
            this.LiveFileOpenDialogBtn.Location = new System.Drawing.Point(796, 105);
            this.LiveFileOpenDialogBtn.Name = "LiveFileOpenDialogBtn";
            this.LiveFileOpenDialogBtn.Size = new System.Drawing.Size(75, 23);
            this.LiveFileOpenDialogBtn.TabIndex = 9;
            this.LiveFileOpenDialogBtn.Text = "Open";
            this.LiveFileOpenDialogBtn.UseVisualStyleBackColor = true;
            this.LiveFileOpenDialogBtn.Click += new System.EventHandler(this.LiveFileOpenDialogBtn_Click);
            // 
            // NewFileOpenDialogBtn
            // 
            this.NewFileOpenDialogBtn.Location = new System.Drawing.Point(796, 161);
            this.NewFileOpenDialogBtn.Name = "NewFileOpenDialogBtn";
            this.NewFileOpenDialogBtn.Size = new System.Drawing.Size(75, 23);
            this.NewFileOpenDialogBtn.TabIndex = 10;
            this.NewFileOpenDialogBtn.Text = "Open";
            this.NewFileOpenDialogBtn.UseVisualStyleBackColor = true;
            this.NewFileOpenDialogBtn.Click += new System.EventHandler(this.NewFileOpenDialogBtn_Click);
            // 
            // newFileOpenFileDialog
            // 
            this.newFileOpenFileDialog.FileOk += new System.ComponentModel.CancelEventHandler(this.newFileOpenFileDialog_FileOk);
            // 
            // GeneratedFilePath
            // 
            this.GeneratedFilePath.Location = new System.Drawing.Point(796, 218);
            this.GeneratedFilePath.Name = "GeneratedFilePath";
            this.GeneratedFilePath.Size = new System.Drawing.Size(75, 23);
            this.GeneratedFilePath.TabIndex = 11;
            this.GeneratedFilePath.Text = "Select";
            this.GeneratedFilePath.UseVisualStyleBackColor = true;
            this.GeneratedFilePath.Click += new System.EventHandler(this.GeneratedFilePath_Click);
            // 
            // txtGeneratedFileName
            // 
            this.txtGeneratedFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGeneratedFileName.Location = new System.Drawing.Point(286, 260);
            this.txtGeneratedFileName.Name = "txtGeneratedFileName";
            this.txtGeneratedFileName.Size = new System.Drawing.Size(494, 24);
            this.txtGeneratedFileName.TabIndex = 12;
            this.txtGeneratedFileName.Text = "appsettingsGenerated.json";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(90, 259);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(191, 24);
            this.label5.TabIndex = 13;
            this.label5.Text = "Generated File Name";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1027, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtGeneratedFileName);
            this.Controls.Add(this.GeneratedFilePath);
            this.Controls.Add(this.NewFileOpenDialogBtn);
            this.Controls.Add(this.LiveFileOpenDialogBtn);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnGenerateFile);
            this.Controls.Add(this.txtNewFilePath);
            this.Controls.Add(this.txtGeneratedFilePath);
            this.Controls.Add(this.txtLiveFilePath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "FileGenerator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLiveFilePath;
        private System.Windows.Forms.TextBox txtGeneratedFilePath;
        private System.Windows.Forms.TextBox txtNewFilePath;
        private System.Windows.Forms.Button btnGenerateFile;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.OpenFileDialog liveFileOpenFileDialog;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialogForGeneratedFile;
        private System.Windows.Forms.Button LiveFileOpenDialogBtn;
        private System.Windows.Forms.Button NewFileOpenDialogBtn;
        private System.Windows.Forms.OpenFileDialog newFileOpenFileDialog;
        private System.Windows.Forms.Button GeneratedFilePath;
        private System.Windows.Forms.TextBox txtGeneratedFileName;
        private System.Windows.Forms.Label label5;
    }
}

