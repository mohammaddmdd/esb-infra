using OpenFileFormsApp.Models;
using System;
using System.Security;
using System.Windows.Forms;

namespace OpenFileFormsApp
{
    public class OpenFile : Form
    {
        private TextBox textBox1;
        private Button button1;
        private Label label1;
        private TextBox txtMediatorNamespace;
        private Label label2;
        OpenFileDialog openFileDialog = new OpenFileDialog();
        private string mediatorName;
        private TextBox txtTags;
        private Label label4;
        private TextBox txtWriter;
        private Label label5;
        private TextBox txtDevelopReview;
        private Label label6;
        private TextBox txtTestReview;
        private Label label7;
        private string season;
        Helpers helpers = new Helpers();
        public OpenFile()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMediatorNamespace = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTags = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtWriter = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDevelopReview = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTestReview = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(318, 309);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Browse";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(149, 21);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(290, 35);
            this.textBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "FilePath";
            // 
            // txtMediatorNamespace
            // 
            this.txtMediatorNamespace.Location = new System.Drawing.Point(149, 68);
            this.txtMediatorNamespace.Multiline = true;
            this.txtMediatorNamespace.Name = "txtMediatorNamespace";
            this.txtMediatorNamespace.Size = new System.Drawing.Size(290, 28);
            this.txtMediatorNamespace.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "MediatorNamespace";
            // 
            // txtTags
            // 
            this.txtTags.Location = new System.Drawing.Point(149, 113);
            this.txtTags.Multiline = true;
            this.txtTags.Name = "txtTags";
            this.txtTags.Size = new System.Drawing.Size(290, 28);
            this.txtTags.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 116);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "Tags";
            // 
            // txtWriter
            // 
            this.txtWriter.Location = new System.Drawing.Point(149, 156);
            this.txtWriter.Multiline = true;
            this.txtWriter.Name = "txtWriter";
            this.txtWriter.Size = new System.Drawing.Size(290, 28);
            this.txtWriter.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(17, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "Writer";
            // 
            // txtDevelopReview
            // 
            this.txtDevelopReview.Location = new System.Drawing.Point(149, 201);
            this.txtDevelopReview.Multiline = true;
            this.txtDevelopReview.Name = "txtDevelopReview";
            this.txtDevelopReview.Size = new System.Drawing.Size(290, 28);
            this.txtDevelopReview.TabIndex = 12;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(17, 204);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "DevelopReview";
            // 
            // txtTestReview
            // 
            this.txtTestReview.Location = new System.Drawing.Point(149, 244);
            this.txtTestReview.Multiline = true;
            this.txtTestReview.Name = "txtTestReview";
            this.txtTestReview.Size = new System.Drawing.Size(290, 28);
            this.txtTestReview.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 247);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 15);
            this.label7.TabIndex = 13;
            this.label7.Text = "TestReview";
            // 
            // OpenFile
            // 
            this.ClientSize = new System.Drawing.Size(467, 366);
            this.Controls.Add(this.txtTestReview);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtDevelopReview);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtWriter);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTags);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMediatorNamespace);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Name = "OpenFile";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            openFileDialog.InitialDirectory = @"D:\Mediators";
            openFileDialog.Filter = "Dll files (*.dll)|*.dll*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBox1.Text = openFileDialog.FileName;

                    var inputModel = new ScenarioInputModel()
                    {
                        DevelopReview = txtDevelopReview.Text,
                        TestReview = txtTestReview.Text,
                        Writer = txtWriter.Text,
                        Tags = txtTags.Text,
                        MediatorNamespace = txtMediatorNamespace.Text
                    };

                    var exportResult = helpers.LoadFile(openFileDialog.FileName, inputModel);
                    if (exportResult.Exception == null)
                        MessageBox.Show($"Export is done");
                    else
                        MessageBox.Show($"Exception : {exportResult.Exception}");
                }
                catch (SecurityException ex)
                {
                    MessageBox.Show($"Error message: {ex.Message}");
                }
            }
        }
    }
}
