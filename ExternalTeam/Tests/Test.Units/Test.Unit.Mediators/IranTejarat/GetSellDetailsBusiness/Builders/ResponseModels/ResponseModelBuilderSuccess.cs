using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.ResponseModels
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidListData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidMultiListModel()
                };
            }
        }

        public InputTest OutFlowValidSingleData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidSingleModel()
                };
            }
        }

        #region PrivateMethods

        private string BuildValidMultiListModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
            <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">{RandomGenerator.StringMaker.GetNumeric(1)}</Code>
                <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">{RandomGenerator.StringMaker.GetNumeric(1)}</Key>
                <ObjList xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs"">
                    <b:GetSellDetails_BusinessResponse>
                        <b:AcceptOrRejectDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:AcceptOrRejectDateTime_Miladi>
                        <b:AcceptOrRejectDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:AcceptOrRejectDateTime_Shamsi>
                        <b:BarnamehInformation>
                            <b:BLNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</b:BLNumber>
                            <b:wayBillDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:wayBillDate>
                            <b:wayBillNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</b:wayBillNumber>
                            <b:wayBillSerial>{RandomGenerator.StringMaker.Get()}</b:wayBillSerial>
                        </b:BarnamehInformation>
                        <b:BuyerIdentity>{RandomGenerator.StringMaker.GetNumeric(5)}</b:BuyerIdentity>
                        <b:BuyerName>{RandomGenerator.StringMaker.Get()}</b:BuyerName>
                        <b:CreateDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:CreateDateTime_Miladi>
                        <b:CreateDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:CreateDateTime_Shamsi>
                        <b:Description/>
                        <b:DestPostalCode>{RandomGenerator.StringMaker.GetNumeric(10)}</b:DestPostalCode>
                        <b:DestWarehouseId i:nil=""true""/>
                        <b:Id>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Id>
                        <b:SellStatusId>{RandomGenerator.StringMaker.GetNumeric(1)}</b:SellStatusId>
                        <b:SellTRDId>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellTRDId>
                        <b:SellTRDServices xmlns:c=""http://schemas.datacontract.org/2004/07/InternalTradePrototypes.Models.ViewModels.TRD""/>
                        <b:SellType>{RandomGenerator.StringMaker.GetNumeric(1)}</b:SellType>

                        <b:SellerBankID>{RandomGenerator.StringMaker.Get()}</b:SellerBankID>
                        <b:SellerBankName>{RandomGenerator.StringMaker.Get()}</b:SellerBankName>
                        <b:SellerIBANNumber>{RandomGenerator.StringMaker.Get()}</b:SellerIBANNumber>

                        <b:SellerIdentity>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellerIdentity>
                        <b:SellerName>{RandomGenerator.StringMaker.Get()}</b:SellerName>
                        <b:SourcePostalCode>{RandomGenerator.StringMaker.GetNumeric(10)}</b:SourcePostalCode>
                        <b:SourceWarehouseId>{RandomGenerator.StringMaker.GetGuid()}</b:SourceWarehouseId>
                        <b:UserSellDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:UserSellDateTime_Miladi>
                        <b:UserSellDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:UserSellDateTime_Shamsi>
                        <b:sell_Stuff_BusinessDetailsmodel>
                            <b:Sell_Stuff_BusinessDetailsmodel>
                                <b:Discount>{RandomGenerator.StringMaker.GetNumeric(1)}</b:Discount>
                                <b:DocNumber i:nil=""true""/>
                                <b:HSCode>{RandomGenerator.StringMaker.GetNumeric(5)}</b:HSCode>
                                <b:MeasurementUnit_ID>{RandomGenerator.StringMaker.GetNumeric(1)}</b:MeasurementUnit_ID>
                                <b:MeasurementUnit_Title>{RandomGenerator.StringMaker.Get()}</b:MeasurementUnit_Title>
                                <b:Price>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Price>
                                <b:Production_Type>{RandomGenerator.StringMaker.Get()}</b:Production_Type>
                                <b:SellDetail_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellDetail_ID>
                                <b:SellTRDId>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellTRDId>
                                <b:StuffClass_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:StuffClass_ID>
                                <b:StuffClass_Title>{RandomGenerator.StringMaker.Get()}</b:StuffClass_Title>
                                <b:StuffGroup_ID>{RandomGenerator.StringMaker.GetNumeric(2)}</b:StuffGroup_ID>
                                <b:StuffGroup_Title>{RandomGenerator.StringMaker.Get()}</b:StuffGroup_Title>
                                <b:Stuff_Code>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Code>
                                <b:Stuff_Count>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Count>
                                <b:Stuff_Title>{RandomGenerator.StringMaker.Get()}</b:Stuff_Title>
                                <b:Stuff_TotalWeight>{RandomGenerator.StringMaker.GetNumeric(2)}</b:Stuff_TotalWeight>
                                <b:Stuff_ISIC>{RandomGenerator.StringMaker.Get()}</b:Stuff_ISIC>
                                <b:Stuff_UnitWeight i:nil=""true""/>
                                <b:VAT>{RandomGenerator.StringMaker.GetNumeric(1)}</b:VAT>
                            </b:Sell_Stuff_BusinessDetailsmodel>
                            <b:Sell_Stuff_BusinessDetailsmodel>
                                <b:Discount>{RandomGenerator.StringMaker.GetNumeric(1)}</b:Discount>
                                <b:DocNumber i:nil=""true""/>
                                <b:HSCode>{RandomGenerator.StringMaker.GetNumeric(5)}</b:HSCode>
                                <b:MeasurementUnit_ID>{RandomGenerator.StringMaker.GetNumeric(1)}</b:MeasurementUnit_ID>
                                <b:MeasurementUnit_Title>{RandomGenerator.StringMaker.Get()}</b:MeasurementUnit_Title>
                                <b:Price>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Price>
                                <b:Production_Type>{RandomGenerator.StringMaker.Get()}</b:Production_Type>
                                <b:SellDetail_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellDetail_ID>
                                <b:SellTRDId>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellTRDId>
                                <b:StuffClass_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:StuffClass_ID>
                                <b:StuffClass_Title>{RandomGenerator.StringMaker.Get()}</b:StuffClass_Title>
                                <b:StuffGroup_ID>{RandomGenerator.StringMaker.GetNumeric(2)}</b:StuffGroup_ID>
                                <b:StuffGroup_Title>{RandomGenerator.StringMaker.Get()}</b:StuffGroup_Title>
                                <b:Stuff_Code>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Code>
                                <b:Stuff_Count>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Count>
                                <b:Stuff_Title>{RandomGenerator.StringMaker.Get()}</b:Stuff_Title>
                                <b:Stuff_TotalWeight>{RandomGenerator.StringMaker.GetNumeric(2)}</b:Stuff_TotalWeight>
                                <b:Stuff_ISIC>{RandomGenerator.StringMaker.Get()}</b:Stuff_ISIC>
                                <b:Stuff_UnitWeight i:nil=""true""/>
                                <b:VAT>{RandomGenerator.StringMaker.GetNumeric(1)}</b:VAT>
                            </b:Sell_Stuff_BusinessDetailsmodel>                                               
                        </b:sell_Stuff_BusinessDetailsmodel>
                    </b:GetSellDetails_BusinessResponse>
                </ObjList>
                <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</ResultCode>
                <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">عملیات با موفقیت انجام شد</ResultMessage>
                <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">1</TotalCount>
            </GetSellDetails_Business_SIResult>
        </GetSellDetails_Business_SIResponse>
    </s:Body>
</s:Envelope>";
        }

        private string BuildValidSingleModel()
        {
            return $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
    <s:Body>
        <GetSellDetails_Business_SIResponse xmlns=""http://tempuri.org/"">
            <GetSellDetails_Business_SIResult xmlns:a=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results.TRD"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <Code xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">{RandomGenerator.StringMaker.GetNumeric(1)}</Code>
                <Key xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">{RandomGenerator.StringMaker.GetNumeric(1)}</Key>
                <ObjList xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"" xmlns:b=""http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs"">
                    <b:GetSellDetails_BusinessResponse>
                        <b:AcceptOrRejectDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:AcceptOrRejectDateTime_Miladi>
                        <b:AcceptOrRejectDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:AcceptOrRejectDateTime_Shamsi>
                        <b:BarnamehInformation>
                            <b:BLNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</b:BLNumber>
                            <b:wayBillDate>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:wayBillDate>
                            <b:wayBillNumber>{RandomGenerator.StringMaker.GetNumeric(5)}</b:wayBillNumber>
                            <b:wayBillSerial>{RandomGenerator.StringMaker.Get()}</b:wayBillSerial>
                        </b:BarnamehInformation>
                        <b:BuyerIdentity>{RandomGenerator.StringMaker.GetNumeric(5)}</b:BuyerIdentity>
                        <b:BuyerName>{RandomGenerator.StringMaker.Get()}</b:BuyerName>
                        <b:CreateDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:CreateDateTime_Miladi>
                        <b:CreateDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:CreateDateTime_Shamsi>
                        <b:Description/>
                        <b:DestPostalCode>{RandomGenerator.StringMaker.GetNumeric(10)}</b:DestPostalCode>
                        <b:DestWarehouseId i:nil=""true""/>
                        <b:Id>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Id>
                        <b:SellStatusId>{RandomGenerator.StringMaker.GetNumeric(1)}</b:SellStatusId>
                        <b:SellTRDId>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellTRDId>
                        <b:SellTRDServices xmlns:c=""http://schemas.datacontract.org/2004/07/InternalTradePrototypes.Models.ViewModels.TRD""/>
                        <b:SellType>{RandomGenerator.StringMaker.GetNumeric(1)}</b:SellType>

                        <b:SellerBankID>{RandomGenerator.StringMaker.Get()}</b:SellerBankID>
                        <b:SellerBankName>{RandomGenerator.StringMaker.Get()}</b:SellerBankName>
                        <b:SellerIBANNumber>{RandomGenerator.StringMaker.Get()}</b:SellerIBANNumber>

                        <b:SellerIdentity>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellerIdentity>
                        <b:SellerName>{RandomGenerator.StringMaker.Get()}</b:SellerName>
                        <b:SourcePostalCode>{RandomGenerator.StringMaker.GetNumeric(10)}</b:SourcePostalCode>
                        <b:SourceWarehouseId>{RandomGenerator.StringMaker.GetGuid()}</b:SourceWarehouseId>
                        <b:UserSellDateTime_Miladi>{RandomGenerator.StringMaker.GetDateTimeNow("s")}</b:UserSellDateTime_Miladi>
                        <b:UserSellDateTime_Shamsi>{RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd")}</b:UserSellDateTime_Shamsi>
                        <b:sell_Stuff_BusinessDetailsmodel>
                            <b:Sell_Stuff_BusinessDetailsmodel>
                                <b:Discount>{RandomGenerator.StringMaker.GetNumeric(1)}</b:Discount>
                                <b:DocNumber i:nil=""true""/>
                                <b:HSCode>{RandomGenerator.StringMaker.GetNumeric(5)}</b:HSCode>
                                <b:MeasurementUnit_ID>{RandomGenerator.StringMaker.GetNumeric(1)}</b:MeasurementUnit_ID>
                                <b:MeasurementUnit_Title>{RandomGenerator.StringMaker.Get()}</b:MeasurementUnit_Title>
                                <b:Price>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Price>
                                <b:Production_Type>{RandomGenerator.StringMaker.Get()}</b:Production_Type>
                                <b:SellDetail_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellDetail_ID>
                                <b:SellTRDId>{RandomGenerator.StringMaker.GetNumeric(5)}</b:SellTRDId>
                                <b:StuffClass_ID>{RandomGenerator.StringMaker.GetNumeric(5)}</b:StuffClass_ID>
                                <b:StuffClass_Title>{RandomGenerator.StringMaker.Get()}</b:StuffClass_Title>
                                <b:StuffGroup_ID>{RandomGenerator.StringMaker.GetNumeric(2)}</b:StuffGroup_ID>
                                <b:StuffGroup_Title>{RandomGenerator.StringMaker.Get()}</b:StuffGroup_Title>
                                <b:Stuff_Code>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Code>
                                <b:Stuff_Count>{RandomGenerator.StringMaker.GetNumeric(5)}</b:Stuff_Count>
                                <b:Stuff_Title>{RandomGenerator.StringMaker.Get()}</b:Stuff_Title>
                                <b:Stuff_TotalWeight>{RandomGenerator.StringMaker.GetNumeric(2)}</b:Stuff_TotalWeight>
                                <b:Stuff_UnitWeight i:nil=""true""/>
                                <b:VAT>{RandomGenerator.StringMaker.GetNumeric(1)}</b:VAT>
                                <b:Stuff_ISIC>{RandomGenerator.StringMaker.Get()}</b:Stuff_ISIC>
                            </b:Sell_Stuff_BusinessDetailsmodel>                                                                       
                        </b:sell_Stuff_BusinessDetailsmodel>
                    </b:GetSellDetails_BusinessResponse>
                </ObjList>
                <ResultCode xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">0</ResultCode>
                <ResultMessage xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">عملیات با موفقیت انجام شد</ResultMessage>
                <TotalCount xmlns=""http://schemas.datacontract.org/2004/07/InternalTradeServices.Results"">1</TotalCount>
            </GetSellDetails_Business_SIResult>
        </GetSellDetails_Business_SIResponse>
    </s:Body>
</s:Envelope>";
        }

        #endregion
    }
}
