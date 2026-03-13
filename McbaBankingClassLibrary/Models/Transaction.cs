using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Author: Vyshnavi Rajendrababu - S4106346
namespace McbaBankingApplication.Models
{
    // Transaction class created according to the json structure.
    public class Transaction
    {
        public int TransactionID { get; set; }
        public string TransactionType { get; set; }
        public int? DestinationAccountNumber { get; set; }
        public int AccountNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionTimeUtc { get; set; }
        public string Comment { get; set; }
        public string DisplayTime()
        {
            return TransactionTimeUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
        }

        public override string ToString()
        {
            return $"{DisplayTime()} | {TransactionType} | {Amount:C} | {Comment}";
        }
    }

}
