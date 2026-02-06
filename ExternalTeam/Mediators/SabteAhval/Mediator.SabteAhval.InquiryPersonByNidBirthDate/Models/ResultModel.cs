using Mediator.SabteAhval.InquiryPersonByNidBirthDate.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }

    public class SuccessResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public BaseResultDataModel ResultData { get; set; }

        public object Exceptions { get; set; }

        public static IResult Set(Message modelMessage, Envelope model)
        {
            if (modelMessage == null)
                return null;

            return new SuccessResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultDataModel.Set(model?.Body?.getEstelam4Response?.@return),
                Exceptions = string.IsNullOrEmpty(model?.Body?.getEstelam4Response?.@return?.exceptionMessage) ? string.Empty : model?.Body?.getEstelam4Response?.@return?.exceptionMessage?.JsonDeserialize<ExceptionMessage>()?.Exceptions
            };
        }

        public static IResult SetTourism(Message modelMessage, Envelope model)
        {
            if (modelMessage == null)
                return null;

            return new SuccessResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                ResultData = ResultDataTourismModel.Set(model?.Body?.getEstelam4Response?.@return),
                Exceptions = string.IsNullOrEmpty(model?.Body?.getEstelam4Response?.@return?.exceptionMessage) ? string.Empty : model?.Body?.getEstelam4Response?.@return?.exceptionMessage?.JsonDeserialize<ExceptionMessage>()?.Exceptions
            };
        }

        public static IResult SetWithException(Message modelMessage, Envelope model, object exception)
        {
            if (modelMessage == null)
                return null;

            var res = new SuccessResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = true,
                ResultData = ResultDataModel.Set(model?.Body?.getEstelam4Response?.@return),
                Exceptions = exception
            };
            return res;
        }

        public static IResult SetTourismWithException(Message modelMessage, Envelope model, object exception)
        {
            if (modelMessage == null)
                return null;

            var res = new SuccessResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = true,
                ResultData = ResultDataTourismModel.Set(model?.Body?.getEstelam4Response?.@return),
                Exceptions = exception
            };
            return res;
        }
    }

    public class FailedResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public object Exceptions { get; set; }

        public static IResult Set(Message modelMessage)
        {
            if (modelMessage == null)
                return null;

            return new FailedResultModel
            {
                RsCode = modelMessage.RsCode,
                Message = modelMessage.FaMessage,
                IsSuccess = modelMessage.RsCode == 1,
                Exceptions = string.Empty
            };
        }
    }

    public class BaseResultDataModel
    {
        public long BirthDate { get; set; }
        public long BookNo { get; set; }
        public long BookRow { get; set; }
        public int DeathStatus { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public int Gender { get; set; }
        public string Name { get; set; }
        public long OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public long ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public int DeathDate { get; set; }
        public string Zipcode { get; set; }
        public string Zipcode_Desc { get; set; }
    }

    public class ResultDataModel : BaseResultDataModel
    {
        public string NationalId { get; set; }

        public static ResultDataModel Set(@return model)
        {
            if (model == null)
                return null;

            return new ResultDataModel
            {
                BirthDate = model.birthDate.ToSafeLong(),
                BookNo = model.bookNo.ToSafeLong(),
                BookRow = model.bookRow.ToSafeLong(),
                DeathStatus = model.deathStatus.ToSafeInt(),
                Family = model.family,
                FatherName = model.fatherName,
                Gender = model.gender.ToSafeInt(),
                Name = model.name,
                NationalId = model.nin,
                OfficeCode = model.officeCode.ToSafeLong(),
                OfficeName = model.officeName,
                ShenasnameNo = model.shenasnameNo.ToSafeLong(),
                ShenasnameSeri = model.shenasnameSeri,
                ShenasnameSerial = model.shenasnameSerial,
                DeathDate = model.deathDate.ToSafeInt(),
                Zipcode = model.zipcode,
                Zipcode_Desc = model.zipcode_Desc
            };
        }
    }

    public class ResultDataTourismModel : BaseResultDataModel
    {
        public long NationalId { get; set; }

        public static ResultDataTourismModel Set(@return model)
        {
            if (model == null)
                return null;

            return new ResultDataTourismModel
            {
                BirthDate = model.birthDate.ToSafeLong(),
                BookNo = model.bookNo.ToSafeLong(),
                BookRow = model.bookRow.ToSafeLong(),
                DeathStatus = model.deathStatus.ToSafeInt(),
                Family = model.family,
                FatherName = model.fatherName,
                Gender = model.gender.ToSafeInt(),
                Name = model.name,
                NationalId = model.nin.ToSafeLong(),
                OfficeCode = model.officeCode.ToSafeLong(),
                OfficeName = model.officeName,
                ShenasnameNo = model.shenasnameNo.ToSafeLong(),
                ShenasnameSeri = model.shenasnameSeri,
                ShenasnameSerial = model.shenasnameSerial,
                DeathDate = model.deathDate.ToSafeInt(),
                Zipcode = model.zipcode,
                Zipcode_Desc = model.zipcode_Desc
            };
        }
    }
}
