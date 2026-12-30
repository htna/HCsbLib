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
            public partial class echg
            {
                // Default values are from Tinker 25.6 initprm.f, as field initializers in the 6.2.06 port.
/*  c                                                                           */
/*  c                                                                           */
/*  c     ###################################################                   */
/*  c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/*  c     ##              All Rights Reserved              ##                   */
/*  c     ###################################################                   */
/*  c                                                                           */
/*  c     ################################################################      */
/*  c     ##                                                            ##      */
/*  c     ##  module chgpot  --  charge-charge functional form details  ##      */
/*  c     ##                                                            ##      */
/*  c     ################################################################      */
/*  c                                                                           */
/*  c                                                                           */
/*  c     electric   energy factor in kcal/mole for current force field         */  public static double _electric = coulomb; public static double electric { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _electric; } }
/*  c     dielec     dielectric constant for electrostatic interactions         */  public static double _dielec   = 1.0    ; public static double dielec   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _dielec  ; } }
/*  c     ebuffer    electrostatic buffering constant added to distance         */  public static double _ebuffer  = 0.0    ; public static double ebuffer  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _ebuffer ; } }
/*  c     c1scale    factor by which 1-1 charge interactions are scaled         */  public static double _c1scale  = 0.0    ; public static double c1scale  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c1scale ; } }
/*  c     c2scale    factor by which 1-2 charge interactions are scaled         */  public static double _c2scale  = 0.0    ; public static double c2scale  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c2scale ; } }
/*  c     c3scale    factor by which 1-3 charge interactions are scaled         */  public static double _c3scale  = 0.0    ; public static double c3scale  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c3scale ; } }
/*  c     c4scale    factor by which 1-4 charge interactions are scaled         */  public static double _c4scale  = 1.0    ; public static double c4scale  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c4scale ; } }
/*  c     c5scale    factor by which 1-5 charge interactions are scaled         */  public static double _c5scale  = 1.0    ; public static double c5scale  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c5scale ; } }
/*  c     neutnbr    logical flag governing use of neutral group neighbors      */
/*  c     neutcut    logical flag governing use of neutral group cutoffs        */
/*  c                                                                           */
/*  c                                                                           */
/*       module chgpot                                                          */
/*       implicit none                                                          */
/*       real*8 electric                                                        */
/*       real*8 dielec,ebuffer                                                  */
/*       real*8 c1scale,c2scale                                                 */
/*       real*8 c3scale,c4scale                                                 */
/*       real*8 c5scale                                                         */
/*       logical neutnbr,neutcut                                                */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
