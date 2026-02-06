using System;
using System.Collections.Generic;
using InsuranceLibrary.Models;
using InsuranceLibrary.Services;


namespace InsuranceSolution
{
    internal class Program

    {

        static PolicyService service = new PolicyService();
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            service.SeedSampleData();

            while(true)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine(" Insurance Management System");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Add Policy");
                Console.WriteLine("2. View All Policies");
                Console.WriteLine("3. Search Policy by ID");
                Console.WriteLine("4. Update Policy");
                Console.WriteLine("5. Delete Policy");
                Console.WriteLine("6. Deactivate Policy (Optional)");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                int choice = ReadInt();
                Console.WriteLine();

                switch(choice)
                {
                    case 1:AddPolicy();
                        break;
                    case 2:ViewPolicies();
                        break;
                    case 3:
                        SearchPolicy();
                        break;
                    case 4:UpdatePolicy();
                        break;
                    case 5:DeletePolicy();
                        break;
                    case 6:DeactivatePolicy();
                        break;
                    case 0: Console.WriteLine("Exiting.. Bye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }

        }

        static void AddPolicy()
        {
            Console.WriteLine("=== Add Policy===");
            Console.WriteLine("Policy Id (int):");
            int id = ReadInt();

            Console.WriteLine("Policy Header Name: ");
            string holder = Console.ReadLine()??"";
            holder = holder.Trim();

            Console.WriteLine("Policy Type (Health/Life/Vehicle): ");
            string type = Console.ReadLine() ?? "";
            type = type.Trim();

            Console.WriteLine("Policy Amount(decimal): ");

            decimal premium = ReadDecimal();

            Console.WriteLine("Policy Term (years int): ");
            int term = ReadInt();

            Console.WriteLine("Is Active? (true/false): ");
            bool isActive = ReadBool();

            InsurancePolicy p = new InsuranceLibrary.Models.InsurancePolicy(id,holder,type,premium,term,isActive);

            bool added = service.AddPolicy(p);

            if (!added)
                Console.WriteLine($"PolicyId{id} already exists. Not added.");
            else
                Console.WriteLine("Policy added successfully.");
        }


        static void ViewPolicies()
        {
            Console.WriteLine("=== All Policies ===");
            List<InsurancePolicy> policies = service.GetAllPolicies();

            if (policies.Count == 0)
            {
                Console.WriteLine("No policies found.");
                return;
            }

            PrintTable(policies);
        }

        static void SearchPolicy()
        {
            Console.WriteLine("=== Search Policy by ID ===");
            Console.Write("Enter Policy ID: ");
            int id = ReadInt();

            InsurancePolicy? p = service.GetPolicyById(id);
            if (p == null)
            {
                Console.WriteLine("Policy not found.");
                return;
            }

            // show as one-row table
            PrintTable(new List<InsurancePolicy> { p });
        }

        static void UpdatePolicy()
        {
            Console.WriteLine("=== Update Policy ===");
            Console.Write("Enter Policy ID to update: ");
            int id = ReadInt();

            Console.Write("Enter New Premium Amount: ");
            decimal newPremium = ReadDecimal();

            Console.Write("Enter New Policy Term (years): ");
            int newTerm = ReadInt();

            bool updated = service.UpdatePolicy(id, newPremium, newTerm);
            Console.WriteLine(updated ? "Policy updated successfully." : "Policy not found. Update failed.");
        }


        static void DeletePolicy()
        {
            Console.WriteLine("=== Delete Policy ===");
            Console.Write("Enter Policy ID to delete: ");
            int id = ReadInt();

            bool deleted = service.DeletePolicy(id);
            Console.WriteLine(deleted ? "Policy deleted successfully." : "Policy not found. Delete failed.");
        }


        static void DeactivatePolicy()
        {
            Console.WriteLine("=== Deactivate Policy (Optional) ===");
            Console.Write("Enter Policy ID to deactivate: ");
            int id = ReadInt();

            bool ok = service.DeactivatePolicy(id);
            Console.WriteLine(ok ? "Policy deactivated successfully." : "Policy not found. Deactivate failed.");
        }

        // ------------------ Helpers (TryParse style) ------------------


        static int ReadInt()
        {
            while (true)
            {
                string? s = Console.ReadLine();
                if (int.TryParse(s, out int val))
                    return val;

                Console.Write("Invalid integer. Try again: ");
            }
        }


        static decimal ReadDecimal()
        {
            while (true)
            {
                string? s = Console.ReadLine();
                if (decimal.TryParse(s, out decimal val))
                    return val;

                Console.Write("Invalid decimal. Try again: ");
            }
        }

        static bool ReadBool()
        {
            while (true)
            {
                string? s = Console.ReadLine();
                if (bool.TryParse(s, out bool val))
                    return val;

                Console.Write("Invalid boolean (true/false). Try again: ");
            }
        }

        static void PrintTable(List<InsurancePolicy> policies)
        {
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine($"{"ID",-6} {"Holder",-18} {"Type",-10} {"Premium",-12} {"Term",-6} {"Active",-6}");
            Console.WriteLine("--------------------------------------------------------------------------------");

            
            for(int i=0;i<policies.Count;i++)
            {
                InsurancePolicy p = policies[i];
                Console.WriteLine($"{p.PolicyId,-6} {TrimTo(p.PolicyHolderName,18),-18} {TrimTo(p.PolicyType,10),-10} {p.PremiumAmount,-12} {p.PolicyTerm,-6} {p.IsActive,-6}");
            }

            Console.WriteLine("--------------------------------------------------------------------------------");

        }

        static string TrimTo(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s=s.Trim();
            return s.Length <=max ? s: s.Substring(0,max-3) + "...";
        }
    }
}
