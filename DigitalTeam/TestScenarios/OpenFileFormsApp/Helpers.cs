using OpenFileFormsApp.Models;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace OpenFileFormsApp
{
    public class Helpers
    {
        public async Task LoadFile(string filePath, ScenarioInputModel model = null)
        {
            try
            {
                Assembly myAssembly;
                myAssembly = Assembly.LoadFile(filePath);

                var mediatorNameSpace = filePath.Replace(@"D:\Mediators\", "").Replace(".dll", "");
                Type selectedType = myAssembly.GetType($@"{mediatorNameSpace}.Models.InputRequest");

                Type testScenarioType = typeof(TestScenarioGenerator<>);
                Type[] typeArgs = { selectedType };
                var createdGenericType = testScenarioType.MakeGenericType(typeArgs);
                object typeInstance = Activator.CreateInstance(createdGenericType);

                MethodInfo methodInfo = createdGenericType.GetMethod("GetTestScenario");
                var result = await (Task<byte[]>)methodInfo.Invoke(this, new object[] { model });

                var mediatorName = model.MediatorNamespace.Substring(model.MediatorNamespace.LastIndexOf(".") + 1);
                var fileName = $@"TestScenario-{mediatorName}-{DateTime.Now.ToString("G").Replace(" ", "").Replace(@"/", "-").Replace(":", "-")}.xlsx";
                await SaveFile(mediatorName, fileName, result);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private async Task SaveFile(string mediatorName, string fileName, byte[] file)
        {
            var filePath = @$"D:/TestScenarios/{mediatorName}";
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            await File.WriteAllBytesAsync($@"{filePath}/{fileName}", file);
        }
    }
}