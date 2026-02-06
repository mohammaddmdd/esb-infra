using Serilog;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ORMProvider;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ORMProvider.Models;
using System;
using System.Data;
using System.Diagnostics;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace XmlFileProcessor
{
    partial class Program
    {
        static void Main(string[] args)
        {

            try
            {
               // creating Large xml file
                using (var xmlWriter = XmlWriter.Create("result.xml"))
                using (var xmlReader = XmlReader.Create("D:\\userXml.xml"))
                {
                    xmlWriter.WriteStartElement("xmlResult");
                    xmlWriter.WriteStartElement("users");
                    while (xmlReader.ReadToFollowing("user"))
                    {
                        using (var nodeReader = xmlReader.ReadSubtree())
                        {
                            nodeReader.MoveToContent();
                            var elem = (XElement)XNode.ReadFrom(nodeReader);
                            var id = elem.Elements("id").FirstOrDefault();

                            for (int i = 0; i < 50000; i++)
                            {
                                elem.Elements("id").FirstOrDefault().Value = i.ToString();
                                elem.WriteTo(xmlWriter);

                            }

                        }
                    }
                }

                var watcher = new Stopwatch();
                 
                watcher.Start();

                //// load xml file
              
                var filePath = "D:\\result.xml";



                using (TextReader textReader = new StreamReader(filePath))
                {
                    using (XmlTextReader reader = new XmlTextReader(textReader))
                    {
                        reader.Namespaces = false;
                        XmlSerializer serializer = new XmlSerializer(typeof(Xml));
                        var result = (Xml)serializer.Deserialize(reader);
                    }
                }

                //var query = DbRequestModel
                //            .CreateXmlFileProcess(
                //                requestId: Guid.NewGuid(),
                //                connectionName: "ESBDB",
                //                timeOut: 120,
                //                maxRetryCount: 2,
                //                paramList: logParams,
                //                dbKind: SystemSettings.RequestManagerOptions.DbType, //DbKind.Sql.ToString(),
                //                commandOperator: DbCommandOperator.ExecuteAsyncList,
                //                useSingletonConnection: true);

                XElement xmlFromFile = XElement.Load(@"D:\result.xml");

                Dictionary<string, object> ParamList = new Dictionary<string, object>();
                ParamList.Add("xmlName", "test");
                ParamList.Add("xmlText",xmlFromFile );

                var query = DbRequestModel.Create(
                            requestId: Guid.NewGuid().ToString(),
                            connectionName: "ESBDB",
                            timeOut: 120,
                            commandText: GetXmlCommandText(),
                            maxRetryCount:2,
                            parameters: ParamList,
                            commandOperator: DbCommandOperator.ExecuteAsync,
                            useSingletonConnection: true,
                            dbKind: DbKind.Oracle,
                           commandType: CommandType.Text,
                            paramList: null
                           );

              //  var res = await dataBaseEngineHandler.ComputeAsync(query);

                watcher.Stop();
                Console.WriteLine($"ElsepsedMil: {watcher.ElapsedMilliseconds}");
                Console.ReadKey();

            }
            catch (Exception ex)
            {

                throw ex;
            }
 
        }

        private static string GetXmlCommandText()
        {
            return $@"BEGIN INSERT INTO TestXml(XmlFileName,XmlFileValue) VALUES(:xmlName, xmltype(:xmlText));Commit; END;";

        }

    }

}
