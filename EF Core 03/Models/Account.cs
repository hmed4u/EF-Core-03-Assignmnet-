using EF_Core_03.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Models
{
    public class Account
    {
        public string AccountNumber { get; set; } = null!;
        public AccountType AccountType { get; set; }
        public decimal CurrentBalance { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; } = null!;
        public Branch Branch { get; set; } = null!;

        public List<CustomerAccount> CustomerAccounts { get; set; } = new();
        public List<Transaction> Transactions { get; set; } = new();
    }
}
