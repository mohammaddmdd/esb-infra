

using Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models.ResultModels;

public class ResultUser
{
    public long? Id { get; set; }

    public string PreferredUsername { get; set; }

    public string GivenName { get; set; }

    public string FamilyName { get; set; }

    public string Picture { get; set; }

    public bool? PhoneNumberVerified { get; set; }

    public bool? EmailVerified { get; set; }

    public bool? NationalcodeVerified { get; set; }

    public static ResultUser Create(ResponseUser data)
    {
        if (data == null)
            return null;

        return new ResultUser
        {
            EmailVerified = data.EmailVerified,
            FamilyName = data.FamilyName,
            GivenName = data.GivenName,
            Id = data.Id,
            NationalcodeVerified = data.NationalcodeVerified,
            PhoneNumberVerified = data.PhoneNumberVerified,
            Picture = data.Picture,
            PreferredUsername = data.PreferredUsername,
        };
    }
}
