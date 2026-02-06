
using MySqlX.XDevAPI.Common;

namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class DataObjectResponse
    {
        public string ImagePath { get; set; }
        
        public string CardType { get; set; }
        
        public FaceResponse Face { get; set; }
        
        public NationalCodeResponse NationalCode { get; set; }
        
        public NameResponse Name { get; set; }
        
        public FamilyNameResponse FamilyName { get; set; }
        
        public BirthdayResponse Birthday { get; set; }
        
        public FatherNameResponse FatherName { get; set; }
        
        public ExpirationDateResponse ExpirationDate { get; set; }
        
        public string Checksum { get; set; }
        
        public string Base64 { get; set; }
    }

    public class DataObjectResult
    {
        public string ImagePath { get; set; }

        public string CardType { get; set; }

        public FaceResult Face { get; set; }

        public NationalCodeResult NationalCode { get; set; }

        public NameResult Name { get; set; }

        public FamilyNameResult FamilyName { get; set; }

        public BirthdayResult Birthday { get; set; }

        public FatherNameResult FatherName { get; set; }

        public ExpirationDateResult ExpirationDate { get; set; }

        public string Checksum { get; set; }

        public string Base64 { get; set; }

        public static DataObjectResult Set(DataObjectResponse model)
        {
            if(model is null) return null;

            return new DataObjectResult
            {
                Base64= model.Base64,
                Birthday= BirthdayResult.Set(model.Birthday),
                CardType= model.CardType,
                Checksum= model.Checksum,
                ExpirationDate= ExpirationDateResult.Set(model.ExpirationDate),
                Face= FaceResult.Set(model.Face),
                FamilyName= FamilyNameResult.Set(model.FamilyName),
                FatherName= FatherNameResult.Set(model.FatherName),
                ImagePath= model.ImagePath,
                Name= NameResult.Set(model.Name),
                NationalCode= NationalCodeResult.Set(model.NationalCode)
            };
        }
    }
}
