using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Author: Vyshnavi Rajendrababu - S4106346
namespace McbaBankingApplication.Models
{
    // Login class created according to the json structure.
    public class Login
    {
        public string CustomerID { get; set; }
        public string LoginID { get; set; }
        public string PasswordHash { get; set; }
    }
}
