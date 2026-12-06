using System;
using System.Collections.Generic;
using System.Text;
using EF_Core_03.Context;
using EF_Core_03.Enums;
using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace EF_Core_03
{
    


    public class BankApp
    {
        private readonly BankContext _context;

        public BankApp(BankContext context) => _context = context;

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                PrintMenu();

                var choice = Console.ReadLine()?.Trim();
                if (choice == "0") break;

                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddCustomer(); break;
                        case "2": OpenAccount(); break;
                        case "3": UpdateAccountStatus(); break;
                        case "4": RemoveAccountFromCustomer(); break;
                        case "5": ListCustomers(); break;
                        default: Input.Error("Invalid choice. Please enter a number from the menu."); break;
                    }
                }
                catch (DbUpdateException ex)
                {
                    Input.Error("Database error: " + (ex.InnerException?.Message ?? ex.Message));
                }
                catch (Exception ex)
                {
                    Input.Error("Unexpected error: " + ex.Message);
                }
                finally
                {
                    // لو عملية فشلت ما نسيبش كيانات معلّقة في الـ Tracker تبوظ العملية اللي بعدها
                    _context.ChangeTracker.Clear();
                }

                Input.Pause();
            }

            _context.Database.CloseConnection();
            Console.WriteLine("Connection closed. Goodbye!");
        }

        private static void PrintMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   National Bank - Management");
            Console.WriteLine("========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("----------------------------------------");
            Console.Write("  Enter choice: ");
        }

        // 1) Add a new Customer
        private void AddCustomer()
        {
            const int w = Input.FormWidth;

            Console.WriteLine("--- Add New Customer ---");

            var fullName = Input.ReadText("Full Name", 150, w);

            string nationalId;
            while (true)
            {
                nationalId = Input.ReadDigits("National ID", 10, 14, w);
                if (!_context.Customers.Any(c => c.NationalId == nationalId)) break;

                Input.Error("A customer with this National ID already exists.");
            }

            var dateOfBirth = Input.ReadPastDate("Date of Birth", w);
            var email = Input.ReadEmail("Email", 200, w);
            var phone = Input.ReadPhone("Phone", w);
            var address = Input.ReadText("Address", 250, w);
            var customerType = Input.ReadEnum<CustomerType>("Customer Type");

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();

            Console.WriteLine();
            Input.Success($"Customer created successfully. CustomerId = {customer.Id}");
        }

        // 2) Open a new Account for a Customer
        private void OpenAccount()
        {
            Console.WriteLine("--- Open New Account ---");

            var accountNumber = Input.ReadCode("Account Number", 20).ToUpperInvariant();
            var accountType = Input.ReadEnum<AccountType>("Account Type");
            var branchCode = Input.ReadCode("Branch Code", 10).ToUpperInvariant();
            var customerId = Input.ReadInt("Customer Id");
            var role = Input.ReadEnum<OwnershipType>("Ownership Role");

            Input.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

            if (!_context.Branches.Any(b => b.Code == branchCode))
            {
                Input.Error($"Branch '{branchCode}' does not exist.");
                return;
            }

            if (!_context.Customers.Any(c => c.Id == customerId))
            {
                Input.Error($"Customer #{customerId} does not exist.");
                return;
            }

            var account = _context.Accounts
                .Include(a => a.CustomerAccounts)
                .FirstOrDefault(a => a.AccountNumber == accountNumber);

            if (account is null)
            {
                // حساب جديد: أول مالك لازم يكون Primary
                if (role != OwnershipType.Primary)
                {
                    Input.Error("The first owner of a new account must be Primary.");
                    return;
                }

                _context.Accounts.Add(new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    BranchCode = branchCode,
                    OpeningDate = DateTime.Today,
                    CurrentBalance = 0
                });
            }
            else
            {
                // حساب موجود: بنضيف مالك تاني (حساب مشترك)
                if (account.BranchCode != branchCode || account.AccountType != accountType)
                {
                    Input.Error($"Account '{accountNumber}' already exists as {account.AccountType} in branch '{account.BranchCode}'.");
                    return;
                }

                if (account.CustomerAccounts.Any(ca => ca.CustomerId == customerId))
                {
                    Input.Error($"Customer #{customerId} is already linked to this account.");
                    return;
                }

                if (role == OwnershipType.Primary
                    && account.CustomerAccounts.Any(ca => ca.OwnershipType == OwnershipType.Primary))
                {
                    Input.Error("This account already has a Primary owner.");
                    return;
                }
            }

            _context.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            });

            _context.SaveChanges();

            Input.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
        }

        // 3) Update Account Status
        private void UpdateAccountStatus()
        {
            Console.WriteLine("--- Update Account Status ---");

            var accountNumber = Input.ReadCode("Account Number", 20).ToUpperInvariant();
            var customerId = Input.ReadInt("Customer Id");
            var newStatus = Input.ReadEnum<AccountStatus>("New Status");

            var link = _context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link is null)
            {
                Input.Error($"Customer #{customerId} does not own account '{accountNumber}'.");
                return;
            }

            link.AccountStatus = newStatus;
            _context.SaveChanges();

            Input.Success($"Status updated to {newStatus}.");
        }

        // 4) Remove an Account from a Customer
        private void RemoveAccountFromCustomer()
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            var accountNumber = Input.ReadCode("Account Number", 20).ToUpperInvariant();
            var customerId = Input.ReadInt("Customer Id");

            var link = _context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link is null)
            {
                Input.Error($"Customer #{customerId} does not own account '{accountNumber}'.");
                return;
            }

            var isLastOwner = !_context.CustomerAccounts
                .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);

            _context.CustomerAccounts.Remove(link);

            if (isLastOwner)
            {
                var account = _context.Accounts.Find(accountNumber);
                if (account is not null)
                    _context.Accounts.Remove(account);
            }

            _context.SaveChanges();

            Console.WriteLine();
            Input.Success("  Ownership link deleted.");

            if (isLastOwner)
                Input.Info($"     That was the last owner – account '{accountNumber}' was also removed.");
        }

        // 5) List all Customers (with accounts) - Eager Loading
        private void ListCustomers()
        {
            var customers = _context.Customers
                .AsNoTracking()
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .OrderBy(c => c.Id)
                .ToList();

            Console.WriteLine("--- All Customers ---");
            Console.WriteLine();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var customer in customers)
            {
                Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("     (no accounts)");
                    continue;
                }

                foreach (var ca in customer.CustomerAccounts)
                {
                    var a = ca.Account;
                    var balance = a.CurrentBalance.ToString("N2", CultureInfo.InvariantCulture);

                    Console.WriteLine(
                        $"     {a.AccountNumber,-9}  {a.AccountType,-9} Balance: {balance,11}   " +
                        $"{ca.OwnershipType,-8} {ca.AccountStatus,-7} @ {a.Branch.Name}");
                }
            }
        }
    }
}
