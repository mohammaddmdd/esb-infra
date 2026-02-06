using Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models.ResultModels;

public class ResultBaseUser
{
    public long? Id { get; set; }

    public string Name { get; set; }

    public string SsoId { get; set; }

    public long? SsoIssuerCode { get; set; }

    
}
