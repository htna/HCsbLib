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
            // Whole-system assembly based on the 6.2.06 implementation.
            // grad = dE/dx; physical force is -grad. pwgrad uses the same sign.
            // This uses the current InitCharmm setup and explicit supplied sites.
            // TIP4P M-site projection, periodic imaging and Ewald are not applied here.
            public static (double enrg, Vector[] grad, HessMatrix hess, Universe univ) GetEnrgGradHess
                ( Tinker.Xyz xyz
                , Tinker.Prm prm
                , double? cutoff //=null
                , double? taper  //=null
                , Vector[][] pwgrad //=null
                , params string[] keys
                )
            {
                double     enrg;
                Vector[]   grad;
                HessMatrix hess;
                Universe   univ;
                CGetEnrgGradHess.GetEnrgGradHess
                    ( xyz, prm
                    , cutoff : cutoff
                    , taper  : taper
                    , pwgrad : pwgrad
                    , enrg   : out enrg
                    , grad   : out grad
                    , hess   : out hess
                    , univ   : out univ
                    , keys   : keys
                    );

                return (enrg, grad, hess, univ);
            }
        }
    }
}
