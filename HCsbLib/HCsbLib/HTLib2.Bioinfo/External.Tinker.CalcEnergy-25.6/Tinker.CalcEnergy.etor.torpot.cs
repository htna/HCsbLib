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
/*  c     idihunit  convert improper dihedral energy to kcal/mole               */  public static double idihunit = 1.0 / (radian*radian);
/*  c     itorunit  convert improper torsion amplitudes to kcal/mole            */  public static double itorunit = 1.0;
/*  c     torsunit  convert torsional parameter amplitudes to kcal/mole         */  public static double torsunit = 1.0;
/*  c     ptorunit  convert pi-system torsion energy to kcal/mole               */  public static double ptorunit = 1.0;
/*  c     storunit  convert stretch-torsion energy to kcal/mole                 */  public static double storunit = 1.0;
/*  c     atorunit  convert angle-torsion energy to kcal/mole                   */  public static double atorunit = 1.0 / radian;
/*  c     ttorunit  convert torsion-torsion energy to kcal/mole                 */  public static double ttorunit = 1.0;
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
