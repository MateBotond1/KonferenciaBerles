using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    public class Teremberles
    {
        public string CegNev {  get; set; }
        public string TeremTipus {  get; set; }
        public int BereltOrak {  get; set; }
        public int ResztvevokSzama {  get; set; }
        public bool KaveSzunet {  get; set; }

        public Teremberles(string sor)
        {
            string[] darabol = sor.Split(";");
            CegNev= darabol[0];
            TeremTipus= darabol[1];
            BereltOrak=int.Parse(darabol[2]);
            ResztvevokSzama= int.Parse(darabol[3]);
            KaveSzunet=bool.Parse(darabol[4]);
        }
        public double FizetendoOsszeg()
        {
            int oradij = 0;
            int kavedij = 0;
            double kedvezmeny = 1.0;
            if (TeremTipus == "KISTEREM") { oradij = 12000*BereltOrak; }
            else { oradij = 25000 * BereltOrak; }
            if (KaveSzunet == true) { kavedij = ResztvevokSzama * 1800; }
            if (BereltOrak >= 6) { kedvezmeny = 0.9; }
            return (oradij + kavedij) * kedvezmeny;
        }
        public override string ToString()
        {
            string kaveszunetes = "";
            if (KaveSzunet == true) { kaveszunetes = "Kávészünettel"; }
            else if (KaveSzunet == false) { kaveszunetes = "Kávészünet nélkül"; }
            return $"{CegNev} ({TeremTipus}): {BereltOrak} óra, {ResztvevokSzama} fő [{kaveszunetes}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
