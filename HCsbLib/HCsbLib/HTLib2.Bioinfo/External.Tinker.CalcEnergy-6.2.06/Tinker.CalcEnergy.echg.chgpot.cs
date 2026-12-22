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
            public partial class echg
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
/// c     ##  chgpot.i  --  specifics of charge-charge functional form  ##      */
/// c     ##                                                            ##      */
/// c     ################################################################      */
/// c                                                                           */
/// c                                                                           */
/*/ c     electric   energy factor in kcal/mole for current force field         */  public static double electric = coulomb;
/*/ c     dielec     dielectric constant for electrostatic interactions         */  public static double dielec   = 1.0; 
/*/ c     ebuffer    electrostatic buffering constant added to distance         */  public static double ebuffer  = 0.0;
/*/ c     c2scale    factor by which 1-2 charge interactions are scaled         */  public static double c2scale  = 0.0;
/*/ c     c3scale    factor by which 1-3 charge interactions are scaled         */  public static double c3scale  = 0.0;
/*/ c     c4scale    factor by which 1-4 charge interactions are scaled         */  public static double c4scale  = 1.0;
/*/ c     c5scale    factor by which 1-5 charge interactions are scaled         */  public static double c5scale  = 1.0;
/*/ c     neutnbr    logical flag governing use of neutral group neighbors      */
/*/ c     neutcut    logical flag governing use of neutral group cutoffs        */
/*/ c                                                                           */
/*/ c                                                                           */
/*        real*8 electric                                                       */
/*        real*8 dielec,ebuffer                                                 */
/*        real*8 c2scale,c3scale                                                */
/*        real*8 c4scale,c5scale                                                */
/*        logical neutnbr,neutcut                                               */
/*        common /chgpot/ electric,dielec,ebuffer,c2scale,c3scale,c4scale,      */
/*       &                c5scale,neutnbr,neutcut                               */
            }
        }
    }
}






