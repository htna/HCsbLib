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
            public partial class eang
            {
                // Default values are from Tinker 25.6 initprm.f, as field initializers in the 6.2.06 port.
/*/ c                                                                           */
/*/ c                                                                           */
/*/ c     ###################################################                   */
/*/ c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/*/ c     ##              All Rights Reserved              ##                   */
/*/ c     ###################################################                   */
/*/ c                                                                           */
/*/ c     #############################################################         */
/*/ c     ##                                                         ##         */
/*/ c     ##  module angpot  --  angle bend functional form details  ##         */
/*/ c     ##                                                         ##         */
/*/ c     #############################################################         */
/*/ c                                                                           */
/*/ c                                                                           */
/*/ c     angunit    convert angle bending energy to kcal/mole                  */  public static double angunit  = 1.0 / (radian*radian);
/*/ c     stbnunit   convert stretch-bend energy to kcal/mole                   */  public static double stbnunit = 1.0 / radian         ;
/*/ c     aaunit     convert angle-angle energy to kcal/mole                    */  public static double aaunit   = 1.0 / (radian*radian);
/*/ c     opbunit    convert out-of-plane bend energy to kcal/mole              */  public static double opbunit  = 1.0 / (radian*radian);
/*/ c     opdunit    convert out-of-plane distance energy to kcal/mole          */  public static double opdunit  = 1.0                  ;
/*/ c     cang       cubic coefficient in angle bending potential               */  public static double cang     = 0.0                  ;
/*/ c     qang       quartic coefficient in angle bending potential             */  public static double qang     = 0.0                  ;
/*/ c     pang       quintic coefficient in angle bending potential             */  public static double pang     = 0.0                  ;
/*/ c     sang       sextic coefficient in angle bending potential              */  public static double sang     = 0.0                  ;
/*/ c     copb       cubic coefficient in out-of-plane bend potential           */  public static double copb     = 0.0                  ;
/*/ c     qopb       quartic coefficient in out-of-plane bend potential         */  public static double qopb     = 0.0                  ;
/*/ c     popb       quintic coefficient in out-of-plane bend potential         */  public static double popb     = 0.0                  ;
/*/ c     sopb       sextic coefficient in out-of-plane bend potential          */  public static double sopb     = 0.0                  ;
/*/ c     copd       cubic coefficient in out-of-plane distance potential       */  public static double copd     = 0.0                  ;
/*/ c     qopd       quartic coefficient in out-of-plane distance potential     */  public static double qopd     = 0.0                  ;
/*/ c     popd       quintic coefficient in out-of-plane distance potential     */  public static double popd     = 0.0                  ;
/*/ c     sopd       sextic coefficient in out-of-plane distance potential      */  public static double sopd     = 0.0                  ;
/*/ c     opbtyp     type of out-of-plane bend potential energy function        */
/*/ c     angtyp     type of angle bending function for each bond angle         */
/*/ c                                                                           */
/*/ c                                                                           */
/*       module angpot                                                          */
/*       implicit none                                                          */
/*       real*8 angunit,stbnunit                                                */
/*       real*8 aaunit,opbunit                                                  */
/*       real*8 opdunit                                                         */
/*       real*8 cang,qang                                                       */
/*       real*8 pang,sang                                                       */
/*       real*8 copb,qopb                                                       */
/*       real*8 popb,sopb                                                       */
/*       real*8 copd,qopd                                                       */
/*       real*8 popd,sopd                                                       */
/*       character*8 opbtyp                                                     */
/*       character*8, allocatable :: angtyp(:)                                  */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
