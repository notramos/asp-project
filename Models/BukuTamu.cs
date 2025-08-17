using System.ComponentModel.DataAnnotations;

namespace BukuTamu.Models
{
    public class BukuTamuEntry
    {
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Pesan { get; set; }
    }
}
