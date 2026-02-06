using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        private static InputMetaQuery MetaQuery => new InputMetaQuery { Field = "qr_code" };

        private static InputMetaQuery MetaQueryHas => new InputMetaQuery { Field = "qr_code", Has = "111" };

        private static InputMetaQuery MetaQueryIs => new InputMetaQuery { Field = "qr_code", Is = "111" };

        private static InputMetaQuery MetaQueryAndIs => new InputMetaQuery { Field = "qr_code", Has = "111", And = InnerMetaQueryIs };

        private static InputMetaQuery MetaQueryOrHas => new InputMetaQuery { Field = "qr_code", Has = "111", Or = InnerMetaQueryHas };

        private static InputMetaQuery MetaQueryAndOr => new InputMetaQuery { Field = "qr_code", Has = "111", And = InnerMetaQueryHasIs, Or = InnerMetaQueryHasIs };

        private static List<InputInnerMetaQuery> InnerMetaQueryIs => new List<InputInnerMetaQuery> { new InputInnerMetaQuery { Field = "qr_code", Is = "222" }, new InputInnerMetaQuery { Field = "qr_code", Is = "444" } };

        private static List<InputInnerMetaQuery> InnerMetaQueryHas => new List<InputInnerMetaQuery> { new InputInnerMetaQuery { Field = "qr_code", Has = "222" }, new InputInnerMetaQuery { Field = "qr_code", Has = "444" } };

        private static List<InputInnerMetaQuery> InnerMetaQueryHasIs => new List<InputInnerMetaQuery> { new InputInnerMetaQuery { Field = "qr_code", Has = "222" }, new InputInnerMetaQuery { Field = "qr_code", Is = "444" } };

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel(MetaQueryAndOr);
        }

        public static TheoryData<InputTest> MetaQueryValidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQuery).ToJson(), new [] { MetaQuery.ToJson() }),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQueryHas).ToJson(), new [] { MetaQueryHas.ToJson() }),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQueryIs).ToJson(), new [] { MetaQueryIs.ToJson() }),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQueryAndIs).ToJson(), new [] { MetaQueryAndIs.ToJson() }),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQueryOrHas).ToJson(), new [] { MetaQueryOrHas.ToJson() }),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidMetaQueryModel(MetaQueryAndOr).ToJson(), new [] { MetaQueryAndOr.ToJson() })
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel(InputMetaQuery metaQuery)
        {
            return new InputRequest()
            {
                BranchId = RandomGenerator.LongMaker.Get(),
                BranchName = RandomGenerator.StringMaker.Get(),
                FormType = RandomGenerator.StringMaker.Get(),
                FromDate = RandomGenerator.LongMaker.Get(),
                ToDate = RandomGenerator.LongMaker.Get(),
                Size = RandomGenerator.IntegerMaker.Get(),
                Start = RandomGenerator.IntegerMaker.Get(),
                MetaQuery = metaQuery,
                Token = RandomGenerator.StringMaker.Get()
            };
        }

        public static InputRequest BuildValidTokenLessModel()
        {
            var inputRequest = BuildValidModel(MetaQueryAndOr);
            inputRequest.Token = string.Empty;
            return inputRequest;
        }

        private static InputRequest BuildValidMetaQueryModel(InputMetaQuery metaQuery)
        {
            ValidModel.MetaQuery = metaQuery;

            return ValidModel;
        }
    }
}