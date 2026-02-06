namespace SiaghSignApp
{
    partial class NewEnc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewEnc));
            this.txt_privateKey = new System.Windows.Forms.TextBox();
            this.txt_publicKey = new System.Windows.Forms.TextBox();
            this.txt_body = new System.Windows.Forms.TextBox();
            this.txt_response = new System.Windows.Forms.TextBox();
            this.Enc = new System.Windows.Forms.Button();
            this.Dec = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_privateKey
            // 
            this.txt_privateKey.Location = new System.Drawing.Point(12, 24);
            this.txt_privateKey.Multiline = true;
            this.txt_privateKey.Name = "txt_privateKey";
            this.txt_privateKey.Size = new System.Drawing.Size(799, 80);
            this.txt_privateKey.TabIndex = 0;
            this.txt_privateKey.Text = resources.GetString("txt_privateKey.Text");
            // 
            // txt_publicKey
            // 
            this.txt_publicKey.Location = new System.Drawing.Point(12, 133);
            this.txt_publicKey.Multiline = true;
            this.txt_publicKey.Name = "txt_publicKey";
            this.txt_publicKey.Size = new System.Drawing.Size(799, 80);
            this.txt_publicKey.TabIndex = 1;
            this.txt_publicKey.Text = resources.GetString("txt_publicKey.Text");
            // 
            // txt_body
            // 
            this.txt_body.Location = new System.Drawing.Point(12, 247);
            this.txt_body.Multiline = true;
            this.txt_body.Name = "txt_body";
            this.txt_body.Size = new System.Drawing.Size(799, 241);
            this.txt_body.TabIndex = 2;
            // 
            // txt_response
            // 
            this.txt_response.Location = new System.Drawing.Point(12, 560);
            this.txt_response.Multiline = true;
            this.txt_response.Name = "txt_response";
            this.txt_response.Size = new System.Drawing.Size(799, 241);
            this.txt_response.TabIndex = 3;
            // 
            // Enc
            // 
            this.Enc.Location = new System.Drawing.Point(229, 502);
            this.Enc.Name = "Enc";
            this.Enc.Size = new System.Drawing.Size(132, 46);
            this.Enc.TabIndex = 4;
            this.Enc.Text = "Enc";
            this.Enc.UseVisualStyleBackColor = true;
            this.Enc.Click += new System.EventHandler(this.Enc_Click);
            // 
            // Dec
            // 
            this.Dec.Location = new System.Drawing.Point(455, 502);
            this.Dec.Name = "Dec";
            this.Dec.Size = new System.Drawing.Size(132, 46);
            this.Dec.TabIndex = 5;
            this.Dec.Text = "Dec";
            this.Dec.UseVisualStyleBackColor = true;
            this.Dec.Click += new System.EventHandler(this.Dec_Click);
            // 
            // NewEnc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 813);
            this.Controls.Add(this.Dec);
            this.Controls.Add(this.Enc);
            this.Controls.Add(this.txt_response);
            this.Controls.Add(this.txt_body);
            this.Controls.Add(this.txt_publicKey);
            this.Controls.Add(this.txt_privateKey);
            this.Name = "NewEnc";
            this.Text = "NewEnc";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_privateKey;
        private System.Windows.Forms.TextBox txt_publicKey;
        private System.Windows.Forms.TextBox txt_body;
        private System.Windows.Forms.TextBox txt_response;
        private System.Windows.Forms.Button Enc;
        private System.Windows.Forms.Button Dec;
    }
}