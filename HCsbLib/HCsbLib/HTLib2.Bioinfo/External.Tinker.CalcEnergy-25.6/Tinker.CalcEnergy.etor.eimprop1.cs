#pragma warning disable CS0168 // CS0168 The variable _____ is declared but never used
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
                public static void eimprop1_symm
                    ( (int cls, double[] coord) a, (int cls, double[] coord) b, (int cls, double[] coord) c, (int cls, double[] coord) d
                    , double Kpsi, double psi0
                    , ref SVector3 forc_a, ref SVector3 forc_b, ref SVector3 forc_c, ref SVector3 forc_d, ref double enrg
                    )
                {
                    double[][] coords = new double  [4][] { a.coord, b.coord, c.coord, d.coord };
                    SVector3[] forces = new SVector3[4];
                    foreach(var conf_symm in kimprop((a.cls,0), (b.cls,1), (c.cls,2), (d.cls,3), Kpsi, psi0))
                    {
                        int ia = conf_symm.a_idx;
                        int ib = conf_symm.b_idx;
                        int ic = conf_symm.c_idx;
                        int id = conf_symm.d_idx;
                        eimprop1
                        ( coords[ia], coords[ib], coords[ic], coords[id]  
                        , conf_symm.Kpsi, conf_symm.psi0
                        , ref forces[ia], ref forces[ib], ref forces[ic], ref forces[id], ref enrg
                        );
                    }
                    {
                        int ia = 0;
                        int ib = 1;
                        int ic = 2;
                        int id = 3;
                        forc_a.UpdateByAdd(forces[ia]);
                        forc_b.UpdateByAdd(forces[ib]);
                        forc_c.UpdateByAdd(forces[ic]);
                        forc_d.UpdateByAdd(forces[id]);
                    }
                }
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
                // The forc arguments accumulate the energy gradient (+dE/dx), as in Tinker.
                // idihunit uses the 25.6 convention (default 1/(radian*radian)); dt is in degrees.
/// c                                                                            */
/// c                                                                            */
/// c     ###################################################                    */
/// c     ##  COPYRIGHT (C)  1993  by  Jay William Ponder  ##                    */
/// c     ##              All Rights Reserved              ##                    */
/// c     ###################################################                    */
/// c                                                                            */
/// c     #################################################################      */
/// c     ##                                                             ##      */
/// c     ##  subroutine eimprop1  --  impr. dihedral energy & gradient  ##      */
/// c     ##                                                             ##      */
/// c     #################################################################      */
/// c                                                                            */
/// c                                                                            */
/// c     "eimprop1" calculates improper dihedral energy and its                 */
/// c     first derivatives with respect to Cartesian coordinates                */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eimprop1                                                    */  public static void eimprop1
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use deriv                                                              */
/*       use energi                                                             */
/*       use group                                                              */
/*       use improp                                                             */
/*       use math                                                               */
/*       use torpot                                                             */
/*       use usage                                                              */
/*       use virial                                                             */
/*       implicit none                                                          */      ( double[] coord_a, double[] coord_b, double[] coord_c, double[] coord_d, Tinker.Prm.Improper improper
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_b, ref SVector3 forc_c, ref SVector3 forc_d, ref double enrg
/*                                                                              */      )
/*                                                                              */  {
/*                                                                              */      eimprop1( coord_a, coord_b, coord_c, coord_d, improper.Kpsi, improper.psi0
/*                                                                              */              , ref forc_a, ref forc_b, ref forc_c, ref forc_d, ref enrg);
/*                                                                              */  }
/*                                                                              */  public static void eimprop1
/*                                                                              */      ( double[] coord_a, double[] coord_b, double[] coord_c, double[] coord_d
/*                                                                              */      , double Kpsi, double psi0
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_b, ref SVector3 forc_c, ref SVector3 forc_d, ref double enrg
/*                                                                              */      )
/*       integer i,ia,ib,ic,id                                                  */  {
/*                                                                              */      double e,term,dedphi            ;
/*                                                                              */      double eps;
/*                                                                              */      double dt,fgrp             ;
/*       real*8 e,eps,fgrp                                                      */
/*       real*8 dt,term                                                         */
/*       real*8 dedphi                                                          */
/*       real*8 ideal,force                                                     */      double ideal,force         ;
/*       real*8 cosine,sine                                                     */      double cosine,sine         ;
/*       real*8 rcb,angle                                                       */      double rcb,angle           ;
/*       real*8 xt,yt,zt                                                        */      double xt,yt,zt            ;
/*       real*8 xu,yu,zu                                                        */      double xu,yu,zu            ;
/*       real*8 xtu,ytu,ztu                                                     */      double xtu,ytu,ztu         ;
/*       real*8 rt2,ru2,rtru                                                    */      double rt2,ru2,rtru        ;
/*       real*8 xia,yia,zia                                                     */      double xia,yia,zia         ;
/*       real*8 xib,yib,zib                                                     */      double xib,yib,zib         ;
/*       real*8 xic,yic,zic                                                     */      double xic,yic,zic         ;
/*       real*8 xid,yid,zid                                                     */      double xid,yid,zid         ;
/*       real*8 xba,yba,zba                                                     */      double xba,yba,zba         ;
/*       real*8 xcb,ycb,zcb                                                     */      double xcb,ycb,zcb         ;
/*       real*8 xdc,ydc,zdc                                                     */      double xdc,ydc,zdc         ;
/*       real*8 xca,yca,zca                                                     */      double xca,yca,zca         ;
/*       real*8 xdb,ydb,zdb                                                     */      double xdb,ydb,zdb         ;
/*       real*8 dedxt,dedyt,dedzt                                               */      double dedxt,dedyt,dedzt   ;
/*       real*8 dedxu,dedyu,dedzu                                               */      double dedxu,dedyu,dedzu   ;
/*       real*8 dedxia,dedyia,dedzia                                            */      double dedxia,dedyia,dedzia;
/*       real*8 dedxib,dedyib,dedzib                                            */      double dedxib,dedyib,dedzib;
/*       real*8 dedxic,dedyic,dedzic                                            */      double dedxic,dedyic,dedzic;
/*       real*8 dedxid,dedyid,dedzid                                            */      double dedxid,dedyid,dedzid;
/*       real*8 vxx,vyy,vzz                                                     */      double vxx,vyy,vzz         ;
/*       real*8 vyx,vzx,vzy                                                     */      double vyx,vzx,vzy         ;
/*       logical proceed                                                        */
/// c                                                                            */
/// c                                                                            */
/// c     zero out energy and first derivative components                        */
/// c                                                                            */
/*       eid = 0.0d0                                                            */
/*       do i = 1, n                                                            */
/*          deid(1,i) = 0.0d0                                                   */
/*          deid(2,i) = 0.0d0                                                   */
/*          deid(3,i) = 0.0d0                                                   */
/*       end do                                                                 */
/*       if (niprop .eq. 0)  return                                             */
/// c                                                                            */
/// c     set tolerance for minimum distance and angle values                    */
/// c                                                                            */
/*       eps = 0.0001d0                                                         */      eps = 0.0001;
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP PARALLEL default(private) shared(niprop,iiprop,use,                    */
/* !$OMP& x,y,z,kprop,vprop,idihunit,eps,use_group,use_polymer)                 */
/* !$OMP& shared(eid,deid,vir)                                                  */
/* !$OMP DO reduction(+:eid,deid,vir)                                           */
/// c                                                                            */
/// c     calculate the improper dihedral angle energy term                      */
/// c                                                                            */
/*       do i = 1, niprop                                                       */
/*          ia = iiprop(1,i)                                                    */
/*          ib = iiprop(2,i)                                                    */
/*          ic = iiprop(3,i)                                                    */
/*          id = iiprop(4,i)                                                    */
/// c                                                                            */
/// c     decide whether to compute the current interaction                      */
/// c                                                                            */
/*          proceed = .true.                                                    */
/*          if (use_group)  call groups (proceed,fgrp,ia,ib,ic,id,0,0)          */
/*          if (proceed)  proceed = (use(ia) .or. use(ib) .or.                  */
/*      &                              use(ic) .or. use(id))                    */
/// c                                                                            */
/// c     compute the value of the improper dihedral angle                       */
/// c                                                                            */
/*          if (proceed) then                                                   */
/*             xia = x(ia)                                                      */      xia = coord_a[0];
/*             yia = y(ia)                                                      */      yia = coord_a[1];
/*             zia = z(ia)                                                      */      zia = coord_a[2];
/*             xib = x(ib)                                                      */      xib = coord_b[0];
/*             yib = y(ib)                                                      */      yib = coord_b[1];
/*             zib = z(ib)                                                      */      zib = coord_b[2];
/*             xic = x(ic)                                                      */      xic = coord_c[0];
/*             yic = y(ic)                                                      */      yic = coord_c[1];
/*             zic = z(ic)                                                      */      zic = coord_c[2];
/*             xid = x(id)                                                      */      xid = coord_d[0];
/*             yid = y(id)                                                      */      yid = coord_d[1];
/*             zid = z(id)                                                      */      zid = coord_d[2];
/*             xba = xib - xia                                                  */      xba = xib - xia ;
/*             yba = yib - yia                                                  */      yba = yib - yia ;
/*             zba = zib - zia                                                  */      zba = zib - zia ;
/*             xcb = xic - xib                                                  */      xcb = xic - xib ;
/*             ycb = yic - yib                                                  */      ycb = yic - yib ;
/*             zcb = zic - zib                                                  */      zcb = zic - zib ;
/*             xdc = xid - xic                                                  */      xdc = xid - xic ;
/*             ydc = yid - yic                                                  */      ydc = yid - yic ;
/*             zdc = zid - zic                                                  */      zdc = zid - zic ;
/*             if (use_polymer) then                                            */
/*                call image (xba,yba,zba)                                      */
/*                call image (xcb,ycb,zcb)                                      */
/*                call image (xdc,ydc,zdc)                                      */
/*             end if                                                           */
/*             rcb = sqrt(max(xcb*xcb+ycb*ycb+zcb*zcb,eps))                     */      rcb = sqrt(max(xcb*xcb+ycb*ycb+zcb*zcb,eps));
/*             xt = yba*zcb - ycb*zba                                           */      xt = yba*zcb - ycb*zba     ;
/*             yt = zba*xcb - zcb*xba                                           */      yt = zba*xcb - zcb*xba     ;
/*             zt = xba*ycb - xcb*yba                                           */      zt = xba*ycb - xcb*yba     ;
/*             xu = ycb*zdc - ydc*zcb                                           */      xu = ycb*zdc - ydc*zcb     ;
/*             yu = zcb*xdc - zdc*xcb                                           */      yu = zcb*xdc - zdc*xcb     ;
/*             zu = xcb*ydc - xdc*ycb                                           */      zu = xcb*ydc - xdc*ycb     ;
/*             xtu = yt*zu - yu*zt                                              */      xtu = yt*zu - yu*zt        ;
/*             ytu = zt*xu - zu*xt                                              */      ytu = zt*xu - zu*xt        ;
/*             ztu = xt*yu - xu*yt                                              */      ztu = xt*yu - xu*yt        ;
/*             rt2 = max(xt*xt+yt*yt+zt*zt,eps)                                 */      rt2 = max(xt*xt+yt*yt+zt*zt,eps);
/*             ru2 = max(xu*xu+yu*yu+zu*zu,eps)                                 */      ru2 = max(xu*xu+yu*yu+zu*zu,eps);
/*             rtru = sqrt(rt2 * ru2)                                           */      rtru = sqrt(rt2 * ru2)     ;
/*             cosine = (xt*xu + yt*yu + zt*zu) / rtru                          */          cosine = (xt*xu + yt*yu + zt*zu) / rtru          ;
/*             sine = (xcb*xtu + ycb*ytu + zcb*ztu) / (rcb*rtru)                */          sine = (xcb*xtu + ycb*ytu + zcb*ztu) / (rcb*rtru);
/*             cosine = min(1.0d0,max(-1.0d0,cosine))                           */          cosine = min(1.0,max(-1.0,cosine))               ;
/*             angle = radian * acos(cosine)                                    */          angle = radian * acos(cosine)                    ;
/*             if (sine .lt. 0.0d0)  angle = -angle                             */          if (sine < 0.0)  angle = -angle                  ;
/// c                                                                            */
/// c     set the improper dihedral parameters for this angle                    */
/// c                                                                            */
/*             ideal = vprop(i)                                                 */          ideal = psi0;
/*             force = kprop(i)                                                 */          force = Kpsi;
/*             if (abs(angle+ideal) .lt. abs(angle-ideal))                      */          if (abs(angle+ideal) < abs(angle-ideal))
/*      &         ideal = -ideal                                                */             ideal = -ideal;
/*             dt = angle - ideal                                               */          dt = angle - ideal;
/*             do while (dt .gt. 180.0d0)                                       */          while (dt > 180.0) {
/*                dt = dt - 360.0d0                                             */             dt = dt - 360.0;
/*             end do                                                           */          }
/*             do while (dt .lt. -180.0d0)                                      */          while (dt < -180.0) {
/*                dt = dt + 360.0d0                                             */             dt = dt + 360.0;
/*             end do                                                           */          }
/// c                                                                            */
/// c     calculate improper energy and master chain rule term                   */
/// c                                                                            */
/*             term = idihunit * force * dt                                     */      term = idihunit * force * dt;
/*             e = term * dt                                                    */          e = term * dt;
/*             dedphi = 2.0d0 * radian * term                                   */          dedphi = 2.0 * radian * term;
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*             if (use_group) then                                              */
/*                e = e * fgrp                                                  */
/*                dedphi = dedphi * fgrp                                        */
/*             end if                                                           */
/// c                                                                            */
/// c     chain rule terms for first derivative components                       */
/// c                                                                            */
/*             xca = xic - xia                                                  */          xca = xic - xia;
/*             yca = yic - yia                                                  */          yca = yic - yia;
/*             zca = zic - zia                                                  */          zca = zic - zia;
/*             xdb = xid - xib                                                  */          xdb = xid - xib;
/*             ydb = yid - yib                                                  */          ydb = yid - yib;
/*             zdb = zid - zib                                                  */          zdb = zid - zib;
/*             if (use_polymer) then                                            */
/*                call image (xca,yca,zca)                                      */
/*                call image (xdb,ydb,zdb)                                      */
/*             end if                                                           */
/*             dedxt = dedphi * (yt*zcb - ycb*zt) / (rt2*rcb)                   */          dedxt = dedphi * (yt*zcb - ycb*zt) / (rt2*rcb) ;
/*             dedyt = dedphi * (zt*xcb - zcb*xt) / (rt2*rcb)                   */          dedyt = dedphi * (zt*xcb - zcb*xt) / (rt2*rcb) ;
/*             dedzt = dedphi * (xt*ycb - xcb*yt) / (rt2*rcb)                   */          dedzt = dedphi * (xt*ycb - xcb*yt) / (rt2*rcb) ;
/*             dedxu = -dedphi * (yu*zcb - ycb*zu) / (ru2*rcb)                  */          dedxu = -dedphi * (yu*zcb - ycb*zu) / (ru2*rcb);
/*             dedyu = -dedphi * (zu*xcb - zcb*xu) / (ru2*rcb)                  */          dedyu = -dedphi * (zu*xcb - zcb*xu) / (ru2*rcb);
/*             dedzu = -dedphi * (xu*ycb - xcb*yu) / (ru2*rcb)                  */          dedzu = -dedphi * (xu*ycb - xcb*yu) / (ru2*rcb);
/// c                                                                            */
/// c     compute first derivative components for this angle                     */
/// c                                                                            */
/*             dedxia = zcb*dedyt - ycb*dedzt                                   */          dedxia = zcb*dedyt - ycb*dedzt                        ;
/*             dedyia = xcb*dedzt - zcb*dedxt                                   */          dedyia = xcb*dedzt - zcb*dedxt                        ;
/*             dedzia = ycb*dedxt - xcb*dedyt                                   */          dedzia = ycb*dedxt - xcb*dedyt                        ;
/*             dedxib = yca*dedzt - zca*dedyt + zdc*dedyu - ydc*dedzu           */          dedxib = yca*dedzt - zca*dedyt + zdc*dedyu - ydc*dedzu;
/*             dedyib = zca*dedxt - xca*dedzt + xdc*dedzu - zdc*dedxu           */          dedyib = zca*dedxt - xca*dedzt + xdc*dedzu - zdc*dedxu;
/*             dedzib = xca*dedyt - yca*dedxt + ydc*dedxu - xdc*dedyu           */          dedzib = xca*dedyt - yca*dedxt + ydc*dedxu - xdc*dedyu;
/*             dedxic = zba*dedyt - yba*dedzt + ydb*dedzu - zdb*dedyu           */          dedxic = zba*dedyt - yba*dedzt + ydb*dedzu - zdb*dedyu;
/*             dedyic = xba*dedzt - zba*dedxt + zdb*dedxu - xdb*dedzu           */          dedyic = xba*dedzt - zba*dedxt + zdb*dedxu - xdb*dedzu;
/*             dedzic = yba*dedxt - xba*dedyt + xdb*dedyu - ydb*dedxu           */          dedzic = yba*dedxt - xba*dedyt + xdb*dedyu - ydb*dedxu;
/*             dedxid = zcb*dedyu - ycb*dedzu                                   */          dedxid = zcb*dedyu - ycb*dedzu                        ;
/*             dedyid = xcb*dedzu - zcb*dedxu                                   */          dedyid = xcb*dedzu - zcb*dedxu                        ;
/*             dedzid = ycb*dedxu - xcb*dedyu                                   */          dedzid = ycb*dedxu - xcb*dedyu                        ;
/// c                                                                            */
/// c     calculate improper dihedral energy and derivatives                     */
/// c                                                                            */
/*             eid = eid + e                                                    */          enrg = enrg + e                   ;
/*             deid(1,ia) = deid(1,ia) + dedxia                                 */          forc_a[1-1] = forc_a[1-1] + dedxia;
/*             deid(2,ia) = deid(2,ia) + dedyia                                 */          forc_a[2-1] = forc_a[2-1] + dedyia;
/*             deid(3,ia) = deid(3,ia) + dedzia                                 */          forc_a[3-1] = forc_a[3-1] + dedzia;
/*             deid(1,ib) = deid(1,ib) + dedxib                                 */          forc_b[1-1] = forc_b[1-1] + dedxib;
/*             deid(2,ib) = deid(2,ib) + dedyib                                 */          forc_b[2-1] = forc_b[2-1] + dedyib;
/*             deid(3,ib) = deid(3,ib) + dedzib                                 */          forc_b[3-1] = forc_b[3-1] + dedzib;
/*             deid(1,ic) = deid(1,ic) + dedxic                                 */          forc_c[1-1] = forc_c[1-1] + dedxic;
/*             deid(2,ic) = deid(2,ic) + dedyic                                 */          forc_c[2-1] = forc_c[2-1] + dedyic;
/*             deid(3,ic) = deid(3,ic) + dedzic                                 */          forc_c[3-1] = forc_c[3-1] + dedzic;
/*             deid(1,id) = deid(1,id) + dedxid                                 */          forc_d[1-1] = forc_d[1-1] + dedxid;
/*             deid(2,id) = deid(2,id) + dedyid                                 */          forc_d[2-1] = forc_d[2-1] + dedyid;
/*             deid(3,id) = deid(3,id) + dedzid                                 */          forc_d[3-1] = forc_d[3-1] + dedzid;
/// c                                                                            */
/// c     increment the internal virial tensor components                        */
/// c                                                                            */
/*             vxx = xcb*(dedxic+dedxid) - xba*dedxia + xdc*dedxid              */
/*             vyx = ycb*(dedxic+dedxid) - yba*dedxia + ydc*dedxid              */
/*             vzx = zcb*(dedxic+dedxid) - zba*dedxia + zdc*dedxid              */
/*             vyy = ycb*(dedyic+dedyid) - yba*dedyia + ydc*dedyid              */
/*             vzy = zcb*(dedyic+dedyid) - zba*dedyia + zdc*dedyid              */
/*             vzz = zcb*(dedzic+dedzid) - zba*dedzia + zdc*dedzid              */
/*             vir(1,1) = vir(1,1) + vxx                                        */
/*             vir(2,1) = vir(2,1) + vyx                                        */
/*             vir(3,1) = vir(3,1) + vzx                                        */
/*             vir(1,2) = vir(1,2) + vyx                                        */
/*             vir(2,2) = vir(2,2) + vyy                                        */
/*             vir(3,2) = vir(3,2) + vzy                                        */
/*             vir(1,3) = vir(1,3) + vzx                                        */
/*             vir(2,3) = vir(2,3) + vzy                                        */
/*             vir(3,3) = vir(3,3) + vzz                                        */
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
