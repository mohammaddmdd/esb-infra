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
    public partial class AcceptVersion : Form
    {
        public AcceptVersion()
        {
            InitializeComponent();
        }

        private void btnsend_Click(object sender, EventArgs e)
        {
            dgvpatternfinder.Rows.Clear();
            dgvpatternfinder.Refresh();
            var directory = txtsend.Text;
            if (Directory.Exists(directory))
            {
                var fileName = "*.cs";
                string[] allfiles = Directory.GetFiles(directory, fileName, SearchOption.AllDirectories);
                string sPattern1 = "[[]JsonConverter[(]typeof[(]";
                string sPattern2 = "[[]JsonConverter[(]typeof[(]ESBJsonConverter";

                foreach (var file in allfiles)
                {
                    var readText = File.ReadAllText(file);
                    if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern1, System.Text.RegularExpressions.RegexOptions.IgnoreCase) && !System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern2, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        dgvpatternfinder.Rows.Add(file);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please Enter ...");
            }
        }
    }
}
