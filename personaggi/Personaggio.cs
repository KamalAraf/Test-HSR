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
    }
}
