using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Shared.Resources;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Simata.MyPromissoryInquery.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public static ResultData CreateSuccessResult(Response response)
        {
            return new ResultData
            {
                SaftehInfoList = response.Info.Select(c => new SaftehInfo
                {
                    Role = c.Role,
                    PromissoryId = c.PromissoryId,
                    IssuerType = c.IssuerType,
                    IssuerNN = c.IssuerNN,
                    IssuerSanaCode = c.IssuerSanaCode,
                    IssuerCellphone = c.IssuerCellphone,
                    IssuerFullName = c.IssuerFullName,
                    IssuerAccountNumber = c.IssuerAccountNumber,
                    IssuerAddress = c.IssuerAddress,
                    RecipientType = c.RecipientType,
                    RecipientNN = c.RecipientNN,
                    RecipientSanaCode = c.RecipientSanaCode,
                    RecipientCellphone = c.RecipientCellphone,
                    RecipientFullName = c.RecipientFullName,
                    RecipientAddress = c.RecipientAddress,
                    Amount = c.Amount,
                    DueDate = c.DueDate,
                    Description = c.Description,
                    PaymentId = c.PaymentId,
                    CreationDate = c.CreationDate,
                    CreationTime = c.CreationTime,
                    State = c.State,
                    Guarantors = c.Guarantors.Select(c => new GuarantorResult
                    {
                        GuaranteeType = c.GuaranteeType,
                        GuaranteeNN = c.GuaranteeNN,
                        GuaranteeSanaCode = c.GuaranteeSanaCode,
                        GuaranteeCellphone = c.GuaranteeCellphone,
                        GuaranteeFullName = c.GuaranteeFullName,
                        GuaranteeAccountNumber = c.GuaranteeAccountNumber,
                        GuaranteeAddress = c.GuaranteeAddress,
                        NationalNumber = c.NationalNumber,
                        Description = c.Description,
                        CreationDate = c.CreationDate,
                        CreationTime = c.CreationTime
                    }).ToList(),
                    Endorsements = c.Endorsements.Select(c => new EndorsementResult
                    {
                        IssuerType = c.IssuerType,
                        IssuerNN = c.IssuerNN,
                        IssuerSanaCode = c.IssuerSanaCode,
                        IssuerCellphone = c.IssuerCellphone,
                        IssuerFullName = c.IssuerFullName,
                        IssuerAccountNumber = c.IssuerAccountNumber,
                        IssuerAddress = c.IssuerAddress,
                        RecipientType = c.RecipientType,
                        RecipientNN = c.RecipientNN,
                        RecipientSanaCode = c.RecipientSanaCode,
                        RecipientCellphone = c.RecipientCellphone,
                        RecipientFullName = c.RecipientFullName,
                        RecipientAddress = c.RecipientAddress,
                        Description = c.Description,
                        CreationDate = c.CreationDate,
                        CreationTime = c.CreationTime
                    }).ToList()
                }).ToList()
            };
        }
    }
}
