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
            public partial class eang
            {
                public static void init
                    ( double? angunit  = null // 1.0 / (radian*radian)
                    , double? stbnunit = null // 1.0 / radian         
                    , double? aaunit   = null // 1.0 / (radian*radian)
                    , double? opbunit  = null // 1.0 / (radian*radian)
                    , double? opdunit  = null // 1.0                  
                    , double? cang     = null // 0.0                  
                    , double? qang     = null // 0.0                  
                    , double? pang     = null // 0.0                  
                    , double? sang     = null // 0.0                  
                    , double? copb     = null // 0.0                  
                    , double? qopb     = null // 0.0                  
                    , double? popb     = null // 0.0                  
                    , double? sopb     = null // 0.0                  
                    , double? copd     = null // 0.0                  
                    , double? qopd     = null // 0.0                  
                    , double? popd     = null // 0.0                  
                    , double? sopd     = null // 0.0                  
                    )
                {
                    if(angunit  != null) _angunit  = angunit .Value;
                    if(stbnunit != null) _stbnunit = stbnunit.Value;
                    if(aaunit   != null) _aaunit   = aaunit  .Value;
                    if(opbunit  != null) _opbunit  = opbunit .Value;
                    if(opdunit  != null) _opdunit  = opdunit .Value;
                    if(cang     != null) _cang     = cang    .Value;
                    if(qang     != null) _qang     = qang    .Value;
                    if(pang     != null) _pang     = pang    .Value;
                    if(sang     != null) _sang     = sang    .Value;
                    if(copb     != null) _copb     = copb    .Value;
                    if(qopb     != null) _qopb     = qopb    .Value;
                    if(popb     != null) _popb     = popb    .Value;
                    if(sopb     != null) _sopb     = sopb    .Value;
                    if(copd     != null) _copd     = copd    .Value;
                    if(qopd     != null) _qopd     = qopd    .Value;
                    if(popd     != null) _popd     = popd    .Value;
                    if(sopd     != null) _sopd     = sopd    .Value;
                }
            }
        }
    }
}
