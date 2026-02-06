using ServiceBus.Dashboard.Api.SharedModel.Security;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;

public class FeatureAndUser
{
    public List<Permission> Features { get; set; } = new List<Permission>();
    public List<string> Users { get; set; } = new List<string>();
}
