using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatternFinder
{
    public partial class CMSQueueRequest : Form
    {
        public CMSQueueRequest()
        {
            InitializeComponent();
        }

        private void CMSQueueRequest_Load(object sender, EventArgs e)
        {

        }

        private void btnsend_Click(object sender, EventArgs e)
        {
            dgvcmsqueuerquest.Rows.Clear();
            dgvcmsqueuerquest.Refresh();
            var directory = txtsend.Text;
            if (Directory.Exists(directory))
            {
                var fileName = "*.cs";
                string[] allfiles = Directory.GetFiles(directory, fileName, SearchOption.AllDirectories);
                List<string> duplicates = new List<string>();

                foreach (var file in allfiles)
                {
                    var readText = File.ReadAllText(file);
                    string sPattern1 = "dispatcherMessage.QueueRequest.properties";
                    string sPattern2 = "method";
                    if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern1, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern2, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            int queueRequestStartLength = readText.IndexOf("dispatcherMessage.QueueRequest.propertie");
                            int queueRequestEndLength = readText.IndexOf("}", queueRequestStartLength) + 1;
                            int queueRequestLength = queueRequestEndLength - queueRequestStartLength;
                            string queueRequest = readText.Substring(queueRequestStartLength, queueRequestLength).Trim().ToLower().Replace(System.Environment.NewLine, "").Replace(" ", "");
                            int startLength = queueRequest.IndexOf("method");
                            int EndLength = queueRequest.IndexOf(")}");
                            int length = EndLength - startLength;
                            string result = queueRequest.Substring(startLength, length);
                            duplicates.Add(result);
                            dgvcmsqueuerquest.Rows.Add(result, file);
                        }
                    }
                    lblcount.Text = "Count = " + ((dgvcmsqueuerquest.RowCount).ToString());
                    var duplicateKeys = duplicates.GroupBy(x => x)
               .Where(group => group.Count() > 1)
               .Select(group => group.Key);

                    if (duplicateKeys.Count() > 0)
                    {
                        txtduplicate.Text = "The duplicate elements in the list are : " + String.Join(", ", duplicateKeys);
                    }
                    else
                    {
                        txtduplicate.Text = "No Duplicate!";
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Enter ...");
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            dgvcmsqueuerquest.ClearSelection();
            string searchValue = txtsearch.Text;
            dgvcmsqueuerquest.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            try
            {
                bool valueResult = false;
                foreach (DataGridViewRow row in dgvcmsqueuerquest.Rows)
                {
                    row.Visible = false;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        if (row.Cells[i].Value != null && row.Cells[i].Value.ToString().Equals(searchValue))
                        {
                            int rowIndex = row.Index;
                            row.Visible = true;
                            dgvcmsqueuerquest.Rows[rowIndex].Selected = true;
                            valueResult = true;
                            break;
                        }
                    }
                }
                if (!valueResult)
                {
                    MessageBox.Show("Unable to find " + txtsearch.Text, "Not Found");
                    return;
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }
    }
}
