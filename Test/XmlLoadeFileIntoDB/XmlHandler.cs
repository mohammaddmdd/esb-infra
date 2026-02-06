using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ORMProvider;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;
using System.Xml.Linq;

namespace XmlLoadeFileIntoDB
{
    public class XmlHandler
    {
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;

        public  XmlHandler(IDataBaseEngineHandler dataBaseEngineHandler)
        {
            _dataBaseEngineHandler = dataBaseEngineHandler;
        }

        public async Task LoadandAddToDb()
        {
            try
            {
                
                var filePath = "D:\\result.xml";
                XElement xmlFromFile = XElement.Load(@"D:\result.xml");

                Dictionary<string, object> ParamList = new Dictionary<string, object>();
                ParamList.Add("xmlName", "test");
                ParamList.Add("xmlText", xmlFromFile);

                var query = DbRequestModel.Create(
                            requestId: Guid.NewGuid().ToString(),
                            connectionName: "ESBDB",
                            timeOut: 120,
                            commandText: GetXmlCommandText(),
                            maxRetryCount: 2,
                            parameters: ParamList,
                            commandOperator: DbCommandOperator.ExecuteAsync,
                            useSingletonConnection: true,
                dbKind: DbKind.Oracle,
                           commandType: CommandType.Text,
                            paramList: null
                           );

                var res = await _dataBaseEngineHandler.ComputeAsync(query);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private static string GetXmlCommandText()
        {
            return $@"BEGIN INSERT INTO TestXml(XmlFileName,XmlFileValue) VALUES(:xmlName, xmltype(:xmlText));Commit; END;";

        }
    }
}
