using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAulaPOO
{
    public class Pessoa
    {
        public string nome;
        public string nacionalidade;
        public int altura;
        public int idade;
        private double peso;

        public void setPeso(double peso)
        {
            this.peso = peso;
        }
    }
}
