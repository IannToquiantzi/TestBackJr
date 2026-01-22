using System.ComponentModel.DataAnnotations;

namespace Nuxiba.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Login { get; set; }
    }
}