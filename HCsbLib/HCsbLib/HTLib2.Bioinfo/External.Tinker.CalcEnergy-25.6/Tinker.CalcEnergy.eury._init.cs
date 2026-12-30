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
            public partial class eury
            {
                public static void init
                    ( double? cury     = null // 0.0
                    , double? qury     = null // 0.0
                    , double? ureyunit = null // 1.0
                    )
                {
                    if(cury     != null) _cury     = cury    .Value;
                    if(qury     != null) _qury     = qury    .Value;
                    if(ureyunit != null) _ureyunit = ureyunit.Value;
                }
            }
        }
    }
}
