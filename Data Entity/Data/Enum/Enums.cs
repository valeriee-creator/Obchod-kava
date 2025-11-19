using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.Data.Enum
{
    public class Enums
    {

        public enum Dostupnost
        {
            [Description("Dostupné")]
            Dostupna = 0,


            [Description("Nedostupne")]
            Nedostupne = 1
        }

        public enum StavObjednavky
        {
            [Description("Zakoupeno")]
            Zakoupeno = 0,

            [Description("Rezervováno")]
            Rezervovano = 1




        }
    }
}
