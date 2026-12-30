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
            public enum InterType { i12, i13, i14, nbnd }

            public static void InitCharmm
                ( double? cutoff //=null
                , double? taper  //=null
                , params string[] keywords
                )
            {
                field(keywords);

                List<string> lkeywords = new List<string>();
                lkeywords.AddRange(keywords);
                if(cutoff != null) lkeywords.Add("CUTOFF "+cutoff.Value);
                if(taper  != null) lkeywords.Add("TAPER " +taper .Value);

                cutoffs(lkeywords.ToArray());

                evdw.init
                    ( v4scale  : 1.0
                    , vdwcut   : vdwcut
                    , vdwtaper : vdwtaper
                    );
                echg.init
                    ( electric : 332.0716 // charmm parameter
                    , dielec   : 1.0
                    , c4scale  : 1.0
                    , chgcut   : chgcut
                    , chgtaper : chgtaper
                    );
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        }
    }
}
