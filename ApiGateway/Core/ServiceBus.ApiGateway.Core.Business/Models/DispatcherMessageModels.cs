using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Text;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
	public class DispatcherMessageBase
	{
		public string RequestId { get; set; }
	}
	public class DispatcherMessageHttpReq : DispatcherMessageBase
	{
		public DispatcherMessageHttpReq()
		{
			SoapModuleApiReplaceItems = new List<SoapModuleApiReplaceItemModel>();
			OutPutTransformHeaders = new List<TransformHeaderModel>();
			RequestHeaders = new Dictionary<string, string[]>();
		}
		public string TransactionId { get; set; }
		public HttpMethodType HttpMethod { get; set; }
		public string ContentType { get; set; }
		public string AcceptEncoding { get; set; }
		public string ContentEncoding { get; set; }
		public byte[] BodyBytes { get; set; }
		public int ClientId { get; set; }
		public string EndPointResponse { get; set; }
		public Dictionary<string, string[]> RequestHeaders { get; set; }
		public EndPointModel EndPointModel { get; set; }
		public ModuleType ModuleType { get; set; }
		public string SoapTargetNamespace { get; set; }
		public string SoapOutputTag { get; set; }
		public List<SoapModuleApiReplaceItemModel> SoapModuleApiReplaceItems { get; set; }
		public string ModuleSection { get; set; }
		public ESBConnectionType ESBConnectionType { get; set; }
		public List<TransformHeaderModel> OutPutTransformHeaders { get; set; }
		public string X_Www_Form_Urlencoded_Content { get; set; }
		public QueueExecutorZone RequestZone { get; set; }
		public QueueExecutorZone ExecuterZone { get; set; }
		public List<KeyValuePair<string, string>> UrlEncodeParams { get; set; }
		public TimeSpan RequestTimeout { get; set; }
		public string EndPointThumbPrint { get; set; }
		public string RequestEndPointId { get; set; }
		public bool IncludeClientCert { get; set; }
		public Dictionary<string, MultipartContent> MultipartContents { get; set; }
		public bool IsSameSession { get; set; }
		public bool IsIgnoreCookie { get; set; }
		public ExtraInfo ExtraInfo { get; set; }
		public bool SendBodyInGetRequest { get; set; } = false;

		public static DispatcherMessageHttpReq Set(DispatcherMessage model)
		{
			if (model == null)
				return null;

			return new DispatcherMessageHttpReq
			{
				TransactionId = model.Irreversible ? string.Empty : model.TransactionId,
				HttpMethod = model.HttpMethod,
				ContentType = model.ContentType,
				AcceptEncoding = model.AcceptEncoding,
				ContentEncoding = model.ContentEncoding,
				BodyBytes = model.MultipartContents == null ? model.SecondaryBodyBytes ?? model.BodyBytes : null,
				EndPointResponse = model.EndPointResponse,
				RequestHeaders = model.RequestHeaders,
				EndPointModel = model.EndPointModel,
				ModuleType = model.ModuleType,
				SoapTargetNamespace = model.SoapTargetNamespace,
				SoapOutputTag = model.SoapOutputTag,
				SoapModuleApiReplaceItems = model.SoapModuleApiReplaceItems,
				ModuleSection = model.ModuleSection,
				ESBConnectionType = model.ESBConnectionType,
				OutPutTransformHeaders = model.OutPutTransformHeaders,
				X_Www_Form_Urlencoded_Content = model.X_Www_Form_Urlencoded_Content,
				RequestId = model.RequestId,
				ClientId = model.ClientId,
				UrlEncodeParams = model.UrlEncodeParams,
				RequestTimeout = model.GetRequestTimeout(),
				EndPointThumbPrint = model.GetEndPointThumbPrint(),
				RequestEndPointId = model.GetEndPointId(),
				IncludeClientCert = model.GetEndPointIncludeCert(),
				RequestZone = model.GetMediatorZone(),
				ExecuterZone = QueueExecutorZoneManager.Deserialize(SystemSettings.DispatcherOptions.CurrentZone),
				MultipartContents = model.MultipartContents,
				IsSameSession = model.IsSameSession,
				IsIgnoreCookie = model.IsIgnoreCookie,
				ExtraInfo = model.ExtraInfo,
				SendBodyInGetRequest = model.SendBodyInGetRequest
			};
		}


		public static DispatcherMessageHttpReq Set(HttpMethodType httpMethodType, string requestTimeout,
		   Dictionary<string, string[]> requestHeaders, string requestUrl, string content = "")
		{
			DispatcherMessageHttpReq dispatcherMessage = new DispatcherMessageHttpReq();

			dispatcherMessage.RequestTimeout = TimeSpan.Parse(requestTimeout);
			dispatcherMessage.EndPointModel = new EndPointModel { EndPointUri = requestUrl };
			dispatcherMessage.ContentEncoding = content ?? null;
			dispatcherMessage.HttpMethod = httpMethodType;

			dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
			foreach (var item in requestHeaders)
			{
				if (!dispatcherMessage.RequestHeaders.ContainsKey(item.Key))
					dispatcherMessage.RequestHeaders.TryAdd(item.Key, item.Value);
			}
			return dispatcherMessage;
		}
	}


	[Serializable]
	public class SmallDispatcherMessage
	{
		public string Content { get; set; }
		public Dictionary<string, string[]> RequestHeaders { get; set; }
		public string RequestId { get; set; }
		public string TransactionId { get; set; }
		public HttpMethodType HttpMethod { get; set; }
		public int ClientId { get; set; }
		public List<KeyValuePair<string, string>> UrlEncodeParams { get; set; }
		public EndPointModel EndPointModel { get; set; }
		public ModuleType ModuleType { get; set; }

		public static string GetBase64(DispatcherMessageHttpReq model)
		{
			if (model == null)
				return "";

			var content = string.Empty;
			if (!string.IsNullOrEmpty(model.X_Www_Form_Urlencoded_Content))
				content = model.X_Www_Form_Urlencoded_Content;
			else if (model.BodyBytes.Length > 0)
				content = model.BodyBytes.ConvertToString();

			var smallModel = new SmallDispatcherMessage
			{
				Content = content,
				ClientId = model.ClientId,
				ModuleType = model.ModuleType,
				EndPointModel = model.EndPointModel,
				RequestHeaders = model.RequestHeaders,
				HttpMethod = model.HttpMethod,
				RequestId = model.RequestId,
				TransactionId = model.TransactionId,
				UrlEncodeParams = model.UrlEncodeParams
			}.ToJson(true);
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(smallModel));
		}
	}
}
