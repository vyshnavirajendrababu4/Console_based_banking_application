using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

//Author: Vyshnavi Rajendrababu - S4106346
namespace McbaBankingApplication.Models
{
    // Account class created according to the json structure.
    public class Account
    {
        public int AccountNumber { get; set; }
        public string AccountType { get; set; }
        public decimal Balance { get; set; }
        public List<Transaction> Transactions { get; set; }
        public int CustomerID { get; set; }

    }
}
