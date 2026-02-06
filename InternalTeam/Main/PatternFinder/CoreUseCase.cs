namespace PatternFinder
{
    public partial class CoreUseCase : Form
    {
        public CoreUseCase()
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
                string sPattern1 = "<?xml";
                string sPattern2 = "<list";
                List<string> duplicates = new List<string>();

                foreach (var file in allfiles)
                {
                    var readText = File.ReadAllText(file);

                    string sPattern3 = "</list>";
                    if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern1, System.Text.RegularExpressions.RegexOptions.IgnoreCase) || System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern2, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    {
                        if (System.Text.RegularExpressions.Regex.IsMatch(readText, sPattern3, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                        {
                            int useCaseStartLength = readText.IndexOf("<usecase ");
                            int useCaseEndLength = readText.IndexOf("</usecase>") + 11;
                            int useCaseLength = (useCaseEndLength < useCaseStartLength ? readText.IndexOf("/>", useCaseStartLength) + 2 : useCaseEndLength) - useCaseStartLength;
                            string useCase = readText.Substring(useCaseStartLength, useCaseLength).Trim().ToLower().Replace(System.Environment.NewLine, "").Replace(" ", "");
                            int nameStartLength = useCase.IndexOf("name=");
                            int nameEndLength = useCase.IndexOf(">") + 1;
                            int nameLength = nameEndLength - nameStartLength;
                            string name = useCase.Substring(nameStartLength, nameLength);
                            int startLength = name.IndexOf("name=");
                            int endLength = name.IndexOf("\"\"", 8) + 2;
                            int length = endLength - startLength;
                            string result = name.Substring(startLength, length);
                            if (result == "n")
                            {
                                result = "null";
                            }
                            duplicates.Add(result);
                            dgvpatternfinder.Rows.Add(result, file);
                        }
                    }
                    lblcount.Text = "Count = " + ((dgvpatternfinder.RowCount).ToString());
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dgvpatternfinder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            dgvpatternfinder.ClearSelection();
            string searchValue = txtsearch.Text;
            dgvpatternfinder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            try
            {
                bool valueResult = false;
                foreach (DataGridViewRow row in dgvpatternfinder.Rows)
                {
                    row.Visible = false;
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        if (row.Cells[i].Value != null && row.Cells[i].Value.ToString().Equals(searchValue))
                        {
                            int rowIndex = row.Index;
                            row.Visible = true;
                            dgvpatternfinder.Rows[rowIndex].Selected = true;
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


