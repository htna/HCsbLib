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
            public partial class ebnd
            {
                // Default values are from Tinker 25.6 initprm.f, as field initializers in the 6.2.06 port.
/*  c                                                                           */
/*  c                                                                           */
/*  c     ###################################################                   */
/*  c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/*  c     ##              All Rights Reserved              ##                   */
/*  c     ###################################################                   */
/*  c                                                                           */
/*  c     ###############################################################       */
/*  c     ##                                                           ##       */
/*  c     ##  module bndpot  --  bond stretch functional form details  ##       */
/*  c     ##                                                           ##       */
/*  c     ###############################################################       */
/*  c                                                                           */
/*  c                                                                           */
/*  c     cbnd      cubic coefficient in bond stretch potential                 */  public static double _cbnd    = 0.0; public static double cbnd    { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _cbnd   ; } }
/*  c     qbnd      quartic coefficient in bond stretch potential               */  public static double _qbnd    = 0.0; public static double qbnd    { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _qbnd   ; } }
/*  c     bndunit   convert bond stretch energy to kcal/mole                    */  public static double _bndunit = 1.0; public static double bndunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _bndunit; } }
/*  c     bndtyp    type of bond stretch potential energy function              */
/*  c                                                                           */
/*  c                                                                           */
/*       module bndpot                                                          */
/*       implicit none                                                          */
/*       real*8 cbnd                                                            */
/*       real*8 qbnd                                                            */
/*       real*8 bndunit                                                         */
/*       character*8 bndtyp                                                     */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
