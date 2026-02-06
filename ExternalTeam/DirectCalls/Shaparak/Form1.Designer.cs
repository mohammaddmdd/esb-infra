namespace Shaparak
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.txt_BodyOtp = new System.Windows.Forms.TextBox();
            this.txt_Headers = new System.Windows.Forms.TextBox();
            this.btn_Send = new System.Windows.Forms.Button();
            this.txt_Shaparak = new System.Windows.Forms.TextBox();
            this.txt_esb = new System.Windows.Forms.TextBox();
            this.txt_BodyCardInfo = new System.Windows.Forms.TextBox();
            this.txt_PkShaparak = new System.Windows.Forms.TextBox();
            this.txt_res = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_timer = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txt_connectionType = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // txt_BodyOtp
            // 
            this.txt_BodyOtp.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txt_BodyOtp.Location = new System.Drawing.Point(12, 198);
            this.txt_BodyOtp.Multiline = true;
            this.txt_BodyOtp.Name = "txt_BodyOtp";
            this.txt_BodyOtp.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_BodyOtp.Size = new System.Drawing.Size(500, 314);
            this.txt_BodyOtp.TabIndex = 0;
            // 
            // txt_Headers
            // 
            this.txt_Headers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txt_Headers.Location = new System.Drawing.Point(12, 100);
            this.txt_Headers.Multiline = true;
            this.txt_Headers.Name = "txt_Headers";
            this.txt_Headers.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Headers.Size = new System.Drawing.Size(1012, 68);
            this.txt_Headers.TabIndex = 1;
            // 
            // btn_Send
            // 
            this.btn_Send.Location = new System.Drawing.Point(447, 538);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(142, 42);
            this.btn_Send.TabIndex = 2;
            this.btn_Send.Text = "Send";
            this.btn_Send.UseVisualStyleBackColor = true;
            this.btn_Send.Click += new System.EventHandler(this.button1_Click);
            // 
            // txt_Shaparak
            // 
            this.txt_Shaparak.Location = new System.Drawing.Point(12, 24);
            this.txt_Shaparak.Multiline = true;
            this.txt_Shaparak.Name = "txt_Shaparak";
            this.txt_Shaparak.Size = new System.Drawing.Size(500, 47);
            this.txt_Shaparak.TabIndex = 3;
            // 
            // txt_esb
            // 
            this.txt_esb.Location = new System.Drawing.Point(539, 24);
            this.txt_esb.Multiline = true;
            this.txt_esb.Name = "txt_esb";
            this.txt_esb.Size = new System.Drawing.Size(485, 47);
            this.txt_esb.TabIndex = 4;
            // 
            // txt_BodyCardInfo
            // 
            this.txt_BodyCardInfo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txt_BodyCardInfo.Location = new System.Drawing.Point(536, 198);
            this.txt_BodyCardInfo.Multiline = true;
            this.txt_BodyCardInfo.Name = "txt_BodyCardInfo";
            this.txt_BodyCardInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_BodyCardInfo.Size = new System.Drawing.Size(488, 314);
            this.txt_BodyCardInfo.TabIndex = 6;
            // 
            // txt_PkShaparak
            // 
            this.txt_PkShaparak.Location = new System.Drawing.Point(12, 538);
            this.txt_PkShaparak.Multiline = true;
            this.txt_PkShaparak.Name = "txt_PkShaparak";
            this.txt_PkShaparak.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_PkShaparak.Size = new System.Drawing.Size(418, 76);
            this.txt_PkShaparak.TabIndex = 7;
            // 
            // txt_res
            // 
            this.txt_res.Location = new System.Drawing.Point(12, 627);
            this.txt_res.Multiline = true;
            this.txt_res.Name = "txt_res";
            this.txt_res.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_res.Size = new System.Drawing.Size(1012, 308);
            this.txt_res.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(12, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "shaparakOtpUrl :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(538, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "GetCardInfoUrl :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(12, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "Headers :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(12, 171);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "otpBody :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(539, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 13;
            this.label5.Text = "getCardInfoBody :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(12, 515);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(146, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "PrivateKeyShaparak :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(606, 538);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(121, 20);
            this.label7.TabIndex = 15;
            this.label7.Text = "NewConnection :";
            // 
            // lbl_timer
            // 
            this.lbl_timer.AutoSize = true;
            this.lbl_timer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lbl_timer.ForeColor = System.Drawing.Color.Red;
            this.lbl_timer.Location = new System.Drawing.Point(497, 583);
            this.lbl_timer.Name = "lbl_timer";
            this.lbl_timer.Size = new System.Drawing.Size(0, 21);
            this.lbl_timer.TabIndex = 16;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txt_connectionType
            // 
            this.txt_connectionType.Location = new System.Drawing.Point(747, 538);
            this.txt_connectionType.Multiline = true;
            this.txt_connectionType.Name = "txt_connectionType";
            this.txt_connectionType.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txt_connectionType.Size = new System.Drawing.Size(245, 30);
            this.txt_connectionType.TabIndex = 17;
            this.txt_connectionType.Text = "true";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1050, 751);
            this.Controls.Add(this.txt_connectionType);
            this.Controls.Add(this.lbl_timer);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_res);
            this.Controls.Add(this.txt_PkShaparak);
            this.Controls.Add(this.txt_BodyCardInfo);
            this.Controls.Add(this.txt_esb);
            this.Controls.Add(this.txt_Shaparak);
            this.Controls.Add(this.btn_Send);
            this.Controls.Add(this.txt_Headers);
            this.Controls.Add(this.txt_BodyOtp);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_BodyOtp;
        private System.Windows.Forms.TextBox txt_Headers;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.TextBox txt_Shaparak;
        private System.Windows.Forms.TextBox txt_esb;
        private System.Windows.Forms.TextBox txt_BodyCardInfo;
        private System.Windows.Forms.TextBox txt_PkShaparak;
        private System.Windows.Forms.TextBox txt_res;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbl_timer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txt_connectionType;
    }
}
