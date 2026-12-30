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
            public partial class etor
            {
                // Default values are from Tinker 25.6 initprm.f, as field initializers in the 6.2.06 port.
/*  c                                                                           */
/*  c                                                                           */
/*  c     ###################################################                   */
/*  c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/*  c     ##              All Rights Reserved              ##                   */
/*  c     ###################################################                   */
/*  c                                                                           */
/*  c     ############################################################          */
/*  c     ##                                                        ##          */
/*  c     ##  module torpot  --  torsional functional form details  ##          */
/*  c     ##                                                        ##          */
/*  c     ############################################################          */
/*  c                                                                           */
/*  c                                                                           */
/*  c     idihunit  convert improper dihedral energy to kcal/mole               */  public static double _idihunit = 1.0 / (radian*radian); public static double idihunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _idihunit; } }
/*  c     itorunit  convert improper torsion amplitudes to kcal/mole            */  public static double _itorunit = 1.0;                   public static double itorunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _itorunit; } }
/*  c     torsunit  convert torsional parameter amplitudes to kcal/mole         */  public static double _torsunit = 1.0;                   public static double torsunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _torsunit; } }
/*  c     ptorunit  convert pi-system torsion energy to kcal/mole               */  public static double _ptorunit = 1.0;                   public static double ptorunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _ptorunit; } }
/*  c     storunit  convert stretch-torsion energy to kcal/mole                 */  public static double _storunit = 1.0;                   public static double storunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _storunit; } }
/*  c     atorunit  convert angle-torsion energy to kcal/mole                   */  public static double _atorunit = 1.0 / radian;          public static double atorunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _atorunit; } }
/*  c     ttorunit  convert torsion-torsion energy to kcal/mole                 */  public static double _ttorunit = 1.0;                   public static double ttorunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _ttorunit; } }
/*  c                                                                           */
/*  c                                                                           */
/*       module torpot                                                          */
/*       implicit none                                                          */
/*       real*8 idihunit                                                        */
/*       real*8 itorunit                                                        */
/*       real*8 torsunit                                                        */
/*       real*8 ptorunit                                                        */
/*       real*8 storunit                                                        */
/*       real*8 atorunit                                                        */
/*       real*8 ttorunit                                                        */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
