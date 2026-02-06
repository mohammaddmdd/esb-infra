using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;

public class SiteAndPoolDto
{
    public Site Site { get; set; }
    public AppPool AppPool {  get; set; }  
}
