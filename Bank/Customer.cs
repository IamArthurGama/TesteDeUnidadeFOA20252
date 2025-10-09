using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class Customer
    {
        private string _nome;
        private string _telefone;

        public Customer(string nome)
        {
            _nome = nome;
        }

        public string Name 
        { 
            get => _nome; 
            private set => _nome=value; 
        }

        public string Phone 
        { 
            get => _telefone; 
            private set => _telefone = value; 
        }
    }
}
