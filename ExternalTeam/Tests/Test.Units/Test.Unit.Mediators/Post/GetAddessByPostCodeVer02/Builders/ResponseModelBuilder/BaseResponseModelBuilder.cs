using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Post.GetAddessByPostCodeVer02.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public static ResponseTest SuccessResponse { get; }
        public static ResponseTest FailedResponse { get; }
        public static ResponseTest TwoSuccessOneFailedResponse { get; }
        public static ResponseTest TwoSuccessResponse { get; }
        public static ResponseTest OneSuccessOneFailedResponse { get; }

        static BaseResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessResponseModel();
            FailedResponse = BuildFailedResponseModel();
            TwoSuccessOneFailedResponse = BuildTwoSuccessOneFailedResponseModel();
            TwoSuccessResponse = BuildTwoSuccessResponseModel();
            OneSuccessOneFailedResponse = BuildOneSuccessOneFailedResponseModel();
        }

        private static ResponseTest BuildSuccessResponseModel()
        {
            return new ResponseTest()
            {
                ResCode = 0,
                ResMsg = RandomGenerator.StringMaker.Get(),
                Data = new List<object>()
                {
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    }
                }
            };
        }

        private static ResponseTest BuildFailedResponseModel()
        {
            return new ResponseTest()
            {
                ResCode = 12,
                ResMsg = RandomGenerator.StringMaker.Get(),
                Data = new List<object>()
                {
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = false,
                        Result = (object)null,
                        Errors = new List<object>
                        {
                            new
                            {
                                ErrorCode= RandomGenerator.IntegerMaker.Get(),
                                ErrorMessage = RandomGenerator.StringMaker.Get()
                            }
                        }
                    }
                }
            };
        }

        private static ResponseTest BuildTwoSuccessOneFailedResponseModel()
        {
            return new ResponseTest()
            {
                ResCode = 0,
                ResMsg = RandomGenerator.StringMaker.Get(),
                Data = new List<object>()
                {
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    },
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    },
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = false,
                        Result = (object)null,
                        Errors = new List<object>
                        {
                            new
                            {
                                ErrorCode= RandomGenerator.IntegerMaker.Get(),
                                ErrorMessage = RandomGenerator.StringMaker.Get()
                            }
                        }
                    }
                }
            };
        }

        private static ResponseTest BuildTwoSuccessResponseModel()
        {
            return new ResponseTest()
            {
                ResCode = 0,
                ResMsg = RandomGenerator.StringMaker.Get(),
                Data = new List<object>()
                {
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    },
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    }                   
                }
            };
        }

        private static ResponseTest BuildOneSuccessOneFailedResponseModel()
        {
            return new ResponseTest()
            {
                ResCode = 0,
                ResMsg = RandomGenerator.StringMaker.Get(),
                Data = new List<object>()
                {
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = true,
                        Result = new
                        {
                            TraceID = RandomGenerator.IntegerMaker.Get(),
                            ErrorCode = RandomGenerator.IntegerMaker.Get(),
                            Province = RandomGenerator.StringMaker.Get(),
                            TownShip = RandomGenerator.StringMaker.Get(),
                            Zone = RandomGenerator.StringMaker.Get(),
                            Village = RandomGenerator.StringMaker.Get(),
                            LocalityType = RandomGenerator.StringMaker.Get(),
                            LocalityName = RandomGenerator.StringMaker.Get(),
                            LocalityCode = RandomGenerator.IntegerMaker.Get(),
                            SubLocality = RandomGenerator.StringMaker.Get(),
                            Street = RandomGenerator.StringMaker.Get(),
                            Street2 = RandomGenerator.StringMaker.Get(),
                            HouseNumber = RandomGenerator.DoubleMaker.Get(),
                            Floor = RandomGenerator.StringMaker.Get(),
                            SideFloor = RandomGenerator.StringMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            PostCode = RandomGenerator.StringMaker.Get()
                        },
                        Errors = (object)null
                    },
                    new
                    {
                        ClientRowID = RandomGenerator.IntegerMaker.Get(),
                        Postcode = RandomGenerator.StringMaker.GetNumeric(5),
                        Succ = false,
                        Result = (object)null,
                        Errors = new List<object>
                        {
                            new
                            {
                                ErrorCode= RandomGenerator.IntegerMaker.Get(),
                                ErrorMessage = RandomGenerator.StringMaker.Get()
                            }
                        }
                    }
                }
            };
        }
    }
}
