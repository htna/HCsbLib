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
                public static double eimprop_symm
                    ( (int cls, double[] coord) a, (int cls, double[] coord) b, (int cls, double[] coord) c, (int cls, double[] coord) d
                    , double Kpsi, double psi0
                    )
                {
                    double enrg = 0;
                    double[][] coords = new double  [4][] { a.coord, b.coord, c.coord, d.coord };
                    foreach(var conf_symm in kimprop((a.cls,0), (b.cls,1), (c.cls,2), (d.cls,3), Kpsi, psi0))
                    {
                        int ia = conf_symm.a_idx;
                        int ib = conf_symm.b_idx;
                        int ic = conf_symm.c_idx;
                        int id = conf_symm.d_idx;
                        enrg += eimprop
                        ( coords[ia], coords[ib], coords[ic], coords[id]  
                        , conf_symm.Kpsi, conf_symm.psi0
                        );
                    }
                    return enrg;
                }
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
                // idihunit uses the 25.6 convention (default 1/(radian*radian)); dt is in degrees.
/// c                                                                            */
/// c                                                                            */
/// c     ###################################################                    */
/// c     ##  COPYRIGHT (C)  1993  by  Jay William Ponder  ##                    */
/// c     ##              All Rights Reserved              ##                    */
/// c     ###################################################                    */
/// c                                                                            */
/// c     ########################################################               */
/// c     ##                                                    ##               */
/// c     ##  subroutine eimprop  --  improper dihedral energy  ##               */
/// c     ##                                                    ##               */
/// c     ########################################################               */
/// c                                                                            */
/// c                                                                            */
/// c     "eimprop" calculates the improper dihedral potential energy            */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eimprop                                                     */  public static double eimprop
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use energi                                                             */
/*       use group                                                              */
/*       use improp                                                             */
/*       use math                                                               */
/*       use torpot                                                             */
/*       use usage                                                              */
/*       implicit none                                                          */      ( double[] coord_a, double[] coord_b, double[] coord_c, double[] coord_d, Tinker.Prm.Improper improper )
/*                                                                              */  {
/*                                                                              */      return eimprop( coord_a, coord_b, coord_c, coord_d, improper.Kpsi, improper.psi0 );
/*                                                                              */  }
/*                                                                              */  public static double eimprop
/*                                                                              */      ( double[] coord_a, double[] coord_b, double[] coord_c, double[] coord_d
/*                                                                              */      , double Kpsi, double psi0
/*                                                                              */      )
/*                                                                              */  {
/*       integer i,ia,ib,ic,id                                                  */
/*                                                                              */      double e=0,dt      ;
/*                                                                              */      double eps;
/*       real*8 e,eps,dt,fgrp                                                   */
/*       real*8 ideal,force                                                     */      double ideal,force ;
/*       real*8 cosine,sine                                                     */      double cosine,sine ;
/*       real*8 rcb,angle                                                       */      double rcb,angle   ;
/*       real*8 xt,yt,zt                                                        */      double xt,yt,zt    ;
/*       real*8 xu,yu,zu                                                        */      double xu,yu,zu    ;
/*       real*8 xtu,ytu,ztu                                                     */      double xtu,ytu,ztu ;
/*       real*8 rt2,ru2,rtru                                                    */      double rt2,ru2,rtru;
/*       real*8 xia,yia,zia                                                     */      double xia,yia,zia ;
/*       real*8 xib,yib,zib                                                     */      double xib,yib,zib ;
/*       real*8 xic,yic,zic                                                     */      double xic,yic,zic ;
/*       real*8 xid,yid,zid                                                     */      double xid,yid,zid ;
/*       real*8 xba,yba,zba                                                     */      double xba,yba,zba ;
/*       real*8 xcb,ycb,zcb                                                     */      double xcb,ycb,zcb ;
/*       real*8 xdc,ydc,zdc                                                     */      double xdc,ydc,zdc ;
/*       logical proceed                                                        */
/// c                                                                            */
/// c                                                                            */
/// c     zero out improper dihedral energy                                      */
/// c                                                                            */
/*       eid = 0.0d0                                                            */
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
/* !$OMP& shared(eid)                                                           */
/* !$OMP DO reduction(+:eid)                                                    */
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
/// c     calculate the improper dihedral energy                                 */
/// c                                                                            */
/*             e = idihunit * force * dt**2                                     */          e = idihunit * force * (dt*dt);
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*             if (use_group)  e = e * fgrp                                     */
/// c                                                                            */
/// c     increment the total improper dihedral energy                           */
/// c                                                                            */
/*             eid = eid + e                                                    */
/*          end if                                                              */
/*       end do                                                                 */
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP END DO                                                                 */
/* !$OMP END PARALLEL                                                           */
/*       return                                                                 */      return e;
/*       end                                                                    */  }
            }
        }
    }
}
