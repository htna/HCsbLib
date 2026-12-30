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
            public partial class eury
            {
                // Default values are from Tinker 25.6 initprm.f, as field initializers in the 6.2.06 port.
/*  c                                                                           */
/*  c                                                                           */
/*  c     ###################################################                   */
/*  c     ##  COPYRIGHT (C)  2000  by  Jay William Ponder  ##                   */
/*  c     ##              All Rights Reserved              ##                   */
/*  c     ###################################################                   */
/*  c                                                                           */
/*  c     ###############################################################       */
/*  c     ##                                                           ##       */
/*  c     ##  module urypot  --  Urey-Bradley functional form details  ##       */
/*  c     ##                                                           ##       */
/*  c     ###############################################################       */
/*  c                                                                           */
/*  c                                                                           */
/*  c     cury       cubic coefficient in Urey-Bradley potential                */  public static double _cury     = 0.0; public static double cury     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _cury    ; } }
/*  c     qury       quartic coefficient in Urey-Bradley potential              */  public static double _qury     = 0.0; public static double qury     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _qury    ; } }
/*  c     ureyunit   convert Urey-Bradley energy to kcal/mole                   */  public static double _ureyunit = 1.0; public static double ureyunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _ureyunit; } }
/*  c                                                                           */
/*  c                                                                           */
/*       module urypot                                                          */
/*       implicit none                                                          */
/*       real*8 cury                                                            */
/*       real*8 qury                                                            */
/*       real*8 ureyunit                                                        */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
