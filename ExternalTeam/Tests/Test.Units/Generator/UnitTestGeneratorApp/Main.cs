using UnitTest.Interfaces;
using System.Reflection;
using System.Text;
using UnitTestGenerator.Helpers;

namespace UnitTestGeneratorApp
{
    public partial class Main : Form
    {
        private readonly StringBuilder _mediateTheorySb;
        private string _mediatorName;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;

        public Main(IDataBaseEngineHandler dataBaseEngineHandler)
        {
            InitializeComponent();
            _mediateTheorySb = new StringBuilder();
            _dataBaseEngineHandler = dataBaseEngineHandler;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                FileInfo[] file = null;
                var mediatorBytes = await ScenarioExtractor.ExecuteDbRequest(namespaceTxt.Text, versionTxt.Text, _dataBaseEngineHandler);
                if (mediatorBytes == null)
                    file = new DirectoryInfo(@"D:\Mediators").GetFiles($"{namespaceTxt.Text}.dll", SearchOption.TopDirectoryOnly);
                if (string.IsNullOrWhiteSpace(pathTxt.Text))
                {
                    MessageBox.Show("PathIsEmpty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(providerTxt.Text))
                {
                    MessageBox.Show("ProviderIsEmpty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(versionTxt.Text))
                {
                    MessageBox.Show("VersionIsEmpty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                else
                {
                    var pathParts = pathTxt.Text.Split('.');
                    var pth = $@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}";
                    if (Directory.Exists(pth))
                    {
                        var dialogResult = MessageBox.Show("Directory already Exists,Do You Want To Remove?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialogResult == DialogResult.No)
                            Application.Exit();
                        else
                            new DirectoryInfo(pth).Delete(true);
                    }

                    Assembly dll = null;
                    if (mediatorBytes != null)
                    {
                        dll = Assembly.Load(mediatorBytes);
                    }
                    else if (file.FirstOrDefault() != null)
                    {
                        dll = Assembly.Load(File.ReadAllBytes(file.FirstOrDefault().FullName));
                    }
                    else
                    {
                        MessageBox.Show("MediatorNotFound", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _mediatorName = dll.GetName().Name;
                    var modelTypes = dll.GetTypes().Where(t => !t.Name.StartsWith('<') && t.IsClass && t.Namespace != null && t.Namespace.Contains(".models", StringComparison.OrdinalIgnoreCase));
                    var sbb = new StringBuilder();
                    ScenarioExtractor.GeneratePropsWithAttribute(modelTypes, sbb, inputTxt.Text, pathTxt.Text);
                    //var types = dll.GetTypes().Where(t => t.GetProperties().Any(p => p.CustomAttributes.Any(ca => ca.AttributeType.Name == "JsonConverterAttribute" || (ca.AttributeType.Name == "JsonPropertyAttribute" && ca?.NamedArguments != null && ca.NamedArguments.Any() && ca.NamedArguments.FirstOrDefault().MemberName == "Required")))).ToList();
                    var types = dll.GetTypes().Where(t => !t.IsInterface && t.Name.ToLower() == (string.IsNullOrWhiteSpace(inputTxt.Text) ? "inputrequest" : inputTxt.Text.ToLower())).FirstOrDefault();
                    var baseClass = Generator.CreateBaseRequestModelBuilder(pathTxt.Text, namespaceTxt.Text);
                    FileGenerator.CreateBaseRequestModelBuilder(pathTxt.Text, baseClass);

                    if (!singleFlow.Checked)
                    {
                        var responseClass = Generator.CreateBaseResponseModelBuilder(pathTxt.Text, providerTxt.Text);
                        FileGenerator.CreateBaseResponseModelBuilder(pathTxt.Text, responseClass);
                    }

                    var sbPath = new StringBuilder();
                    var mediateTheorySb = new StringBuilder();

                    ScenarioExtractor.CheckPropType(types, sbPath, _mediateTheorySb, pathTxt.Text, false);

                    string inflowContent = string.Empty;
                    if (methodType.SelectedIndex == 0)
                        inflowContent = Generator.CreateInflowPostTest(_mediatorName, pathTxt.Text, _mediateTheorySb.ToString());
                    else
                        inflowContent = Generator.CreateInflowGetTest(_mediatorName, pathTxt.Text, _mediateTheorySb.ToString(), sbb.ToString());

                    FileGenerator.CreateMediateInflowTest(pathTxt.Text, inflowContent);

                    if (!singleFlow.Checked)
                    {
                        var outflowContent = Generator.CreateOutflowTest(_mediatorName, pathTxt.Text, providerTxt.Text);
                        FileGenerator.CreateMediateOutflowTest(pathTxt.Text, outflowContent);
                    }
                }
                MessageBox.Show($"{_mediatorName} UnitTest Created Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}