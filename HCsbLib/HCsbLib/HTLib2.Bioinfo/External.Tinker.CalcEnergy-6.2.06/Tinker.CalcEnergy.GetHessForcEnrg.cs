using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_6_2_06
    {
        public partial class CalcEnergy
        {
            public static (HessMatrix hess, Vector[] forc, double enrg, Universe univ) GetHessForcEnrg
                ( Tinker.Xyz xyz
                , Tinker.Prm prm
                , double? cutoff //=null
                , double? taper  //=null
                , Vector[][] pwforc //=null
                , params string[] keys
                )
            {
                HessMatrix hess;
                Vector[]   forc;
                double     enrg;
                Universe   univ;
                CGetHessForcEnrg.GetHessForcEnrg
                    ( xyz, prm
                    , cutoff : cutoff
                    , taper  : taper
                    , pwforc : pwforc
                    , hess   : out hess
                    , forc   : out forc
                    , enrg   : out enrg
                    , univ   : out univ
                    , keys   : keys
                    );

                return (hess, forc, enrg, univ);
            }

            public static partial class CGetHessForcEnrg
            {
            }
        }
    }
}
