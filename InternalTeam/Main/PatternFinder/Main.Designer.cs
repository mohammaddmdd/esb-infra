namespace PatternFinder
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
            btncmsqueuerequest = new Button();
            lblmain = new Label();
            btncore = new Button();
            btncmsquerystrings = new Button();
            btnacceptversion = new Button();
            SuspendLayout();
            // 
            // btncmsqueuerequest
            // 
            btncmsqueuerequest.Location = new Point(14, 48);
            btncmsqueuerequest.Margin = new Padding(3, 4, 3, 4);
            btncmsqueuerequest.Name = "btncmsqueuerequest";
            btncmsqueuerequest.Size = new Size(175, 31);
            btncmsqueuerequest.TabIndex = 0;
            btncmsqueuerequest.Text = "CMS QueueRequest";
            btncmsqueuerequest.UseVisualStyleBackColor = true;
            btncmsqueuerequest.Click += btncmsqueuerequest_Click;
            // 
            // lblmain
            // 
            lblmain.AutoSize = true;
            lblmain.Location = new Point(14, 12);
            lblmain.Name = "lblmain";
            lblmain.Size = new Size(95, 20);
            lblmain.TabIndex = 1;
            lblmain.Text = "Please Select";
            // 
            // btncore
            // 
            btncore.Location = new Point(377, 48);
            btncore.Margin = new Padding(3, 4, 3, 4);
            btncore.Name = "btncore";
            btncore.Size = new Size(175, 31);
            btncore.TabIndex = 2;
            btncore.Text = "Core UseCase";
            btncore.UseVisualStyleBackColor = true;
            btncore.Click += btncore_Click;
            // 
            // btncmsquerystrings
            // 
            btncmsquerystrings.Location = new Point(195, 48);
            btncmsquerystrings.Margin = new Padding(3, 4, 3, 4);
            btncmsquerystrings.Name = "btncmsquerystrings";
            btncmsquerystrings.Size = new Size(175, 31);
            btncmsquerystrings.TabIndex = 3;
            btncmsquerystrings.Text = "CMS QueryStrings";
            btncmsquerystrings.UseVisualStyleBackColor = true;
            btncmsquerystrings.Click += btncmsquerystrings_Click;
            // 
            // btnacceptversion
            // 
            btnacceptversion.Location = new Point(558, 48);
            btnacceptversion.Margin = new Padding(3, 4, 3, 4);
            btnacceptversion.Name = "btnacceptversion";
            btnacceptversion.Size = new Size(175, 31);
            btnacceptversion.TabIndex = 4;
            btnacceptversion.Text = "Accept Version";
            btnacceptversion.UseVisualStyleBackColor = true;
            btnacceptversion.Click += btnacceptversion_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(746, 119);
            Controls.Add(btnacceptversion);
            Controls.Add(btncmsquerystrings);
            Controls.Add(btncore);
            Controls.Add(lblmain);
            Controls.Add(btncmsqueuerequest);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Main";
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btncmsqueuerequest;
        private Label lblmain;
        private Button btncore;
        private Button btncmsquerystrings;
        private Button btnacceptversion;
    }
}