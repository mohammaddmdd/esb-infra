using Xunit;

namespace MediatorTests.Sepah.Edgham.Card.ChangeKosarPin1Card
{
    public class DataGenerator
    {
        public static TheoryData<string, string, string, string> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<string, string, string, string>
                {
                    {
                        "5058011230178862354", "BED6A74B5A778E35", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    },
                    {
                        "505801123", "BED6A74B5A778E35", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    },
                    {
                        "", "BED6A74B5A778E35", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    },
                    {
                        "5058011230178862", "", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    },
                    {
                        "5058011230178862", "BED6A74B5A778E35", "",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    },
                    {
                        "5058011230178862", "BED6A74B5A778E35", "48A125E813457EBB",
                        ""
                    },
                };
                return data;
            }
        }

        public static TheoryData<string, string, string, string> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<string, string, string, string>
                {
                    {
                        "5058011230178862", "BED6A74B5A778E35", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    }
                };
                return data;
            }
        }
        public static TheoryData<string, string, string, string> InvalidInFlowData
        {
            get
            {
                var data = new TheoryData<string, string, string, string>
                {
                    {
                        "5058011230178863", "BED6A74B5A778E35", "48A125E813457EBB",
                        "C5163-Ec4cd82c101be4349b21ecfb5e7ec1765-20210313100043174-3520"
                    }
                };
                return data;
            }
        }
    }
}