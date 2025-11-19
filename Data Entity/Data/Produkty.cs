using DataEntity.Data.Base;
using DataEntity.Data.Enum;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface()]
    [Table("Produkt")]
    public class Produkty : BaseModel
    {

        [Key]
        public int ProduktId { get; set; }

        [Required(ErrorMessage = "Název produktu je povinné pole")]
        [StringLength(150, ErrorMessage = "Maximální délka je 150")]
        public string Nazev { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pocet na skladě je povinné pole")]
        [Range(0, int.MaxValue, ErrorMessage = "Počet na skladě musí být kladný")]
        public int PocetNaSklade { get; set; } = 0;

        [Required(ErrorMessage = "Množství na centrálním skladě je povinné pole")]
        [Range(0, int.MaxValue, ErrorMessage = "Množství na centrálním skladě musí být kladný")]
        public int PocetNaCentrSklade { get; set; } = 0;

        [Required(ErrorMessage = "Země půvo produktu je povinné pole")]
        [StringLength(150, ErrorMessage = "Maximální délka je 150")]
        public string ZemePuvodu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cena produktu bez DPH je povinné pole")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CenaBezDPH { get; set; } 

        [Required(ErrorMessage = "Cena produktu s DPH je povinné pole")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CenaSDPH { get; set; }

        public Enums.Dostupnost Dostupnost { get; set; } 

        [Column(TypeName = "date")]
        public DateTime Datum { get; set; } = DateTime.Now;

        public string? Komentar { get; set; }

 

        public void CalculateCenaSDPH(decimal dphPercent = 21m)
        {
            if (dphPercent < 0m) dphPercent = 0m;
            var multiplier = 1m + (dphPercent / 100m);
            var net = CenaBezDPH < 0m ? 0m : CenaBezDPH;
            CenaSDPH = decimal.Round(net * multiplier, 2, MidpointRounding.AwayFromZero);
        }

        public void SetCenaBezDPH(decimal net, decimal dphPercent = 21m)
        {
            CenaBezDPH = decimal.Round(net < 0m ? 0m : net, 2, MidpointRounding.AwayFromZero);
            CalculateCenaSDPH(dphPercent);
        }

        public string CenaBezDPHFormat() =>
            CenaBezDPH.ToString("C", CultureInfo.GetCultureInfo("cs-CZ"));

        public string CenaSDPHFormat() =>
            CenaSDPH.ToString("C", CultureInfo.GetCultureInfo("cs-CZ"));

    } 
}
