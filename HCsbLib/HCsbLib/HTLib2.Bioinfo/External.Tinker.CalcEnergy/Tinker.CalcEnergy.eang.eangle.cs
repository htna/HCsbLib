using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_6_2_06
    {
        public partial class CalcEnergy
        {
            public partial class eang
            {
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1990  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     #############################################################         */
/// c     ##                                                         ##         */
/// c     ##  subroutine eangle  --  angle bending potential energy  ##         */
/// c     ##                                                         ##         */
/// c     #############################################################         */
/// c                                                                           */
/// c                                                                           */
/// c     "eangle" calculates the angle bending potential energy;               */
/// c     projected in-plane angles at trigonal centers, special                */
/// c     linear or Fourier angle bending terms are optionally used             */
/// c                                                                           */
/// c                                                                           */
/*        subroutine eangle                                                     */  public static double eangle
/*        implicit none                                                         */      ( double[] coord_a, double[] coord_b, double[] coord_c, Tinker.Prm.Angle angle )
/*        include 'sizes.i'                                                     */  {
/*        include 'angle.i'                                                     */      return eangle( coord_a, coord_b, coord_c, angle.Ktheta, angle.Theta0 );
/*        include 'angpot.i'                                                    */  }
/*        include 'atoms.i'                                                     */  public static double eangle
/*        include 'bound.i'                                                     */      ( double[] coord_a, double[] coord_b, double[] coord_c
/*        include 'energi.i'                                                    */      , double angle_Ktheta, double angle_Theta0
/*        include 'group.i'                                                     */      )
/*        include 'math.i'                                                      */  {
/*        include 'usage.i'                                                     */
/*        integer i,ia,ib,ic,id                                                 */
/*        real*8 e,ideal,force                                                  */      double e=0,ideal,force;
/*        real*8 fold,factor                                                    */
/*        real*8 dot,cosine                                                     */      double dot,cosine;
/*        real*8 angle,fgrp                                                     */      double angle;
/*        real*8 dt,dt2,dt3,dt4                                                 */      double dt,dt2,dt3,dt4;
/*        real*8 xia,yia,zia                                                    */      double xia,yia,zia;
/*        real*8 xib,yib,zib                                                    */      double xib,yib,zib;
/*        real*8 xic,yic,zic                                                    */      double xic,yic,zic;
/*        real*8 xid,yid,zid                                                    */
/*        real*8 xab,yab,zab                                                    */      double xab,yab,zab;
/*        real*8 xcb,ycb,zcb                                                    */      double xcb,ycb,zcb;
/*        real*8 xad,yad,zad                                                    */
/*        real*8 xbd,ybd,zbd                                                    */
/*        real*8 xcd,ycd,zcd                                                    */
/*        real*8 xip,yip,zip                                                    */
/*        real*8 xap,yap,zap                                                    */
/*        real*8 xcp,ycp,zcp                                                    */
/*        real*8 rab2,rcb2                                                      */      double rab2,rcb2;
/*        real*8 rap2,rcp2                                                      */
/*        real*8 xt,yt,zt                                                       */
/*        real*8 rt2,delta                                                      */
/*        logical proceed                                                       */
/// c                                                                           */
/// c                                                                           */
/// c     zero out the angle bending energy component                           */
/// c                                                                           */
/*        ea = 0.0d0                                                            */
/// c                                                                           */
/// c     calculate the bond angle bending energy term                          */
/// c                                                                           */
/*        do i = 1, nangle                                                      */
/*           ia = iang(1,i)                                                     */
/*           ib = iang(2,i)                                                     */
/*           ic = iang(3,i)                                                     */
/*           id = iang(4,i)                                                     */
/*           ideal = anat(i)                                                    */      ideal = angle_Theta0;
/*           force = ak(i)                                                      */      force = angle_Ktheta;
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*           proceed = .true.                                                   */
/*           if (angtyp(i) .eq. 'IN-PLANE') then                                */
/*              if (use_group)  call groups (proceed,fgrp,ia,ib,ic,id,0,0)      */
/*              if (proceed)  proceed = (use(ia) .or. use(ib) .or.              */
/*       &                                 use(ic) .or. use(id))                */
/*           else                                                               */
/*              if (use_group)  call groups (proceed,fgrp,ia,ib,ic,0,0,0)       */
/*              if (proceed)  proceed = (use(ia) .or. use(ib) .or. use(ic))     */
/*           end if                                                             */
/// c                                                                           */
/// c     get the coordinates of the atoms in the angle                         */
/// c                                                                           */
/*           if (proceed) then                                                  */
/*              xia = x(ia)                                                     */      xia = coord_a[0];
/*              yia = y(ia)                                                     */      yia = coord_a[1];
/*              zia = z(ia)                                                     */      zia = coord_a[2];
/*              xib = x(ib)                                                     */      xib = coord_b[0];
/*              yib = y(ib)                                                     */      yib = coord_b[1];
/*              zib = z(ib)                                                     */      zib = coord_b[2];
/*              xic = x(ic)                                                     */      xic = coord_c[0];
/*              yic = y(ic)                                                     */      yic = coord_c[1];
/*              zic = z(ic)                                                     */      zic = coord_c[2];
/// c                                                                           */
/// c     compute the bond angle bending energy                                 */
/// c                                                                           */
/*              if (angtyp(i) .ne. 'IN-PLANE') then                             */
/*                 xab = xia - xib                                              */      xab = xia - xib;
/*                 yab = yia - yib                                              */      yab = yia - yib;
/*                 zab = zia - zib                                              */      zab = zia - zib;
/*                 xcb = xic - xib                                              */      xcb = xic - xib;
/*                 ycb = yic - yib                                              */      ycb = yic - yib;
/*                 zcb = zic - zib                                              */      zcb = zic - zib;
/*                 if (use_polymer) then                                        */
/*                    call image (xab,yab,zab)                                  */
/*                    call image (xcb,ycb,zcb)                                  */
/*                 end if                                                       */
/*                 rab2 = xab*xab + yab*yab + zab*zab                           */      rab2 = xab*xab + yab*yab + zab*zab;
/*                 rcb2 = xcb*xcb + ycb*ycb + zcb*zcb                           */      rcb2 = xcb*xcb + ycb*ycb + zcb*zcb;
/*                 if (rab2.ne.0.0d0 .and. rcb2.ne.0.0d0) then                  */      if (rab2 != 0.0 && rcb2 != 0.0) {
/*                    dot = xab*xcb + yab*ycb + zab*zcb                         */          dot = xab*xcb + yab*ycb + zab*zcb ;
/*                    cosine = dot / sqrt(rab2*rcb2)                            */          cosine = dot / sqrt(rab2*rcb2)    ;
/*                    cosine = min(1.0d0,max(-1.0d0,cosine))                    */          cosine = min(1.0,max(-1.0,cosine));
/*                    angle = radian * acos(cosine)                             */          angle = radian * acos(cosine)     ;
/*                    if (angtyp(i) .eq. 'HARMONIC') then                       */
/*                       dt = angle - ideal                                     */          dt = angle - ideal;
/*                       dt2 = dt * dt                                          */          dt2 = dt * dt     ;
/*                       dt3 = dt2 * dt                                         */          dt3 = dt2 * dt    ;
/*                       dt4 = dt2 * dt2                                        */          dt4 = dt2 * dt2   ;
/*                       e = angunit * force * dt2                              */          e = angunit * force * dt2
/*       &                      * (1.0d0+cang*dt+qang*dt2+pang*dt3+sang*dt4)    */                 * (1.0+cang*dt+qang*dt2+pang*dt3+sang*dt4);
/*                    else if (angtyp(i) .eq. 'LINEAR') then                    */
/*                       factor = 2.0d0 * angunit * radian**2                   */
/*                       e = factor * force * (1.0d0+cosine)                    */
/*                    else if (angtyp(i) .eq. 'FOURIER') then                   */
/*                       fold = afld(i)                                         */
/*                       factor = 2.0d0 * angunit * (radian/fold)**2            */
/*                       cosine = cos((fold*angle-ideal)/radian)                */
/*                       e = factor * force * (1.0d0+cosine)                    */
/*                    end if                                                    */
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*                    if (use_group)  e = e * fgrp                              */
/// c                                                                           */
/// c     increment the total bond angle bending energy                         */
/// c                                                                           */
/*                    ea = ea + e                                               */
/*                 end if                                                       */      }
/// c                                                                           */
/// c     compute the projected in-plane angle bend energy                      */
/// c                                                                           */
/*              else                                                            */
/*                 xid = x(id)                                                  */
/*                 yid = y(id)                                                  */
/*                 zid = z(id)                                                  */
/*                 xad = xia - xid                                              */
/*                 yad = yia - yid                                              */
/*                 zad = zia - zid                                              */
/*                 xbd = xib - xid                                              */
/*                 ybd = yib - yid                                              */
/*                 zbd = zib - zid                                              */
/*                 xcd = xic - xid                                              */
/*                 ycd = yic - yid                                              */
/*                 zcd = zic - zid                                              */
/*                 if (use_polymer) then                                        */
/*                    call image (xad,yad,zad)                                  */
/*                    call image (xbd,ybd,zbd)                                  */
/*                    call image (xcd,ycd,zcd)                                  */
/*                 end if                                                       */
/*                 xt = yad*zcd - zad*ycd                                       */
/*                 yt = zad*xcd - xad*zcd                                       */
/*                 zt = xad*ycd - yad*xcd                                       */
/*                 rt2 = xt*xt + yt*yt + zt*zt                                  */
/*                 delta = -(xt*xbd + yt*ybd + zt*zbd) / rt2                    */
/*                 xip = xib + xt*delta                                         */
/*                 yip = yib + yt*delta                                         */
/*                 zip = zib + zt*delta                                         */
/*                 xap = xia - xip                                              */
/*                 yap = yia - yip                                              */
/*                 zap = zia - zip                                              */
/*                 xcp = xic - xip                                              */
/*                 ycp = yic - yip                                              */
/*                 zcp = zic - zip                                              */
/*                 if (use_polymer) then                                        */
/*                    call image (xap,yap,zap)                                  */
/*                    call image (xcp,ycp,zcp)                                  */
/*                 end if                                                       */
/*                 rap2 = xap*xap + yap*yap + zap*zap                           */
/*                 rcp2 = xcp*xcp + ycp*ycp + zcp*zcp                           */
/*                 if (rap2.ne.0.0d0 .and. rcp2.ne.0.0d0) then                  */
/*                    dot = xap*xcp + yap*ycp + zap*zcp                         */
/*                    cosine = dot / sqrt(rap2*rcp2)                            */
/*                    cosine = min(1.0d0,max(-1.0d0,cosine))                    */
/*                    angle = radian * acos(cosine)                             */
/*                    dt = angle - ideal                                        */
/*                    dt2 = dt * dt                                             */
/*                    dt3 = dt2 * dt                                            */
/*                    dt4 = dt2 * dt2                                           */
/*                    e = angunit * force * dt2                                 */
/*       &                   * (1.0d0+cang*dt+qang*dt2+pang*dt3+sang*dt4)       */
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*                    if (use_group)  e = e * fgrp                              */
/// c                                                                           */
/// c     increment the total bond angle bending energy                         */
/// c                                                                           */
/*                    ea = ea + e                                               */
/*                 end if                                                       */
/*              end if                                                          */
/*           end if                                                             */
/*        end do                                                                */
/*        return                                                                */      return e;
/*        end                                                                   */  }
            }
        }
    }
}
