using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;

public class AsyncInquiryReportDto
{
    public string TrackerId { get; set; }
    public int? Page { get; set; } = null;
    public int? Count { get; set; } = null;
    public int? RefId { get; set; } = null;
}
