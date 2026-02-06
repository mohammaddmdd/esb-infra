using Mediator.Ex.In.GetSamCodeWithBranch.Order.Models;
using System.Collections.Generic;

namespace Mediator.Ex.In.GetSamCodeWithBranch.Order.Helpers
{
    public static class CommonHelper
    {
        public static Dictionary<string, int> CreateInputOutputMapping(List<string> output, InputRequest inputRequest)
        {
            var mappings = new Dictionary<string, int>();

            for (int o = 0; o < output.Count; o++)
            {
                for (int a = 0; a < inputRequest.AccountOwnersNationalCode.Count; a++)
                {
                    if (inputRequest.AccountOwnersNationalCode[a] == output[o])
                        mappings.Add($"AccountOwnersNationalCode[{a}]", o);
                    else
                        continue;
                }

                for (int s = 0; s < inputRequest.SignersNationalCodelist.Count; s++)
                {
                    if (inputRequest.SignersNationalCodelist[s].SignerNationalCode == output[o])
                        mappings.Add($"SignersNationalCodelist[{s}].SignerNationalCode", o);
                    if (inputRequest.SignersNationalCodelist[s].SignGrantorNationalCode == output[o])
                        mappings.Add($"SignersNationalCodelist[{s}].SignGrantorNationalCode", o);
                    else
                        continue;
                }

                if (inputRequest.SignerNationalCode == output[o])
                    mappings.Add("SignerNationalCode", o);

                if (inputRequest.SignerOrganizationNationalCode == output[o])
                    mappings.Add("SignerOrganizationNationalCode", o);
            }

            return mappings;
        }
    }
}
