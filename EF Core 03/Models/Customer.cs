using EF_Core_03.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public CustomerType CustomerType { get; set; }

        public List<CustomerAccount> CustomerAccounts { get; set; } = new();
    }
}
