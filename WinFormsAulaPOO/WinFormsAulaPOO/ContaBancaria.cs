using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsAulaPOO
{
    public class ContaBancaria
    {
        public string dono;
        private double saldo = 0;

        public void sacar(double valor)
        {
            this.saldo -= valor;
        }

        public void depositar(double valor)
        {
            this.saldo += valor;
        }

        public double getSaldo()
        {
            return this.saldo;
        }
    }
}
