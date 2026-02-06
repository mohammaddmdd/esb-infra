namespace SiaghSignApp
{
    partial class Main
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
            this.plainTextBox = new System.Windows.Forms.TextBox();
            this.plainSignedTextBox = new System.Windows.Forms.TextBox();
            this.plainCipherTextBox = new System.Windows.Forms.TextBox();
            this.plainSignedCipherTextBox = new System.Windows.Forms.TextBox();
            this.plainCipherSignedTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.plainToSignBtn = new System.Windows.Forms.Button();
            this.signToCipherBtn1 = new System.Windows.Forms.Button();
            this.plainToCipherBtn = new System.Windows.Forms.Button();
            this.cipherToSignBtn2 = new System.Windows.Forms.Button();
            this.signToPlainBtn = new System.Windows.Forms.Button();
            this.cipherToSignBtn1 = new System.Windows.Forms.Button();
            this.cipherToPlainBtn = new System.Windows.Forms.Button();
            this.signToCipherBtn2 = new System.Windows.Forms.Button();
            this.clearAll = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // plainTextBox
            // 
            this.plainTextBox.Location = new System.Drawing.Point(27, 50);
            this.plainTextBox.Multiline = true;
            this.plainTextBox.Name = "plainTextBox";
            this.plainTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.plainTextBox.Size = new System.Drawing.Size(354, 640);
            this.plainTextBox.TabIndex = 0;
            // 
            // plainSignedTextBox
            // 
            this.plainSignedTextBox.Location = new System.Drawing.Point(457, 50);
            this.plainSignedTextBox.Multiline = true;
            this.plainSignedTextBox.Name = "plainSignedTextBox";
            this.plainSignedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.plainSignedTextBox.Size = new System.Drawing.Size(330, 302);
            this.plainSignedTextBox.TabIndex = 1;
            // 
            // plainCipherTextBox
            // 
            this.plainCipherTextBox.Location = new System.Drawing.Point(457, 398);
            this.plainCipherTextBox.Multiline = true;
            this.plainCipherTextBox.Name = "plainCipherTextBox";
            this.plainCipherTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.plainCipherTextBox.Size = new System.Drawing.Size(329, 292);
            this.plainCipherTextBox.TabIndex = 2;
            // 
            // plainSignedCipherTextBox
            // 
            this.plainSignedCipherTextBox.Location = new System.Drawing.Point(862, 50);
            this.plainSignedCipherTextBox.Multiline = true;
            this.plainSignedCipherTextBox.Name = "plainSignedCipherTextBox";
            this.plainSignedCipherTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.plainSignedCipherTextBox.Size = new System.Drawing.Size(318, 302);
            this.plainSignedCipherTextBox.TabIndex = 3;
            // 
            // plainCipherSignedTextBox
            // 
            this.plainCipherSignedTextBox.Location = new System.Drawing.Point(862, 398);
            this.plainCipherSignedTextBox.Multiline = true;
            this.plainCipherSignedTextBox.Name = "plainCipherSignedTextBox";
            this.plainCipherSignedTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.plainCipherSignedTextBox.Size = new System.Drawing.Size(318, 292);
            this.plainCipherSignedTextBox.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(153, 699);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Plain";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(585, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Signed";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(994, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Cipher";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(599, 699);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Cipher";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(994, 699);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Signed";
            // 
            // plainToSignBtn
            // 
            this.plainToSignBtn.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.plainToSignBtn.Location = new System.Drawing.Point(396, 150);
            this.plainToSignBtn.Name = "plainToSignBtn";
            this.plainToSignBtn.Size = new System.Drawing.Size(45, 35);
            this.plainToSignBtn.TabIndex = 6;
            this.plainToSignBtn.Text = "è";
            this.plainToSignBtn.UseVisualStyleBackColor = true;
            this.plainToSignBtn.Click += new System.EventHandler(this.plainToSignBtn_Click);
            // 
            // signToCipherBtn1
            // 
            this.signToCipherBtn1.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.signToCipherBtn1.Location = new System.Drawing.Point(800, 150);
            this.signToCipherBtn1.Name = "signToCipherBtn1";
            this.signToCipherBtn1.Size = new System.Drawing.Size(45, 35);
            this.signToCipherBtn1.TabIndex = 6;
            this.signToCipherBtn1.Text = "è";
            this.signToCipherBtn1.UseVisualStyleBackColor = true;
            this.signToCipherBtn1.Click += new System.EventHandler(this.signToCipherBtn1_Click);
            // 
            // plainToCipherBtn
            // 
            this.plainToCipherBtn.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.plainToCipherBtn.Location = new System.Drawing.Point(396, 487);
            this.plainToCipherBtn.Name = "plainToCipherBtn";
            this.plainToCipherBtn.Size = new System.Drawing.Size(45, 35);
            this.plainToCipherBtn.TabIndex = 6;
            this.plainToCipherBtn.Text = "è";
            this.plainToCipherBtn.UseVisualStyleBackColor = true;
            this.plainToCipherBtn.Click += new System.EventHandler(this.plainToCipherBtn_Click);
            // 
            // cipherToSignBtn2
            // 
            this.cipherToSignBtn2.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cipherToSignBtn2.Location = new System.Drawing.Point(800, 487);
            this.cipherToSignBtn2.Name = "cipherToSignBtn2";
            this.cipherToSignBtn2.Size = new System.Drawing.Size(45, 35);
            this.cipherToSignBtn2.TabIndex = 6;
            this.cipherToSignBtn2.Text = "è";
            this.cipherToSignBtn2.UseVisualStyleBackColor = true;
            this.cipherToSignBtn2.Click += new System.EventHandler(this.cipherToSignBtn2_Click);
            // 
            // signToPlainBtn
            // 
            this.signToPlainBtn.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.signToPlainBtn.Location = new System.Drawing.Point(396, 215);
            this.signToPlainBtn.Name = "signToPlainBtn";
            this.signToPlainBtn.Size = new System.Drawing.Size(45, 35);
            this.signToPlainBtn.TabIndex = 6;
            this.signToPlainBtn.Text = "ç";
            this.signToPlainBtn.UseVisualStyleBackColor = true;
            this.signToPlainBtn.Click += new System.EventHandler(this.signToPlainBtn_Click);
            // 
            // cipherToSignBtn1
            // 
            this.cipherToSignBtn1.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cipherToSignBtn1.Location = new System.Drawing.Point(800, 215);
            this.cipherToSignBtn1.Name = "cipherToSignBtn1";
            this.cipherToSignBtn1.Size = new System.Drawing.Size(45, 35);
            this.cipherToSignBtn1.TabIndex = 6;
            this.cipherToSignBtn1.Text = "ç";
            this.cipherToSignBtn1.UseVisualStyleBackColor = true;
            this.cipherToSignBtn1.Click += new System.EventHandler(this.cipherToSignBtn1_Click);
            // 
            // cipherToPlainBtn
            // 
            this.cipherToPlainBtn.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cipherToPlainBtn.Location = new System.Drawing.Point(396, 550);
            this.cipherToPlainBtn.Name = "cipherToPlainBtn";
            this.cipherToPlainBtn.Size = new System.Drawing.Size(45, 35);
            this.cipherToPlainBtn.TabIndex = 6;
            this.cipherToPlainBtn.Text = "ç";
            this.cipherToPlainBtn.UseVisualStyleBackColor = true;
            this.cipherToPlainBtn.Click += new System.EventHandler(this.cipherToPlainBtn_Click);
            // 
            // signToCipherBtn2
            // 
            this.signToCipherBtn2.Font = new System.Drawing.Font("Wingdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.signToCipherBtn2.Location = new System.Drawing.Point(800, 550);
            this.signToCipherBtn2.Name = "signToCipherBtn2";
            this.signToCipherBtn2.Size = new System.Drawing.Size(45, 35);
            this.signToCipherBtn2.TabIndex = 6;
            this.signToCipherBtn2.Text = "ç";
            this.signToCipherBtn2.UseVisualStyleBackColor = true;
            this.signToCipherBtn2.Click += new System.EventHandler(this.signToCipherBtn2_Click);
            // 
            // clearAll
            // 
            this.clearAll.Font = new System.Drawing.Font("Wingdings 2", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.clearAll.Location = new System.Drawing.Point(174, 9);
            this.clearAll.Name = "clearAll";
            this.clearAll.Size = new System.Drawing.Size(47, 32);
            this.clearAll.TabIndex = 7;
            this.clearAll.Text = "3";
            this.clearAll.UseVisualStyleBackColor = true;
            this.clearAll.Click += new System.EventHandler(this.clearAll_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1224, 740);
            this.Controls.Add(this.clearAll);
            this.Controls.Add(this.signToCipherBtn2);
            this.Controls.Add(this.cipherToPlainBtn);
            this.Controls.Add(this.cipherToSignBtn1);
            this.Controls.Add(this.signToPlainBtn);
            this.Controls.Add(this.cipherToSignBtn2);
            this.Controls.Add(this.plainToCipherBtn);
            this.Controls.Add(this.signToCipherBtn1);
            this.Controls.Add(this.plainToSignBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.plainCipherSignedTextBox);
            this.Controls.Add(this.plainSignedCipherTextBox);
            this.Controls.Add(this.plainCipherTextBox);
            this.Controls.Add(this.plainSignedTextBox);
            this.Controls.Add(this.plainTextBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox plainTextBox;
        private System.Windows.Forms.TextBox plainSignedTextBox;
        private System.Windows.Forms.TextBox plainCipherTextBox;
        private System.Windows.Forms.TextBox plainSignedCipherTextBox;
        private System.Windows.Forms.TextBox plainCipherSignedTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button plainToSignBtn;
        private System.Windows.Forms.Button signToCipherBtn1;
        private System.Windows.Forms.Button plainToCipherBtn;
        private System.Windows.Forms.Button cipherToSignBtn2;
        private System.Windows.Forms.Button signToPlainBtn;
        private System.Windows.Forms.Button cipherToSignBtn1;
        private System.Windows.Forms.Button cipherToPlainBtn;
        private System.Windows.Forms.Button signToCipherBtn2;
        private System.Windows.Forms.Button clearAll;
    }
}