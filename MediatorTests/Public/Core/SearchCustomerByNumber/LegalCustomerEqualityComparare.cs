using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Mediator.Core.SearchCustomerByNumber;

namespace MediatorTests.Public.Core.SearchCustomerByNumber
{
    public class LegalCustomerEqualityComparare// : IEqualityComparer<EsbSearchCustomerResultVO>
    {
        //public bool Equals([DisallowNull] EsbSearchCustomerResultVO first, [DisallowNull] EsbSearchCustomerResultVO second)
        //{
        //    if (first == null && second == null) return true;

        //    if (first == null && second != null) return false;

        //    if (first != null && second == null) return false;

        //    return first.rsCode == second.rsCode &&
        //           first.transactionCode == second.transactionCode &&
        //           first.responseTimeMillis == second.responseTimeMillis &&
        //           first.requestDateTime == second.requestDateTime &&
        //           first.responseDateTime == second.responseDateTime &&
        //           RealCustomerCompere(first.Customer, second.Customer);
        //}

        ////todo: check functionality
        //public int GetHashCode([DisallowNull] EsbSearchCustomerResultVO obj)
        //{
        //    return obj.ToString().ToLower().GetHashCode();
        //}

        //private bool RealCustomerCompere(Customer first, Customer second) 
        //{
        //    return first.address == second.address &&
        //            first.customerId == second.customerId &&
        //            first.shahab == second.shahab &&
        //            first.eparchyCode == second.eparchyCode &&
        //            first.provinceCode == second.provinceCode &&
        //            first.state == second.state &&
        //            first.registerNumber == second.registerNumber &&
        //            first.registerDate == second.registerDate &&
        //            first.postCode == second.postCode &&
        //            first.validateCustomer == second.validateCustomer &&
        //            first.cityName == second.cityName &&
        //            first.createBranchCode == second.createBranchCode &&
        //            first.nameDescPe == second.nameDescPe &&
        //            first.email == second.email &&
        //            first.createTime == second.createTime &&
        //            first.customerType == second.customerType &&
        //            first.createDate == second.createDate &&
        //            first.addressType == second.addressType &&
        //            first.cellphoneNumber == second.cellphoneNumber &&
        //            first.cellphoneNo == second.cellphoneNo &&
        //            first.approveType == second.approveType &&
        //            first.approveDate == second.approveDate &&
        //            first.cid == second.cid;
        //}

        
    }
}
