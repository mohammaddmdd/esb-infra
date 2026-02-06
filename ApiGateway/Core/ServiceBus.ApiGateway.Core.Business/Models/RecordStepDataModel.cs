using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace ServiceBus.ApiGateway.Core.Business.Models;

public class ModuleApiRequestDataModel
{
    public string RequestId { get; set; }
    public string ClientIp { get; set; }
    public int ClientId { get; set; }
    public RequestResponseModel RequestResponse { get; set; }

    public static ModuleApiRequestDataModel Set(DispatcherMessage dispatcherMessage)
    {
        if (dispatcherMessage == null)
            return null;

        return new ModuleApiRequestDataModel()
        {
            ClientId = dispatcherMessage.ClientId,
            ClientIp = dispatcherMessage.ClientIp,
            RequestId = dispatcherMessage.RequestId,
            //RequestResponse = dispatcherMessage.RequestResponse
        };
    }
}

public class RecordStepDataModel
{
    public string MediatorOperationName { get; set; }
    public int MediatorIndex { get; set; }
    public Dictionary<string, string[]> RequestHeaders { get; set; }
    public Dictionary<string, string[]> ResponseHeaders { get; set; }
    public string EndPointResponse { get; set; }
    public List<ResponseMessage> ResponseMessages { get; set; }
    public List<KeyValuePair<string, string>> UrlEncodeParams { get; set; }
    public string X_Www_Form_Urlencoded_Content { get; set; }
    public byte[] SecondaryBodyBytes { get; set; }
    public Dictionary<string, object> ApiProps { get; set; } = new Dictionary<string, object>();
    public ExternalQueueRequestModel QueueRequest { get; set; }
    public DbRequestModel DbRequest { get; set; }
    public ModuleApiStepModel ModuleApiStep { get; set; }

    public Dictionary<string, string> RequestDetail { get; set; }

    public static RecordStepDataModel RecordMediatorData(DispatcherMessage dispatcherMessage, ApiStepOperationKind apiStepOperationKind, int tempIndex)
    {
        if (dispatcherMessage == null)
            return new RecordStepDataModel();

        return new RecordStepDataModel
        {
            MediatorOperationName = apiStepOperationKind.ToString(),
            //EndPointResponse = dispatcherMessage.EndPointResponse,
            //ResponseHeaders = dispatcherMessage.ResponseHeaders,
            //RequestHeaders = dispatcherMessage.RequestHeaders,
            X_Www_Form_Urlencoded_Content = dispatcherMessage.X_Www_Form_Urlencoded_Content,
            //ResponseMessages = dispatcherMessage.ResponseMessages,
            MediatorIndex = tempIndex,
            //UrlEncodeParams = dispatcherMessage.UrlEncodeParams,
            //ModuleApiStep = dispatcherMessage.ModuleApiSteps.FirstOrDefault(p => p.Step == tempIndex),
            //SecondaryBodyBytes = dispatcherMessage.SecondaryBodyBytes,
            QueueRequest = dispatcherMessage.QueueRequest,
            //DbRequest = dispatcherMessage.DbRequest,
            //ApiProps = dispatcherMessage.ApiProps
        };
    }

    #warning WHEN ADDING PROPERTIES: Remember to update ValidPropertyNames 
    private static readonly HashSet<string> ValidPropertyNames = new HashSet<string>
    {
        nameof(MediatorOperationName),
        nameof(EndPointResponse),
        nameof(ResponseHeaders),
        nameof(RequestHeaders),
        nameof(X_Www_Form_Urlencoded_Content),
        nameof(MediatorIndex),
        nameof(UrlEncodeParams),
        nameof(ModuleApiStep),
        nameof(SecondaryBodyBytes),
        nameof(QueueRequest),
        nameof(DbRequest),
        nameof(ApiProps)
    };

    #warning WHEN ADDING PROPERTIES: Remember to update GetPropertyValue switch statement!
    public object GetPropertyValue(string propertyName)
    {
        return propertyName switch
        {
            nameof(MediatorOperationName) => MediatorOperationName,
            nameof(MediatorIndex) => MediatorIndex,
            nameof(RequestHeaders) => RequestHeaders,
            nameof(ResponseHeaders) => ResponseHeaders,
            nameof(EndPointResponse) => EndPointResponse,
            nameof(ResponseMessages) => ResponseMessages,
            nameof(UrlEncodeParams) => UrlEncodeParams,
            nameof(X_Www_Form_Urlencoded_Content) => X_Www_Form_Urlencoded_Content,
            nameof(SecondaryBodyBytes) => SecondaryBodyBytes,
            nameof(ApiProps) => ApiProps,
            nameof(QueueRequest) => QueueRequest,
            nameof(DbRequest) => DbRequest,
            nameof(ModuleApiStep) => ModuleApiStep,
            nameof(RequestDetail) => RequestDetail,
            _ => throw new ArgumentException($"Property '{propertyName}' not found in RecordStepDataModel")
        };
    }

    public static bool Contains(string propertyName)
    => ValidPropertyNames.Contains(propertyName);

    public string GetPropertyValueAsJson(string propertyName)
        => GetPropertyValue(propertyName)?.ToJson() ?? "null";

    public static string GetPropertyValueAsJson(RecordStepDataModel model, string propertyName)
        => model?.GetPropertyValueAsJson(propertyName) ?? "null";
}
