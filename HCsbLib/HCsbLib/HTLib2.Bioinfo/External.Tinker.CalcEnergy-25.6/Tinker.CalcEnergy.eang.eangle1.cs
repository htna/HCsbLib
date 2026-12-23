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
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
                // The forc arguments accumulate the energy gradient (+dE/dx), as in Tinker.
/// c                                                                            */
/// c                                                                            */
/// c     ###################################################                    */
/// c     ##  COPYRIGHT (C)  1990  by  Jay William Ponder  ##                    */
/// c     ##              All Rights Reserved              ##                    */
/// c     ###################################################                    */
/// c                                                                            */
/// c     #################################################################      */
/// c     ##                                                             ##      */
/// c     ##  subroutine eangle1  --  angle bend energy and derivatives  ##      */
/// c     ##                                                             ##      */
/// c     #################################################################      */
/// c                                                                            */
/// c                                                                            */
/// c     "eangle1" calculates the angle bending potential energy and            */
/// c     the first derivatives with respect to Cartesian coordinates;           */
/// c     projected in-plane angles at trigonal centers, special linear          */
/// c     or Fourier angle bending terms are optionally used                     */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eangle1                                                     */  public static void eangle1
/*       use angbnd                                                             */
/*       use angpot                                                             */
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use deriv                                                              */
/*       use energi                                                             */
/*       use group                                                              */
/*       use math                                                               */
/*       use usage                                                              */
/*       use virial                                                             */
/*       implicit none                                                          */      ( double[] coord_a, double[] coord_b, double[] coord_c, Tinker.Prm.Angle angle
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_b, ref SVector3 forc_c, ref double enrg
/*                                                                              */      )
/*                                                                              */  {
/*                                                                              */      eangle1(coord_a, coord_b, coord_c, angle.Ktheta, angle.Theta0
/*                                                                              */             , ref forc_a, ref forc_b, ref forc_c, ref enrg);
/*                                                                              */  }
/*                                                                              */  public static void eangle1
/*                                                                              */      ( double[] coord_a, double[] coord_b, double[] coord_c
/*                                                                              */      , double angle_Ktheta, double angle_Theta0
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_b, ref SVector3 forc_c, ref double enrg
/*                                                                              */      )
/*       integer i,ia,ib,ic,id                                                  */  {
/*                                                                              */      double e,ideal,force;
/*                                                                              */      double eps;
/*       real*8 e,eps                                                           */
/*       real*8 ideal,force                                                     */
/*       real*8 fold,factor,dot                                                 */      double dot;
/*       real*8 cosine,sine                                                     */      double cosine;
/*       real*8 angle,fgrp                                                      */      double angle;
/*       real*8 dt,dt2,dt3,dt4                                                  */      double dt,dt2,dt3,dt4;
/*       real*8 deddt,term                                                      */      double deddt;
/*       real*8 terma,termc                                                     */      double terma,termc;
/*       real*8 xia,yia,zia                                                     */      double xia,yia,zia;
/*       real*8 xib,yib,zib                                                     */      double xib,yib,zib;
/*       real*8 xic,yic,zic                                                     */      double xic,yic,zic;
/*       real*8 xid,yid,zid                                                     */
/*       real*8 xab,yab,zab                                                     */      double xab,yab,zab;
/*       real*8 xcb,ycb,zcb                                                     */      double xcb,ycb,zcb;
/*       real*8 xp,yp,zp,rp                                                     */      double xp,yp,zp,rp;
/*       real*8 xad,yad,zad                                                     */
/*       real*8 xbd,ybd,zbd                                                     */
/*       real*8 xcd,ycd,zcd                                                     */
/*       real*8 xip,yip,zip                                                     */
/*       real*8 xap,yap,zap                                                     */
/*       real*8 xcp,ycp,zcp                                                     */
/*       real*8 rab2,rcb2                                                       */      double rab2,rcb2;
/*       real*8 rap2,rcp2                                                       */
/*       real*8 xt,yt,zt                                                        */
/*       real*8 rt2,ptrt2                                                       */
/*       real*8 xm,ym,zm,rm                                                     */
/*       real*8 delta,delta2                                                    */
/*       real*8 dedxia,dedyia,dedzia                                            */      double dedxia,dedyia,dedzia;
/*       real*8 dedxib,dedyib,dedzib                                            */      double dedxib,dedyib,dedzib;
/*       real*8 dedxic,dedyic,dedzic                                            */      double dedxic,dedyic,dedzic;
/*       real*8 dedxid,dedyid,dedzid                                            */
/*       real*8 dedxip,dedyip,dedzip                                            */
/*       real*8 dpdxia,dpdyia,dpdzia                                            */
/*       real*8 dpdxic,dpdyic,dpdzic                                            */
/*       real*8 vxx,vyy,vzz                                                     */
/*       real*8 vyx,vzx,vzy                                                     */
/*       logical proceed                                                        */
/// c                                                                            */
/// c                                                                            */
/// c     zero out energy and first derivative components                        */
/// c                                                                            */
/*       ea = 0.0d0                                                             */
/*       do i = 1, n                                                            */
/*          dea(1,i) = 0.0d0                                                    */
/*          dea(2,i) = 0.0d0                                                    */
/*          dea(3,i) = 0.0d0                                                    */
/*       end do                                                                 */
/*       if (nangle .eq. 0)  return                                             */
/// c                                                                            */
/// c     set tolerance for minimum distance and angle values                    */
/// c                                                                            */
/*       eps = 0.0001d0                                                         */      eps = 0.0001;
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP PARALLEL default(private) shared(nangle,iang,anat,ak,afld,             */
/* !$OMP& use,x,y,z,cang,qang,pang,sang,angtyp,angunit,eps,use_group,           */
/* !$OMP& use_polymer)                                                          */
/* !$OMP& shared(ea,dea,vir)                                                    */
/* !$OMP DO reduction(+:ea,dea,vir)                                             */
/// c                                                                            */
/// c     calculate the bond angle bending energy term                           */
/// c                                                                            */
/*       do i = 1, nangle                                                       */
/*          ia = iang(1,i)                                                      */
/*          ib = iang(2,i)                                                      */
/*          ic = iang(3,i)                                                      */
/*          id = iang(4,i)                                                      */
/*          ideal = anat(i)                                                     */      ideal = angle_Theta0;
/*          force = ak(i)                                                       */      force = angle_Ktheta;
/// c                                                                            */
/// c     decide whether to compute the current interaction                      */
/// c                                                                            */
/*          proceed = .true.                                                    */
/*          if (angtyp(i) .eq. 'IN-PLANE') then                                 */
/*             if (use_group)  call groups (proceed,fgrp,ia,ib,ic,id,0,0)       */
/*             if (proceed)  proceed = (use(ia) .or. use(ib) .or.               */
/*      &                                 use(ic) .or. use(id))                 */
/*          else                                                                */
/*             if (use_group)  call groups (proceed,fgrp,ia,ib,ic,0,0,0)        */
/*             if (proceed)  proceed = (use(ia) .or. use(ib) .or. use(ic))      */
/*          end if                                                              */
/// c                                                                            */
/// c     get the coordinates of the atoms in the angle                          */
/// c                                                                            */
/*          if (proceed) then                                                   */
/*             xia = x(ia)                                                      */       xia = coord_a[0];
/*             yia = y(ia)                                                      */       yia = coord_a[1];
/*             zia = z(ia)                                                      */       zia = coord_a[2];
/*             xib = x(ib)                                                      */       xib = coord_b[0];
/*             yib = y(ib)                                                      */       yib = coord_b[1];
/*             zib = z(ib)                                                      */       zib = coord_b[2];
/*             xic = x(ic)                                                      */       xic = coord_c[0];
/*             yic = y(ic)                                                      */       yic = coord_c[1];
/*             zic = z(ic)                                                      */       zic = coord_c[2];
/// c                                                                            */
/// c     compute the bond angle bending energy and gradient                     */
/// c                                                                            */
/*             if (angtyp(i) .ne. 'IN-PLANE') then                              */
/*                xab = xia - xib                                               */      xab = xia - xib;
/*                yab = yia - yib                                               */      yab = yia - yib;
/*                zab = zia - zib                                               */      zab = zia - zib;
/*                xcb = xic - xib                                               */      xcb = xic - xib;
/*                ycb = yic - yib                                               */      ycb = yic - yib;
/*                zcb = zic - zib                                               */      zcb = zic - zib;
/*                if (use_polymer) then                                         */
/*                   call image (xab,yab,zab)                                   */
/*                   call image (xcb,ycb,zcb)                                   */
/*                end if                                                        */
/*                rab2 = max(xab*xab+yab*yab+zab*zab,eps)                       */      rab2 = max(xab*xab+yab*yab+zab*zab,eps);
/*                rcb2 = max(xcb*xcb+ycb*ycb+zcb*zcb,eps)                       */      rcb2 = max(xcb*xcb+ycb*ycb+zcb*zcb,eps);
/*                xp = ycb*zab - zcb*yab                                        */          xp = ycb*zab - zcb*yab              ;
/*                yp = zcb*xab - xcb*zab                                        */          yp = zcb*xab - xcb*zab              ;
/*                zp = xcb*yab - ycb*xab                                        */          zp = xcb*yab - ycb*xab              ;
/*                rp = sqrt(max(xp*xp+yp*yp+zp*zp,eps))                         */          rp = sqrt(max(xp*xp+yp*yp+zp*zp,eps));
/*                dot = xab*xcb + yab*ycb + zab*zcb                             */          dot = xab*xcb + yab*ycb + zab*zcb   ;
/*                cosine = dot / sqrt(rab2*rcb2)                                */          cosine = dot / sqrt(rab2*rcb2)      ;
/*                cosine = min(1.0d0,max(-1.0d0,cosine))                        */          cosine = min(1.0,max(-1.0,cosine))  ;
/*                angle = radian * acos(cosine)                                 */          angle = radian * acos(cosine)       ;
/// c                                                                            */
/// c     get the energy and master chain rule term for derivatives              */
/// c                                                                            */
/*                if (angtyp(i) .eq. 'HARMONIC') then                           */
/*                   dt = angle - ideal                                         */          dt = angle - ideal;
/*                   dt2 = dt * dt                                              */          dt2 = dt * dt     ;
/*                   dt3 = dt2 * dt                                             */          dt3 = dt2 * dt    ;
/*                   dt4 = dt2 * dt2                                            */          dt4 = dt2 * dt2   ;
/*                   e = angunit * force * dt2                                  */          e = angunit * force * dt2
/*      &                   * (1.0d0+cang*dt+qang*dt2+pang*dt3+sang*dt4)        */                 * (1.0+cang*dt+qang*dt2+pang*dt3+sang*dt4);
/*                   deddt = angunit * force * dt * radian                      */          deddt = angunit * force * dt * radian
/*      &                       * (2.0d0 + 3.0d0*cang*dt + 4.0d0*qang*dt2       */                    * (2.0 + 3.0*cang*dt + 4.0*qang*dt2
/*      &                            + 5.0d0*pang*dt3 + 6.0d0*sang*dt4)         */                         + 5.0*pang*dt3 + 6.0*sang*dt4);
/*                else if (angtyp(i) .eq. 'LINEAR') then                        */
/*                   factor = 2.0d0 * angunit * radian**2                       */
/*                   sine = sqrt(1.0d0-cosine*cosine)                           */
/*                   e = factor * force * (1.0d0+cosine)                        */
/*                   deddt = -factor * force * sine                             */
/*                else if (angtyp(i) .eq. 'FOURIER') then                       */
/*                   fold = afld(i)                                             */
/*                   factor = 2.0d0 * angunit * (radian/fold)**2                */
/*                   cosine = cos((fold*angle-ideal)/radian)                    */
/*                   sine = sin((fold*angle-ideal)/radian)                      */
/*                   e = factor * force * (1.0d0+cosine)                        */
/*                   deddt = -factor * force * fold * sine                      */
/*                end if                                                        */
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*                if (use_group) then                                           */
/*                   e = e * fgrp                                               */
/*                   deddt = deddt * fgrp                                       */
/*                end if                                                        */
/// c                                                                            */
/// c     compute derivative components for this interaction                     */
/// c                                                                            */
/*                terma = -deddt / (rab2*rp)                                    */          terma = -deddt / (rab2*rp)      ;
/*                termc = deddt / (rcb2*rp)                                     */          termc = deddt / (rcb2*rp)       ;
/*                dedxia = terma * (yab*zp-zab*yp)                              */          dedxia = terma * (yab*zp-zab*yp);
/*                dedyia = terma * (zab*xp-xab*zp)                              */          dedyia = terma * (zab*xp-xab*zp);
/*                dedzia = terma * (xab*yp-yab*xp)                              */          dedzia = terma * (xab*yp-yab*xp);
/*                dedxic = termc * (ycb*zp-zcb*yp)                              */          dedxic = termc * (ycb*zp-zcb*yp);
/*                dedyic = termc * (zcb*xp-xcb*zp)                              */          dedyic = termc * (zcb*xp-xcb*zp);
/*                dedzic = termc * (xcb*yp-ycb*xp)                              */          dedzic = termc * (xcb*yp-ycb*xp);
/*                dedxib = -dedxia - dedxic                                     */          dedxib = -dedxia - dedxic       ;
/*                dedyib = -dedyia - dedyic                                     */          dedyib = -dedyia - dedyic       ;
/*                dedzib = -dedzia - dedzic                                     */          dedzib = -dedzia - dedzic       ;
/// c                                                                            */
/// c     increment the total bond angle energy and derivatives                  */
/// c                                                                            */
/*                ea = ea + e                                                   */          enrg = enrg + e                   ;
/*                dea(1,ia) = dea(1,ia) + dedxia                                */          forc_a[1-1] = forc_a[1-1] + dedxia;
/*                dea(2,ia) = dea(2,ia) + dedyia                                */          forc_a[2-1] = forc_a[2-1] + dedyia;
/*                dea(3,ia) = dea(3,ia) + dedzia                                */          forc_a[3-1] = forc_a[3-1] + dedzia;
/*                dea(1,ib) = dea(1,ib) + dedxib                                */          forc_b[1-1] = forc_b[1-1] + dedxib;
/*                dea(2,ib) = dea(2,ib) + dedyib                                */          forc_b[2-1] = forc_b[2-1] + dedyib;
/*                dea(3,ib) = dea(3,ib) + dedzib                                */          forc_b[3-1] = forc_b[3-1] + dedzib;
/*                dea(1,ic) = dea(1,ic) + dedxic                                */          forc_c[1-1] = forc_c[1-1] + dedxic;
/*                dea(2,ic) = dea(2,ic) + dedyic                                */          forc_c[2-1] = forc_c[2-1] + dedyic;
/*                dea(3,ic) = dea(3,ic) + dedzic                                */          forc_c[3-1] = forc_c[3-1] + dedzic;
/// c                                                                            */
/// c     increment the internal virial tensor components                        */
/// c                                                                            */
/*                vxx = xab*dedxia + xcb*dedxic                                 */
/*                vyx = yab*dedxia + ycb*dedxic                                 */
/*                vzx = zab*dedxia + zcb*dedxic                                 */
/*                vyy = yab*dedyia + ycb*dedyic                                 */
/*                vzy = zab*dedyia + zcb*dedyic                                 */
/*                vzz = zab*dedzia + zcb*dedzic                                 */
/*                vir(1,1) = vir(1,1) + vxx                                     */
/*                vir(2,1) = vir(2,1) + vyx                                     */
/*                vir(3,1) = vir(3,1) + vzx                                     */
/*                vir(1,2) = vir(1,2) + vyx                                     */
/*                vir(2,2) = vir(2,2) + vyy                                     */
/*                vir(3,2) = vir(3,2) + vzy                                     */
/*                vir(1,3) = vir(1,3) + vzx                                     */
/*                vir(2,3) = vir(2,3) + vzy                                     */
/*                vir(3,3) = vir(3,3) + vzz                                     */
/// c                                                                            */
/// c     compute the projected in-plane angle energy and gradient               */
/// c                                                                            */
/*             else                                                             */
/*                xid = x(id)                                                   */
/*                yid = y(id)                                                   */
/*                zid = z(id)                                                   */
/*                xad = xia - xid                                               */
/*                yad = yia - yid                                               */
/*                zad = zia - zid                                               */
/*                xbd = xib - xid                                               */
/*                ybd = yib - yid                                               */
/*                zbd = zib - zid                                               */
/*                xcd = xic - xid                                               */
/*                ycd = yic - yid                                               */
/*                zcd = zic - zid                                               */
/*                if (use_polymer) then                                         */
/*                   call image (xad,yad,zad)                                   */
/*                   call image (xbd,ybd,zbd)                                   */
/*                   call image (xcd,ycd,zcd)                                   */
/*                end if                                                        */
/*                xt = yad*zcd - zad*ycd                                        */
/*                yt = zad*xcd - xad*zcd                                        */
/*                zt = xad*ycd - yad*xcd                                        */
/*                rt2 = max(xt*xt+yt*yt+zt*zt,eps)                              */
/*                delta = -(xt*xbd + yt*ybd + zt*zbd) / rt2                     */
/*                xip = xib + xt*delta                                          */
/*                yip = yib + yt*delta                                          */
/*                zip = zib + zt*delta                                          */
/*                xap = xia - xip                                               */
/*                yap = yia - yip                                               */
/*                zap = zia - zip                                               */
/*                xcp = xic - xip                                               */
/*                ycp = yic - yip                                               */
/*                zcp = zic - zip                                               */
/*                if (use_polymer) then                                         */
/*                   call image (xap,yap,zap)                                   */
/*                   call image (xcp,ycp,zcp)                                   */
/*                end if                                                        */
/*                rap2 = max(xap*xap+yap*yap+zap*zap,eps)                       */
/*                rcp2 = max(xcp*xcp+ycp*ycp+zcp*zcp,eps)                       */
/*                xm = ycp*zap - zcp*yap                                        */
/*                ym = zcp*xap - xcp*zap                                        */
/*                zm = xcp*yap - ycp*xap                                        */
/*                rm = sqrt(max(xm*xm+ym*ym+zm*zm,eps))                         */
/*                dot = xap*xcp + yap*ycp + zap*zcp                             */
/*                cosine = dot / sqrt(rap2*rcp2)                                */
/*                cosine = min(1.0d0,max(-1.0d0,cosine))                        */
/*                angle = radian * acos(cosine)                                 */
/// c                                                                            */
/// c     get the energy and master chain rule term for derivatives              */
/// c                                                                            */
/*                dt = angle - ideal                                            */
/*                dt2 = dt * dt                                                 */
/*                dt3 = dt2 * dt                                                */
/*                dt4 = dt2 * dt2                                               */
/*                e = angunit * force * dt2                                     */
/*      &                * (1.0d0+cang*dt+qang*dt2+pang*dt3+sang*dt4)           */
/*                deddt = angunit * force * dt * radian                         */
/*      &                    * (2.0d0 + 3.0d0*cang*dt + 4.0d0*qang*dt2          */
/*      &                         + 5.0d0*pang*dt3 + 6.0d0*sang*dt4)            */
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*                if (use_group) then                                           */
/*                   e = e * fgrp                                               */
/*                   deddt = deddt * fgrp                                       */
/*                end if                                                        */
/// c                                                                            */
/// c     chain rule terms for first derivative components                       */
/// c                                                                            */
/*                terma = -deddt / (rap2*rm)                                    */
/*                termc = deddt / (rcp2*rm)                                     */
/*                dedxia = terma * (yap*zm-zap*ym)                              */
/*                dedyia = terma * (zap*xm-xap*zm)                              */
/*                dedzia = terma * (xap*ym-yap*xm)                              */
/*                dedxic = termc * (ycp*zm-zcp*ym)                              */
/*                dedyic = termc * (zcp*xm-xcp*zm)                              */
/*                dedzic = termc * (xcp*ym-ycp*xm)                              */
/*                dedxip = -dedxia - dedxic                                     */
/*                dedyip = -dedyia - dedyic                                     */
/*                dedzip = -dedzia - dedzic                                     */
/// c                                                                            */
/// c     chain rule components for the projection of the central atom           */
/// c                                                                            */
/*                delta2 = 2.0d0 * delta                                        */
/*                ptrt2 = (dedxip*xt + dedyip*yt + dedzip*zt) / rt2             */
/*                term = (zcd*ybd-ycd*zbd) + delta2*(yt*zcd-zt*ycd)             */
/*                dpdxia = delta*(ycd*dedzip-zcd*dedyip) + term*ptrt2           */
/*                term = (xcd*zbd-zcd*xbd) + delta2*(zt*xcd-xt*zcd)             */
/*                dpdyia = delta*(zcd*dedxip-xcd*dedzip) + term*ptrt2           */
/*                term = (ycd*xbd-xcd*ybd) + delta2*(xt*ycd-yt*xcd)             */
/*                dpdzia = delta*(xcd*dedyip-ycd*dedxip) + term*ptrt2           */
/*                term = (yad*zbd-zad*ybd) + delta2*(zt*yad-yt*zad)             */
/*                dpdxic = delta*(zad*dedyip-yad*dedzip) + term*ptrt2           */
/*                term = (zad*xbd-xad*zbd) + delta2*(xt*zad-zt*xad)             */
/*                dpdyic = delta*(xad*dedzip-zad*dedxip) + term*ptrt2           */
/*                term = (xad*ybd-yad*xbd) + delta2*(yt*xad-xt*yad)             */
/*                dpdzic = delta*(yad*dedxip-xad*dedyip) + term*ptrt2           */
/// c                                                                            */
/// c     compute derivative components for this interaction                     */
/// c                                                                            */
/*                dedxia = dedxia + dpdxia                                      */
/*                dedyia = dedyia + dpdyia                                      */
/*                dedzia = dedzia + dpdzia                                      */
/*                dedxib = dedxip                                               */
/*                dedyib = dedyip                                               */
/*                dedzib = dedzip                                               */
/*                dedxic = dedxic + dpdxic                                      */
/*                dedyic = dedyic + dpdyic                                      */
/*                dedzic = dedzic + dpdzic                                      */
/*                dedxid = -dedxia - dedxib - dedxic                            */
/*                dedyid = -dedyia - dedyib - dedyic                            */
/*                dedzid = -dedzia - dedzib - dedzic                            */
/// c                                                                            */
/// c     increment the total bond angle energy and derivatives                  */
/// c                                                                            */
/*                ea = ea + e                                                   */
/*                dea(1,ia) = dea(1,ia) + dedxia                                */
/*                dea(2,ia) = dea(2,ia) + dedyia                                */
/*                dea(3,ia) = dea(3,ia) + dedzia                                */
/*                dea(1,ib) = dea(1,ib) + dedxib                                */
/*                dea(2,ib) = dea(2,ib) + dedyib                                */
/*                dea(3,ib) = dea(3,ib) + dedzib                                */
/*                dea(1,ic) = dea(1,ic) + dedxic                                */
/*                dea(2,ic) = dea(2,ic) + dedyic                                */
/*                dea(3,ic) = dea(3,ic) + dedzic                                */
/*                dea(1,id) = dea(1,id) + dedxid                                */
/*                dea(2,id) = dea(2,id) + dedyid                                */
/*                dea(3,id) = dea(3,id) + dedzid                                */
/// c                                                                            */
/// c     increment the internal virial tensor components                        */
/// c                                                                            */
/*                vxx = xad*dedxia + xbd*dedxib + xcd*dedxic                    */
/*                vyx = yad*dedxia + ybd*dedxib + ycd*dedxic                    */
/*                vzx = zad*dedxia + zbd*dedxib + zcd*dedxic                    */
/*                vyy = yad*dedyia + ybd*dedyib + ycd*dedyic                    */
/*                vzy = zad*dedyia + zbd*dedyib + zcd*dedyic                    */
/*                vzz = zad*dedzia + zbd*dedzib + zcd*dedzic                    */
/*                vir(1,1) = vir(1,1) + vxx                                     */
/*                vir(2,1) = vir(2,1) + vyx                                     */
/*                vir(3,1) = vir(3,1) + vzx                                     */
/*                vir(1,2) = vir(1,2) + vyx                                     */
/*                vir(2,2) = vir(2,2) + vyy                                     */
/*                vir(3,2) = vir(3,2) + vzy                                     */
/*                vir(1,3) = vir(1,3) + vzx                                     */
/*                vir(2,3) = vir(2,3) + vzy                                     */
/*                vir(3,3) = vir(3,3) + vzz                                     */
/*             end if                                                           */
/*          end if                                                              */
/*       end do                                                                 */
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP END DO                                                                 */
/* !$OMP END PARALLEL                                                           */
/*       return                                                                 */
/*       end                                                                    */  }
            }
        }
    }
}
