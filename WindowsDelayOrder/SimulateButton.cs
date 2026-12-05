using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsDelayOrder
{
    public class SimulateButton
    {
        private int _pointx;
        private int _pointy;
        private int _distance;
        
        public int PointX
        {

            get { return _pointx; }

            set { _pointx = value; }

        }

        public int PointY
        {

            get { return _pointy; }

            set { _pointy = value; }

        }

        public int Distance
        {

            get { return _distance; }

            set { _distance = value; }

        }
    }
}
