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
            public partial class echg
            {
                public static void init
                    ( double? electric = null // coulomb
                    , double? dielec   = null // 1.0
                    , double? ebuffer  = null // 0.0
                    , double? c1scale  = null // 0.0
                    , double? c2scale  = null // 0.0
                    , double? c3scale  = null // 0.0
                    , double? c4scale  = null // 1.0
                    , double? c5scale  = null // 1.0

                    , double? chgcut   = null // 9.0  for periodic , 1.0e12 for nonperiodic
                    , double? chgtaper = null // 5.85 for periodic , 6.5e11 for nonperiodic      or      (0.65 * chgcut)
                    )
                {
                    if(electric != null) _electric = electric.Value;
                    if(dielec   != null) _dielec   = dielec  .Value;
                    if(ebuffer  != null) _ebuffer  = ebuffer .Value;
                    if(c1scale  != null) _c1scale  = c1scale .Value;
                    if(c2scale  != null) _c2scale  = c2scale .Value;
                    if(c3scale  != null) _c3scale  = c3scale .Value;
                    if(c4scale  != null) _c4scale  = c4scale .Value;
                    if(c5scale  != null) _c5scale  = c5scale .Value;

                    if(chgcut   == null) chgcut   = 9.0;
                    if(chgtaper == null) chgtaper = 0.65 * chgcut.Value;
                    switch_CHARGE(chgcut.Value, chgtaper.Value);
                }
            }
        }
    }
}
