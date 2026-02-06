using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using InsuranceLibrary.Models;
namespace InsuranceLibrary.Services
{
    public class PolicyService
    {
        private readonly List<InsurancePolicy> _policies = new List<InsurancePolicy> ();

        public void SeedSampleData()
        {
            if(_policies.Count>0)
            {
                return;
            }

            _policies.Add(new InsurancePolicy(101, "Nanda", "Health", 12000m, 2, true));

            _policies.Add(new InsurancePolicy(101, "kishor", "Vehicle", 800m, 1, true));
            _policies.Add(new InsurancePolicy(101, "Gudala", "Life", 15000m, 5, false));
        }

        public bool AddPolicy(InsurancePolicy policy)
        {
            if (GetPolicyById(policy.PolicyId) != null) return false;

            _policies.Add(policy);
            return true;
        }



        public List<InsurancePolicy>GetAllPolicies()
        {
            return new List<InsurancePolicy>(_policies);
        }

        public InsurancePolicy? GetPolicyById(int id)
        {
            for(int i = 0; i < _policies.Count; i++)
            {
                if (_policies[i].PolicyId == id)
                    return _policies[i];
            }
            return null;
        }



        public bool UpdatePolicy(int id, decimal newPremium, int newTerm)
        {
            InsurancePolicy? policy = GetPolicyById(id);

            policy.PremiumAmount = newPremium;
            policy.PolicyTerm = newTerm;
            return true;
        }

        public bool DeletePolicy(int id)
        {
            for(int i = 0; i < _policies.Count; i++)
            {
                if (_policies[i].PolicyId == id)
                {
                    _policies.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public bool DeactivatePolicy(int id)
        {
            InsurancePolicy? policy = GetPolicyById(id);

           policy.IsActive = false;
            return true;

        }
    }
}
