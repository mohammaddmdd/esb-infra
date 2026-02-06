using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultProduct
    {
        public long? Id { get; set; }

        public long? Version { get; set; }

        public long? TimelineId { get; set; }

        public long? EntityId { get; set; }

        public long? ForwardedId { get; set; }

        public long? NumOfLikes { get; set; }

        public long? NumOfDisLikes { get; set; }

        public long? NumOfShare { get; set; }

        public long? NumOfFavorites { get; set; }

        public long? NumOfComments { get; set; }

        public long? Timestamp { get; set; }

        public bool? Enable { get; set; }

        public bool? Hide { get; set; }

        public bool? ReplyPostConfirmation { get; set; }

        public ResultBusiness Business { get; set; }

        public ResultUser User { get; set; }
        public ResultRate Rate { get; set; }

        public ResultUserPostInfo UserPostInfo { get; set; }

        public string Metadata { get; set; }

        public string LgContent { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string UniqueId { get; set; }

        public bool? CanComment { get; set; }

        public bool? CanLike { get; set; }

        public bool? CanRate { get; set; }

        public List<string> Tags { get; set; }

        public List<ResultTagTreeSoft> TagTrees { get; set; }

        public ResultItem RepliedItem { get; set; }

        public List<ResultAttributeValue> AttributeValues { get; set; }

        public string TemplateCode { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public List<string> CategoryList { get; set; }

        public ResultImageInfo PreviewInfo { get; set; }

        public string Preview { get; set; }

        public bool? Unlimited { get; set; }

        public decimal? AvailableCount { get; set; }

        public decimal? Price { get; set; }

        public decimal? Discount { get; set; }

        public ResultSaleInfo SaleInfo { get; set; }

        public ResultGuild Guild { get; set; }

        public bool? AllowUserInvoice { get; set; }

        public bool? AllowUserPrice { get; set; }

        public List<ResultSubProduct> SubProducts { get; set; }

        public ResultProductGroup ProductGroup { get; set; }

        public string Content { get; set; }

        public ResultCurrency Currency { get; set; }

        public Object ParentProduct { get; set; }

        public long? RelatedProductsId { get; set; }

        public decimal? PreferredTaxRate { get; set; }


        internal static ResultProduct Create(ResponseProductSrv data , ILogger logger)
        {
            if (data == null)
                return null;
            return new ResultProduct()
            {
                Id = data.Id,
                Version = data.Version,
                TimelineId = data.TimelineId,
                EntityId = data.EntityId,
                ForwardedId = data.ForwardedId,
                Enable = data.Enable,
                Hide = data.Hide,
                NumOfComments = data.NumOfComments,
                NumOfDisLikes = data.NumOfDisLikes,
                NumOfFavorites = data.NumOfFavorites,
                NumOfLikes = data.NumOfLikes,
                NumOfShare = data.NumOfShare,
                ReplyPostConfirmation = data.ReplyPostConfirmation,
                Timestamp = data.Timestamp,
                Business = ResultBusiness.Create(data.Business),
                User = ResultUser.Create(data.User),
                Rate = ResultRate.Create(data.Rate),
                UserPostInfo = ResultUserPostInfo.Create(data.UserPostInfo),
                AllowUserInvoice = data.AllowUserInvoice,
                AllowUserPrice = data.AllowUserPrice,
                AvailableCount = data.AvailableCount,
                AttributeValues = ResultAttributeValue.Create(data.AttributeValues),
                CanComment = data.CanComment,
                CanLike = data.CanLike,
                CanRate = data.CanRate,
                CategoryList = data.CategoryList,
                Content = data.Content,
                Currency = ResultCurrency.Create(data.Currency),
                Description = data.Description,
                Discount = data.Discount,
                Guild = ResultGuild.Create(data.Guild),
                Latitude = data.Latitude,
                LgContent = data.LgContent,
                Longitude = data.Longitude,
                Metadata = data.Metadata,
                Name = data.Name,
                PreferredTaxRate = data.PreferredTaxRate,
                Preview = data.Preview,
                PreviewInfo = ResultImageInfo.Create(data.PreviewInfo),
                Price = data.Price,
                ProductGroup = ResultProductGroup.Create(data.ProductGroup),
                RelatedProductsId = data.RelatedProductsId,
                SaleInfo = ResultSaleInfo.Create(data.SaleInfo , logger),
                SubProducts = ResultSubProduct.Create(data.SubProducts),
                Tags = data.Tags,
                TagTrees = ResultTagTreeSoft.Create(data.TagTrees),
                TemplateCode = data.TemplateCode,
                UniqueId = data.UniqueId,
                Unlimited = data.Unlimited,
                ParentProduct = null,
                RepliedItem = ResultItem.Create(data.RepliedItem)
            };
        }
    }
}
