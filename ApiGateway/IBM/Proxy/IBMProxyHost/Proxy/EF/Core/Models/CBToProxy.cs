using System.ComponentModel.DataAnnotations;

namespace IBMProxy.EF.Core.Models
{
	public class CBToProxy
	{
		[Key]
		public string Id { get; set; }
		public string CorellationId { get; set; }
		public DateTime? InsertDate { get; set; }
		public string Message { get; set; }

	}
}
