using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GroceryApp
{
    [Table("UsersT")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public int CategoryId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Address { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }
    }
}