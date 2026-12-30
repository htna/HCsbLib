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
/*/ c     angunit    convert angle bending energy to kcal/mole                  */  public static double _angunit  = 1.0 / (radian*radian); public static double angunit  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _angunit ; } }
/*/ c     stbnunit   convert stretch-bend energy to kcal/mole                   */  public static double _stbnunit = 1.0 / radian         ; public static double stbnunit { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _stbnunit; } }
/*/ c     aaunit     convert angle-angle energy to kcal/mole                    */  public static double _aaunit   = 1.0 / (radian*radian); public static double aaunit   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _aaunit  ; } }
/*/ c     opbunit    convert out-of-plane bend energy to kcal/mole              */  public static double _opbunit  = 1.0 / (radian*radian); public static double opbunit  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _opbunit ; } }
/*/ c     opdunit    convert out-of-plane distance energy to kcal/mole          */  public static double _opdunit  = 1.0                  ; public static double opdunit  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _opdunit ; } }
/*/ c     cang       cubic coefficient in angle bending potential               */  public static double _cang     = 0.0                  ; public static double cang     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _cang    ; } }
/*/ c     qang       quartic coefficient in angle bending potential             */  public static double _qang     = 0.0                  ; public static double qang     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _qang    ; } }
/*/ c     pang       quintic coefficient in angle bending potential             */  public static double _pang     = 0.0                  ; public static double pang     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _pang    ; } }
/*/ c     sang       sextic coefficient in angle bending potential              */  public static double _sang     = 0.0                  ; public static double sang     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _sang    ; } }
/*/ c     copb       cubic coefficient in out-of-plane bend potential           */  public static double _copb     = 0.0                  ; public static double copb     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _copb    ; } }
/*/ c     qopb       quartic coefficient in out-of-plane bend potential         */  public static double _qopb     = 0.0                  ; public static double qopb     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _qopb    ; } }
/*/ c     popb       quintic coefficient in out-of-plane bend potential         */  public static double _popb     = 0.0                  ; public static double popb     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _popb    ; } }
/*/ c     sopb       sextic coefficient in out-of-plane bend potential          */  public static double _sopb     = 0.0                  ; public static double sopb     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _sopb    ; } }
/*/ c     copd       cubic coefficient in out-of-plane distance potential       */  public static double _copd     = 0.0                  ; public static double copd     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _copd    ; } }
/*/ c     qopd       quartic coefficient in out-of-plane distance potential     */  public static double _qopd     = 0.0                  ; public static double qopd     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _qopd    ; } }
/*/ c     popd       quintic coefficient in out-of-plane distance potential     */  public static double _popd     = 0.0                  ; public static double popd     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _popd    ; } }
/*/ c     sopd       sextic coefficient in out-of-plane distance potential      */  public static double _sopd     = 0.0                  ; public static double sopd     { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _sopd    ; } }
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
