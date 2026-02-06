namespace TransactionQueueConsumer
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
            this.buttonStartConsumer = new System.Windows.Forms.Button();
            this.labelConsumerStatus = new System.Windows.Forms.Label();
            this.rtbResult = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // buttonStartConsumer
            // 
            this.buttonStartConsumer.Location = new System.Drawing.Point(38, 31);
            this.buttonStartConsumer.Name = "buttonStartConsumer";
            this.buttonStartConsumer.Size = new System.Drawing.Size(189, 45);
            this.buttonStartConsumer.TabIndex = 0;
            this.buttonStartConsumer.Text = "Start Consumer";
            this.buttonStartConsumer.UseVisualStyleBackColor = true;
            this.buttonStartConsumer.Click += new System.EventHandler(this.buttonStartConsumer_Click);
            // 
            // labelConsumerStatus
            // 
            this.labelConsumerStatus.AutoSize = true;
            this.labelConsumerStatus.Location = new System.Drawing.Point(273, 47);
            this.labelConsumerStatus.Name = "labelConsumerStatus";
            this.labelConsumerStatus.Size = new System.Drawing.Size(89, 13);
            this.labelConsumerStatus.TabIndex = 1;
            this.labelConsumerStatus.Text = "CosumerDisabled";
            // 
            // rtbResult
            // 
            this.rtbResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbResult.Location = new System.Drawing.Point(38, 109);
            this.rtbResult.Name = "rtbResult";
            this.rtbResult.Size = new System.Drawing.Size(1057, 313);
            this.rtbResult.TabIndex = 2;
            this.rtbResult.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1134, 461);
            this.Controls.Add(this.rtbResult);
            this.Controls.Add(this.labelConsumerStatus);
            this.Controls.Add(this.buttonStartConsumer);
            this.Name = "Form1";
            this.Text = "Transaction Queue Consumer";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonStartConsumer;
        private System.Windows.Forms.Label labelConsumerStatus;
        private System.Windows.Forms.RichTextBox rtbResult;
    }
}

