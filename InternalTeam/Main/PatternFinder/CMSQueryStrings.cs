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
    public partial class CMSQueryStrings : Form
    {
        public CMSQueryStrings()
        {
            InitializeComponent();
        }

        private void btnsend_Click(object sender, EventArgs e)
        {
            dgvcmsquerystrings.Rows.Clear();
            dgvcmsquerystrings.Refresh();
            var directory = txtsend.Text;
            if (Directory.Exists(directory))
            {
                var fileName = "*.cs";
                string[] allfiles = Directory.GetFiles(directory, fileName, SearchOption.AllDirectories);
                List<string> duplicates = new List<string>();

                foreach (var file in allfiles)
                {
                    var readText = File.ReadAllText(file).Trim().ToLower().Replace(System.Environment.NewLine, "").Replace(" ", "");
                    string sPattern1 = "servicename\",\"";
                    if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern1))
                    {
                        int queueRequestStartLength = readText.IndexOf("\"servicename");
                        int queueRequestEndLength = readText.IndexOf("}", queueRequestStartLength);
                        int queueRequestLength = queueRequestEndLength - queueRequestStartLength;
                        string queueRequest = readText.Substring(queueRequestStartLength, queueRequestLength);
                        duplicates.Add(queueRequest);
                        dgvcmsquerystrings.Rows.Add(queueRequest, file);
                    }
                    lblcount.Text = "Count = " + ((dgvcmsquerystrings.RowCount).ToString());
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
            dgvcmsquerystrings.ClearSelection();
            string searchValue = txtsearch.Text;
            dgvcmsquerystrings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            try
            {
                bool valueResult = false;
                foreach (DataGridViewRow row in dgvcmsquerystrings.Rows)
                {
                    row.Visible = false;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        if (row.Cells[i].Value != null && row.Cells[i].Value.ToString().Equals(searchValue))
                        {
                            int rowIndex = row.Index;
                            row.Visible = true;
                            dgvcmsquerystrings.Rows[rowIndex].Selected = true;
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
