using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EncapsulamentoConta //namespace é uma pasta
{
    public class Conta //tipo de dados meu de programador
    {
        //declaração dos atributos
        private int numero;
        private string? titular;
        private double saldo;
        public int Numero//numero maiúsculo é a propriedade
        //propriedade é a representação dos métodos de encapsulamento get e set
        {
            set//numero minúculo é o atributo
            {
                if (value > 0)
                    numero = value;
                else
                    Console.WriteLine("Número de conta inválido!");
            }
            get//numero minúsculo é o atributo
            {
                return numero;
            }
        }

        public string? Titular//propriedade
        {
            get
            {
                return titular;//atributo
            }
            set
            {
                titular = value;
            }
        }
        
        public double Saldo
        {
            set { saldo = value; }
            get { return saldo; }
        }

        //declaração dos métodos
        public void Sacar(double valorSaque)
        {
            saldo = saldo - valorSaque;
        }
        public void Depositar(double valorDeposito)
        {
            saldo += valorDeposito;
        }
        public void MostrarAtributos()
        {
            Console.WriteLine("Número: " + numero +
            "\tTitular: " + titular + "\tSaldo: " + saldo);
        }
    }
}