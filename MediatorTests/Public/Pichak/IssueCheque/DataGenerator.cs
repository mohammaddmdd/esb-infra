using Mediator.Pichak.IssueCheque.Models;
using Xunit;
using System.Collections.Generic;
using SharedLibrary_Temp;

namespace MediatorTests.Public.Pichak.IssueCheque
{

    internal class DataGenerator
    {

        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>(),
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        Receivers=new List<Receiver>(),
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>(),
                        ToIban="IR660570020102000101116001",
                    },
                     new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>(),
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>(),
                        ToIban="IR660570020102000101116001",
                    },

                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>(),
                        ToIban="IR660570020102000101116001",
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}
                            }
                        },
                        Amount=1000000000020000000,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001",
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1} }
                        },
                        Amount=1000000000020,
                        BankCode="575",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001",
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}}
                        },
                        Amount=1000000000020,
                        BankCode="",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001",
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}}
                        },
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001",
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}}
                        },
                        Amount=1000000000020,
                        BankCode="575",
                        BranchCode="5702017555",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001"
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1} }
                        },
                        Amount=1000000000020,
                        BankCode="575",
                        BranchCode="5702017555",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSAAA",
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001"
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}
                            }
                        },
                        Amount=1000000000020,
                        BankCode="575",
                        BranchCode="5702017555",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSAAA",
                        SayadId="22010000010605245555555",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001"
                    },
                      new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>{ new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }},
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        Signers=new List<Signers>()
                        {
                            new Signers {LegalStamp=0, Signer = new Signer{Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}
                            }
                        },
                        Amount=1000000000020,
                        BankCode="575",
                        BranchCode="5702017555",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSAAA",
                        SayadId="",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        ToIban="IR660570020102000101116001"
                    },
                };

                return data;
            }
        }

        public static TheoryData<InputRequest> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>(){
                            new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }
                        },
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>()
                        {
                            new Signers
                        {
                            LegalStamp=0,
                            Signer = new Signer
                             {Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1}
                        }

                        },
                        ToIban="IR660570020102000101116001",
                    },

                    new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>(){
                            new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }
                        },
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="POSA",
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>()
                        {
                            new Signers
                        {
                            LegalStamp=0,
                            Signer = new Signer
                             {Name= "حسين دوست محمدي ",IdCode= "2991095652",ShahabId= "1000002991095656",IdType =1},
                            SignGrantor=new Signer
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }
                        }

                        },
                        ToIban="IR660570020102000101116001",
                    }
                };

                return data;
            }
        }

        public static TheoryData<InputRequest> InvalidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>
                {
                    new InputRequest
                    {
                        AccountOwners=new List<AccountOwner>(){
                            new AccountOwner
                            {
                                Name="علی شهابی",
                                ShahabId="2000010500004424",
                                IdCode="10500004421",
                                IdType=2,
                            }
                        },
                        Amount=1000000000020,
                        BankCode="57",
                        BranchCode="5702017",
                        ChequeMedia =1,
                        ChequeType =1,
                        Currency=1,
                        Description="توضیحات چک",
                        DueDate="13980725",
                        FromIban="IR520570020102000142136001",
                        Reason="",
                        Receivers=new List<Receiver>
                        {
                            new Receiver
                            {
                                Name="زمان احمدی",
                                ShahabId="1000005399896010",
                                IdCode="5399896011",
                                IdType=1
                            }
                        },
                        SayadId="2201000001060524",
                        SerialNo="0010203",
                        SeriesNo="1500",
                        Signers=new List<Signers>()
                        {
                            new Signers
                            {
                            LegalStamp=0,
                            Signer = new Signer()
                            {
                                Name= "حسين دوست محمدي ",
                                IdCode= "2991095652",
                                ShahabId= "1000002991095656",
                                IdType =1
                            }
                        }

                        },
                        ToIban="IR660570020102000101116001",
                    },
                };

                return data;
            }
        }
    }
}
