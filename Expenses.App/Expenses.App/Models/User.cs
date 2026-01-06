using Expenses.App.Models.Base;

namespace Expenses.App.Models
{
    public class User : BaseEntity
    {
        public string Email { get; set; }
        public string Password { get; set; }

        public List<Transaction> Transactions { get; set; }
    
    }
}
// Add-Migration Added_UserId_Column 