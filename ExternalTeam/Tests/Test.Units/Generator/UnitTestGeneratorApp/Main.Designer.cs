namespace UnitTestGeneratorApp
{
    partial class Main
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
            this.namespaceTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pathTxt = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.providerTxt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.methodType = new System.Windows.Forms.ComboBox();
            this.singleFlow = new System.Windows.Forms.CheckBox();
            this.input = new System.Windows.Forms.Label();
            this.inputTxt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.versionTxt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // namespaceTxt
            // 
            this.namespaceTxt.Location = new System.Drawing.Point(158, 38);
            this.namespaceTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.namespaceTxt.Name = "namespaceTxt";
            this.namespaceTxt.PlaceholderText = "Mediator.Ex.Sample";
            this.namespaceTxt.Size = new System.Drawing.Size(366, 23);
            this.namespaceTxt.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Namespace*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Path*";
            // 
            // pathTxt
            // 
            this.pathTxt.Location = new System.Drawing.Point(158, 120);
            this.pathTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pathTxt.Name = "pathTxt";
            this.pathTxt.PlaceholderText = "Cbi.Sample";
            this.pathTxt.Size = new System.Drawing.Size(366, 23);
            this.pathTxt.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(258, 332);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(82, 32);
            this.button1.TabIndex = 4;
            this.button1.Text = "Create";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 169);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Provider*";
            // 
            // providerTxt
            // 
            this.providerTxt.Location = new System.Drawing.Point(158, 166);
            this.providerTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.providerTxt.Name = "providerTxt";
            this.providerTxt.PlaceholderText = "Sample";
            this.providerTxt.Size = new System.Drawing.Size(366, 23);
            this.providerTxt.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 263);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "MethodType*";
            // 
            // methodType
            // 
            this.methodType.FormattingEnabled = true;
            this.methodType.Items.AddRange(new object[] {
            "POST",
            "GET"});
            this.methodType.Location = new System.Drawing.Point(158, 260);
            this.methodType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.methodType.Name = "methodType";
            this.methodType.Size = new System.Drawing.Size(92, 23);
            this.methodType.TabIndex = 9;
            // 
            // singleFlow
            // 
            this.singleFlow.AutoSize = true;
            this.singleFlow.Location = new System.Drawing.Point(61, 307);
            this.singleFlow.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.singleFlow.Name = "singleFlow";
            this.singleFlow.Size = new System.Drawing.Size(83, 19);
            this.singleFlow.TabIndex = 12;
            this.singleFlow.Text = "SingleFlow";
            this.singleFlow.UseVisualStyleBackColor = true;
            // 
            // input
            // 
            this.input.AutoSize = true;
            this.input.Location = new System.Drawing.Point(61, 217);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(69, 15);
            this.input.TabIndex = 14;
            this.input.Text = "InputModel";
            // 
            // inputTxt
            // 
            this.inputTxt.Location = new System.Drawing.Point(158, 214);
            this.inputTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.inputTxt.Name = "inputTxt";
            this.inputTxt.PlaceholderText = "InputRequest";
            this.inputTxt.Size = new System.Drawing.Size(366, 23);
            this.inputTxt.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(61, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 15);
            this.label5.TabIndex = 16;
            this.label5.Text = "Version*";
            // 
            // versionTxt
            // 
            this.versionTxt.Location = new System.Drawing.Point(158, 77);
            this.versionTxt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.versionTxt.Name = "versionTxt";
            this.versionTxt.PlaceholderText = "1.0.0";
            this.versionTxt.Size = new System.Drawing.Size(366, 23);
            this.versionTxt.TabIndex = 15;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(588, 408);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.versionTxt);
            this.Controls.Add(this.input);
            this.Controls.Add(this.inputTxt);
            this.Controls.Add(this.singleFlow);
            this.Controls.Add(this.methodType);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.providerTxt);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pathTxt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.namespaceTxt);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UnitTestGenerator";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox namespaceTxt;
        private Label label1;
        private Label label2;
        private TextBox pathTxt;
        private Button button1;
        private Label label3;
        private TextBox providerTxt;
        private Label label4;
        private ComboBox methodType;
        private CheckBox singleFlow;
        private Label input;
        private TextBox inputTxt;
        private Label label5;
        private TextBox versionTxt;
    }
}