using System;

namespace Test.WriteReadActiveMq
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_props = new System.Windows.Forms.TextBox();
            this.btn_Write = new System.Windows.Forms.Button();
            this.txt_Body = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_pass = new System.Windows.Forms.TextBox();
            this.txt_user = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_listenTime = new System.Windows.Forms.TextBox();
            this.btn_Read = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_timeToLive = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_ReqId = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // txt_Wq
            // 
            this.txt_Wq.Location = new System.Drawing.Point(167, 153);
            this.txt_Wq.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Wq.Multiline = true;
            this.txt_Wq.Name = "txt_Wq";
            this.txt_Wq.Size = new System.Drawing.Size(276, 38);
            this.txt_Wq.TabIndex = 4;
            // 
            // txt_uri
            // 
            this.txt_uri.Location = new System.Drawing.Point(144, 15);
            this.txt_uri.Margin = new System.Windows.Forms.Padding(4);
            this.txt_uri.Multiline = true;
            this.txt_uri.Name = "txt_uri";
            this.txt_uri.Size = new System.Drawing.Size(799, 42);
            this.txt_uri.TabIndex = 1;
            // 
            // txt_Rq
            // 
            this.txt_Rq.Location = new System.Drawing.Point(623, 279);
            this.txt_Rq.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Rq.Multiline = true;
            this.txt_Rq.Name = "txt_Rq";
            this.txt_Rq.Size = new System.Drawing.Size(276, 38);
            this.txt_Rq.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(33, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "ConnectionUri:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 165);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 17);
            this.label2.TabIndex = 6;
            this.label2.Text = "WrteQueue:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(484, 291);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 17);
            this.label3.TabIndex = 7;
            this.label3.Text = "ReadQueue:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 231);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 17);
            this.label6.TabIndex = 11;
            this.label6.Text = "props spe by ;";
            // 
            // txt_props
            // 
            this.txt_props.Location = new System.Drawing.Point(167, 219);
            this.txt_props.Margin = new System.Windows.Forms.Padding(4);
            this.txt_props.Multiline = true;
            this.txt_props.Name = "txt_props";
            this.txt_props.Size = new System.Drawing.Size(732, 38);
            this.txt_props.TabIndex = 8;
            // 
            // btn_Write
            // 
            this.btn_Write.Location = new System.Drawing.Point(623, 407);
            this.btn_Write.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Write.Name = "btn_Write";
            this.btn_Write.Size = new System.Drawing.Size(277, 44);
            this.btn_Write.TabIndex = 12;
            this.btn_Write.Text = "write";
            this.btn_Write.UseVisualStyleBackColor = true;
            this.btn_Write.Click += new System.EventHandler(this.btn_Write_Click);
            // 
            // txt_Body
            // 
            this.txt_Body.Location = new System.Drawing.Point(167, 407);
            this.txt_Body.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Body.Multiline = true;
            this.txt_Body.Name = "txt_Body";
            this.txt_Body.Size = new System.Drawing.Size(424, 311);
            this.txt_Body.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 421);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 17);
            this.label7.TabIndex = 15;
            this.label7.Text = "Request To Send";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(484, 95);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 17);
            this.label10.TabIndex = 22;
            this.label10.Text = "Password:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(20, 95);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 17);
            this.label11.TabIndex = 21;
            this.label11.Text = "UserName:";
            // 
            // txt_pass
            // 
            this.txt_pass.Location = new System.Drawing.Point(623, 82);
            this.txt_pass.Margin = new System.Windows.Forms.Padding(4);
            this.txt_pass.Multiline = true;
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.Size = new System.Drawing.Size(276, 38);
            this.txt_pass.TabIndex = 3;
            // 
            // txt_user
            // 
            this.txt_user.Location = new System.Drawing.Point(167, 82);
            this.txt_user.Margin = new System.Windows.Forms.Padding(4);
            this.txt_user.Multiline = true;
            this.txt_user.Name = "txt_user";
            this.txt_user.Size = new System.Drawing.Size(276, 38);
            this.txt_user.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(484, 357);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(107, 17);
            this.label13.TabIndex = 26;
            this.label13.Text = "ListenTime min:";
            // 
            // txt_listenTime
            // 
            this.txt_listenTime.Location = new System.Drawing.Point(623, 345);
            this.txt_listenTime.Margin = new System.Windows.Forms.Padding(4);
            this.txt_listenTime.Multiline = true;
            this.txt_listenTime.Name = "txt_listenTime";
            this.txt_listenTime.Size = new System.Drawing.Size(276, 38);
            this.txt_listenTime.TabIndex = 25;
            // 
            // btn_Read
            // 
            this.btn_Read.Location = new System.Drawing.Point(623, 470);
            this.btn_Read.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Read.Name = "btn_Read";
            this.btn_Read.Size = new System.Drawing.Size(277, 44);
            this.btn_Read.TabIndex = 27;
            this.btn_Read.Text = "read";
            this.btn_Read.UseVisualStyleBackColor = true;
            this.btn_Read.Click += new System.EventHandler(this.btn_Read_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 291);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(74, 17);
            this.label9.TabIndex = 29;
            this.label9.Text = "NMSType:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 350);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(131, 17);
            this.label12.TabIndex = 31;
            this.label12.Text = "NMSTimeLive(min):";
            // 
            // txt_timeToLive
            // 
            this.txt_timeToLive.Location = new System.Drawing.Point(167, 338);
            this.txt_timeToLive.Margin = new System.Windows.Forms.Padding(4);
            this.txt_timeToLive.Multiline = true;
            this.txt_timeToLive.Name = "txt_timeToLive";
            this.txt_timeToLive.Size = new System.Drawing.Size(276, 38);
            this.txt_timeToLive.TabIndex = 30;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(484, 165);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 17);
            this.label4.TabIndex = 33;
            this.label4.Text = "ReqId:";
            // 
            // txt_ReqId
            // 
            this.txt_ReqId.Location = new System.Drawing.Point(623, 153);
            this.txt_ReqId.Margin = new System.Windows.Forms.Padding(4);
            this.txt_ReqId.Multiline = true;
            this.txt_ReqId.Name = "txt_ReqId";
            this.txt_ReqId.Size = new System.Drawing.Size(276, 38);
            this.txt_ReqId.TabIndex = 32;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(167, 284);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(276, 24);
            this.comboBox1.TabIndex = 34;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 725);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_ReqId);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txt_timeToLive);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btn_Read);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_listenTime);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txt_pass);
            this.Controls.Add(this.txt_user);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_Body);
            this.Controls.Add(this.btn_Write);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_props);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Rq);
            this.Controls.Add(this.txt_uri);
            this.Controls.Add(this.txt_Wq);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

       

        #endregion

        private System.Windows.Forms.TextBox txt_Wq;
        private System.Windows.Forms.TextBox txt_uri;
        private System.Windows.Forms.TextBox txt_Rq;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_props;
        private System.Windows.Forms.Button btn_Write;
        private System.Windows.Forms.TextBox txt_Body;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt_pass;
        private System.Windows.Forms.TextBox txt_user;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_listenTime;
        private System.Windows.Forms.Button btn_Read;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_timeToLive;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_ReqId;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

