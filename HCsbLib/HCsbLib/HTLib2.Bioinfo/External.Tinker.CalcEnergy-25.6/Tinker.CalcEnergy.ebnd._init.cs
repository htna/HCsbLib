using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_25_6
    {
        public partial class CalcEnergy
        {
            public partial class ebnd
            {
                public static void init
                    ( double? cbnd    = null // 0.0
                    , double? qbnd    = null // 0.0
                    , double? bndunit = null // 1.0
                    )
                {
                    if(cbnd    != null) _cbnd    = cbnd   .Value;
                    if(qbnd    != null) _qbnd    = qbnd   .Value;
                    if(bndunit != null) _bndunit = bndunit.Value;
                }
            }
        }
    }
}
