using System.ComponentModel.DataAnnotations;

namespace sinav_pazar.Models
{

    public class Kullanici
    {
        public int Kod { get; set; }
        [Key]
        public int Id { get; set; }
        public bool Durum { get; set; }
        [Required]
        [MaxLength(50)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [MaxLength(250)]
        public string SifreHash { get; set; } = string.Empty;
        [MaxLength(50)] public string? Ad { get; set; }
        [MaxLength(50)] public string? Soyad { get; set; }
        [MaxLength(15)] public string? Telefon { get; set; }
        [MaxLength(250)] public string? Adres { get; set; }
        [MaxLength(500)] public string? KisaBilgi { get; set; }
        public bool ikifaktor_aktifmi { get; set; }
    }

}
