using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Core.GeneralAddAssurance.Models
{
    public class ProviderRequestModel
    {
        public static string Create(InputRequestModel requestItem, string username , string password , string branch , string ip)
        {
            string attCode = requestItem?.AttCode != null && requestItem.AttCode.Any() ? string.Join("#", requestItem.AttCode.Where(y => !string.IsNullOrEmpty(y))) : "";
            string attValue = requestItem?.AttValue != null && requestItem.AttValue.Any() ? string.Join("#", requestItem.AttValue.Where(y => !string.IsNullOrEmpty(y))) : "";

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                             <list version=""2"">
                             <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
                             <usecase name=""add-assurance-pad"">
                             <parameter key=""customerNo"" value=""{requestItem.CustomerNumber}""/>
                             <parameter key=""assuranceTypeCode"" value=""{requestItem.AssuranceTypeCode}""/>
                             <parameter key=""price"" value=""{requestItem.Price}""/>
                             <parameter key=""mortgageDuration"" value=""{requestItem.MortgageDuration}""/>
                             <parameter key=""mortgageStartDate"" value=""{requestItem.MortgageStartDate}""/>
                             <parameter key=""attCode"" value=""{attCode}""/>
                             <parameter key=""attValue"" value=""{attValue}""/>
                             <parameter key=""location"" value=""{requestItem.Location}""/>
                             </usecase>
                             </usecases>
                             </list>";
        }
    }
}
