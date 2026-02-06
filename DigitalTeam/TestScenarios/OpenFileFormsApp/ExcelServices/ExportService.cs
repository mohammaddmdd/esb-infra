using OpenFileFormsApp.ExcelServices.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenFileFormsApp.ExcelServices
{
    public static class ExportService
    {
        public static async Task<byte[]> ExportToXlsxAsync(List<ScenarioItemExcelDto> testScenarioItems)
        {
            var manager = new PropertyManager<ScenarioItemExcelDto>(new[]
            {
                new PropertyByName<ScenarioItemExcelDto>("خلاصه سناریو", p => p.Title),
                new PropertyByName<ScenarioItemExcelDto>("شرح سناریو", p => p.ScenarioDescription),
                new PropertyByName<ScenarioItemExcelDto>("نویسنده", p => p.Writer),
                new PropertyByName<ScenarioItemExcelDto>("تگ", p => p.Tag),
                new PropertyByName<ScenarioItemExcelDto>("بازبینی تولید", p => p.DevelopReview),
                new PropertyByName<ScenarioItemExcelDto>("بازبینی تست", p => p.TestReview),
                new PropertyByName<ScenarioItemExcelDto>("توضیحات", p => p.Explain)
            });

            return await manager.ExportToXlsxAsync((IEnumerable<ScenarioItemExcelDto>)testScenarioItems);
        }
    }
}