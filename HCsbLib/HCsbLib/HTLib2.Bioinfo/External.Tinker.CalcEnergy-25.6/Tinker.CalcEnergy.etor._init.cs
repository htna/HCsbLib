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
            public partial class etor
            {
                public static void init
                    ( double? idihunit = null // 1.0 / (radian*radian);
                    , double? itorunit = null // 1.0;
                    , double? torsunit = null // 1.0;
                    , double? ptorunit = null // 1.0;
                    , double? storunit = null // 1.0;
                    , double? atorunit = null // 1.0 / radian;
                    , double? ttorunit = null // 1.0;
                    )
                {
                    if(idihunit != null) _idihunit = idihunit.Value;
                    if(itorunit != null) _itorunit = itorunit.Value;
                    if(torsunit != null) _torsunit = torsunit.Value;
                    if(ptorunit != null) _ptorunit = ptorunit.Value;
                    if(storunit != null) _storunit = storunit.Value;
                    if(atorunit != null) _atorunit = atorunit.Value;
                    if(ttorunit != null) _ttorunit = ttorunit.Value;
                }
            }
        }
    }
}
