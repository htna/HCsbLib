#pragma warning disable CS0168 // The variable _____ is declared but never used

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
/// c                                                                            */
/// c                                                                            */
/// c     ###################################################                    */
/// c     ##  COPYRIGHT (C)  1990  by  Jay William Ponder  ##                    */
/// c     ##              All Rights Reserved              ##                    */
/// c     ###################################################                    */
/// c                                                                            */
/// c     ###############################################################        */
/// c     ##                                                           ##        */
/// c     ##  subroutine eangle2  --  atom-by-atom angle bend Hessian  ##        */
/// c     ##                                                           ##        */
/// c     ###############################################################        */
/// c                                                                            */
/// c                                                                            */
/// c     "eangle2" calculates second derivatives of the angle bending           */
/// c     energy for a single atom using a mixture of analytical and             */
/// c     finite difference methods; projected in-plane angles at trigonal       */
/// c     centers, special linear or Fourier angle bending terms are             */
/// c     optionally used                                                        */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eangle2 (i)                                                 */  public static void eangle2
/*       use angbnd                                                             */
/*       use angpot                                                             */
/*       use atoms                                                              */
/*       use group                                                              */
/*       use hessn                                                              */
/*       implicit none                                                          */      ( double[] coord_a, double[] coord_b, double[] coord_c, Tinker.Prm.Angle angle
/*                                                                              */      , ref SMatrix3x3 aa, ref SMatrix3x3 ab, ref SMatrix3x3 ac
/*                                                                              */      , ref SMatrix3x3 ba, ref SMatrix3x3 bb, ref SMatrix3x3 bc
/*                                                                              */      , ref SMatrix3x3 ca, ref SMatrix3x3 cb, ref SMatrix3x3 cc)
/*                                                                              */  {
/*                                                                              */      eangle2(coord_a, coord_b, coord_c, angle.Ktheta, angle.Theta0
/*                                                                              */             , ref aa, ref ab, ref ac, ref ba, ref bb, ref bc, ref ca, ref cb, ref cc);
/*                                                                              */  }
/*       integer i,j,k                                                          */  public static void eangle2
/*       integer ia,ib,ic,id                                                    */      ( double[] coord_a, double[] coord_b, double[] coord_c
/*       real*8 eps,fgrp                                                        */      , double angle_Ktheta, double angle_Theta0
/*       real*8 old,term                                                        */      , ref SMatrix3x3 ia_hess_ia, ref SMatrix3x3 ia_hess_ib, ref SMatrix3x3 ia_hess_ic
/*       real*8, allocatable :: de(:,:)                                         */
/*       real*8, allocatable :: d0(:,:)                                         */      , ref SMatrix3x3 ib_hess_ia, ref SMatrix3x3 ib_hess_ib, ref SMatrix3x3 ib_hess_ic
/*       logical proceed                                                        */      , ref SMatrix3x3 ic_hess_ia, ref SMatrix3x3 ic_hess_ib, ref SMatrix3x3 ic_hess_ic
/*       logical twosided                                                       */  ) {
/// c                                                                            */
/// c                                                                            */
/// c     compute analytical angle bending Hessian elements                      */
/// c                                                                            */
/*       call eangle2a (i)                                                      */
/// c                                                                            */
/// c     set stepsize for derivatives and default group weight                  */
/// c                                                                            */
/*       eps = 1.0d-5                                                           */
/*       fgrp = 1.0d0                                                           */
/*       twosided = .false.                                                     */
/*       if (n .le. 50)  twosided = .true.                                      */
/// c                                                                            */
/// c     perform dynamic allocation of some local arrays                        */
/// c                                                                            */
/*       allocate (de(3,n))                                                     */
/*       allocate (d0(3,n))                                                     */
/// c                                                                            */
/// c     calculate numerical in-plane bend Hessian for current atom             */
/// c                                                                            */
/*       do k = 1, nangle                                                       */
/*          proceed = .false.                                                   */
/*          if (angtyp(k) .eq. 'IN-PLANE') then                                 */
/*             ia = iang(1,k)                                                   */
/*             ib = iang(2,k)                                                   */
/*             ic = iang(3,k)                                                   */
/*             id = iang(4,k)                                                   */
/*             proceed = (i.eq.ia .or. i.eq.ib .or. i.eq.ic .or. i.eq.id)       */
/*             if (proceed .and. use_group)                                     */
/*      &         call groups (proceed,fgrp,ia,ib,ic,id,0,0)                    */
/*          end if                                                              */
/*          if (proceed) then                                                   */
/*             term = fgrp / eps                                                */
/// c                                                                            */
/// c     find first derivatives for the base structure                          */
/// c                                                                            */
/*             if (.not. twosided) then                                         */
/*                call eangle2b (k,de)                                          */
/*                do j = 1, 3                                                   */
/*                   d0(j,ia) = de(j,ia)                                        */
/*                   d0(j,ib) = de(j,ib)                                        */
/*                   d0(j,ic) = de(j,ic)                                        */
/*                   d0(j,id) = de(j,id)                                        */
/*                end do                                                        */
/*             end if                                                           */
/// c                                                                            */
/// c     find numerical x-components via perturbed structures                   */
/// c                                                                            */
/*             old = x(i)                                                       */
/*             if (twosided) then                                               */
/*                x(i) = x(i) - 0.5d0*eps                                       */
/*                call eangle2b (k,de)                                          */
/*                do j = 1, 3                                                   */
/*                   d0(j,ia) = de(j,ia)                                        */
/*                   d0(j,ib) = de(j,ib)                                        */
/*                   d0(j,ic) = de(j,ic)                                        */
/*                   d0(j,id) = de(j,id)                                        */
/*                end do                                                        */
/*             end if                                                           */
/*             x(i) = x(i) + eps                                                */
/*             call eangle2b (k,de)                                             */
/*             x(i) = old                                                       */
/*             do j = 1, 3                                                      */
/*                hessx(j,ia) = hessx(j,ia) + term*(de(j,ia)-d0(j,ia))          */
/*                hessx(j,ib) = hessx(j,ib) + term*(de(j,ib)-d0(j,ib))          */
/*                hessx(j,ic) = hessx(j,ic) + term*(de(j,ic)-d0(j,ic))          */
/*                hessx(j,id) = hessx(j,id) + term*(de(j,id)-d0(j,id))          */
/*             end do                                                           */
/// c                                                                            */
/// c     find numerical y-components via perturbed structures                   */
/// c                                                                            */
/*             old = y(i)                                                       */
/*             if (twosided) then                                               */
/*                y(i) = y(i) - 0.5d0*eps                                       */
/*                call eangle2b (k,de)                                          */
/*                do j = 1, 3                                                   */
/*                   d0(j,ia) = de(j,ia)                                        */
/*                   d0(j,ib) = de(j,ib)                                        */
/*                   d0(j,ic) = de(j,ic)                                        */
/*                   d0(j,id) = de(j,id)                                        */
/*                end do                                                        */
/*             end if                                                           */
/*             y(i) = y(i) + eps                                                */
/*             call eangle2b (k,de)                                             */
/*             y(i) = old                                                       */
/*             do j = 1, 3                                                      */
/*                hessy(j,ia) = hessy(j,ia) + term*(de(j,ia)-d0(j,ia))          */
/*                hessy(j,ib) = hessy(j,ib) + term*(de(j,ib)-d0(j,ib))          */
/*                hessy(j,ic) = hessy(j,ic) + term*(de(j,ic)-d0(j,ic))          */
/*                hessy(j,id) = hessy(j,id) + term*(de(j,id)-d0(j,id))          */
/*             end do                                                           */
/// c                                                                            */
/// c     find numerical z-components via perturbed structures                   */
/// c                                                                            */
/*             old = z(i)                                                       */
/*             if (twosided) then                                               */
/*                z(i) = z(i) - 0.5d0*eps                                       */
/*                call eangle2b (k,de)                                          */
/*                do j = 1, 3                                                   */
/*                   d0(j,ia) = de(j,ia)                                        */
/*                   d0(j,ib) = de(j,ib)                                        */
/*                   d0(j,ic) = de(j,ic)                                        */
/*                   d0(j,id) = de(j,id)                                        */
/*                end do                                                        */
/*             end if                                                           */
/*             z(i) = z(i) + eps                                                */
/*             call eangle2b (k,de)                                             */
/*             z(i) = old                                                       */
/*             do j = 1, 3                                                      */
/*                hessz(j,ia) = hessz(j,ia) + term*(de(j,ia)-d0(j,ia))          */
/*                hessz(j,ib) = hessz(j,ib) + term*(de(j,ib)-d0(j,ib))          */
/*                hessz(j,ic) = hessz(j,ic) + term*(de(j,ic)-d0(j,ic))          */
/*                hessz(j,id) = hessz(j,id) + term*(de(j,id)-d0(j,id))          */
/*             end do                                                           */
/*          end if                                                              */
/*       end do                                                                 */
/// c                                                                            */
/// c     perform deallocation of some local arrays                              */
/// c                                                                            */
/*       deallocate (de)                                                        */
/*       deallocate (d0)                                                        */
/*       return                                                                 */
/*       end                                                                    */
/// c                                                                            */
/// c                                                                            */
/// c     ##################################################################     */
/// c     ##                                                              ##     */
/// c     ##  subroutine eangle2a  --  angle bending Hessian; analytical  ##     */
/// c     ##                                                              ##     */
/// c     ##################################################################     */
/// c                                                                            */
/// c                                                                            */
/// c     "eangle2a" calculates bond angle bending potential energy              */
/// c     second derivatives with respect to Cartesian coordinates               */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eangle2a (iatom)                                            */
/*       use angbnd                                                             */
/*       use angpot                                                             */
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use group                                                              */
/*       use hessn                                                              */
/*       use math                                                               */
/*       implicit none                                                          */
/*       integer i,iatom                                                        */
/*       integer ia,ib,ic                                                       */
/*       real*8 eps,seps                                                        */
/*       real*8 ideal,force                                                     */      double ideal,force;
/*                                                                              */      double eps,seps;
/*       real*8 fold,factor,dot                                                 */      double fold,factor,dot;
/*       real*8 cosine,sine                                                     */      double cosine,sine;
/*       real*8 angle,fgrp                                                      */      double angle,fgrp;
/*       real*8 dt,dt2,dt3,dt4                                                  */      double dt,dt2,dt3,dt4;
/*       real*8 xia,yia,zia                                                     */      double xia,yia,zia;
/*       real*8 xib,yib,zib                                                     */      double xib,yib,zib;
/*       real*8 xic,yic,zic                                                     */      double xic,yic,zic;
/*       real*8 xab,yab,zab                                                     */      double xab,yab,zab;
/*       real*8 xcb,ycb,zcb                                                     */      double xcb,ycb,zcb;
/*       real*8 rab2,rcb2                                                       */      double rab2,rcb2;
/*       real*8 xpo,ypo,zpo                                                     */      double xpo,ypo,zpo;
/*       real*8 xp,yp,zp,rp,rp2                                                 */      double xp,yp,zp,rp,rp2;
/*       real*8 xrab,yrab,zrab                                                  */      double xrab,yrab,zrab;
/*       real*8 xrcb,yrcb,zrcb                                                  */      double xrcb,yrcb,zrcb;
/*       real*8 xabp,yabp,zabp                                                  */      double xabp,yabp,zabp;
/*       real*8 xcbp,ycbp,zcbp                                                  */      double xcbp,ycbp,zcbp;
/*       real*8 deddt,d2eddt2                                                   */      double deddt,d2eddt2;
/*       real*8 terma,termc                                                     */      double terma,termc;
/*       real*8 ddtdxia,ddtdyia,ddtdzia                                         */      double ddtdxia,ddtdyia,ddtdzia;
/*       real*8 ddtdxib,ddtdyib,ddtdzib                                         */      double ddtdxib,ddtdyib,ddtdzib;
/*       real*8 ddtdxic,ddtdyic,ddtdzic                                         */      double ddtdxic,ddtdyic,ddtdzic;
/*       real*8 dxiaxia,dxiayia,dxiazia                                         */      double dxiaxia,dxiayia,dxiazia;
/*       real*8 dxibxib,dxibyib,dxibzib                                         */      double dxibxib,dxibyib,dxibzib;
/*       real*8 dxicxic,dxicyic,dxiczic                                         */      double dxicxic,dxicyic,dxiczic;
/*       real*8 dyiayia,dyiazia,dziazia                                         */      double dyiayia,dyiazia,dziazia;
/*       real*8 dyibyib,dyibzib,dzibzib                                         */      double dyibyib,dyibzib,dzibzib;
/*       real*8 dyicyic,dyiczic,dziczic                                         */      double dyicyic,dyiczic,dziczic;
/*       real*8 dxibxia,dxibyia,dxibzia                                         */      double dxibxia,dxibyia,dxibzia;
/*       real*8 dyibxia,dyibyia,dyibzia                                         */      double dyibxia,dyibyia,dyibzia;
/*       real*8 dzibxia,dzibyia,dzibzia                                         */      double dzibxia,dzibyia,dzibzia;
/*       real*8 dxibxic,dxibyic,dxibzic                                         */      double dxibxic,dxibyic,dxibzic;
/*       real*8 dyibxic,dyibyic,dyibzic                                         */      double dyibxic,dyibyic,dyibzic;
/*       real*8 dzibxic,dzibyic,dzibzic                                         */      double dzibxic,dzibyic,dzibzic;
/*       real*8 dxiaxic,dxiayic,dxiazic                                         */      double dxiaxic,dxiayic,dxiazic;
/*       real*8 dyiaxic,dyiayic,dyiazic                                         */      double dyiaxic,dyiayic,dyiazic;
/*       real*8 dziaxic,dziayic,dziazic                                         */      double dziaxic,dziayic,dziazic;
/*       logical proceed,linear                                                 */      bool linear;
/// c                                                                            */
/// c                                                                            */
/// c     set tolerance for minimum distance and angle values                    */
/// c                                                                            */
/*       eps = 0.0001d0                                                         */      eps = 0.0001;
/*       seps = sqrt(eps)                                                       */      seps = sqrt(eps);
/// c                                                                            */
/// c     calculate the bond angle bending energy term                           */
/// c                                                                            */
/*       do i = 1, nangle                                                       */
/*          ia = iang(1,i)                                                      */
/*          ib = iang(2,i)                                                      */
/*          ic = iang(3,i)                                                      */
/*          ideal = anat(i)                                                     */      ideal = angle_Theta0;
/*          force = ak(i)                                                       */      force = angle_Ktheta;
/// c                                                                            */
/// c     decide whether to compute the current interaction                      */
/// c                                                                            */
/*          proceed = (iatom.eq.ia .or. iatom.eq.ib .or. iatom.eq.ic)           */
/*          if (proceed .and. use_group)                                        */
/*      &      call groups (proceed,fgrp,ia,ib,ic,0,0,0)                        */
/// c                                                                            */
/// c     get the coordinates of the atoms in the angle                          */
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
/// c                                                                            */
/// c     compute the bond angle bending Hessian elements                        */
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
/*                xp = ycb*zab - zcb*yab                                        */         xp = ycb*zab - zcb*yab;
/*                yp = zcb*xab - xcb*zab                                        */         yp = zcb*xab - xcb*zab;
/*                zp = xcb*yab - ycb*xab                                        */         zp = xcb*yab - ycb*xab;
/*                rp = sqrt(max(xp*xp+yp*yp+zp*zp,eps))                         */          rp = sqrt(max(xp*xp+yp*yp+zp*zp,eps));
/*                dot = xab*xcb + yab*ycb + zab*zcb                             */         dot = xab*xcb + yab*ycb + zab*zcb;
/*                cosine = dot / sqrt(rab2*rcb2)                                */         cosine = dot / sqrt(rab2*rcb2);
/*                cosine = min(1.0d0,max(-1.0d0,cosine))                        */         cosine = min(1.0,max(-1.0,cosine));
/*                angle = radian * acos(cosine)                                 */         angle = radian * acos(cosine);
/// c                                                                            */
/// c     get the master chain rule terms for derivatives                        */
/// c                                                                            */
/*                if (angtyp(i) .eq. 'HARMONIC') then                           */
/*                   dt = angle - ideal                                         */          dt = angle - ideal;
/*                   dt2 = dt * dt                                              */          dt2 = dt * dt ;
/*                   dt3 = dt2 * dt                                             */          dt3 = dt2 * dt;
/*                   dt4 = dt3 * dt                                             */          dt4 = dt3 * dt;
/*                   deddt = angunit * force * dt * radian                      */          deddt = angunit * force * dt * radian
/*      &                       * (2.0d0 + 3.0d0*cang*dt + 4.0d0*qang*dt2       */                    * (2.0 + 3.0*cang*dt + 4.0*qang*dt2
/*      &                            + 5.0d0*pang*dt3 + 6.0d0*sang*dt4)         */                        + 5.0*pang*dt3 + 6.0*sang*dt4);
/*                   d2eddt2 = angunit * force * radian**2                      */          d2eddt2 = angunit * force * (radian*radian)
/*      &                     * (2.0d0 + 6.0d0*cang*dt + 12.0d0*qang*dt2        */                   * (2.0 + 6.0*cang*dt + 12.0*qang*dt2
/*      &                          + 20.0d0*pang*dt3 + 30.0d0*sang*dt4)         */                       + 20.0*pang*dt3 + 30.0*sang*dt4);
/*                else if (angtyp(i) .eq. 'LINEAR') then                        */
/*                   factor = 2.0d0 * angunit * radian**2                       */
/*                   sine = sqrt(1.0d0-cosine*cosine)                           */
/*                   deddt = -factor * force * sine                             */
/*                   d2eddt2 = -factor * force * cosine                         */
/*                else if (angtyp(i) .eq. 'FOURIER') then                       */
/*                   fold = afld(i)                                             */
/*                   factor = 2.0d0 * angunit * (radian**2/fold)                */
/*                   cosine = cos((fold*angle-ideal)/radian)                    */
/*                   sine = sin((fold*angle-ideal)/radian)                      */
/*                   deddt = -factor * force * sine                             */
/*                   d2eddt2 = -factor * force * fold * cosine                  */
/*                end if                                                        */
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*                if (use_group) then                                           */
/*                   deddt = deddt * fgrp                                       */
/*                   d2eddt2 = d2eddt2 * fgrp                                   */
/*                end if                                                        */
/// c                                                                            */
/// c     construct an orthogonal direction for linear angles                    */
/// c                                                                            */
/*                linear = .false.                                              */          linear = false;
/*                if (rp .le. seps) then                                        */          if (rp <= seps) {
/*                   linear = .true.                                            */             linear = true;
/*                   if (xab.ne.0.0d0 .and. yab.ne.0.0d0) then                  */             if (xab != 0.0 && yab != 0.0) {
/*                      xp = -yab                                               */                xp = -yab;
/*                      yp = xab                                                */                yp = xab ;
/*                      zp = 0.0d0                                              */                zp = 0.0 ;
/*                   else if (xab.eq.0.0d0 .and. yab.eq.0.0d0) then             */             } else if (xab == 0.0 && yab == 0.0) {
/*                      xp = 1.0d0                                              */                xp = 1.0;
/*                      yp = 0.0d0                                              */                yp = 0.0;
/*                      zp = 0.0d0                                              */                zp = 0.0;
/*                   else if (xab.ne.0.0d0 .and. yab.eq.0.0d0) then             */             } else if (xab != 0.0 && yab == 0.0) {
/*                      xp = 0.0d0                                              */                xp = 0.0;
/*                      yp = 1.0d0                                              */                yp = 1.0;
/*                      zp = 0.0d0                                              */                zp = 0.0;
/*                   else if (xab.eq.0.0d0 .and. yab.ne.0.0d0) then             */             } else if (xab == 0.0 && yab != 0.0) {
/*                      xp = 1.0d0                                              */                xp = 1.0;
/*                      yp = 0.0d0                                              */                yp = 0.0;
/*                      zp = 0.0d0                                              */                zp = 0.0;
/*                   end if                                                     */             }
/*                   rp = sqrt(xp*xp + yp*yp + zp*zp)                           */             rp = sqrt(xp*xp + yp*yp + zp*zp);
/*                end if                                                        */          }
/// c                                                                            */
/// c     first derivatives of bond angle with respect to coordinates            */
/// c                                                                            */
/*    10          continue                                                      */          label_10:
/*                terma = -1.0d0 / (rab2*rp)                                    */          terma = -1.0 / (rab2*rp);
/*                termc = 1.0d0 / (rcb2*rp)                                     */          termc = 1.0 / (rcb2*rp);
/*                ddtdxia = terma * (yab*zp-zab*yp)                             */          ddtdxia = terma * (yab*zp-zab*yp);
/*                ddtdyia = terma * (zab*xp-xab*zp)                             */          ddtdyia = terma * (zab*xp-xab*zp);
/*                ddtdzia = terma * (xab*yp-yab*xp)                             */          ddtdzia = terma * (xab*yp-yab*xp);
/*                ddtdxic = termc * (ycb*zp-zcb*yp)                             */          ddtdxic = termc * (ycb*zp-zcb*yp);
/*                ddtdyic = termc * (zcb*xp-xcb*zp)                             */          ddtdyic = termc * (zcb*xp-xcb*zp);
/*                ddtdzic = termc * (xcb*yp-ycb*xp)                             */          ddtdzic = termc * (xcb*yp-ycb*xp);
/*                ddtdxib = -ddtdxia - ddtdxic                                  */          ddtdxib = -ddtdxia - ddtdxic;
/*                ddtdyib = -ddtdyia - ddtdyic                                  */          ddtdyib = -ddtdyia - ddtdyic;
/*                ddtdzib = -ddtdzia - ddtdzic                                  */          ddtdzib = -ddtdzia - ddtdzic;
/// c                                                                            */
/// c     abbreviations used in defining chain rule terms                        */
/// c                                                                            */
/*                xrab = 2.0d0 * xab / rab2                                     */          xrab = 2.0 * xab / rab2;
/*                yrab = 2.0d0 * yab / rab2                                     */          yrab = 2.0 * yab / rab2;
/*                zrab = 2.0d0 * zab / rab2                                     */          zrab = 2.0 * zab / rab2;
/*                xrcb = 2.0d0 * xcb / rcb2                                     */          xrcb = 2.0 * xcb / rcb2;
/*                yrcb = 2.0d0 * ycb / rcb2                                     */          yrcb = 2.0 * ycb / rcb2;
/*                zrcb = 2.0d0 * zcb / rcb2                                     */          zrcb = 2.0 * zcb / rcb2;
/*                rp2 = 1.0d0 / (rp*rp)                                         */          rp2 = 1.0 / (rp*rp);
/*                xabp = (yab*zp-zab*yp) * rp2                                  */          xabp = (yab*zp-zab*yp) * rp2;
/*                yabp = (zab*xp-xab*zp) * rp2                                  */          yabp = (zab*xp-xab*zp) * rp2;
/*                zabp = (xab*yp-yab*xp) * rp2                                  */          zabp = (xab*yp-yab*xp) * rp2;
/*                xcbp = (ycb*zp-zcb*yp) * rp2                                  */          xcbp = (ycb*zp-zcb*yp) * rp2;
/*                ycbp = (zcb*xp-xcb*zp) * rp2                                  */          ycbp = (zcb*xp-xcb*zp) * rp2;
/*                zcbp = (xcb*yp-ycb*xp) * rp2                                  */          zcbp = (xcb*yp-ycb*xp) * rp2;
/// c                                                                            */
/// c     chain rule terms for second derivative components                      */
/// c                                                                            */
/*                dxiaxia = terma*(xab*xcb-dot) + ddtdxia*(xcbp-xrab)           */          dxiaxia = terma*(xab*xcb-dot) + ddtdxia*(xcbp-xrab);
/*                dxiayia = terma*(zp+yab*xcb) + ddtdxia*(ycbp-yrab)            */          dxiayia = terma*(zp+yab*xcb) + ddtdxia*(ycbp-yrab) ;
/*                dxiazia = terma*(zab*xcb-yp) + ddtdxia*(zcbp-zrab)            */          dxiazia = terma*(zab*xcb-yp) + ddtdxia*(zcbp-zrab) ;
/*                dyiayia = terma*(yab*ycb-dot) + ddtdyia*(ycbp-yrab)           */          dyiayia = terma*(yab*ycb-dot) + ddtdyia*(ycbp-yrab);
/*                dyiazia = terma*(xp+zab*ycb) + ddtdyia*(zcbp-zrab)            */          dyiazia = terma*(xp+zab*ycb) + ddtdyia*(zcbp-zrab) ;
/*                dziazia = terma*(zab*zcb-dot) + ddtdzia*(zcbp-zrab)           */          dziazia = terma*(zab*zcb-dot) + ddtdzia*(zcbp-zrab);
/*                dxicxic = termc*(dot-xab*xcb) - ddtdxic*(xabp+xrcb)           */          dxicxic = termc*(dot-xab*xcb) - ddtdxic*(xabp+xrcb);
/*                dxicyic = termc*(zp-ycb*xab) - ddtdxic*(yabp+yrcb)            */          dxicyic = termc*(zp-ycb*xab) - ddtdxic*(yabp+yrcb) ;
/*                dxiczic = -termc*(yp+zcb*xab) - ddtdxic*(zabp+zrcb)           */          dxiczic = -termc*(yp+zcb*xab) - ddtdxic*(zabp+zrcb);
/*                dyicyic = termc*(dot-yab*ycb) - ddtdyic*(yabp+yrcb)           */          dyicyic = termc*(dot-yab*ycb) - ddtdyic*(yabp+yrcb);
/*                dyiczic = termc*(xp-zcb*yab) - ddtdyic*(zabp+zrcb)            */          dyiczic = termc*(xp-zcb*yab) - ddtdyic*(zabp+zrcb) ;
/*                dziczic = termc*(dot-zab*zcb) - ddtdzic*(zabp+zrcb)           */          dziczic = termc*(dot-zab*zcb) - ddtdzic*(zabp+zrcb);
/*                dxiaxic = terma*(yab*yab+zab*zab) - ddtdxia*xabp              */          dxiaxic = terma*(yab*yab+zab*zab) - ddtdxia*xabp   ;
/*                dxiayic = -terma*xab*yab - ddtdxia*yabp                       */          dxiayic = -terma*xab*yab - ddtdxia*yabp            ;
/*                dxiazic = -terma*xab*zab - ddtdxia*zabp                       */          dxiazic = -terma*xab*zab - ddtdxia*zabp            ;
/*                dyiaxic = -terma*xab*yab - ddtdyia*xabp                       */          dyiaxic = -terma*xab*yab - ddtdyia*xabp            ;
/*                dyiayic = terma*(xab*xab+zab*zab) - ddtdyia*yabp              */          dyiayic = terma*(xab*xab+zab*zab) - ddtdyia*yabp   ;
/*                dyiazic = -terma*yab*zab - ddtdyia*zabp                       */          dyiazic = -terma*yab*zab - ddtdyia*zabp            ;
/*                dziaxic = -terma*xab*zab - ddtdzia*xabp                       */          dziaxic = -terma*xab*zab - ddtdzia*xabp            ;
/*                dziayic = -terma*yab*zab - ddtdzia*yabp                       */          dziayic = -terma*yab*zab - ddtdzia*yabp            ;
/*                dziazic = terma*(xab*xab+yab*yab) - ddtdzia*zabp              */          dziazic = terma*(xab*xab+yab*yab) - ddtdzia*zabp   ;
/// c                                                                            */
/// c     get some second derivative chain rule terms by difference              */
/// c                                                                            */
/*                dxibxia = -dxiaxia - dxiaxic                                  */          dxibxia = -dxiaxia - dxiaxic;
/*                dxibyia = -dxiayia - dyiaxic                                  */          dxibyia = -dxiayia - dyiaxic;
/*                dxibzia = -dxiazia - dziaxic                                  */          dxibzia = -dxiazia - dziaxic;
/*                dyibxia = -dxiayia - dxiayic                                  */          dyibxia = -dxiayia - dxiayic;
/*                dyibyia = -dyiayia - dyiayic                                  */          dyibyia = -dyiayia - dyiayic;
/*                dyibzia = -dyiazia - dziayic                                  */          dyibzia = -dyiazia - dziayic;
/*                dzibxia = -dxiazia - dxiazic                                  */          dzibxia = -dxiazia - dxiazic;
/*                dzibyia = -dyiazia - dyiazic                                  */          dzibyia = -dyiazia - dyiazic;
/*                dzibzia = -dziazia - dziazic                                  */          dzibzia = -dziazia - dziazic;
/*                dxibxic = -dxicxic - dxiaxic                                  */          dxibxic = -dxicxic - dxiaxic;
/*                dxibyic = -dxicyic - dxiayic                                  */          dxibyic = -dxicyic - dxiayic;
/*                dxibzic = -dxiczic - dxiazic                                  */          dxibzic = -dxiczic - dxiazic;
/*                dyibxic = -dxicyic - dyiaxic                                  */          dyibxic = -dxicyic - dyiaxic;
/*                dyibyic = -dyicyic - dyiayic                                  */          dyibyic = -dyicyic - dyiayic;
/*                dyibzic = -dyiczic - dyiazic                                  */          dyibzic = -dyiczic - dyiazic;
/*                dzibxic = -dxiczic - dziaxic                                  */          dzibxic = -dxiczic - dziaxic;
/*                dzibyic = -dyiczic - dziayic                                  */          dzibyic = -dyiczic - dziayic;
/*                dzibzic = -dziczic - dziazic                                  */          dzibzic = -dziczic - dziazic;
/*                dxibxib = -dxibxia - dxibxic                                  */          dxibxib = -dxibxia - dxibxic;
/*                dxibyib = -dxibyia - dxibyic                                  */          dxibyib = -dxibyia - dxibyic;
/*                dxibzib = -dxibzia - dxibzic                                  */          dxibzib = -dxibzia - dxibzic;
/*                dyibyib = -dyibyia - dyibyic                                  */          dyibyib = -dyibyia - dyibyic;
/*                dyibzib = -dyibzia - dyibzic                                  */          dyibzib = -dyibzia - dyibzic;
/*                dzibzib = -dzibzia - dzibzic                                  */          dzibzib = -dzibzia - dzibzic;
/// c                                                                            */
/// c     increment diagonal and off-diagonal Hessian elements                   */
/// c                                                                            */
/*                if (ia .eq. iatom) then                                       */          //if (ia .eq. iatom) then
/*                   hessx(1,ia) = hessx(1,ia) + deddt*dxiaxia                  */             ia_hess_ia[0,1-1] = ia_hess_ia[0,1-1] + deddt*dxiaxia
/*      &                               + d2eddt2*ddtdxia*ddtdxia               */                                                                   + d2eddt2*ddtdxia*ddtdxia ;
/*                   hessx(2,ia) = hessx(2,ia) + deddt*dxiayia                  */             ia_hess_ia[0,2-1] = ia_hess_ia[0,2-1] + deddt*dxiayia
/*      &                               + d2eddt2*ddtdxia*ddtdyia               */                                                                   + d2eddt2*ddtdxia*ddtdyia ;
/*                   hessx(3,ia) = hessx(3,ia) + deddt*dxiazia                  */             ia_hess_ia[0,3-1] = ia_hess_ia[0,3-1] + deddt*dxiazia
/*      &                               + d2eddt2*ddtdxia*ddtdzia               */                                                                   + d2eddt2*ddtdxia*ddtdzia ;
/*                   hessy(1,ia) = hessy(1,ia) + deddt*dxiayia                  */             ia_hess_ia[1,1-1] = ia_hess_ia[1,1-1] + deddt*dxiayia
/*      &                               + d2eddt2*ddtdyia*ddtdxia               */                                                                   + d2eddt2*ddtdyia*ddtdxia ;
/*                   hessy(2,ia) = hessy(2,ia) + deddt*dyiayia                  */             ia_hess_ia[1,2-1] = ia_hess_ia[1,2-1] + deddt*dyiayia
/*      &                               + d2eddt2*ddtdyia*ddtdyia               */                                                                   + d2eddt2*ddtdyia*ddtdyia ;
/*                   hessy(3,ia) = hessy(3,ia) + deddt*dyiazia                  */             ia_hess_ia[1,3-1] = ia_hess_ia[1,3-1] + deddt*dyiazia
/*      &                               + d2eddt2*ddtdyia*ddtdzia               */                                                                   + d2eddt2*ddtdyia*ddtdzia ;
/*                   hessz(1,ia) = hessz(1,ia) + deddt*dxiazia                  */             ia_hess_ia[2,1-1] = ia_hess_ia[2,1-1] + deddt*dxiazia
/*      &                               + d2eddt2*ddtdzia*ddtdxia               */                                                                   + d2eddt2*ddtdzia*ddtdxia ;
/*                   hessz(2,ia) = hessz(2,ia) + deddt*dyiazia                  */             ia_hess_ia[2,2-1] = ia_hess_ia[2,2-1] + deddt*dyiazia
/*      &                               + d2eddt2*ddtdzia*ddtdyia               */                                                                   + d2eddt2*ddtdzia*ddtdyia ;
/*                   hessz(3,ia) = hessz(3,ia) + deddt*dziazia                  */             ia_hess_ia[2,3-1] = ia_hess_ia[2,3-1] + deddt*dziazia
/*      &                               + d2eddt2*ddtdzia*ddtdzia               */                                                                   + d2eddt2*ddtdzia*ddtdzia ;
/*                   hessx(1,ib) = hessx(1,ib) + deddt*dxibxia                  */             ia_hess_ib[0,1-1] = ia_hess_ib[0,1-1] + deddt*dxibxia
/*      &                               + d2eddt2*ddtdxia*ddtdxib               */                                                                   + d2eddt2*ddtdxia*ddtdxib ;
/*                   hessx(2,ib) = hessx(2,ib) + deddt*dyibxia                  */             ia_hess_ib[0,2-1] = ia_hess_ib[0,2-1] + deddt*dyibxia
/*      &                               + d2eddt2*ddtdxia*ddtdyib               */                                                                   + d2eddt2*ddtdxia*ddtdyib ;
/*                   hessx(3,ib) = hessx(3,ib) + deddt*dzibxia                  */             ia_hess_ib[0,3-1] = ia_hess_ib[0,3-1] + deddt*dzibxia
/*      &                               + d2eddt2*ddtdxia*ddtdzib               */                                                                   + d2eddt2*ddtdxia*ddtdzib ;
/*                   hessy(1,ib) = hessy(1,ib) + deddt*dxibyia                  */             ia_hess_ib[1,1-1] = ia_hess_ib[1,1-1] + deddt*dxibyia
/*      &                               + d2eddt2*ddtdyia*ddtdxib               */                                                                   + d2eddt2*ddtdyia*ddtdxib ;
/*                   hessy(2,ib) = hessy(2,ib) + deddt*dyibyia                  */             ia_hess_ib[1,2-1] = ia_hess_ib[1,2-1] + deddt*dyibyia
/*      &                               + d2eddt2*ddtdyia*ddtdyib               */                                                                   + d2eddt2*ddtdyia*ddtdyib ;
/*                   hessy(3,ib) = hessy(3,ib) + deddt*dzibyia                  */             ia_hess_ib[1,3-1] = ia_hess_ib[1,3-1] + deddt*dzibyia
/*      &                               + d2eddt2*ddtdyia*ddtdzib               */                                                                   + d2eddt2*ddtdyia*ddtdzib ;
/*                   hessz(1,ib) = hessz(1,ib) + deddt*dxibzia                  */             ia_hess_ib[2,1-1] = ia_hess_ib[2,1-1] + deddt*dxibzia
/*      &                               + d2eddt2*ddtdzia*ddtdxib               */                                                                   + d2eddt2*ddtdzia*ddtdxib ;
/*                   hessz(2,ib) = hessz(2,ib) + deddt*dyibzia                  */             ia_hess_ib[2,2-1] = ia_hess_ib[2,2-1] + deddt*dyibzia
/*      &                               + d2eddt2*ddtdzia*ddtdyib               */                                                                   + d2eddt2*ddtdzia*ddtdyib ;
/*                   hessz(3,ib) = hessz(3,ib) + deddt*dzibzia                  */             ia_hess_ib[2,3-1] = ia_hess_ib[2,3-1] + deddt*dzibzia
/*      &                               + d2eddt2*ddtdzia*ddtdzib               */                                                                   + d2eddt2*ddtdzia*ddtdzib ;
/*                   hessx(1,ic) = hessx(1,ic) + deddt*dxiaxic                  */             ia_hess_ic[0,1-1] = ia_hess_ic[0,1-1] + deddt*dxiaxic
/*      &                               + d2eddt2*ddtdxia*ddtdxic               */                                                                   + d2eddt2*ddtdxia*ddtdxic ;
/*                   hessx(2,ic) = hessx(2,ic) + deddt*dxiayic                  */             ia_hess_ic[0,2-1] = ia_hess_ic[0,2-1] + deddt*dxiayic
/*      &                               + d2eddt2*ddtdxia*ddtdyic               */                                                                   + d2eddt2*ddtdxia*ddtdyic ;
/*                   hessx(3,ic) = hessx(3,ic) + deddt*dxiazic                  */             ia_hess_ic[0,3-1] = ia_hess_ic[0,3-1] + deddt*dxiazic
/*      &                               + d2eddt2*ddtdxia*ddtdzic               */                                                                   + d2eddt2*ddtdxia*ddtdzic ;
/*                   hessy(1,ic) = hessy(1,ic) + deddt*dyiaxic                  */             ia_hess_ic[1,1-1] = ia_hess_ic[1,1-1] + deddt*dyiaxic
/*      &                               + d2eddt2*ddtdyia*ddtdxic               */                                                                   + d2eddt2*ddtdyia*ddtdxic ;
/*                   hessy(2,ic) = hessy(2,ic) + deddt*dyiayic                  */             ia_hess_ic[1,2-1] = ia_hess_ic[1,2-1] + deddt*dyiayic
/*      &                               + d2eddt2*ddtdyia*ddtdyic               */                                                                   + d2eddt2*ddtdyia*ddtdyic ;
/*                   hessy(3,ic) = hessy(3,ic) + deddt*dyiazic                  */             ia_hess_ic[1,3-1] = ia_hess_ic[1,3-1] + deddt*dyiazic
/*      &                               + d2eddt2*ddtdyia*ddtdzic               */                                                                   + d2eddt2*ddtdyia*ddtdzic ;
/*                   hessz(1,ic) = hessz(1,ic) + deddt*dziaxic                  */             ia_hess_ic[2,1-1] = ia_hess_ic[2,1-1] + deddt*dziaxic
/*      &                               + d2eddt2*ddtdzia*ddtdxic               */                                                                   + d2eddt2*ddtdzia*ddtdxic ;
/*                   hessz(2,ic) = hessz(2,ic) + deddt*dziayic                  */             ia_hess_ic[2,2-1] = ia_hess_ic[2,2-1] + deddt*dziayic
/*      &                               + d2eddt2*ddtdzia*ddtdyic               */                                                                   + d2eddt2*ddtdzia*ddtdyic ;
/*                   hessz(3,ic) = hessz(3,ic) + deddt*dziazic                  */             ia_hess_ic[2,3-1] = ia_hess_ic[2,3-1] + deddt*dziazic
/*      &                               + d2eddt2*ddtdzia*ddtdzic               */                                                                   + d2eddt2*ddtdzia*ddtdzic ;
/*                else if (ib .eq. iatom) then                                  */          //else if (ib .eq. iatom) then
/*                   hessx(1,ib) = hessx(1,ib) + deddt*dxibxib                  */             ib_hess_ib[0,1-1] = ib_hess_ib[0,1-1] + deddt*dxibxib   
/*      &                               + d2eddt2*ddtdxib*ddtdxib               */                                                                   + d2eddt2*ddtdxib*ddtdxib ;
/*                   hessx(2,ib) = hessx(2,ib) + deddt*dxibyib                  */             ib_hess_ib[0,2-1] = ib_hess_ib[0,2-1] + deddt*dxibyib   
/*      &                               + d2eddt2*ddtdxib*ddtdyib               */                                                                   + d2eddt2*ddtdxib*ddtdyib ;
/*                   hessx(3,ib) = hessx(3,ib) + deddt*dxibzib                  */             ib_hess_ib[0,3-1] = ib_hess_ib[0,3-1] + deddt*dxibzib   
/*      &                               + d2eddt2*ddtdxib*ddtdzib               */                                                                   + d2eddt2*ddtdxib*ddtdzib ;
/*                   hessy(1,ib) = hessy(1,ib) + deddt*dxibyib                  */             ib_hess_ib[1,1-1] = ib_hess_ib[1,1-1] + deddt*dxibyib   
/*      &                               + d2eddt2*ddtdyib*ddtdxib               */                                                                   + d2eddt2*ddtdyib*ddtdxib ;
/*                   hessy(2,ib) = hessy(2,ib) + deddt*dyibyib                  */             ib_hess_ib[1,2-1] = ib_hess_ib[1,2-1] + deddt*dyibyib   
/*      &                               + d2eddt2*ddtdyib*ddtdyib               */                                                                   + d2eddt2*ddtdyib*ddtdyib ;
/*                   hessy(3,ib) = hessy(3,ib) + deddt*dyibzib                  */             ib_hess_ib[1,3-1] = ib_hess_ib[1,3-1] + deddt*dyibzib   
/*      &                               + d2eddt2*ddtdyib*ddtdzib               */                                                                   + d2eddt2*ddtdyib*ddtdzib ;
/*                   hessz(1,ib) = hessz(1,ib) + deddt*dxibzib                  */             ib_hess_ib[2,1-1] = ib_hess_ib[2,1-1] + deddt*dxibzib   
/*      &                               + d2eddt2*ddtdzib*ddtdxib               */                                                                   + d2eddt2*ddtdzib*ddtdxib ;
/*                   hessz(2,ib) = hessz(2,ib) + deddt*dyibzib                  */             ib_hess_ib[2,2-1] = ib_hess_ib[2,2-1] + deddt*dyibzib   
/*      &                               + d2eddt2*ddtdzib*ddtdyib               */                                                                   + d2eddt2*ddtdzib*ddtdyib ;
/*                   hessz(3,ib) = hessz(3,ib) + deddt*dzibzib                  */             ib_hess_ib[2,3-1] = ib_hess_ib[2,3-1] + deddt*dzibzib   
/*      &                               + d2eddt2*ddtdzib*ddtdzib               */                                                                   + d2eddt2*ddtdzib*ddtdzib ;
/*                   hessx(1,ia) = hessx(1,ia) + deddt*dxibxia                  */             ib_hess_ia[0,1-1] = ib_hess_ia[0,1-1] + deddt*dxibxia   
/*      &                               + d2eddt2*ddtdxib*ddtdxia               */                                                                   + d2eddt2*ddtdxib*ddtdxia ;
/*                   hessx(2,ia) = hessx(2,ia) + deddt*dxibyia                  */             ib_hess_ia[0,2-1] = ib_hess_ia[0,2-1] + deddt*dxibyia   
/*      &                               + d2eddt2*ddtdxib*ddtdyia               */                                                                   + d2eddt2*ddtdxib*ddtdyia ;
/*                   hessx(3,ia) = hessx(3,ia) + deddt*dxibzia                  */             ib_hess_ia[0,3-1] = ib_hess_ia[0,3-1] + deddt*dxibzia   
/*      &                               + d2eddt2*ddtdxib*ddtdzia               */                                                                   + d2eddt2*ddtdxib*ddtdzia ;
/*                   hessy(1,ia) = hessy(1,ia) + deddt*dyibxia                  */             ib_hess_ia[1,1-1] = ib_hess_ia[1,1-1] + deddt*dyibxia   
/*      &                               + d2eddt2*ddtdyib*ddtdxia               */                                                                   + d2eddt2*ddtdyib*ddtdxia ;
/*                   hessy(2,ia) = hessy(2,ia) + deddt*dyibyia                  */             ib_hess_ia[1,2-1] = ib_hess_ia[1,2-1] + deddt*dyibyia   
/*      &                               + d2eddt2*ddtdyib*ddtdyia               */                                                                   + d2eddt2*ddtdyib*ddtdyia ;
/*                   hessy(3,ia) = hessy(3,ia) + deddt*dyibzia                  */             ib_hess_ia[1,3-1] = ib_hess_ia[1,3-1] + deddt*dyibzia   
/*      &                               + d2eddt2*ddtdyib*ddtdzia               */                                                                   + d2eddt2*ddtdyib*ddtdzia ;
/*                   hessz(1,ia) = hessz(1,ia) + deddt*dzibxia                  */             ib_hess_ia[2,1-1] = ib_hess_ia[2,1-1] + deddt*dzibxia   
/*      &                               + d2eddt2*ddtdzib*ddtdxia               */                                                                   + d2eddt2*ddtdzib*ddtdxia ;
/*                   hessz(2,ia) = hessz(2,ia) + deddt*dzibyia                  */             ib_hess_ia[2,2-1] = ib_hess_ia[2,2-1] + deddt*dzibyia   
/*      &                               + d2eddt2*ddtdzib*ddtdyia               */                                                                   + d2eddt2*ddtdzib*ddtdyia ;
/*                   hessz(3,ia) = hessz(3,ia) + deddt*dzibzia                  */             ib_hess_ia[2,3-1] = ib_hess_ia[2,3-1] + deddt*dzibzia   
/*      &                               + d2eddt2*ddtdzib*ddtdzia               */                                                                   + d2eddt2*ddtdzib*ddtdzia ;
/*                   hessx(1,ic) = hessx(1,ic) + deddt*dxibxic                  */             ib_hess_ic[0,1-1] = ib_hess_ic[0,1-1] + deddt*dxibxic   
/*      &                               + d2eddt2*ddtdxib*ddtdxic               */                                                                   + d2eddt2*ddtdxib*ddtdxic ;
/*                   hessx(2,ic) = hessx(2,ic) + deddt*dxibyic                  */             ib_hess_ic[0,2-1] = ib_hess_ic[0,2-1] + deddt*dxibyic   
/*      &                               + d2eddt2*ddtdxib*ddtdyic               */                                                                   + d2eddt2*ddtdxib*ddtdyic ;
/*                   hessx(3,ic) = hessx(3,ic) + deddt*dxibzic                  */             ib_hess_ic[0,3-1] = ib_hess_ic[0,3-1] + deddt*dxibzic   
/*      &                               + d2eddt2*ddtdxib*ddtdzic               */                                                                   + d2eddt2*ddtdxib*ddtdzic ;
/*                   hessy(1,ic) = hessy(1,ic) + deddt*dyibxic                  */             ib_hess_ic[1,1-1] = ib_hess_ic[1,1-1] + deddt*dyibxic   
/*      &                               + d2eddt2*ddtdyib*ddtdxic               */                                                                   + d2eddt2*ddtdyib*ddtdxic ;
/*                   hessy(2,ic) = hessy(2,ic) + deddt*dyibyic                  */             ib_hess_ic[1,2-1] = ib_hess_ic[1,2-1] + deddt*dyibyic   
/*      &                               + d2eddt2*ddtdyib*ddtdyic               */                                                                   + d2eddt2*ddtdyib*ddtdyic ;
/*                   hessy(3,ic) = hessy(3,ic) + deddt*dyibzic                  */             ib_hess_ic[1,3-1] = ib_hess_ic[1,3-1] + deddt*dyibzic   
/*      &                               + d2eddt2*ddtdyib*ddtdzic               */                                                                   + d2eddt2*ddtdyib*ddtdzic ;
/*                   hessz(1,ic) = hessz(1,ic) + deddt*dzibxic                  */             ib_hess_ic[2,1-1] = ib_hess_ic[2,1-1] + deddt*dzibxic   
/*      &                               + d2eddt2*ddtdzib*ddtdxic               */                                                                   + d2eddt2*ddtdzib*ddtdxic ;
/*                   hessz(2,ic) = hessz(2,ic) + deddt*dzibyic                  */             ib_hess_ic[2,2-1] = ib_hess_ic[2,2-1] + deddt*dzibyic   
/*      &                               + d2eddt2*ddtdzib*ddtdyic               */                                                                   + d2eddt2*ddtdzib*ddtdyic ;
/*                   hessz(3,ic) = hessz(3,ic) + deddt*dzibzic                  */             ib_hess_ic[2,3-1] = ib_hess_ic[2,3-1] + deddt*dzibzic   
/*      &                               + d2eddt2*ddtdzib*ddtdzic               */                                                                   + d2eddt2*ddtdzib*ddtdzic ;
/*                else if (ic .eq. iatom) then                                  */          //else if (ic .eq. iatom) then
/*                   hessx(1,ic) = hessx(1,ic) + deddt*dxicxic                  */             ic_hess_ic[0,1-1] = ic_hess_ic[0,1-1] + deddt*dxicxic   
/*      &                               + d2eddt2*ddtdxic*ddtdxic               */                                                                   + d2eddt2*ddtdxic*ddtdxic ;
/*                   hessx(2,ic) = hessx(2,ic) + deddt*dxicyic                  */             ic_hess_ic[0,2-1] = ic_hess_ic[0,2-1] + deddt*dxicyic   
/*      &                               + d2eddt2*ddtdxic*ddtdyic               */                                                                   + d2eddt2*ddtdxic*ddtdyic ;
/*                   hessx(3,ic) = hessx(3,ic) + deddt*dxiczic                  */             ic_hess_ic[0,3-1] = ic_hess_ic[0,3-1] + deddt*dxiczic   
/*      &                               + d2eddt2*ddtdxic*ddtdzic               */                                                                   + d2eddt2*ddtdxic*ddtdzic ;
/*                   hessy(1,ic) = hessy(1,ic) + deddt*dxicyic                  */             ic_hess_ic[1,1-1] = ic_hess_ic[1,1-1] + deddt*dxicyic   
/*      &                               + d2eddt2*ddtdyic*ddtdxic               */                                                                   + d2eddt2*ddtdyic*ddtdxic ;
/*                   hessy(2,ic) = hessy(2,ic) + deddt*dyicyic                  */             ic_hess_ic[1,2-1] = ic_hess_ic[1,2-1] + deddt*dyicyic   
/*      &                               + d2eddt2*ddtdyic*ddtdyic               */                                                                   + d2eddt2*ddtdyic*ddtdyic ;
/*                   hessy(3,ic) = hessy(3,ic) + deddt*dyiczic                  */             ic_hess_ic[1,3-1] = ic_hess_ic[1,3-1] + deddt*dyiczic   
/*      &                               + d2eddt2*ddtdyic*ddtdzic               */                                                                   + d2eddt2*ddtdyic*ddtdzic ;
/*                   hessz(1,ic) = hessz(1,ic) + deddt*dxiczic                  */             ic_hess_ic[2,1-1] = ic_hess_ic[2,1-1] + deddt*dxiczic   
/*      &                               + d2eddt2*ddtdzic*ddtdxic               */                                                                   + d2eddt2*ddtdzic*ddtdxic ;
/*                   hessz(2,ic) = hessz(2,ic) + deddt*dyiczic                  */             ic_hess_ic[2,2-1] = ic_hess_ic[2,2-1] + deddt*dyiczic   
/*      &                               + d2eddt2*ddtdzic*ddtdyic               */                                                                   + d2eddt2*ddtdzic*ddtdyic ;
/*                   hessz(3,ic) = hessz(3,ic) + deddt*dziczic                  */             ic_hess_ic[2,3-1] = ic_hess_ic[2,3-1] + deddt*dziczic   
/*      &                               + d2eddt2*ddtdzic*ddtdzic               */                                                                   + d2eddt2*ddtdzic*ddtdzic ;
/*                   hessx(1,ib) = hessx(1,ib) + deddt*dxibxic                  */             ic_hess_ib[0,1-1] = ic_hess_ib[0,1-1] + deddt*dxibxic   
/*      &                               + d2eddt2*ddtdxic*ddtdxib               */                                                                   + d2eddt2*ddtdxic*ddtdxib ;
/*                   hessx(2,ib) = hessx(2,ib) + deddt*dyibxic                  */             ic_hess_ib[0,2-1] = ic_hess_ib[0,2-1] + deddt*dyibxic   
/*      &                               + d2eddt2*ddtdxic*ddtdyib               */                                                                   + d2eddt2*ddtdxic*ddtdyib ;
/*                   hessx(3,ib) = hessx(3,ib) + deddt*dzibxic                  */             ic_hess_ib[0,3-1] = ic_hess_ib[0,3-1] + deddt*dzibxic   
/*      &                               + d2eddt2*ddtdxic*ddtdzib               */                                                                   + d2eddt2*ddtdxic*ddtdzib ;
/*                   hessy(1,ib) = hessy(1,ib) + deddt*dxibyic                  */             ic_hess_ib[1,1-1] = ic_hess_ib[1,1-1] + deddt*dxibyic   
/*      &                               + d2eddt2*ddtdyic*ddtdxib               */                                                                   + d2eddt2*ddtdyic*ddtdxib ;
/*                   hessy(2,ib) = hessy(2,ib) + deddt*dyibyic                  */             ic_hess_ib[1,2-1] = ic_hess_ib[1,2-1] + deddt*dyibyic   
/*      &                               + d2eddt2*ddtdyic*ddtdyib               */                                                                   + d2eddt2*ddtdyic*ddtdyib ;
/*                   hessy(3,ib) = hessy(3,ib) + deddt*dzibyic                  */             ic_hess_ib[1,3-1] = ic_hess_ib[1,3-1] + deddt*dzibyic   
/*      &                               + d2eddt2*ddtdyic*ddtdzib               */                                                                   + d2eddt2*ddtdyic*ddtdzib ;
/*                   hessz(1,ib) = hessz(1,ib) + deddt*dxibzic                  */             ic_hess_ib[2,1-1] = ic_hess_ib[2,1-1] + deddt*dxibzic   
/*      &                               + d2eddt2*ddtdzic*ddtdxib               */                                                                   + d2eddt2*ddtdzic*ddtdxib ;
/*                   hessz(2,ib) = hessz(2,ib) + deddt*dyibzic                  */             ic_hess_ib[2,2-1] = ic_hess_ib[2,2-1] + deddt*dyibzic   
/*      &                               + d2eddt2*ddtdzic*ddtdyib               */                                                                   + d2eddt2*ddtdzic*ddtdyib ;
/*                   hessz(3,ib) = hessz(3,ib) + deddt*dzibzic                  */             ic_hess_ib[2,3-1] = ic_hess_ib[2,3-1] + deddt*dzibzic   
/*      &                               + d2eddt2*ddtdzic*ddtdzib               */                                                                   + d2eddt2*ddtdzic*ddtdzib ;
/*                   hessx(1,ia) = hessx(1,ia) + deddt*dxiaxic                  */             ic_hess_ia[0,1-1] = ic_hess_ia[0,1-1] + deddt*dxiaxic   
/*      &                               + d2eddt2*ddtdxic*ddtdxia               */                                                                   + d2eddt2*ddtdxic*ddtdxia ;
/*                   hessx(2,ia) = hessx(2,ia) + deddt*dyiaxic                  */             ic_hess_ia[0,2-1] = ic_hess_ia[0,2-1] + deddt*dyiaxic   
/*      &                               + d2eddt2*ddtdxic*ddtdyia               */                                                                   + d2eddt2*ddtdxic*ddtdyia ;
/*                   hessx(3,ia) = hessx(3,ia) + deddt*dziaxic                  */             ic_hess_ia[0,3-1] = ic_hess_ia[0,3-1] + deddt*dziaxic   
/*      &                               + d2eddt2*ddtdxic*ddtdzia               */                                                                   + d2eddt2*ddtdxic*ddtdzia ;
/*                   hessy(1,ia) = hessy(1,ia) + deddt*dxiayic                  */             ic_hess_ia[1,1-1] = ic_hess_ia[1,1-1] + deddt*dxiayic   
/*      &                               + d2eddt2*ddtdyic*ddtdxia               */                                                                   + d2eddt2*ddtdyic*ddtdxia ;
/*                   hessy(2,ia) = hessy(2,ia) + deddt*dyiayic                  */             ic_hess_ia[1,2-1] = ic_hess_ia[1,2-1] + deddt*dyiayic   
/*      &                               + d2eddt2*ddtdyic*ddtdyia               */                                                                   + d2eddt2*ddtdyic*ddtdyia ;
/*                   hessy(3,ia) = hessy(3,ia) + deddt*dziayic                  */             ic_hess_ia[1,3-1] = ic_hess_ia[1,3-1] + deddt*dziayic   
/*      &                               + d2eddt2*ddtdyic*ddtdzia               */                                                                   + d2eddt2*ddtdyic*ddtdzia ;
/*                   hessz(1,ia) = hessz(1,ia) + deddt*dxiazic                  */             ic_hess_ia[2,1-1] = ic_hess_ia[2,1-1] + deddt*dxiazic   
/*      &                               + d2eddt2*ddtdzic*ddtdxia               */                                                                   + d2eddt2*ddtdzic*ddtdxia ;
/*                   hessz(2,ia) = hessz(2,ia) + deddt*dyiazic                  */             ic_hess_ia[2,2-1] = ic_hess_ia[2,2-1] + deddt*dyiazic   
/*      &                               + d2eddt2*ddtdzic*ddtdyia               */                                                                   + d2eddt2*ddtdzic*ddtdyia ;
/*                   hessz(3,ia) = hessz(3,ia) + deddt*dziazic                  */             ic_hess_ia[2,3-1] = ic_hess_ia[2,3-1] + deddt*dziazic   
/*      &                               + d2eddt2*ddtdzic*ddtdzia               */                                                                   + d2eddt2*ddtdzic*ddtdzia ;
/*                end if                                                        */          //end if                                                
/// c                                                                            */
/// c     construct a second orthogonal direction for linear angles              */
/// c                                                                            */
/*                if (linear) then                                              */          if (linear) {
/*                   linear = .false.                                           */             linear = false;
/*                   xpo = xp                                                   */             xpo = xp;
/*                   ypo = yp                                                   */             ypo = yp;
/*                   zpo = zp                                                   */             zpo = zp;
/*                   xp = ypo*zab - zpo*yab                                     */             xp = ypo*zab - zpo*yab;
/*                   yp = zpo*xab - xpo*zab                                     */             yp = zpo*xab - xpo*zab;
/*                   zp = xpo*yab - ypo*xab                                     */             zp = xpo*yab - ypo*xab;
/*                   rp = sqrt(xp*xp + yp*yp + zp*zp)                           */             rp = sqrt(xp*xp + yp*yp + zp*zp);
/*                   goto 10                                                    */             goto label_10;                                           
/*                end if                                                        */          }
/*             end if                                                           */
/*          end if                                                              */
/*       end do                                                                 */
/*       return                                                                 */
/*       end                                                                    */  }
/// c                                                                            */
/// c                                                                            */
/// c     #################################################################      */
/// c     ##                                                             ##      */
/// c     ##  subroutine eangle2b  --  in-plane bend Hessian; numerical  ##      */
/// c     ##                                                             ##      */
/// c     #################################################################      */
/// c                                                                            */
/// c                                                                            */
/// c     "eangle2b" computes projected in-plane bending first derivatives       */
/// c     for a single angle with respect to Cartesian coordinates;              */
/// c     used in computation of finite difference second derivatives            */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eangle2b (i,de)                                             */
/*       use angbnd                                                             */
/*       use angpot                                                             */
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use math                                                               */
/*       implicit none                                                          */
/*       integer i,ia,ib,ic,id                                                  */
/*       real*8 eps,ideal,force                                                 */
/*       real*8 dot,cosine,angle                                                */
/*       real*8 dt,dt2,dt3,dt4                                                  */
/*       real*8 deddt,term                                                      */
/*       real*8 terma,termc                                                     */
/*       real*8 xia,yia,zia                                                     */
/*       real*8 xib,yib,zib                                                     */
/*       real*8 xic,yic,zic                                                     */
/*       real*8 xid,yid,zid                                                     */
/*       real*8 xad,yad,zad                                                     */
/*       real*8 xbd,ybd,zbd                                                     */
/*       real*8 xcd,ycd,zcd                                                     */
/*       real*8 xip,yip,zip                                                     */
/*       real*8 xap,yap,zap                                                     */
/*       real*8 xcp,ycp,zcp                                                     */
/*       real*8 rap2,rcp2                                                       */
/*       real*8 xt,yt,zt                                                        */
/*       real*8 rt2,ptrt2                                                       */
/*       real*8 xm,ym,zm,rm                                                     */
/*       real*8 delta,delta2                                                    */
/*       real*8 dedxia,dedyia,dedzia                                            */
/*       real*8 dedxib,dedyib,dedzib                                            */
/*       real*8 dedxic,dedyic,dedzic                                            */
/*       real*8 dedxid,dedyid,dedzid                                            */
/*       real*8 dedxip,dedyip,dedzip                                            */
/*       real*8 dpdxia,dpdyia,dpdzia                                            */
/*       real*8 dpdxic,dpdyic,dpdzic                                            */
/*       real*8 de(3,*)                                                         */
/// c                                                                            */
/// c                                                                            */
/// c     set the atom numbers and parameters for this angle                     */
/// c                                                                            */
/*       ia = iang(1,i)                                                         */
/*       ib = iang(2,i)                                                         */
/*       ic = iang(3,i)                                                         */
/*       id = iang(4,i)                                                         */
/*       ideal = anat(i)                                                        */
/*       force = ak(i)                                                          */
/// c                                                                            */
/// c     get the coordinates of the atoms in the angle                          */
/// c                                                                            */
/*       xia = x(ia)                                                            */
/*       yia = y(ia)                                                            */
/*       zia = z(ia)                                                            */
/*       xib = x(ib)                                                            */
/*       yib = y(ib)                                                            */
/*       zib = z(ib)                                                            */
/*       xic = x(ic)                                                            */
/*       yic = y(ic)                                                            */
/*       zic = z(ic)                                                            */
/*       xid = x(id)                                                            */
/*       yid = y(id)                                                            */
/*       zid = z(id)                                                            */
/// c                                                                            */
/// c     zero out the first derivative components                               */
/// c                                                                            */
/*       de(1,ia) = 0.0d0                                                       */
/*       de(2,ia) = 0.0d0                                                       */
/*       de(3,ia) = 0.0d0                                                       */
/*       de(1,ib) = 0.0d0                                                       */
/*       de(2,ib) = 0.0d0                                                       */
/*       de(3,ib) = 0.0d0                                                       */
/*       de(1,ic) = 0.0d0                                                       */
/*       de(2,ic) = 0.0d0                                                       */
/*       de(3,ic) = 0.0d0                                                       */
/*       de(1,id) = 0.0d0                                                       */
/*       de(2,id) = 0.0d0                                                       */
/*       de(3,id) = 0.0d0                                                       */
/// c                                                                            */
/// c     compute the projected in-plane angle gradient                          */
/// c                                                                            */
/*       xad = xia - xid                                                        */
/*       yad = yia - yid                                                        */
/*       zad = zia - zid                                                        */
/*       xbd = xib - xid                                                        */
/*       ybd = yib - yid                                                        */
/*       zbd = zib - zid                                                        */
/*       xcd = xic - xid                                                        */
/*       ycd = yic - yid                                                        */
/*       zcd = zic - zid                                                        */
/*       if (use_polymer) then                                                  */
/*          call image (xad,yad,zad)                                            */
/*          call image (xbd,ybd,zbd)                                            */
/*          call image (xcd,ycd,zcd)                                            */
/*       end if                                                                 */
/*       xt = yad*zcd - zad*ycd                                                 */
/*       yt = zad*xcd - xad*zcd                                                 */
/*       zt = xad*ycd - yad*xcd                                                 */
/*       rt2 = max(xt*xt+yt*yt+zt*zt,eps)                                       */
/*       delta = -(xt*xbd + yt*ybd + zt*zbd) / rt2                              */
/*       xip = xib + xt*delta                                                   */
/*       yip = yib + yt*delta                                                   */
/*       zip = zib + zt*delta                                                   */
/*       xap = xia - xip                                                        */
/*       yap = yia - yip                                                        */
/*       zap = zia - zip                                                        */
/*       xcp = xic - xip                                                        */
/*       ycp = yic - yip                                                        */
/*       zcp = zic - zip                                                        */
/*       if (use_polymer) then                                                  */
/*          call image (xap,yap,zap)                                            */
/*          call image (xcp,ycp,zcp)                                            */
/*       end if                                                                 */
/*       rap2 = max(xap*xap+yap*yap+zap*zap,eps)                                */
/*       rcp2 = max(xcp*xcp+ycp*ycp+zcp*zcp,eps)                                */
/*       xm = ycp*zap - zcp*yap                                                 */
/*       ym = zcp*xap - xcp*zap                                                 */
/*       zm = xcp*yap - ycp*xap                                                 */
/*       rm = sqrt(max(xm*xm+ym*ym+zm*zm,eps))                                  */
/*       dot = xap*xcp + yap*ycp + zap*zcp                                      */
/*       cosine = dot / sqrt(rap2*rcp2)                                         */
/*       cosine = min(1.0d0,max(-1.0d0,cosine))                                 */
/*       angle = radian * acos(cosine)                                          */
/// c                                                                            */
/// c     get the master chain rule term for derivatives                         */
/// c                                                                            */
/*       dt = angle - ideal                                                     */
/*       dt2 = dt * dt                                                          */
/*       dt3 = dt2 * dt                                                         */
/*       dt4 = dt2 * dt2                                                        */
/*       deddt = angunit * force * dt * radian                                  */
/*      &           * (2.0d0 + 3.0d0*cang*dt + 4.0d0*qang*dt2                   */
/*      &                + 5.0d0*pang*dt3 + 6.0d0*sang*dt4)                     */
/// c                                                                            */
/// c     chain rule terms for first derivative components                       */
/// c                                                                            */
/*       terma = -deddt / (rap2*rm)                                             */
/*       termc = deddt / (rcp2*rm)                                              */
/*       dedxia = terma * (yap*zm-zap*ym)                                       */
/*       dedyia = terma * (zap*xm-xap*zm)                                       */
/*       dedzia = terma * (xap*ym-yap*xm)                                       */
/*       dedxic = termc * (ycp*zm-zcp*ym)                                       */
/*       dedyic = termc * (zcp*xm-xcp*zm)                                       */
/*       dedzic = termc * (xcp*ym-ycp*xm)                                       */
/*       dedxip = -dedxia - dedxic                                              */
/*       dedyip = -dedyia - dedyic                                              */
/*       dedzip = -dedzia - dedzic                                              */
/// c                                                                            */
/// c     chain rule components for the projection of the central atom           */
/// c                                                                            */
/*       delta2 = 2.0d0 * delta                                                 */
/*       ptrt2 = (dedxip*xt + dedyip*yt + dedzip*zt) / rt2                      */
/*       term = (zcd*ybd-ycd*zbd) + delta2*(yt*zcd-zt*ycd)                      */
/*       dpdxia = delta*(ycd*dedzip-zcd*dedyip) + term*ptrt2                    */
/*       term = (xcd*zbd-zcd*xbd) + delta2*(zt*xcd-xt*zcd)                      */
/*       dpdyia = delta*(zcd*dedxip-xcd*dedzip) + term*ptrt2                    */
/*       term = (ycd*xbd-xcd*ybd) + delta2*(xt*ycd-yt*xcd)                      */
/*       dpdzia = delta*(xcd*dedyip-ycd*dedxip) + term*ptrt2                    */
/*       term = (yad*zbd-zad*ybd) + delta2*(zt*yad-yt*zad)                      */
/*       dpdxic = delta*(zad*dedyip-yad*dedzip) + term*ptrt2                    */
/*       term = (zad*xbd-xad*zbd) + delta2*(xt*zad-zt*xad)                      */
/*       dpdyic = delta*(xad*dedzip-zad*dedxip) + term*ptrt2                    */
/*       term = (xad*ybd-yad*xbd) + delta2*(yt*xad-xt*yad)                      */
/*       dpdzic = delta*(yad*dedxip-xad*dedyip) + term*ptrt2                    */
/// c                                                                            */
/// c     compute derivative components for this interaction                     */
/// c                                                                            */
/*       dedxia = dedxia + dpdxia                                               */
/*       dedyia = dedyia + dpdyia                                               */
/*       dedzia = dedzia + dpdzia                                               */
/*       dedxib = dedxip                                                        */
/*       dedyib = dedyip                                                        */
/*       dedzib = dedzip                                                        */
/*       dedxic = dedxic + dpdxic                                               */
/*       dedyic = dedyic + dpdyic                                               */
/*       dedzic = dedzic + dpdzic                                               */
/*       dedxid = -dedxia - dedxib - dedxic                                     */
/*       dedyid = -dedyia - dedyib - dedyic                                     */
/*       dedzid = -dedzia - dedzib - dedzic                                     */
/// c                                                                            */
/// c     set the in-plane angle bending first derivatives                       */
/// c                                                                            */
/*       de(1,ia) = dedxia                                                      */
/*       de(2,ia) = dedyia                                                      */
/*       de(3,ia) = dedzia                                                      */
/*       de(1,ib) = dedxib                                                      */
/*       de(2,ib) = dedyib                                                      */
/*       de(3,ib) = dedzib                                                      */
/*       de(1,ic) = dedxic                                                      */
/*       de(2,ic) = dedyic                                                      */
/*       de(3,ic) = dedzic                                                      */
/*       de(1,id) = dedxid                                                      */
/*       de(2,id) = dedyid                                                      */
/*       de(3,id) = dedzid                                                      */
/*       return                                                                 */
/*       end                                                                    */
            }
        }
    }
}
