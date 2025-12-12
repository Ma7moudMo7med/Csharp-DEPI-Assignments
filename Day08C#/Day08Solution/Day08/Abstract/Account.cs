using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08.Abstract
{
    internal struct Account
    {
        private int acountId;
        private string accountHolder;
        private double balance;
       public int AcountId
        { 
            get { return acountId; }
            set { acountId = value; }
        }

        public string AccountHolder 
        { 
            get { return accountHolder; }
            set {  accountHolder = value; }
        }
        public double Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public Account(int _AccontId ,string _AccountHolder , double _Balance)
        {
            acountId = _AccontId;
            accountHolder = _AccountHolder;
            balance = _Balance;
        }


        public override string ToString()
        {
            return $"AcountId: {acountId}, AccountHolder: {accountHolder}, Balance: {balance}";
        }
        //public double Balance
        //{ 
        //    get { return balance; } 
        //    set { balance = (value > 0) ? value : balance; } 
        //}
        //public double Balance
        //{
        //    get { return balance; }
        //    set
        //    {
        //        if (value > 0)
        //        {
        //            balance = value;
        //        }
        //        else
        //        {
        //            Console.WriteLine("Balance cannot be negative. Value not changed.");
        //        }
        //    }
        //}



    }
}
