using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels
{
    public interface IResultData { }

    public class SuccessResultData : IResultData
    {
        public string LicenceTitle { get; set; }

        public string OrganizationAuthority { get; set; }

        public string ProvinceTitle { get; set; }

        public string TownShipTitle { get; set; }

        public string QrLink { get; set; }

        public long? ProvinceId { get; set; }

        public long? TownShipId { get; set; }

        public string Status { get; set; }

        public string QrImage { get; set; }

        public string IsicCode { get; set; }

        public string IsicTitle { get; set; }

        public string ExpireDate { get; set; }

        public string PostalCode { get; set; }

        public string Address { get; set; }

        public string GeoLength { get; set; }

        public string GeoLatitude { get; set; }

        public string RequestId { get; set; }

        public static SuccessResultData Create(DataDetail response, string requestId)
        {
            if (response is null && string.IsNullOrWhiteSpace(requestId))
                return null;

            return new SuccessResultData
            {
                Address = response?.Address,
                ExpireDate = response?.ExpireDate,
                GeoLatitude = response?.GeoLatitude,
                GeoLength = response?.GeoLength,
                IsicTitle = response?.IsicTitle,
                LicenceTitle = response?.LicenceTitle,
                OrganizationAuthority = response?.OrganizationAuthority,
                PostalCode = response?.PostalCode,
                ProvinceId = response?.ProvinceId,
                ProvinceTitle = response?.ProvinceTitle,
                QrImage = response?.QrImage,
                QrLink = response?.QrLink,
                RequestId = requestId,
                IsicCode = response?.IsicCode,
                Status = response?.Status,
                TownShipId = response?.TownShipId,
                TownShipTitle = response?.TownShipTitle
            };
        }
    }

    public class UnSuccessResultData : IResultData
    {
        public string RequestId { get; set; }

        public static UnSuccessResultData Create(string requestId)
        {
            if (string.IsNullOrWhiteSpace(requestId))
                return null;

            return new UnSuccessResultData
            {
                RequestId = requestId
            };
        }
    }
}
