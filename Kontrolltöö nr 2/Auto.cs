using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrolltöö_nr_2
{
    public class  Auto
    {
        public string Mudel { get; set; }
        public double KutuseKulu { get; set; }
        public double PaagisOnKutust { get; set; }

        public Auto(string mudel, double kutuseKulu, double paagisOnKutust)
        {
            Mudel = mudel;
            KutuseKulu = kutuseKulu;
            PaagisOnKutust = paagisOnKutust;
        }

        public double ArvutaSoiduulatus()
        {
            return (PaagisOnKutust / KutuseKulu) * 100;
        }

    }
}
