namespace PichakDirectCall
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
            this.txt_terminal = new System.Windows.Forms.TextBox();
            this.txt_res = new System.Windows.Forms.TextBox();
            this.txt_req = new System.Windows.Forms.TextBox();
            this.txt_url = new System.Windows.Forms.TextBox();
            this.txt_branchCode = new System.Windows.Forms.TextBox();
            this.txt_user = new System.Windows.Forms.TextBox();
            this.txt_auth = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_Send = new System.Windows.Forms.Button();
            this.txt_header = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txt_terminal
            // 
            this.txt_terminal.Location = new System.Drawing.Point(12, 108);
            this.txt_terminal.Multiline = true;
            this.txt_terminal.Name = "txt_terminal";
            this.txt_terminal.Size = new System.Drawing.Size(501, 41);
            this.txt_terminal.TabIndex = 2;
            // 
            // txt_res
            // 
            this.txt_res.Location = new System.Drawing.Point(12, 555);
            this.txt_res.Multiline = true;
            this.txt_res.Name = "txt_res";
            this.txt_res.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_res.Size = new System.Drawing.Size(976, 171);
            this.txt_res.TabIndex = 8;
            // 
            // txt_req
            // 
            this.txt_req.Location = new System.Drawing.Point(12, 264);
            this.txt_req.Multiline = true;
            this.txt_req.Name = "txt_req";
            this.txt_req.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_req.Size = new System.Drawing.Size(976, 144);
            this.txt_req.TabIndex = 6;
            // 
            // txt_url
            // 
            this.txt_url.Location = new System.Drawing.Point(12, 29);
            this.txt_url.Multiline = true;
            this.txt_url.Name = "txt_url";
            this.txt_url.Size = new System.Drawing.Size(976, 41);
            this.txt_url.TabIndex = 1;
            // 
            // txt_branchCode
            // 
            this.txt_branchCode.Location = new System.Drawing.Point(549, 108);
            this.txt_branchCode.Multiline = true;
            this.txt_branchCode.Name = "txt_branchCode";
            this.txt_branchCode.Size = new System.Drawing.Size(439, 41);
            this.txt_branchCode.TabIndex = 3;
            // 
            // txt_user
            // 
            this.txt_user.Location = new System.Drawing.Point(12, 178);
            this.txt_user.Multiline = true;
            this.txt_user.Name = "txt_user";
            this.txt_user.Size = new System.Drawing.Size(501, 41);
            this.txt_user.TabIndex = 4;
            // 
            // txt_auth
            // 
            this.txt_auth.Location = new System.Drawing.Point(549, 181);
            this.txt_auth.Multiline = true;
            this.txt_auth.Name = "txt_auth";
            this.txt_auth.Size = new System.Drawing.Size(439, 41);
            this.txt_auth.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "URL:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "TerminalName:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 20);
            this.label3.TabIndex = 12;
            this.label3.Text = "BranchUserName:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(545, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 13;
            this.label4.Text = "BranchCode:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(545, 158);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "customerAuthStatus:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(8, 241);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(114, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "RequestBody:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 523);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 20);
            this.label7.TabIndex = 16;
            this.label7.Text = "ResponseBody:";
            // 
            // btn_Send
            // 
            this.btn_Send.Location = new System.Drawing.Point(456, 414);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(138, 36);
            this.btn_Send.TabIndex = 7;
            this.btn_Send.Text = "send";
            this.btn_Send.UseVisualStyleBackColor = true;
            this.btn_Send.Click += new System.EventHandler(this.btn_Send_Click);
            // 
            // txt_header
            // 
            this.txt_header.Location = new System.Drawing.Point(12, 456);
            this.txt_header.Multiline = true;
            this.txt_header.Name = "txt_header";
            this.txt_header.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_header.Size = new System.Drawing.Size(976, 52);
            this.txt_header.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1015, 728);
            this.Controls.Add(this.txt_header);
            this.Controls.Add(this.btn_Send);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_auth);
            this.Controls.Add(this.txt_user);
            this.Controls.Add(this.txt_branchCode);
            this.Controls.Add(this.txt_url);
            this.Controls.Add(this.txt_req);
            this.Controls.Add(this.txt_res);
            this.Controls.Add(this.txt_terminal);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pichak Direct Call";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_terminal;
        private System.Windows.Forms.TextBox txt_res;
        private System.Windows.Forms.TextBox txt_req;
        private System.Windows.Forms.TextBox txt_url;
        private System.Windows.Forms.TextBox txt_branchCode;
        private System.Windows.Forms.TextBox txt_user;
        private System.Windows.Forms.TextBox txt_auth;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.TextBox txt_header;
    }
}

