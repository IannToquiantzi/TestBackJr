using System.ComponentModel.DataAnnotations;

namespace Nuxiba.Api.Models
{
    public class Login
    {
        public int Id { get; set; }

        [Required]
        public int User_id { get; set; }

        public int Extension { get; set; }

        [Required]
        public int TipoMov { get; set; } // 1 = Login, 0 = Logout

        [Required]
        public DateTime Fecha { get; set; }
    }
}