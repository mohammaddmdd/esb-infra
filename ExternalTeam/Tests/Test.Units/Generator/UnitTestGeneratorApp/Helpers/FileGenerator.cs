using System.Text;

namespace UnitTestGenerator.Helpers
{
    public static class FileGenerator
    {
        public static void CreateRequestModelBuilderProperties(string name, string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Builders\RequestModelBuilder\Properties");
            string fileName = d.Parent + "\\Properties\\" + name + ".cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }

        public static void CreateBaseRequestModelBuilder(string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Builders\RequestModelBuilder\Properties");
            string fileName = d.Parent + "\\BaseRequestModelBuilder.cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }

        public static void CreateBaseResponseModelBuilder(string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Builders\ResponseModelBuilder");
            string fileName = d + "\\ResponseModelBuilder.cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }

        public static void CreateMediateInflowTest(string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Builders");
            string fileName = d.Parent + "\\MediateInFlow.Test.cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }

        public static void CreateMediateOutflowTest(string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Builders");
            string fileName = d.Parent + "\\MediateOutFlow.Test.cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }

        public static void CreateModels(string name, string path, string content)
        {
            var pathParts = path.Split('.');
            var d = Directory.CreateDirectory($@"..\..\..\..\..\Test.Unit.Mediators\{string.Join('\\', pathParts)}\Models");
            string fileName = d + "\\" + name + ".cs";
            var fi = new FileInfo(fileName);
            using FileStream fs = fi.Create();
            var txt = new UTF8Encoding(true).GetBytes(content);
            fs.Write(txt, 0, txt.Length);
        }
    }
}
