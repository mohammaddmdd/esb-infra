namespace Test.SmsPodByQueue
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
            this.txt_Wq = new System.Windows.Forms.TextBox();
            this.txt_uri = new System.Windows.Forms.TextBox();
            this.txt_Rq = new System.Windows.Forms.TextBox();
            this.txt_peerName = new System.Windows.Forms.TextBox();
            this.txt_smsType = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_token = new System.Windows.Forms.TextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.txt_Body = new System.Windows.Forms.TextBox();
            this.txt_Res = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_mobile = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_pass = new System.Windows.Forms.TextBox();
            this.txt_user = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_ServiceName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_listenTime = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txt_Wq
            // 
            this.txt_Wq.Location = new System.Drawing.Point(125, 124);
            this.txt_Wq.Multiline = true;
            this.txt_Wq.Name = "txt_Wq";
            this.txt_Wq.Size = new System.Drawing.Size(208, 32);
            this.txt_Wq.TabIndex = 4;
            // 
            // txt_uri
            // 
            this.txt_uri.Location = new System.Drawing.Point(108, 12);
            this.txt_uri.Multiline = true;
            this.txt_uri.Name = "txt_uri";
            this.txt_uri.Size = new System.Drawing.Size(600, 35);
            this.txt_uri.TabIndex = 1;
            // 
            // txt_Rq
            // 
            this.txt_Rq.Location = new System.Drawing.Point(467, 124);
            this.txt_Rq.Multiline = true;
            this.txt_Rq.Name = "txt_Rq";
            this.txt_Rq.Size = new System.Drawing.Size(208, 32);
            this.txt_Rq.TabIndex = 5;
            // 
            // txt_peerName
            // 
            this.txt_peerName.Location = new System.Drawing.Point(125, 182);
            this.txt_peerName.Multiline = true;
            this.txt_peerName.Name = "txt_peerName";
            this.txt_peerName.Size = new System.Drawing.Size(208, 32);
            this.txt_peerName.TabIndex = 6;
            // 
            // txt_smsType
            // 
            this.txt_smsType.Location = new System.Drawing.Point(467, 182);
            this.txt_smsType.Multiline = true;
            this.txt_smsType.Name = "txt_smsType";
            this.txt_smsType.Size = new System.Drawing.Size(208, 32);
            this.txt_smsType.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "ConnectionUri:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "WrteQueue:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(363, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "ReadQueue:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "PeerName:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(363, 192);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "SmsType:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Token:";
            // 
            // txt_token
            // 
            this.txt_token.Location = new System.Drawing.Point(125, 238);
            this.txt_token.Multiline = true;
            this.txt_token.Name = "txt_token";
            this.txt_token.Size = new System.Drawing.Size(208, 32);
            this.txt_token.TabIndex = 8;
            // 
            // btn_send
            // 
            this.btn_send.Location = new System.Drawing.Point(467, 289);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(208, 36);
            this.btn_send.TabIndex = 12;
            this.btn_send.Text = "SendSms";
            this.btn_send.UseVisualStyleBackColor = true;
            this.btn_send.Click += new System.EventHandler(this.Btn_send_Click);
            // 
            // txt_Body
            // 
            this.txt_Body.Location = new System.Drawing.Point(125, 348);
            this.txt_Body.Multiline = true;
            this.txt_Body.Name = "txt_Body";
            this.txt_Body.Size = new System.Drawing.Size(208, 186);
            this.txt_Body.TabIndex = 11;
            // 
            // txt_Res
            // 
            this.txt_Res.Location = new System.Drawing.Point(467, 348);
            this.txt_Res.Multiline = true;
            this.txt_Res.Name = "txt_Res";
            this.txt_Res.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Res.Size = new System.Drawing.Size(208, 186);
            this.txt_Res.TabIndex = 13;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 351);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Body:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(363, 351);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 13);
            this.label8.TabIndex = 16;
            this.label8.Text = "Response:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(363, 248);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 13);
            this.label9.TabIndex = 18;
            this.label9.Text = "MobileNum(,):";
            // 
            // txt_mobile
            // 
            this.txt_mobile.Location = new System.Drawing.Point(467, 238);
            this.txt_mobile.Multiline = true;
            this.txt_mobile.Name = "txt_mobile";
            this.txt_mobile.Size = new System.Drawing.Size(208, 32);
            this.txt_mobile.TabIndex = 9;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(363, 77);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 13);
            this.label10.TabIndex = 22;
            this.label10.Text = "Password:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(15, 77);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 21;
            this.label11.Text = "UserName:";
            // 
            // txt_pass
            // 
            this.txt_pass.Location = new System.Drawing.Point(467, 67);
            this.txt_pass.Multiline = true;
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.Size = new System.Drawing.Size(208, 32);
            this.txt_pass.TabIndex = 3;
            // 
            // txt_user
            // 
            this.txt_user.Location = new System.Drawing.Point(125, 67);
            this.txt_user.Multiline = true;
            this.txt_user.Name = "txt_user";
            this.txt_user.Size = new System.Drawing.Size(208, 32);
            this.txt_user.TabIndex = 2;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(15, 299);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 13);
            this.label12.TabIndex = 24;
            this.label12.Text = "ServiceName:";
            // 
            // txt_ServiceName
            // 
            this.txt_ServiceName.Location = new System.Drawing.Point(125, 289);
            this.txt_ServiceName.Multiline = true;
            this.txt_ServiceName.Name = "txt_ServiceName";
            this.txt_ServiceName.Size = new System.Drawing.Size(208, 32);
            this.txt_ServiceName.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(15, 576);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 13);
            this.label13.TabIndex = 26;
            this.label13.Text = "ListenTime min:";
            // 
            // txt_listenTime
            // 
            this.txt_listenTime.Location = new System.Drawing.Point(125, 566);
            this.txt_listenTime.Multiline = true;
            this.txt_listenTime.Name = "txt_listenTime";
            this.txt_listenTime.Size = new System.Drawing.Size(208, 32);
            this.txt_listenTime.TabIndex = 25;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 610);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_listenTime);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txt_ServiceName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txt_pass);
            this.Controls.Add(this.txt_user);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_mobile);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_Res);
            this.Controls.Add(this.txt_Body);
            this.Controls.Add(this.btn_send);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_token);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_smsType);
            this.Controls.Add(this.txt_peerName);
            this.Controls.Add(this.txt_Rq);
            this.Controls.Add(this.txt_uri);
            this.Controls.Add(this.txt_Wq);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Wq;
        private System.Windows.Forms.TextBox txt_uri;
        private System.Windows.Forms.TextBox txt_Rq;
        private System.Windows.Forms.TextBox txt_peerName;
        private System.Windows.Forms.TextBox txt_smsType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_token;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.TextBox txt_Body;
        private System.Windows.Forms.TextBox txt_Res;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_mobile;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt_pass;
        private System.Windows.Forms.TextBox txt_user;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_ServiceName;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_listenTime;
    }
}

