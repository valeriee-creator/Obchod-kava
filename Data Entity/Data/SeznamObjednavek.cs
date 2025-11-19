using DataEntity.Data;
using DataEntity.Data.Base;
using DataEntity.Data.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Entity.Data
{
    [Index(nameof(ZakaznikID), IsUnique = true)]
    public class SeznamObjednavek : BaseModel
    {
        [Key]
        public int ObjednavkaId { get; set; }

        public int ZakaznikID { get; set; }

        [ForeignKey(nameof(ZakaznikID))]
        public virtual Zakaznici? Zakaznik { get; set; }

        public virtual ICollection<ObjednavkaPolozka> Polozky { get; set; } = new List<ObjednavkaPolozka>();
    }

    public class ObjednavkaPolozka : BaseModel
    {
        [Key]
        public int Id { get; set; }

        public int SeznamObjednavekId { get; set; }

        [ForeignKey(nameof(SeznamObjednavekId))]
        public virtual SeznamObjednavek? SeznamObjednavek { get; set; }

        public int ProduktId { get; set; }

        [ForeignKey(nameof(ProduktId))]
        public virtual Produkty? Produkt { get; set; }

        public Enums.StavObjednavky Stav { get; set; }

        public int Mnozstvi { get; set; } = 1;
    }
}
