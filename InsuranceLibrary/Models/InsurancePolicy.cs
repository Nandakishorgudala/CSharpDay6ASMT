using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InsuranceLibrary.Models
{
    public class InsurancePolicy
    {
        public int PolicyId { get; set; }
        public string PolicyHolderName { get; set; } = string.Empty;
        public string PolicyType {  get; set; } = string.Empty;

        public decimal PremiumAmount { get; set; }  

        public int PolicyTerm {  get; set; }    
        public bool IsActive { get; set; }

        public InsurancePolicy() { }

        public InsurancePolicy(int policyId, string policyHolderName, string policyType, decimal premiumAmount, int policyTerm, bool isActive)
        {
            PolicyId = policyId;
            PolicyHolderName = policyHolderName;
            PolicyType = policyType;
            PremiumAmount = premiumAmount;
            PolicyTerm = policyTerm;
            IsActive = isActive;
        }

        public override string ToString()
        {
            return $"ID={PolicyId}, Holder={PolicyHolderName}, Type={PolicyType}, Premium={PremiumAmount},Term={PolicyTerm}y, Active={IsActive}";
        }


    }
}
