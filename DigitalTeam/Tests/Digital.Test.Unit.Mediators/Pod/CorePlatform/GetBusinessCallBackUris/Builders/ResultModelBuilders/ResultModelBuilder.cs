using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResultModels;
using Newtonsoft.Json;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GetBusinessCallBackUris.Builders.ResultModelBuilders
{
    public class ResultModelBuilder
    {
        public ResultData CreateSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                CallBackUris = response.Result?.Select(e => new ResultCallBackUri()
                {
                    Active = e.Active,
                    CreationDate = e.CreationDate,
                    Id = e.Id?.ToString(),
                    Url = e.Url,
                    Business = new ResultBusiness()
                    {
                        Id = e.Business.Id?.ToString(),
                        Image = e.Business.Image,
                        ImageInfo = new ResultImageInfo()
                        {
                            ActualHeight=e.Business.ImageInfo.ActualHeight,
                            ActualWidth=e.Business.ImageInfo.ActualWidth,
                            Description=e.Business.ImageInfo.Description,
                            HashCode=e.Business.ImageInfo.HashCode,
                            Height=e.Business.ImageInfo.Height,
                            Id=e.Business.ImageInfo.Id?.ToString(),
                            Name=e.Business.ImageInfo.Name,
                            Width=e.Business.ImageInfo.Width,
                        },
                        Name = e.Business.Name,
                        NumOfProducts = e.Business.NumOfProducts,
                        Phone = e.Business.Phone,
                        Rate = new ResultRate() 
                        { 
                            MyRate=e.Business.Rate.MyRate,
                            Rate = e.Business.Rate.Rate,
                            RateCount = e.Business.Rate.RateCount
                        },
                        ServiceCallName = e.Business.ServiceCallName,
                        Sheba = e.Business.Sheba,
                        SsoId = e.Business.SsoId,

                    }
                }).ToList(),

            };
        }
        public ResultData CreateUnSuccessfulResult(Response response)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}
