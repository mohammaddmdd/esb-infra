using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.SendSmsByDbRequest.Helpers;
using Mediator.SendSmsByDbRequest.Shared;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;

namespace Mediator.SendSmsByDbRequest.Models
{
    public class OutputRequest
    {
        public string Command { get; set; }

        public Dictionary<string, object> Parameters { get; set; }

        public static OutputRequest Set(string command, Dictionary<string, object> parameters)
        {
            return new OutputRequest { Command = command, Parameters = parameters };
        }

        public static OutputRequest Create(DispatcherMessage dispatcherMessage, ILogger logger, Bank bankName, List<RequestModel> model)
        {

            return bankName switch
            {
                Bank.Resalat => CreateResalatQuery(model, dispatcherMessage),
                Bank.Tourism => CreateGardeshgariQuery(model, dispatcherMessage, logger),
                Bank.Sepah => CreateSepahQuery(model, dispatcherMessage),
                Bank.Taavon => CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSmsDbRequest-TaavonVersion", "V1").Equals("V1", StringComparison.OrdinalIgnoreCase)
                ? CreateTaavonQueryV1(logger, model, dispatcherMessage)
                : CreateTaavonQueryV2(logger, model, dispatcherMessage),
                Bank.Karafarin => CreateKarafarinQuery(dispatcherMessage, logger, model),
                _ => throw new MediatorException("Wrong bankName", 0),
            };
        }

        private static OutputRequest CreateTaavonQueryV1(ILogger logger, List<RequestModel> model, DispatcherMessage dispatcherMessage)
        {
            logger.MediatorInFlowData("TaavonQueryV1");
            var command = new StringBuilder();
            var parameters = new Dictionary<string, object>();
            for (int i = 0; i < model.Count; i++)
            {
                logger.MediatorInFlowData($"TaavonV1-SmsType:{model[i].SmsType}");
                var (from, _) = GetDbProperties(model[i].SmsType, dispatcherMessage);

                model[i].MobileNumbers.ForEach(n => command.Append($@"EXEC [app].[OutSmsInsert] @Message{i},'{n}','{from}',3,NULL,1,0;"));
                parameters.Add($"Message{i}", model[i].MessageBody);
            }
            logger.MediatorInFlowData($"TaavonQueryV1-Command:{command.ToString()}");
            return Set(command.ToString(), parameters);
        }

        private static OutputRequest CreateTaavonQueryV2(ILogger logger, List<RequestModel> model, DispatcherMessage dispatcherMessage)
        {
            logger.MediatorInFlowData("TaavonQueryV2");
            var parameters = new Dictionary<string, object>();
            var values = new List<string>();
            for (int i = 0; i < model.Count; i++)
            {
                logger.MediatorInFlowData($"TaavonV2-SmsType:{model[i].SmsType}");

                var data = $"{model[i].ToSafeJson()}:{dispatcherMessage.RequestId}";

                var signdata = data.EncryptText(CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "DbRequest-SymmetricKey"));
                logger.MediatorInFlowData($"TaavonV2-SignData:{signdata}");

                var (from, priority) = GetDbProperties(model[i].SmsType, dispatcherMessage);

                var providerType = GetSmsTypeId(dispatcherMessage, logger, model[i].SmsType);

                model[i].MobileNumbers.ForEach(n => values.Add($" (@Message{i},'{n}','{from}',{providerType},{priority},'{signdata}')"));
                parameters.Add($"Message{i}", model[i].MessageBody);

            }
            var command = (new StringBuilder("INSERT INTO [dbo].[OUTSMS] (MSG, DEST, Orig, AppId, Priority, SignData) VALUES").Append(string.Join(",", values))).ToSafeString();
            logger.MediatorInFlowData(command);
            return Set(command, parameters);
        }

        private static OutputRequest CreateSepahQuery(List<RequestModel> model, DispatcherMessage dispatcherMessage)
        {
            var command = new StringBuilder("insert into SMSDB.dbo.send(DESTINATION, CONTENT, ORIGINATOR, INSERT_TIME, PRIORITY) values");

            var parameters = new Dictionary<string, object>();

            for (var i = 0; i < model.Count; i++)
            {
                var (from, priority) = GetDbProperties(model[i].SmsType, dispatcherMessage);

                model[i].MobileNumbers
                    .ForEach(n => command.Append($"('{n}', @Message{i}, '{from}', '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', '{priority}'),"));

                parameters.Add($"Message{i}", model[i].MessageBody);
            }

            return Set(command.ToString().TrimEnd(','), parameters);
        }

        private static OutputRequest CreateGardeshgariQuery(List<RequestModel> model, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var parameters = new Dictionary<string, object>();

            var command = new StringBuilder("insert into outgoing_message(from_mobile_number,dest_mobile_number,message_body,creation_date,due_date,DCS,Priority,Signdata) values");
            for (int i = 0; i < model.Count; i++)
            {
                var (srtDueDate, creationDate) = GetDates(model[i]);
                var data = $"{model[i].ToSafeJson()}:{dispatcherMessage.RequestId}";
                var signdata = data.EncryptText(dispatcherMessage.ApiOptions["DbRequest-SymmetricKey"]);
                var (from, priority) = GetDbProperties(model[i].SmsType, dispatcherMessage);
                model[i].MobileNumbers
                    .ForEach(n => command.Append($" ('{from}', {"98" + n.Substring(n.Length - 10)}, @Message{i}, '{creationDate}', '{srtDueDate}', '{dispatcherMessage.ApiOptions["SendSms_DCS"]}', '{priority}' , '{signdata}'),"));
                parameters.Add($"Message{i}", model[i].MessageBody);
                logger.MediatorInFlowData($"SignData:{signdata}");
            }

            return Set(command.ToString().TrimEnd(','), parameters);
        }

        private static OutputRequest CreateResalatQuery(List<RequestModel> model, DispatcherMessage dispatcherMessage)
        {
            var command = new StringBuilder("insert into outgoing_message(from_mobile_number,dest_mobile_number,message_body,creation_date,due_date,DCS,Priority) values");
            var parameters = new Dictionary<string, object>();

            for (int i = 0; i < model.Count; i++)
            {
                var (srtDueDate, creationDate) = GetDates(model[i]);
                var (from, priority) = GetDbProperties(model[i].SmsType, dispatcherMessage);
                model[i].MobileNumbers
                    .ForEach(n => command.Append($" ('{from}', {"98" + n.Substring(n.Length - 10)}, @Message{i}, '{creationDate}', '{srtDueDate}', '{dispatcherMessage.ApiOptions["SendSms_DCS"]}', '{priority}'),"));
                parameters.Add($"Message{i}", model[i].MessageBody);
            }

            return Set(command.ToString().TrimEnd(','), parameters);
        }

        private static OutputRequest CreateKarafarinQuery(DispatcherMessage dispatcherMessage, ILogger logger, List<RequestModel> model)
        {
            var command = new StringBuilder("insert into outgoing_message(from_mobile_number,dest_mobile_number,message_body,creation_date,due_date,DCS,signdata) values");
            var parameters = new Dictionary<string, object>();

            for (int i = 0; i < model.Count; i++)
            {
                var data = $"{model[i].ToSafeJson()}:{dispatcherMessage.RequestId}";
                var signdata = data.EncryptText(dispatcherMessage.ApiOptions["DbRequest-SymmetricKey"]);
                var (srtDueDate, creationDate) = GetDates(model[i]);
                var (from, _) = GetDbProperties(model[i].SmsType, dispatcherMessage);
                model[i].MobileNumbers
                    .ForEach(n => command.Append($" ('{from}', {"98" + n.Substring(n.Length - 10)}, @Message{i}, '{creationDate}', '{srtDueDate}', '{dispatcherMessage.ApiOptions["SendSms_DCS"]}','{signdata}'),"));
                parameters.Add($"Message{i}", model[i].MessageBody);
                logger.MediatorInFlowData($"SignData:{signdata}");
            }

            return Set(command.ToString().TrimEnd(','), parameters);
        }

        private static (string, string) GetDates(RequestModel model)
        {
            var creationDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string dueDate = creationDate;

            if (!string.IsNullOrWhiteSpace(model.Scheduler))
                if (!DateTime.TryParseExact(model.Scheduler, "yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out _))
                    throw new MediatorException("Check Input", 1038);
                else
                    dueDate = model.Scheduler;

            return (dueDate, creationDate);
        }

        private static (string originator, string priority) GetDbProperties(string smsType, DispatcherMessage dispatcherMessage)
        {
            var originatorDefault = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_Originator");
            var priorityDefault = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_Priority");
            var originatorPriorityMapping = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "SendSms_SmsTypeOriginatorPriorityMapping");

            if (string.IsNullOrWhiteSpace(originatorPriorityMapping))
                return (originatorDefault, priorityDefault);

            var mapItems = originatorPriorityMapping.SplitString(",")?.Select(x => x.SplitString(":"))?.ToList();

            if (mapItems.Any(x => x[0].Trim()?.ToLower() == smsType?.ToLower()))
            {
                var properties = mapItems.FirstOrDefault(x => x[0]?.ToLower() == smsType?.ToLower());

                if (properties is null)
                    return (originatorDefault, priorityDefault);
                else if (properties.Length == 2)
                    return (properties[1], priorityDefault);
                else if (properties.Length > 2)
                    return (properties[1], properties[2]);
                else
                    return (originatorDefault, priorityDefault);
            }

            return (originatorDefault, priorityDefault);
        }

        private static int GetSmsTypeId(DispatcherMessage dispatcherMessage, ILogger logger, string smsType)
        {
            var podSmsTypeMap = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, "PodSmsTypeMap")?.SplitString(",")?.ToList();
            var podSmsTypeDictionary = podSmsTypeMap.Select(x => x.SplitString(":")).ToDictionary(d => d[0], d => long.Parse(d[1]));

            var smsTypeKeyValue = podSmsTypeDictionary.FirstOrDefault(x => x.Key.Equals(smsType, StringComparison.OrdinalIgnoreCase));
            logger.MediatorInFlowData($"SmsTypeId-SmsType:{smsType}-smsTypeKey:{smsTypeKeyValue.Key}-smsTypeValue:{smsTypeKeyValue.Value}");

            if (string.IsNullOrWhiteSpace(smsTypeKeyValue.Key))
            {
                logger.MediatorInFlowCatch($"InputSmsTypeNotExistInPodSmsTypeMapConfig-SmsType:{smsType}");
                throw new MediatorException($"SmsTypeNotExist-SmsType:{smsType}", 1038);
            }

            return smsTypeKeyValue.Value.ToSafeInt();

        }

    }
}