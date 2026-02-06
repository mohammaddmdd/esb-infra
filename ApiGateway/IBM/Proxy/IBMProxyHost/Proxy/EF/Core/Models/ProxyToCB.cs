using System.ComponentModel.DataAnnotations;

namespace IBMProxy.EF.Core.Models
{
	public class ProxyToCB
	{
		[Key]
		public string Id { get; set; }
		public string CorellationId { get; set; }
		public DateTime? InsertDate { get; set; }
		public string Message { get; set; }
		public int State { get; set; }
		public int RetryCount { get; set; }

		public DateTime? ExpirationMessageDateTime { get; set; }
	}
}
