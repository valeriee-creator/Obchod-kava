using Data_Entity.Data;
using DataEntity.Data.Base;
using DataEntity.Data.Enum;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data
{
    [AddINotifyPropertyChangedInterface()]
    [Table("Zákazník")]
    public class Zakaznici : BaseModel
    {

        [Key]
        public int ZakaznikID { get; set; }

        [Required(ErrorMessage = "Jméno zákazníka je povinné pole")]
        [StringLength(150, ErrorMessage = "Maximální délka je 150")]
        public string Jmeno { get; set; } = string.Empty;

        [Required(ErrorMessage = "Příjmení zákazníka je povinné pole")]
        [StringLength(150, ErrorMessage = "Maximální délka je 150")]
        public string Prijmeni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bydliště zákazníka je povinné pole")]
        [StringLength(300, ErrorMessage = "Maximální délka je 300")]
        public string? Bydliste { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email zákazníka je povinné pole")]
        [StringLength(150, ErrorMessage = "Maximální délka je 150")]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zákazníka je povinné pole")]
        [StringLength(20, ErrorMessage = "Maximální délka je 20")]
        public string? Telefon { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime Datum { get; set; } = DateTime.Now;

        public string? Komentar { get; set; }

        [InverseProperty(nameof(SeznamObjednavek.Zakaznik))]
        public virtual SeznamObjednavek? SeznamObjednavek { get; set; }

    }
}
