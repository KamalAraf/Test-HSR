using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_HSR.enums;

namespace Test_HSR.personaggi
{
    public abstract class Personaggio : IPersonaggio
    {
        // Variabili private
        private int _HP;
        private int _ATK;
        private int _DEF;
        private int _SPD;
        private int _CR;
        private int _CDMG;

        private int _BE;
        private int _EHR;
        private int _ER;
        private int _ERR;
        private int _OHB;
        // elemento dmg boost (da aggiungere dopo in altro metodo)

        // Variabili pubbliche
        public int HP
        {
            get { return _HP; }
            set { if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r29. HP non può essere un valore negativo."); 
                _HP = value; }
        }
        public int ATK
        {
            get { return _ATK; }
            set { if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r35. ATK non può essere un valore negativo."); 
                _ATK = value; }
        }
        public int DEF
        {
            get { return _DEF; }
            set
            {
                if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r43. DEF non può essere un valore negativo.");
                _DEF = value;
            }
        }
        public int SPD
        {
            get { return _SPD; }
            set
            {
                if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r52. SPD non può essere un valore negativo.");
                _SPD = value;
            }
        }
        public int CR
        {
            get { return CR; }
            set
            {
                if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r61. CR non può essere un valore negativo.");
                _CR = value;
            }
        }
        public int CDMG
        {
            get { return _CDMG; }
            set
            {
                if (value < 0) throw new ArgumentException("[personaggi/Personaggio.cs] Errore - r70. CDMG non può essere un valore negativo.");
                _CDMG = value;
            }
        }
    }
}
