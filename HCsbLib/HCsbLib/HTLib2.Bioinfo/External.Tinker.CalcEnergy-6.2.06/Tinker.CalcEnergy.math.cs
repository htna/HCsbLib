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
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double pow(double x, double y) { return Math.Pow(x,y); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double sqrt(double d) { return Math.Sign(d)*Math.Sqrt(Math.Abs(d)); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double min(double v1, double v2) { return Math.Min(v1, v2); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double max(double v1, double v2) { return Math.Max(v1, v2); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double acos(double d) { return Math.Acos(d); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double cos(double d) { return Math.Cos(d); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double sin(double d) { return Math.Sin(d); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double abs(double d) { return Math.Abs(d); }
            [MethodImpl(MethodImplOptions.AggressiveInlining)] public static double mins(params double[] values) { double min=values[0]; foreach(var val in values) min = Math.Min(min, val); return min; }
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ##########################################################            */
/// c     ##                                                      ##            */
/// c     ##  math.i  --  mathematical and geometrical constants  ##            */
/// c     ##                                                      ##            */
/// c     ##########################################################            */
/// c                                                                           */
/// c                                                                           */
/// c     radian   conversion factor from radians to degrees                    */
/// c     pi       numerical value of the geometric constant                    */
/// c     sqrtpi   numerical value of the square root of Pi                     */
/// c     logten   numerical value of the natural log of ten                    */
/// c     sqrttwo  numerical value of the square root of two                    */
/// c     twosix   numerical value of the sixth root of two                     */
/// c                                                                           */
/// c                                                                           */
/*        real*8 radian,pi                                                      */
/*        real*8 sqrtpi,logten                                                  */
/*        real*8 sqrttwo,twosix                                                 */
/*        parameter (radian=57.29577951308232088d0)                             */  public const double radian  = 57.29577951308232088;
/*        parameter (pi=3.141592653589793238d0)                                 */  public const double pi      =  3.141592653589793238;
/*        parameter (sqrtpi=1.772453850905516027d0)                             */  public const double sqrtpi  =  1.772453850905516027;
/*        parameter (logten=2.302585092994045684d0)                             */  public const double logten  =  2.302585092994045684;
/*        parameter (sqrttwo=1.414213562373095049d0)                            */  public const double sqrttwo =  1.414213562373095049;
/*        parameter (twosix=1.122462048309372981d0)                             */  public const double twosix  =  1.122462048309372981;
        }
    }
}
