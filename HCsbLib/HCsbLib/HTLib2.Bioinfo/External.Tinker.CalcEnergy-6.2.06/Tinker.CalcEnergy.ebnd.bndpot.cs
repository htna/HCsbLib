using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_6_2_06
    {
        public partial class CalcEnergy
        {
            public partial class ebnd
            {
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ################################################################      */
/// c     ##                                                            ##      */
/// c     ##  bndpot.i  --  specifics of bond stretch functional forms  ##      */
/// c     ##                                                            ##      */
/// c     ################################################################      */
/// c                                                                           */
/// c                                                                           */
/*  c     cbnd      cubic coefficient in bond stretch potential                 */  public static double cbnd    = 0.0;
/*  c     qbnd      quartic coefficient in bond stretch potential               */  public static double qbnd    = 0.0;
/*  c     bndunit   convert bond stretch energy to kcal/mole                    */  public static double bndunit = 1.0;
/*  c     bndtyp    type of bond stretch potential energy function              */
/*  c                                                                           */
/*  c                                                                           */
/*        real*8 cbnd,qbnd                                                      */
/*        real*8 bndunit                                                        */
/*        character*8 bndtyp                                                    */
/*        common /bndpot/ cbnd,qbnd,bndunit,bndtyp                              */
            }
        }
    }
}
