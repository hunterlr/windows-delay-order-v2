using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsDelayOrder
{
    class Price
    {
        private Int64 _time;
        private double _price;

        public Int64 time
        {

            get { return _time; }

            set { _time = value; }

        }

        public double price
        {

            get { return _price; }

            set { _price = value; }

        }
    }
}
