using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ScenarioGenerator.ScenarioGenerators;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace ScenarioGenerator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestScenarioController : ControllerBase
    {
        private readonly ILogger<TestScenarioController> _logger;

        public TestScenarioController(ILogger<TestScenarioController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ScenarioInputModel model)
        {
            try
            {
                string dllPath = $@"D:\Mediators\{model.MediatorNamespace}.dll";
                var dllAssembly = Assembly.LoadFile(dllPath);
                Type selectedType = dllAssembly.GetType($"{model.MediatorNamespace}.Models.InputRequest");

                Type testScenarioType = typeof(TestScenarioGenerator<>);
                Type[] typeArgs = { selectedType };
                var createdGenericType = testScenarioType.MakeGenericType(typeArgs);
                object typeInstance = Activator.CreateInstance(createdGenericType);

                MethodInfo methodInfo = createdGenericType.GetMethod("GetTestScenario");
                var result = await (Task<byte[]>)methodInfo.Invoke(this, new object[] { model });

                var mediatorName = model.MediatorNamespace.Substring(model.MediatorNamespace.LastIndexOf(".") + 1);
                var fileName = $@"TestScenario-{mediatorName}-{DateTime.Now.ToString("s").Replace(":", "-")}.xlsx";
                await SaveFile(mediatorName, fileName, result);

                return File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task SaveFile(string mediatorName, string fileName, byte[] file)
        {
            var filePath = @$"D:/TestScenarios/{mediatorName}";
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            await System.IO.File.WriteAllBytesAsync($@"{filePath}/{fileName}", file);
        }
    }
}