using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAulaPOO
{
    public class Carro
    {
        public string marca;
        public string modelo;
        public string cor;
        public double motor;
        public int ano;
        private bool ligado = false;

        public void Ligar()
        {
            ligado = true;
        }

        public void Desligar()
        {
            ligado = false;
        }

        public bool RetornaStatus()
        {
            return ligado;
        }
    }
}
