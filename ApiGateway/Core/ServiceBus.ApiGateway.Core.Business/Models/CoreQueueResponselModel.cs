using System.Text.Json;

namespace ServiceBus.ApiGateway.Core.Business.Models;

public class CoreQueueResponselModel
{
	public string MessageId { get; set; }
	public string Result { get; set; }
	public long StartTime { get; set; }
	public long EndTime { get; set; }
	public string ProcessedInServer { get; set; }

	public static string ExtractResult(string value)
	{
		var model = JsonSerializer.Deserialize<CoreQueueResponselModel>(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});
		return model.Result;
	}
}