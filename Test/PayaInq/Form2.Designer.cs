namespace PayaInq
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ApiKey = new System.Windows.Forms.TextBox();
            serviceUrl = new System.Windows.Forms.TextBox();
            Transactionidstxt = new System.Windows.Forms.TextBox();
            button1 = new System.Windows.Forms.Button();
            contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
            label5 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            DBConnectionString = new System.Windows.Forms.TextBox();
            ResultTxt = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(615, 11);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(44, 15);
            label2.TabIndex = 9;
            label2.Text = "ApiKey";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(584, 45);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(75, 15);
            label3.TabIndex = 10;
            label3.Text = "آدرس سرویس";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(576, 132);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(83, 15);
            label1.TabIndex = 11;
            label1.Text = "TransactionIds";
            // 
            // ApiKey
            // 
            ApiKey.Location = new System.Drawing.Point(155, 3);
            ApiKey.Name = "ApiKey";
            ApiKey.Size = new System.Drawing.Size(391, 23);
            ApiKey.TabIndex = 4;
            // 
            // serviceUrl
            // 
            serviceUrl.Location = new System.Drawing.Point(155, 37);
            serviceUrl.Name = "serviceUrl";
            serviceUrl.Size = new System.Drawing.Size(391, 23);
            serviceUrl.TabIndex = 5;
            // 
            // Transactionidstxt
            // 
            Transactionidstxt.Location = new System.Drawing.Point(155, 124);
            Transactionidstxt.Multiline = true;
            Transactionidstxt.Name = "Transactionidstxt";
            Transactionidstxt.PlaceholderText = "1234-4234-6534,342354-3424-534";
            Transactionidstxt.Size = new System.Drawing.Size(391, 307);
            Transactionidstxt.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(307, 437);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(75, 23);
            button1.TabIndex = 3;
            button1.Text = "ارسال";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(584, 84);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(76, 15);
            label5.TabIndex = 12;
            label5.Text = "آدرس دیتابیس";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(627, 433);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(32, 15);
            label4.TabIndex = 13;
            label4.Text = "نتیجه";
            // 
            // DBConnectionString
            // 
            DBConnectionString.Location = new System.Drawing.Point(155, 76);
            DBConnectionString.Name = "DBConnectionString";
            DBConnectionString.Size = new System.Drawing.Size(391, 23);
            DBConnectionString.TabIndex = 7;
            // 
            // ResultTxt
            // 
            ResultTxt.Location = new System.Drawing.Point(155, 466);
            ResultTxt.Multiline = true;
            ResultTxt.Name = "ResultTxt";
            ResultTxt.PlaceholderText = "1234-4234-6534,342354-3424-534";
            ResultTxt.Size = new System.Drawing.Size(391, 246);
            ResultTxt.TabIndex = 8;
            // 
            // Form2
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 735);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(ApiKey);
            Controls.Add(serviceUrl);
            Controls.Add(Transactionidstxt);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(DBConnectionString);
            Controls.Add(ResultTxt);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox ApiKey;
        private System.Windows.Forms.TextBox serviceUrl;
        private System.Windows.Forms.TextBox Transactionidstxt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox DBConnectionString;
        private System.Windows.Forms.TextBox ResultTxt;
    }
}