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
/*  c                                                                           */
/*  c                                                                           */
/*  c     ###################################################                   */
/*  c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/*  c     ##              All Rights Reserved              ##                   */
/*  c     ###################################################                   */
/*  c                                                                           */
/*  c     ##############################################################        */
/*  c     ##                                                          ##        */
/*  c     ##  module shunt  --  polynomial switching function values  ##        */
/*  c     ##                                                          ##        */
/*  c     ##############################################################        */
/*  c                                                                           */
/*  c                                                                           */
/*  c     off    distance at which the potential energy goes to zero            */  public static double _off ; public static double off  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _off ; } }
/*  c     off2   square of distance at which the potential goes to zero         */  public static double _off2; public static double off2 { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _off2; } }
/*  c     cut    distance at which switching of the potential begins            */  public static double _cut ; public static double cut  { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _cut ; } }
/*  c     cut2   square of distance at which the switching begins               */  public static double _cut2; public static double cut2 { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _cut2; } }
/*  c     c0     zeroth order coefficient of multiplicative switch              */  public static double _c0  ; public static double c0   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c0  ; } }
/*  c     c1     first order coefficient of multiplicative switch               */  public static double _c1  ; public static double c1   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c1  ; } }
/*  c     c2     second order coefficient of multiplicative switch              */  public static double _c2  ; public static double c2   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c2  ; } }
/*  c     c3     third order coefficient of multiplicative switch               */  public static double _c3  ; public static double c3   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c3  ; } }
/*  c     c4     fourth order coefficient of multiplicative switch              */  public static double _c4  ; public static double c4   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c4  ; } }
/*  c     c5     fifth order coefficient of multiplicative switch               */  public static double _c5  ; public static double c5   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _c5  ; } }
/*  c     f0     zeroth order coefficient of additive switch function           */  public static double _f0  ; public static double f0   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f0  ; } }
/*  c     f1     first order coefficient of additive switch function            */  public static double _f1  ; public static double f1   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f1  ; } }
/*  c     f2     second order coefficient of additive switch function           */  public static double _f2  ; public static double f2   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f2  ; } }
/*  c     f3     third order coefficient of additive switch function            */  public static double _f3  ; public static double f3   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f3  ; } }
/*  c     f4     fourth order coefficient of additive switch function           */  public static double _f4  ; public static double f4   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f4  ; } }
/*  c     f5     fifth order coefficient of additive switch function            */  public static double _f5  ; public static double f5   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f5  ; } }
/*  c     f6     sixth order coefficient of additive switch function            */  public static double _f6  ; public static double f6   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f6  ; } }
/*  c     f7     seventh order coefficient of additive switch function          */  public static double _f7  ; public static double f7   { [MethodImpl(MethodImplOptions.AggressiveInlining)] get { return _f7  ; } }
/*  c                                                                           */
/*  c                                                                           */
/*       module shunt                                                           */
/*       implicit none                                                          */
/*       real*8 off,off2                                                        */
/*       real*8 cut,cut2                                                        */
/*       real*8 c0,c1,c2                                                        */
/*       real*8 c3,c4,c5                                                        */
/*       real*8 f0,f1,f2,f3                                                     */
/*       real*8 f4,f5,f6,f7                                                     */
/*       save                                                                   */
/*       end                                                                    */
            }
        }
    }
}
