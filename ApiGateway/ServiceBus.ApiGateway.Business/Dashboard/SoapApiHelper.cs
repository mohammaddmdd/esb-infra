//using ServiceBus.ApiGateway.Core.Business.Dashboard;
//using ServiceBus.ApiGateway.Core.Business.DashboardModels;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web.Services.Description;
//using System.Xml.Schema;

//namespace ServiceBus.ApiGateway.Business.Dashboard
//{
//    public class SoapApiHelper : ISoapApiHelper
//    {
//        public List<ModuleApiImportModel> GetApis(ServiceDescription wsdl)
//        {
//            ModuleApiImportModel x = null;
//            Dictionary<string, List<XmlSchemaElementItem>> complexElements = GetComplexElements(wsdl);
//            Dictionary<string, List<SoapItemReplaceModel>> elementReplaces = GetElementReplaces(wsdl, complexElements);

//            List<ModuleApiImportModel> actions = new List<ModuleApiImportModel>();
//            foreach (Binding binding in wsdl.Bindings)
//            {
//                foreach (OperationBinding operation in binding.Operations)
//                {
//                    x = new ModuleApiImportModel();
//                    x.Method = HttpMethodType.Post;
//                    x.Name = operation.Name;
//                    x.Path = "/" + operation.Name;
//                    x.OperationId = operation.Name;
//                    x.SoapElementReplaces = elementReplaces?.Where(a => a.Key == operation.Name).Select(a => a.Value).FirstOrDefault();
//                    var items = elementReplaces?.Where(a => a.Key == operation.Name + "Response").Select(a => a.Value).FirstOrDefault();
//                    if (items != null)
//                    {
//                        if (x.SoapElementReplaces == null)
//                            x.SoapElementReplaces = new List<SoapItemReplaceModel>();
//                        x.SoapElementReplaces?.AddRange(items);
//                    }
//                    foreach (var c in operation.Extensions)
//                    {
//                        SoapOperationBinding b = c as SoapOperationBinding;
//                        if (b != null)
//                        {
//                            x.SoapAction = b.SoapAction;
//                            break;
//                        }
//                    }
//                    actions.Add(x);
//                }

//                break;
//            }

//            return actions;
//        }

//        private Dictionary<string, List<XmlSchemaElementItem>> GetComplexElements(ServiceDescription wsdl)
//        {
//            Dictionary<string, List<XmlSchemaElementItem>> result = new Dictionary<string, List<XmlSchemaElementItem>>();
//            List<XmlSchemaElementItem> values = null;

//            Types types = wsdl.Types;
//            XmlSchema xmlSchema = types.Schemas[0];
//            foreach (var item in xmlSchema.Items)
//            {
//                XmlSchemaComplexType complexType = item as XmlSchemaComplexType;
//                if (complexType == null) continue;

//                XmlSchemaParticle particle = complexType.Particle;
//                XmlSchemaSequence sequence = particle as XmlSchemaSequence;
//                if (sequence != null)
//                {
//                    values = new List<XmlSchemaElementItem>();
//                    foreach (XmlSchemaElement childElement in sequence.Items)
//                    {
//                        values.Add(new XmlSchemaElementItem() { Name = childElement.Name, TypeName = childElement.SchemaTypeName.Name });
//                    }
//                    if (values?.Count > 0)
//                        result.Add(complexType.Name, values);
//                }
//            }
//            return result;
//        }

//        private Dictionary<string, List<SoapItemReplaceModel>> GetElementReplaces(ServiceDescription wsdl, Dictionary<string, List<XmlSchemaElementItem>> complexTypes)
//        {
//            Dictionary<string, List<SoapItemReplaceModel>> result =
//                new Dictionary<string, List<SoapItemReplaceModel>>();

//            List<SoapItemReplaceModel> values = null;

//            Types types = wsdl.Types;
//            XmlSchema xmlSchema = types.Schemas[0];
//            foreach (object item in xmlSchema.Items)
//            {
//                XmlSchemaElement schemaElement = item as XmlSchemaElement;
//                if (schemaElement != null)
//                {
//                    XmlSchemaType schemaType = schemaElement.SchemaType;
//                    XmlSchemaComplexType schemaComplexType = schemaType as XmlSchemaComplexType;

//                    if (schemaComplexType != null)
//                    {
//                        XmlSchemaParticle particle = schemaComplexType.Particle;
//                        XmlSchemaSequence sequence = particle as XmlSchemaSequence;
//                        if (sequence != null)
//                        {
//                            values = new List<SoapItemReplaceModel>();
//                            foreach (XmlSchemaElement childElement in sequence.Items)
//                            {
//                                string replaceName = (childElement.SchemaTypeName.Name.StartsWith("ArrayOf")
//                                    ? GetReplaceName(complexTypes, childElement.SchemaTypeName.Name)
//                                    : childElement.SchemaTypeName.Name);

//                                string parentName = $"{childElement.Name}";

//                                if (childElement.SchemaTypeName.Name.StartsWith("ArrayOf", true, null))
//                                {
//                                    values.Add(new SoapItemReplaceModel()
//                                    {
//                                        ItemRoute = $"{childElement.Name}/item",
//                                        ReplaceName = replaceName
//                                    });
//                                    parentName = $"{childElement.Name}/{replaceName}";
//                                }

//                                values.AddRange(GetElementReplaces(parentName, replaceName, complexTypes));
//                            }

//                            if (values?.Count > 0)
//                                result.Add(schemaElement.Name, values);
//                        }
//                    }
//                }
//            }

//            return result;
//        }

//        private List<SoapItemReplaceModel> GetElementReplaces(string parentName, string itemName, Dictionary<string, List<XmlSchemaElementItem>> complexTypes)
//        {
//            KeyValuePair<string, List<XmlSchemaElementItem>> complexType =
//                complexTypes.Where(s => s.Key == itemName)
//                .SingleOrDefault();

//            List<SoapItemReplaceModel> result = new List<SoapItemReplaceModel>();
//            if (complexType.Key != null)
//            {
//                complexType.Value.ForEach(item =>
//                {
//                    if (item.TypeName.StartsWith("ArrayOf"))
//                    {
//                        result.Add(new SoapItemReplaceModel()
//                        {
//                            ItemRoute = $"{parentName}/{item.Name}/item",
//                            ReplaceName = GetReplaceName(complexTypes, item.TypeName)
//                        });
//                    }
//                    else if (!parentName.Contains(item.Name + "/"))
//                    {
//                        result.AddRange(GetElementReplaces($"{parentName}/{item.Name}", item.TypeName, complexTypes));
//                    }
//                });
//            }
//            return result;
//        }

//        private string GetReplaceName(Dictionary<string, List<XmlSchemaElementItem>> complexTypes, string itemName)
//        {
//            KeyValuePair<string, List<XmlSchemaElementItem>> complexType =
//                complexTypes.Where(s => s.Key == itemName)
//                .Single();

//            return complexType.Value[0].Name;
//        }
//    }
//}
