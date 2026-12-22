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
            public enum InterType { i12, i13, i14, nbnd }

            public static void InitCharmm
                ( double? cutoff //=null
                , double? taper  //=null
                , params string[] keywords
                )
            {
                echg.electric = 332.0716;       // charmm parameter
                echg.dielec   = 1.0;
                echg.c4scale  = 1.0;
                evdw.v4scale  = 1.0;

                field(keywords);

                List<string> lkeywords = new List<string>();
                lkeywords.AddRange(keywords);
                if(cutoff != null) lkeywords.Add("CUTOFF "+cutoff.Value);
                if(taper  != null) lkeywords.Add("TAPER " +taper .Value);

                cutoffs(lkeywords.ToArray());

                evdw.switch_VDW();
                //evdw.off = vdwcut  ;            // off = vdwcut         switch.f:36     : get the switching window for the current potential type
                //evdw.cut = vdwtaper;            // cut = vdwtaper       switch.f:37     : get the switching window for the current potential type
                //evdw.off2 = evdw.off * evdw.off;
                //evdw.cut2 = evdw.cut * evdw.cut;
                echg.switch_CHARGE();
                //echg.off = chgcut  ;            // off = chgcut         switch.f:39     : get the switching window for the current potential type
                //echg.cut = chgtaper;            // cut = chgtaper       switch.f:40     : get the switching window for the current potential type
                //echg.off2 = echg.off * echg.off;
                //echg.cut2 = echg.cut * echg.cut;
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
