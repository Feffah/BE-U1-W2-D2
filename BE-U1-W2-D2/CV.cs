using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_U1_W2_D2
{
    public class CV
    {
        public CV() { }

        public InformazioniPersonali InformazioniPersonali { get; set; } = new InformazioniPersonali();

        public List<Studi> StudiEffettuati { get; set; }
        public List<Impiego> Impieghi { get; set; }


        
        }
    }

