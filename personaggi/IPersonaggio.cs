using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_HSR.personaggi
{
    internal interface IPersonaggio
    {
        // HP
        public abstract void AggiungiHP();
        public abstract void RimuoviHP();

        // ATK
        public abstract void AggiungiATK();
        public abstract void RimuoviATK();

        // DEF
        public abstract void AggiungiDEF();
        public abstract void RimuoviDEF();

        // SPD
        public abstract void AggiungiSPD();
        public abstract void RimuoviSPD();

        // CR
        public abstract void AggiungiCR();
        public abstract void RimuoviCR();

        // CDMG
        public abstract void AggiungiCDMG();
        public abstract void RimuoviCDMG();


        // BE
        public abstract void AggiungiBE();
        public abstract void RimuoviBE();

        // EHR
        public abstract void AggiungiEHR();
        public abstract void RimuoviEHR();

        // ER
        public abstract void AggiungiER();
        public abstract void RimuoviER();

        // ERR
        public abstract void AggiungiERR();
        public abstract void RimuoviERR();

        // OHB
        public abstract void AggiungiOHB();
        public abstract void RimuoviOHB();
    }
}
