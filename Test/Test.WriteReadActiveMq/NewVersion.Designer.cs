namespace Test.WriteReadActiveMq
{
    partial class NewVersion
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btn_write = new System.Windows.Forms.Button();
            this.txt_Body = new System.Windows.Forms.TextBox();
            this.txt_TTL = new System.Windows.Forms.TextBox();
            this.txt_NmsType = new System.Windows.Forms.TextBox();
            this.txt_Properties = new System.Windows.Forms.TextBox();
            this.txt_CorelationId = new System.Windows.Forms.TextBox();
            this.txt_writeQ = new System.Windows.Forms.TextBox();
            this.txt_password = new System.Windows.Forms.TextBox();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Uri = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Read = new System.Windows.Forms.TabPage();
            this.Dgr_Responses = new System.Windows.Forms.DataGridView();
            this.btn_ReadFromQ = new System.Windows.Forms.Button();
            this.txt_ListenTime = new System.Windows.Forms.TextBox();
            this.txt_ReadQ = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.Read.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgr_Responses)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.Read);
            this.tabControl1.Location = new System.Drawing.Point(2, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 597);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btn_write);
            this.tabPage1.Controls.Add(this.txt_Body);
            this.tabPage1.Controls.Add(this.txt_TTL);
            this.tabPage1.Controls.Add(this.txt_NmsType);
            this.tabPage1.Controls.Add(this.txt_Properties);
            this.tabPage1.Controls.Add(this.txt_CorelationId);
            this.tabPage1.Controls.Add(this.txt_writeQ);
            this.tabPage1.Controls.Add(this.txt_password);
            this.tabPage1.Controls.Add(this.txt_username);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.label10);
            this.tabPage1.Controls.Add(this.label11);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txt_Uri);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 571);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Write";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btn_write
            // 
            this.btn_write.Location = new System.Drawing.Point(443, 435);
            this.btn_write.Name = "btn_write";
            this.btn_write.Size = new System.Drawing.Size(115, 38);
            this.btn_write.TabIndex = 52;
            this.btn_write.Text = "Write To Queue";
            this.btn_write.UseVisualStyleBackColor = true;
            this.btn_write.Click += new System.EventHandler(this.btn_write_Click);
            // 
            // txt_Body
            // 
            this.txt_Body.Location = new System.Drawing.Point(104, 266);
            this.txt_Body.Multiline = true;
            this.txt_Body.Name = "txt_Body";
            this.txt_Body.Size = new System.Drawing.Size(290, 295);
            this.txt_Body.TabIndex = 51;
            // 
            // txt_TTL
            // 
            this.txt_TTL.Location = new System.Drawing.Point(443, 219);
            this.txt_TTL.Multiline = true;
            this.txt_TTL.Name = "txt_TTL";
            this.txt_TTL.Size = new System.Drawing.Size(178, 32);
            this.txt_TTL.TabIndex = 50;
            // 
            // txt_NmsType
            // 
            this.txt_NmsType.Location = new System.Drawing.Point(91, 219);
            this.txt_NmsType.Multiline = true;
            this.txt_NmsType.Name = "txt_NmsType";
            this.txt_NmsType.Size = new System.Drawing.Size(208, 32);
            this.txt_NmsType.TabIndex = 49;
            // 
            // txt_Properties
            // 
            this.txt_Properties.Location = new System.Drawing.Point(91, 169);
            this.txt_Properties.Multiline = true;
            this.txt_Properties.Name = "txt_Properties";
            this.txt_Properties.Size = new System.Drawing.Size(673, 35);
            this.txt_Properties.TabIndex = 48;
            // 
            // txt_CorelationId
            // 
            this.txt_CorelationId.Location = new System.Drawing.Point(413, 120);
            this.txt_CorelationId.Multiline = true;
            this.txt_CorelationId.Name = "txt_CorelationId";
            this.txt_CorelationId.Size = new System.Drawing.Size(208, 32);
            this.txt_CorelationId.TabIndex = 47;
            // 
            // txt_writeQ
            // 
            this.txt_writeQ.Location = new System.Drawing.Point(91, 120);
            this.txt_writeQ.Multiline = true;
            this.txt_writeQ.Name = "txt_writeQ";
            this.txt_writeQ.Size = new System.Drawing.Size(208, 32);
            this.txt_writeQ.TabIndex = 46;
            // 
            // txt_password
            // 
            this.txt_password.Location = new System.Drawing.Point(413, 68);
            this.txt_password.Multiline = true;
            this.txt_password.Name = "txt_password";
            this.txt_password.Size = new System.Drawing.Size(208, 32);
            this.txt_password.TabIndex = 45;
            // 
            // txt_username
            // 
            this.txt_username.Location = new System.Drawing.Point(91, 68);
            this.txt_username.Multiline = true;
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(208, 32);
            this.txt_username.TabIndex = 44;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(338, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 43;
            this.label4.Text = "CoRelationId:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(338, 226);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(99, 13);
            this.label12.TabIndex = 42;
            this.label12.Text = "NMSTimeLive(min):";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 226);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 13);
            this.label9.TabIndex = 41;
            this.label9.Text = "NMSType:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(338, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 13);
            this.label10.TabIndex = 39;
            this.label10.Text = "Password:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 75);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 38;
            this.label11.Text = "UserName:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 269);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 13);
            this.label7.TabIndex = 37;
            this.label7.Text = "Request To Send";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 172);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 13);
            this.label6.TabIndex = 36;
            this.label6.Text = "props spe by ;";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "WrteQueue:";
            // 
            // txt_Uri
            // 
            this.txt_Uri.Location = new System.Drawing.Point(91, 17);
            this.txt_Uri.Multiline = true;
            this.txt_Uri.Name = "txt_Uri";
            this.txt_Uri.Size = new System.Drawing.Size(673, 33);
            this.txt_Uri.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Connection Uri:";
            // 
            // Read
            // 
            this.Read.Controls.Add(this.Dgr_Responses);
            this.Read.Controls.Add(this.btn_ReadFromQ);
            this.Read.Controls.Add(this.txt_ListenTime);
            this.Read.Controls.Add(this.txt_ReadQ);
            this.Read.Controls.Add(this.label13);
            this.Read.Controls.Add(this.label3);
            this.Read.Location = new System.Drawing.Point(4, 22);
            this.Read.Name = "Read";
            this.Read.Padding = new System.Windows.Forms.Padding(3);
            this.Read.Size = new System.Drawing.Size(792, 571);
            this.Read.TabIndex = 1;
            this.Read.Text = "Read";
            this.Read.UseVisualStyleBackColor = true;
            this.Read.Click += new System.EventHandler(this.Read_Click);
            // 
            // Dgr_Responses
            // 
            this.Dgr_Responses.AllowUserToAddRows = false;
            this.Dgr_Responses.AllowUserToDeleteRows = false;
            this.Dgr_Responses.AllowUserToOrderColumns = true;
            this.Dgr_Responses.AllowUserToResizeRows = false;
            this.Dgr_Responses.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.Dgr_Responses.Location = new System.Drawing.Point(9, 163);
            this.Dgr_Responses.MultiSelect = false;
            this.Dgr_Responses.Name = "Dgr_Responses";
            this.Dgr_Responses.ReadOnly = true;
            this.Dgr_Responses.RowHeadersWidth = 4;
            this.Dgr_Responses.Size = new System.Drawing.Size(773, 398);
            this.Dgr_Responses.TabIndex = 54;
            // 
            // btn_ReadFromQ
            // 
            this.btn_ReadFromQ.Location = new System.Drawing.Point(173, 119);
            this.btn_ReadFromQ.Name = "btn_ReadFromQ";
            this.btn_ReadFromQ.Size = new System.Drawing.Size(115, 38);
            this.btn_ReadFromQ.TabIndex = 53;
            this.btn_ReadFromQ.Text = "ListenToQueue";
            this.btn_ReadFromQ.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btn_ReadFromQ.UseVisualStyleBackColor = true;
            this.btn_ReadFromQ.Click += new System.EventHandler(this.btn_ReadFromQ_Click);
            // 
            // txt_ListenTime
            // 
            this.txt_ListenTime.Location = new System.Drawing.Point(92, 67);
            this.txt_ListenTime.Multiline = true;
            this.txt_ListenTime.Name = "txt_ListenTime";
            this.txt_ListenTime.Size = new System.Drawing.Size(196, 32);
            this.txt_ListenTime.TabIndex = 46;
            this.txt_ListenTime.Text = "0";
            // 
            // txt_ReadQ
            // 
            this.txt_ReadQ.Location = new System.Drawing.Point(80, 6);
            this.txt_ReadQ.Multiline = true;
            this.txt_ReadQ.Name = "txt_ReadQ";
            this.txt_ReadQ.Size = new System.Drawing.Size(208, 32);
            this.txt_ReadQ.TabIndex = 45;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 78);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 13);
            this.label13.TabIndex = 41;
            this.label13.Text = "ListenTime min:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "ReadQueue:";
            // 
            // NewVersion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 596);
            this.Controls.Add(this.tabControl1);
            this.Name = "NewVersion";
            this.Text = "NewVersion";
            this.Load += new System.EventHandler(this.NewVersion_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.Read.ResumeLayout(false);
            this.Read.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgr_Responses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage Read;
        private System.Windows.Forms.TextBox txt_Uri;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_TTL;
        private System.Windows.Forms.TextBox txt_NmsType;
        private System.Windows.Forms.TextBox txt_Properties;
        private System.Windows.Forms.TextBox txt_CorelationId;
        private System.Windows.Forms.TextBox txt_writeQ;
        private System.Windows.Forms.TextBox txt_password;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_write;
        private System.Windows.Forms.TextBox txt_Body;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_ReadFromQ;
        private System.Windows.Forms.TextBox txt_ListenTime;
        private System.Windows.Forms.TextBox txt_ReadQ;
        private System.Windows.Forms.DataGridView Dgr_Responses;
    }
}