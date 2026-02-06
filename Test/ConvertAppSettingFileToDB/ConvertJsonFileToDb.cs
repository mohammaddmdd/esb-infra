using ConvertAppSettingFileToDB.Contexts;
using JsonFlatten;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using System.Text;
using System.Windows.Forms;

namespace ConvertAppSettingFileToDB
{
    public partial class ConvertJsonFileToDb : Form
    {
        public ConvertJsonFileToDb()
        {
            InitializeComponent();
        }

        private void btmUpload_Click(object sender, EventArgs e)
        {
            var result = openFileDialog1.ShowDialog();
            if (result == DialogResult.OK)
                txtPath.Text = openFileDialog1.FileName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                if (string.IsNullOrWhiteSpace(txtPath.Text))
                {
                    txtVersion.Focus();
                    errorProvider1.SetError(txtPath, "path should not be empty!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(drpAppName.Text))
                {
                    txtVersion.Focus();
                    errorProvider1.SetError(drpAppName, "appname should not be empty!");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtVersion.Text))
                {
                    txtVersion.Focus();
                    errorProvider1.SetError(txtVersion, "version should not be empty!");
                    return;
                }

                var _version = GetVersionFile(txtVersion.Text);

                using (BaseContext db = BaseContext.CreateContext())
                {
                    var json = File.ReadAllText(txtPath.Text);
                    JObject jObj = JObject.Parse(json);
                    var dicObj = jObj.Flatten();

                    var lst = new List<InfraAppSetting>();
                    string[] emptyStringArray = new string[0];
                    var obj = JsonConvert.SerializeObject(new object(), Formatting.Indented);

                    foreach (var item in dicObj)
                    {
                        var infra = new InfraAppSetting();
                        infra.App_Name = drpAppName.Text.ToUpper();
                        infra.InsertDate = DateTime.Now;
                        infra.IsEncrypted = false;
                        infra.Path = item.Key;
                        infra.Using_Version = _version;

                        if (item.Value == Enumerable.Empty<object>())
                        {
                            continue;
                        }
                        else if (JsonConvert.SerializeObject(item.Value, Formatting.Indented) == obj)
                            infra.Default_Value = JsonConvert.SerializeObject(new object(), Formatting.Indented);
                        else if (item.Value == null)
                            infra.Default_Value = string.Empty;
                        else
                            infra.Default_Value = item.Value?.ToString() ?? string.Empty;

                        lst.Add(infra);
                    }

                    db.InfraAppSettings.AddRange(lst);
                    db.SaveChanges();
                }

                MessageBox.Show($"اطلاعات فایل با موفقیت برای برنامه {drpAppName.Text} و ورژن {txtVersion.Text} با موفقیت در دیتابیس کانورت شد.");

                txtVersion.Text = string.Empty;
                txtPath.Text = string.Empty;
                drpAppName.Text = string.Empty;
            }
            catch (OracleException ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private long GetVersionFile(string version)
        {
            var v = version.Split('.');
            StringBuilder num = new StringBuilder();
            for (int i = 0; i < v.Length; i++)
            {
                if (i == 0)
                    num.Append(v[i]);
                else if (int.Parse(v[i]) == 0)
                    num.Append("000");
                else if (int.Parse(v[i]) > 0 && int.Parse(v[i]) < 10)
                    num = v[i].StartsWith("00") ? num.Append(v[i]) : num.Append("00" + v[i]);
                else if (int.Parse(v[i]) > 9 && int.Parse(v[i]) < 100)
                    num = v[i].StartsWith('0') ? num.Append(v[i]) : num.Append("0" + v[i]);
                else
                    num.Append(v[i]);
            }

            return long.Parse(num.ToString());
        }
    }
}