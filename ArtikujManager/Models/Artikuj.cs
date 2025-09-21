using System;
using System.ComponentModel.DataAnnotations;

namespace ArtikujManager.Models
{
    public class Artikuj
    {
        [Key]
        public string Barkod { get; set; } = string.Empty;

        [Required]
        public string Emertimi { get; set; } = string.Empty;

        [Required]
        public string Njesia { get; set; } = string.Empty;

        [Required]
        public DateTime DataSkadences { get; set; } = DateTime.Now.AddMonths(6);

        [Required]
        public decimal Cmimi { get; set; }

        [Required]
        public string Lloj { get; set; } = "I"; 

        [Required]
        public int KaTVSH { get; set; } 

        [Required]
        public string Tipi { get; set; } = "Ushqimore"; 

        public Artikuj()
        {
        }

        public Artikuj(string barkod, string emertimi, string njesia, DateTime dataSkadences, 
                      decimal cmimi, string lloj, int kaTVSH, string tipi)
        {
            Barkod = barkod;
            Emertimi = emertimi;
            Njesia = njesia;
            DataSkadences = dataSkadences;
            Cmimi = cmimi;
            Lloj = lloj;
            KaTVSH = kaTVSH;
            Tipi = tipi;
        }

        
        public bool IsValidLloj() => Lloj == "I" || Lloj == "V";
        public bool IsValidKaTVSH() => KaTVSH == 0 || KaTVSH == 1;
        public bool IsValidTipi() => Tipi == "Ushqimore" || Tipi == "Bulmet" || Tipi == "Pije" || Tipi == "Embelsire";
        public bool IsValidDataSkadences() => DataSkadences >= DateTime.Today;

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Barkod) &&
                   !string.IsNullOrWhiteSpace(Emertimi) &&
                   !string.IsNullOrWhiteSpace(Njesia) &&
                   Cmimi > 0 &&
                   IsValidLloj() &&
                   IsValidKaTVSH() &&
                   IsValidTipi() &&
                   IsValidDataSkadences();
        }

        public override string ToString()
        {
            return $"{Barkod} - {Emertimi}";
        }
    }
}