namespace Expenses.App.Models.Base
{
    public class BaseEntity
    {
        public int Id { get; set; }

        public DateTime createdAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
