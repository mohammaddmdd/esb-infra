using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using JsonConfigFileBuilder.Codes;
using Newtonsoft.Json.Linq;

namespace JsonConfigFileBuilder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetLiveFileDialogDefaults();
            SetNewFileDialogDefaults();
            SetGeneratedFileFolderBrowserDefaults();
        }

        private void SetLiveFileDialogDefaults()
        {
            liveFileOpenFileDialog.InitialDirectory = "D:\\ServerConfigs";
            liveFileOpenFileDialog.RestoreDirectory = true;
            liveFileOpenFileDialog.Title = "Brows for live appsettings File";
            liveFileOpenFileDialog.DefaultExt = "txt";
            liveFileOpenFileDialog.CheckPathExists = true;
            liveFileOpenFileDialog.CheckFileExists = true;
            liveFileOpenFileDialog.FileName = "appsettingsLive.json";
        }
        
        private void SetNewFileDialogDefaults()
        {
            newFileOpenFileDialog.InitialDirectory = "D:\\ServerConfigs";
            newFileOpenFileDialog.RestoreDirectory = true;
            newFileOpenFileDialog.Title = "Brows for appsettings File";
            newFileOpenFileDialog.DefaultExt = "txt";
            newFileOpenFileDialog.CheckPathExists = true;
            newFileOpenFileDialog.CheckFileExists = true;
            newFileOpenFileDialog.FileName = "appsettings.json";
        }

        private void SetGeneratedFileFolderBrowserDefaults()
        {
            folderBrowserDialogForGeneratedFile.SelectedPath = "D:";
        }

        private void btnGenerateFile_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrEmpty(txtLiveFilePath.Text) ||
                string.IsNullOrEmpty(txtNewFilePath.Text) ||
                string.IsNullOrEmpty(txtGeneratedFilePath.Text) ||
                string.IsNullOrEmpty(txtGeneratedFileName.Text))
            {
                lblMessage.Visible = true;
                return;
            }

            try
            {
                var newFileContent = File.ReadAllText(txtNewFilePath.Text);
                var liveFileContent = File.ReadAllText(txtLiveFilePath.Text);

                var generatedFileContent = new FileGenerator().GenerateJsonContent(newFileContent, liveFileContent);
                File.WriteAllText($"{txtGeneratedFilePath.Text}\\{txtGeneratedFileName.Text}", generatedFileContent);

                lblMessage.Text = "File Generated successfully";
                lblMessage.Visible = true;

            }
            catch (Exception exception)
            {
                lblMessage.Text = exception.Message;
                lblMessage.Visible = true;
            }
        }

        private void liveFileOpenFileDialog_FileOk(object sender, CancelEventArgs e)
        {
            if(!string.IsNullOrEmpty(liveFileOpenFileDialog.FileName))
                txtLiveFilePath.Text = liveFileOpenFileDialog.FileName;

        }

        private void LiveFileOpenDialogBtn_Click(object sender, EventArgs e)
        {
            liveFileOpenFileDialog.ShowDialog();
        }

        private void NewFileOpenDialogBtn_Click(object sender, EventArgs e)
        {
            newFileOpenFileDialog.ShowDialog();
        }

        private void newFileOpenFileDialog_FileOk(object sender, CancelEventArgs e)
        {
            if (!string.IsNullOrEmpty(newFileOpenFileDialog.FileName))
                txtNewFilePath.Text = newFileOpenFileDialog.FileName;
        }
        
        private void GeneratedFilePath_Click(object sender, EventArgs e)
        {
            var result = folderBrowserDialogForGeneratedFile.ShowDialog();
            if(result == DialogResult.OK)
                txtGeneratedFilePath.Text = folderBrowserDialogForGeneratedFile.SelectedPath;
        }
    }
}
