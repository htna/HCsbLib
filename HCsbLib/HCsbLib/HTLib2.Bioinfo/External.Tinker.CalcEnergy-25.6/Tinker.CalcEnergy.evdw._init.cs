using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_25_6
    {
        public partial class CalcEnergy
        {
            public partial class evdw
            {
                public static void init
                    ( double? v2scale  = null // 0.0
                    , double? v3scale  = null // 0.0
                    , double? v4scale  = null // 1.0
                    , double? v5scale  = null // 1.0

                    , double? vdwcut   = null // 9.0 for periodic, 1e12 for nonperiodic
                    , double? vdwtaper = null // 8.1 for periodic, 9e11 for nonperiodic      or      (0.90 * vdwcut)
                    )
                {
                    if(v2scale != null) _v2scale = v2scale.Value;
                    if(v3scale != null) _v3scale = v3scale.Value;
                    if(v4scale != null) _v4scale = v4scale.Value;
                    if(v5scale != null) _v5scale = v5scale.Value;

                    if(vdwcut   == null) vdwcut   = 9.0;
                    if(vdwtaper == null) vdwtaper = 0.90 * vdwcut.Value;
                    switch_VDW(vdwcut.Value, vdwtaper.Value);
                }
            }
        }
    }
}
