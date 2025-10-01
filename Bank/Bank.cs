using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankAccount
    {
        private string _customerName;
        private double _balance;

        public BankAccount(string customerName, double initialBalance)
        {
            _customerName = customerName;
            _balance = initialBalance;
        }
        public string CustomerName {
            get
            {
                return _customerName;
            }
            private set
            {
                _customerName = value;
            }
        }


    }
}
