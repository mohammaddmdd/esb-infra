using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models.SubModels
{
    public class ResultData
    {
        public List<InternetPackageViewModelResult> PackageList { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null || response.PackageList == null || !response.PackageList.Any())
                return null;
            var internetPackages = new List<InternetPackageViewModelResult>();
            response.PackageList.ForEach(pkg =>
            {
                internetPackages.Add(InternetPackageViewModelResult.Create(pkg));
            });
            return new ResultData { PackageList = internetPackages };
        }
    }
}
