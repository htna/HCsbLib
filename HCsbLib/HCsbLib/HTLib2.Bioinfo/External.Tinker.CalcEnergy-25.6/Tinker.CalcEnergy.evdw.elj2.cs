using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_25_6
    {
        public partial class CalcEnergy
        {
            public partial class evdw
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void elj2
                    ( (double[] coord, Tinker.Prm.Vdw vdw, Tinker.Prm.Vdw14 vdw14) i
                    , (double[] coord, Tinker.Prm.Vdw vdw, Tinker.Prm.Vdw14 vdw14) j
                    , InterType intertype
                    , ref SMatrix3x3 i_hess_i, ref SMatrix3x3 i_hess_j
                    , ref SMatrix3x3 j_hess_i, ref SMatrix3x3 j_hess_j
                    )
                {
                    SMatrix3x3 i0_hess_i0 = default, i0_hess_j0 = default;
                    double i_vdw14_rmin2 = (i.vdw14 != null) ? i.vdw14.Rmin2_14 : i.vdw.Rmin2;
                    double i_vdw14_eps   = (i.vdw14 != null) ? i.vdw14.Eps_14   : i.vdw.Epsilon;
                    double j_vdw14_rmin2 = (j.vdw14 != null) ? j.vdw14.Rmin2_14 : j.vdw.Rmin2;
                    double j_vdw14_eps   = (j.vdw14 != null) ? j.vdw14.Eps_14   : j.vdw.Epsilon;
                    elj2
                    ( i.coord, i.vdw.Rmin2, abs(i.vdw.Epsilon), i_vdw14_rmin2, abs(i_vdw14_eps)   // some force-fields use positive eps
                    , j.coord, j.vdw.Rmin2, abs(j.vdw.Epsilon), j_vdw14_rmin2, abs(j_vdw14_eps)   // some force-fields use positive eps
                    , intertype
                    , ref i0_hess_i0, ref i0_hess_j0
                    );
                    i_hess_i.UpdateByAdd(i0_hess_i0);
                    i_hess_j.UpdateByAdd(i0_hess_j0);
                    j_hess_i.UpdateByAdd(i0_hess_j0.Tr());
                    j_hess_j.UpdateByAdd(i0_hess_i0);
                }
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1990  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ###############################################################       */
/// c     ##                                                           ##       */
/// c     ##  subroutine elj2  --  atom-by-atom Lennard-Jones Hessian  ##       */
/// c     ##                                                           ##       */
/// c     ###############################################################       */
/// c                                                                           */
/// c                                                                           */
/// c     "elj2" calculates the Lennard-Jones 6-12 van der Waals second         */
/// c     derivatives for a single atom at a time                               */
/// c                                                                           */
/// c                                                                           */
/*       subroutine elj2 (i)                                                    */
/*       use warp                                                               */
/*       implicit none                                                          */
/*       integer i                                                              */
/// c                                                                           */
/// c                                                                           */
/// c     choose the method for summing over pairwise interactions              */
/// c                                                                           */
/*       if (use_stophat) then                                                  */
/*          call elj2c (i)                                                      */
/*       else if (use_smooth) then                                              */
/*          call elj2b (i)                                                      */
/*       else                                                                   */
/*          call elj2a (i)                                                      */
/*       end if                                                                 */
/*       return                                                                 */
/*       end                                                                    */
/// c                                                                           */
/// c                                                                           */
/// c     ###############################################################       */
/// c     ##                                                           ##       */
/// c     ##  subroutine elj2a  --  double loop Lennard-Jones Hessian  ##       */
/// c     ##                                                           ##       */
/// c     ###############################################################       */
/// c                                                                           */
/// c                                                                           */
/// c     "elj2a" calculates the Lennard-Jones 6-12 van der Waals second        */
/// c     derivatives using a double loop over relevant atom pairs              */
/// c                                                                           */
/// c                                                                           */
/*       subroutine elj2a (iatom)                                               */  public static void elj2
/*       use atomid                                                             */      ( double[]  coord_i, double rmin2_i, double epsilon_i, double rmin2_14_i, double eps_14_i
/*       use atoms                                                              */      , double[]  coord_j, double rmin2_j, double epsilon_j, double rmin2_14_j, double eps_14_j
/*       use bound                                                              */      , InterType intertype
/*       use cell                                                               */      , ref SMatrix3x3 i_hess_i, ref SMatrix3x3 i_hess_j
/*       use couple                                                             */      )
/*       use group                                                              */  {
/*       use hessn                                                              */      double xred_k = coord_j[0];
/*       use shunt                                                              */      double yred_k = coord_j[1];
/*       use vdw                                                                */      double zred_k = coord_j[2];
/*       use vdwpot                                                             */
/*       implicit none                                                          */
/*       integer i,j,k                                                          */
/*       integer ii,it,iv                                                       */
/*       integer kk,kt,kv                                                       */
/*       integer iatom,jcell                                                    */
/*       integer nlist,list(5)                                                  */
/*       integer, allocatable :: iv14(:)                                        */
/*       real*8 e,de,d2e                                                        */      double e,de,d2e;
/*       real*8 fgrp,p6,p12                                                     */      double p6,p12;
/*       real*8 eps,rv,rdn                                                      */      double eps,rv;
/*       real*8 xi,yi,zi                                                        */      double xi,yi,zi         ;
/*       real*8 xr,yr,zr                                                        */      double xr,yr,zr         ;
/*       real*8 redi,rediv                                                      */
/*       real*8 redk,redkv                                                      */
/*       real*8 redi2,rediv2                                                    */
/*       real*8 rediiv                                                          */
/*       real*8 redik,redivk                                                    */
/*       real*8 redikv,redivkv                                                  */
/*       real*8 rik,rik2,rik3                                                   */      double rik,rik2,rik3    ;
/*       real*8 rik4,rik5                                                       */      double rik4,rik5        ;
/*       real*8 taper,dtaper                                                    */      double taper,dtaper     ;
/*       real*8 d2taper                                                         */      double d2taper          ;
/*       real*8 d2edx,d2edy,d2edz                                               */      double d2edx,d2edy,d2edz;
/*       real*8 term(3,3)                                                       */      SMatrix3x3 term=default ;
/*       real*8, allocatable :: vscale(:)                                       */      double vscale           ;
/*       logical proceed                                                        */
/*       character*6 mode                                                       */
/// c                                                                           */
/// c                                                                           */
/// c     perform dynamic allocation of some local arrays                       */
/// c                                                                           */
/*       allocate (iv14(n))                                                     */
/*       allocate (vscale(n))                                                   */
/// c                                                                           */
/// c     set arrays needed to scale connected atom interactions                */
/// c                                                                           */
/*       do i = 1, n                                                            */
/*          vscale(i) = 1.0d0                                                   */
/*          iv14(i) = 0                                                         */
/*       end do                                                                 */
/// c                                                                           */
/// c     set the coefficients for the switching function                       */
/// c                                                                           */
/*       mode = 'VDW'                                                           */
/*       call switch (mode)                                                     */
/// c                                                                           */
/// c     check to see if the atom of interest is a vdw site                    */
/// c                                                                           */
/*       nlist = 0                                                              */
/*       do k = 1, nvdw                                                         */
/*          if (ivdw(k) .eq. iatom) then                                        */
/*             nlist = nlist + 1                                                */
/*             list(nlist) = iatom                                              */
/*             goto 10                                                          */
/*          end if                                                              */
/*       end do                                                                 */
/*       return                                                                 */
/*    10 continue                                                               */
/// c                                                                           */
/// c     apply any reduction factor to the atomic coordinates                  */
/// c                                                                           */
/*       do k = 1, nvdw                                                         */
/*          i = ivdw(k)                                                         */
/*          iv = ired(i)                                                        */
/*          rdn = kred(i)                                                       */
/*          xred(i) = rdn*(x(i)-x(iv)) + x(iv)                                  */
/*          yred(i) = rdn*(y(i)-y(iv)) + y(iv)                                  */
/*          zred(i) = rdn*(z(i)-z(iv)) + z(iv)                                  */
/*       end do                                                                 */
/// c                                                                           */
/// c     determine the atoms involved via reduction factors                    */
/// c                                                                           */
/*       nlist = 1                                                              */      // reduct(i) = 0.0d0                            initprm.f:189   : initialize values of some force field parameters
/*       list(nlist) = iatom                                                    */      // rdn = reduct(k)                              kvdw.f:68       : process keywords containing van der Waals parameters
/*       do k = 1, n12(iatom)                                                   */      // read (string,*,err=10,end=10)  rd,ep,rdn     kvdw.f:70       : process keywords containing van der Waals parameters
/*          i = i12(k,iatom)                                                    */      // reduct(k) = rdn                              kvdw.f:88       : process keywords containing van der Waals parameters
/*          if (ired(i) .eq. iatom) then                                        */      // jvdw(i) = class(i)                           kdvw.f:271      : use atom class or type as index into vdw parameters
/*             nlist = nlist + 1                                                */      // kred(i) = reduct(jvdw(i))                    kvdw.f:476      : vdw reduction factor information for each individual atom
/*             list(nlist) = i                                                  */      // ired(i) = i                                  kvdw.f:478      : vdw reduction factor information for each individual atom
/*          end if                                                              */      // ii = ired(i)                                 hessian.f:97    : calculate the reduced atomic coordinates
/*       end do                                                                 */      // rdn = kred(i)                                hessian.f:98    : calculate the reduced atomic coordinates
/* c                                                                            */      // xred(i) = rdn*(x(i)-x(ii)) + x(ii)           hessian.f:99    : calculate the reduced atomic coordinates
/* c     find van der Waals Hessian elements for involved atoms                 */      /// Finally, rdn <= kred(i) <= reduct(jvdw(i) <= reduct(class(i)) <= 0.0 or read
/* c                                                                            */      ///          xred(i) <= rdn*(x(i)-x(ii)) + x(ii) <= 0*(x(i)-x(ii)) + x(i) <= 0*0 + x(i) <= x(i)
/*       do ii = 1, nlist                                                       */
/*          i = list(ii)                                                        */
/*          it = jvdw(i)                                                        */
/*          iv = ired(i)                                                        */
/*          redi = kred(i)                                                      */
/*          if (i .ne. iv) then                                                 */
/*             rediv = 1.0d0 - redi                                             */
/*             redi2 = redi * redi                                              */
/*             rediv2 = rediv * rediv                                           */
/*             rediiv = redi * rediv                                            */
/*          end if                                                              */
/*          xi = xred(i)                                                        */      xi = coord_i[0];
/*          yi = yred(i)                                                        */      yi = coord_i[1];
/*          zi = zred(i)                                                        */      zi = coord_i[2];
/// c                                                                           */
/// c     set exclusion coefficients for connected atoms                        */
/// c                                                                           */
/*                                                                              */      switch(intertype) {
/*                                                                              */          case InterType.nbnd:
/*                                                                              */              vscale = 1.0;
/*                                                                              */              break;
/*          do j = 1, n12(i)                                                    */          case InterType.i12:
/*             vscale(i12(j,i)) = v2scale                                       */              vscale = v2scale;
/*          end do                                                              */              break;
/*          do j = 1, n13(i)                                                    */          case InterType.i13:
/*             vscale(i13(j,i)) = v3scale                                       */              vscale = v3scale;
/*          end do                                                              */              break;
/*          do j = 1, n14(i)                                                    */          case InterType.i14:
/*             vscale(i14(j,i)) = v4scale                                       */              vscale = v4scale;
/*             iv14(i14(j,i)) = i                                               */
/*          end do                                                              */              break;
/*          do j = 1, n15(i)                                                    */          default:
/*             vscale(i15(j,i)) = v5scale                                       */              throw new Exception();
/*          end do                                                              */      }
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          do kk = 1, nvdw                                                     */
/*             k = ivdw(kk)                                                     */
/*             kt = jvdw(k)                                                     */
/*             kv = ired(k)                                                     */
/*             proceed = .true.                                                 */
/*             if (use_group)  call groups (proceed,fgrp,i,k,0,0,0,0)           */
/*             if (proceed)  proceed = (k .ne. i)                               */
/// c                                                                           */
/// c     compute the Hessian elements for this interaction                     */
/// c                                                                           */
/*             if (proceed) then                                                */
/*                xr = xi - xred(k)                                             */      xr = xi - xred_k;
/*                yr = yi - yred(k)                                             */      yr = yi - yred_k;
/*                zr = zi - zred(k)                                             */      zr = zi - zred_k;
/*                call image (xr,yr,zr)                                         */
/*                rik2 = xr*xr + yr*yr + zr*zr                                  */      rik2 = xr*xr + yr*yr + zr*zr;
/// c                                                                           */
/// c     check for an interaction distance less than the cutoff                */
/// c                                                                           */
/*                if (rik2 .le. off2) then                                      */      if (rik2 <= off2) {                             ;// rd = rad(i) + rad(k)        kvdw.f:352  : use combination rules to set pairwise vdw radii sums
/*                   rv = radmin(kt,it)                                         */          rv =         rmin2_i +   rmin2_j            ;// radmin(i,k) = rd            kvdw.f:354  : use combination rules to set pairwise vdw radii sums
/*                   eps = epsilon(kt,it)                                       */          eps = sqrt(epsilon_i) * sqrt(epsilon_j)     ;// seps(i) = sqrt(eps(i))      kvdw.f:321  : get the vdw radii and well depths for each atom type
/*                   if (iv14(k) .eq. i) then                                   */          if (intertype == InterType.i14) {           ;// ep = seps(i) * seps(k)      kvdw.f:379  : use combination rules to set pairwise well depths
/*                      rv = radmin4(kt,it)                                     */             rv =     rmin2_14_i  +    rmin2_14_j     ;// epsilon(i,k) = ep           kvdw.f:381  : use combination rules to set pairwise well depths
/*                      eps = epsilon4(kt,it)                                   */             eps = sqrt(eps_14_i) * sqrt(eps_14_j)    ;
/*                   end if                                                     */          }                                           ;// rd = rad4(i) + rad4(k)      kvdw.f:412  : use combination rules to set pairwise 1-4 vdw radii sums
/*                   eps = eps * vscale(k)                                      */          eps = eps * vscale                          ;// radmin4(i,k) = rd           kvdw.f:414  : use combination rules to set pairwise 1-4 vdw radii sums
/*                   rik = sqrt(rik2)                                           */          rik = sqrt(rik2)                            ;// seps4(i) = sqrt(eps4(i))    kdvw.f:324  : get the vdw radii and well depths for each atom type
/*                   p6 = rv**6 / rik2**3                                       */          p6 = pow(rv,6) / pow(rik2,3)                ;// ep = seps4(i) * seps4(k)    kvdw.f:439  : use combination rules to set pairwise 1-4 well depths
/*                   p12 = p6 * p6                                              */          p12 = p6 * p6                               ;// epsilon4(i,k) = ep          kvdw.f:441  : use combination rules to set pairwise 1-4 well depths
/*                   de = eps * (p12-p6) * (-12.0d0/rik)                        */          de = eps * (p12-p6) * (-12.0/rik)           ;
/*                   d2e = eps * (13.0d0*p12-7.0d0*p6) * (12.0d0/rik2)          */          d2e = eps * (13.0*p12-7.0*p6) * (12.0/rik2) ;
/// c                                                                           */
/// c     use energy switching if near the cutoff distance                      */
/// c                                                                           */
/*                   if (rik2 .gt. cut2) then                                   */          if (rik2 > cut2) {
/*                      e = eps * (p12-2.0d0*p6)                                */             e = eps * (p12-2.0*p6)                     ;
/*                      rik3 = rik2 * rik                                       */             rik3 = rik2 * rik                          ;
/*                      rik4 = rik2 * rik2                                      */             rik4 = rik2 * rik2                         ;
/*                      rik5 = rik2 * rik3                                      */             rik5 = rik2 * rik3                         ;
/*                      taper = c5*rik5 + c4*rik4 + c3*rik3                     */             taper = c5*rik5 + c4*rik4 + c3*rik3        
/*      &                          + c2*rik2 + c1*rik + c0                      */                        + c2*rik2 + c1*rik + c0         ;
/*                      dtaper = 5.0d0*c5*rik4 + 4.0d0*c4*rik3                  */             dtaper = 5.0*c5*rik4 + 4.0*c4*rik3         
/*      &                           + 3.0d0*c3*rik2 + 2.0d0*c2*rik + c1         */                         + 3.0*c3*rik2 + 2.0*c2*rik + c1;
/*                      d2taper = 20.0d0*c5*rik3 + 12.0d0*c4*rik2               */             d2taper = 20.0*c5*rik3 + 12.0*c4*rik2      
/*      &                            + 6.0d0*c3*rik + 2.0d0*c2                  */                          + 6.0*c3*rik + 2.0*c2         ;
/*                      d2e = e*d2taper + 2.0d0*de*dtaper + d2e*taper           */             d2e = e*d2taper + 2.0*de*dtaper + d2e*taper;
/*                      de = e*dtaper + de*taper                                */             de = e*dtaper + de*taper                   ;
/*                   end if                                                     */          }
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*                   if (use_group) then                                        */
/*                      de = de * fgrp                                          */
/*                      d2e = d2e * fgrp                                        */
/*                   end if                                                     */
/// c                                                                           */
/// c     get chain rule terms for van der Waals Hessian elements               */
/// c                                                                           */
/*                   de = de / rik                                              */          de = de / rik                ;
/*                   d2e = (d2e-de) / rik2                                      */          d2e = (d2e-de) / rik2        ;
/*                   d2edx = d2e * xr                                           */          d2edx = d2e * xr             ;
/*                   d2edy = d2e * yr                                           */          d2edy = d2e * yr             ;
/*                   d2edz = d2e * zr                                           */          d2edz = d2e * zr             ;
/*                   term(1,1) = d2edx*xr + de                                  */          term[1-1,1-1] = d2edx*xr + de;
/*                   term(1,2) = d2edx*yr                                       */          term[1-1,2-1] = d2edx*yr     ;
/*                   term(1,3) = d2edx*zr                                       */          term[1-1,3-1] = d2edx*zr     ;
/*                   term(2,1) = term(1,2)                                      */          term[2-1,1-1] = term[1-1,2-1];
/*                   term(2,2) = d2edy*yr + de                                  */          term[2-1,2-1] = d2edy*yr + de;
/*                   term(2,3) = d2edy*zr                                       */          term[2-1,3-1] = d2edy*zr     ;
/*                   term(3,1) = term(1,3)                                      */          term[3-1,1-1] = term[1-1,3-1];
/*                   term(3,2) = term(2,3)                                      */          term[3-1,2-1] = term[2-1,3-1];
/*                   term(3,3) = d2edz*zr + de                                  */          term[3-1,3-1] = d2edz*zr + de;
/// c                                                                           */
/// c     increment diagonal and off-diagonal Hessian elements                  */
/// c                                                                           */
/*                   if (i .eq. iatom) then                                     */
/*                      if (i.eq.iv .and. k.eq.kv) then                         */
/*                         do j = 1, 3                                          */          for(int j=0; j<3; j++) {
/*                            hessx(j,i) = hessx(j,i) + term(1,j)               */              i_hess_i[1-1,j] = i_hess_i[1-1,j] + term[1-1,j];
/*                            hessy(j,i) = hessy(j,i) + term(2,j)               */              i_hess_i[2-1,j] = i_hess_i[2-1,j] + term[2-1,j];
/*                            hessz(j,i) = hessz(j,i) + term(3,j)               */              i_hess_i[3-1,j] = i_hess_i[3-1,j] + term[3-1,j];
/*                            hessx(j,k) = hessx(j,k) - term(1,j)               */              i_hess_j[1-1,j] = i_hess_j[1-1,j] - term[1-1,j];
/*                            hessy(j,k) = hessy(j,k) - term(2,j)               */              i_hess_j[2-1,j] = i_hess_j[2-1,j] - term[2-1,j];
/*                            hessz(j,k) = hessz(j,k) - term(3,j)               */              i_hess_j[3-1,j] = i_hess_j[3-1,j] - term[3-1,j];
/*                         end do                                               */          }
/*                      else if (k .eq. kv) then                                */
/*                         do j = 1, 3                                          */
/*                            hessx(j,i) = hessx(j,i) + term(1,j)*redi2         */
/*                            hessy(j,i) = hessy(j,i) + term(2,j)*redi2         */
/*                            hessz(j,i) = hessz(j,i) + term(3,j)*redi2         */
/*                            hessx(j,k) = hessx(j,k) - term(1,j)*redi          */
/*                            hessy(j,k) = hessy(j,k) - term(2,j)*redi          */
/*                            hessz(j,k) = hessz(j,k) - term(3,j)*redi          */
/*                            hessx(j,iv) = hessx(j,iv) + term(1,j)*rediiv      */
/*                            hessy(j,iv) = hessy(j,iv) + term(2,j)*rediiv      */
/*                            hessz(j,iv) = hessz(j,iv) + term(3,j)*rediiv      */
/*                         end do                                               */
/*                      else if (i .eq. iv) then                                */
/*                         redk = kred(k)                                       */
/*                         redkv = 1.0d0 - redk                                 */
/*                         do j = 1, 3                                          */
/*                            hessx(j,i) = hessx(j,i) + term(1,j)               */
/*                            hessy(j,i) = hessy(j,i) + term(2,j)               */
/*                            hessz(j,i) = hessz(j,i) + term(3,j)               */
/*                            hessx(j,k) = hessx(j,k) - term(1,j)*redk          */
/*                            hessy(j,k) = hessy(j,k) - term(2,j)*redk          */
/*                            hessz(j,k) = hessz(j,k) - term(3,j)*redk          */
/*                            hessx(j,kv) = hessx(j,kv) - term(1,j)*redkv       */
/*                            hessy(j,kv) = hessy(j,kv) - term(2,j)*redkv       */
/*                            hessz(j,kv) = hessz(j,kv) - term(3,j)*redkv       */
/*                         end do                                               */
/*                      else                                                    */
/*                         redk = kred(k)                                       */
/*                         redkv = 1.0d0 - redk                                 */
/*                         redik = redi * redk                                  */
/*                         redikv = redi * redkv                                */
/*                         do j = 1, 3                                          */
/*                            hessx(j,i) = hessx(j,i) + term(1,j)*redi2         */
/*                            hessy(j,i) = hessy(j,i) + term(2,j)*redi2         */
/*                            hessz(j,i) = hessz(j,i) + term(3,j)*redi2         */
/*                            hessx(j,k) = hessx(j,k) - term(1,j)*redik         */
/*                            hessy(j,k) = hessy(j,k) - term(2,j)*redik         */
/*                            hessz(j,k) = hessz(j,k) - term(3,j)*redik         */
/*                            hessx(j,iv) = hessx(j,iv) + term(1,j)*rediiv      */
/*                            hessy(j,iv) = hessy(j,iv) + term(2,j)*rediiv      */
/*                            hessz(j,iv) = hessz(j,iv) + term(3,j)*rediiv      */
/*                            hessx(j,kv) = hessx(j,kv) - term(1,j)*redikv      */
/*                            hessy(j,kv) = hessy(j,kv) - term(2,j)*redikv      */
/*                            hessz(j,kv) = hessz(j,kv) - term(3,j)*redikv      */
/*                         end do                                               */
/*                      end if                                                  */
/*                   else if (iv .eq. iatom) then                               */
/*                      if (k .eq. kv) then                                     */
/*                         do j = 1, 3                                          */
/*                            hessx(j,i) = hessx(j,i) + term(1,j)*rediiv        */
/*                            hessy(j,i) = hessy(j,i) + term(2,j)*rediiv        */
/*                            hessz(j,i) = hessz(j,i) + term(3,j)*rediiv        */
/*                            hessx(j,k) = hessx(j,k) - term(1,j)*rediv         */
/*                            hessy(j,k) = hessy(j,k) - term(2,j)*rediv         */
/*                            hessz(j,k) = hessz(j,k) - term(3,j)*rediv         */
/*                            hessx(j,iv) = hessx(j,iv) + term(1,j)*rediv2      */
/*                            hessy(j,iv) = hessy(j,iv) + term(2,j)*rediv2      */
/*                            hessz(j,iv) = hessz(j,iv) + term(3,j)*rediv2      */
/*                         end do                                               */
/*                      else                                                    */
/*                         redk = kred(k)                                       */
/*                         redkv = 1.0d0 - redk                                 */
/*                         redivk = rediv * redk                                */
/*                         redivkv = rediv * redkv                              */
/*                         do j = 1, 3                                          */
/*                            hessx(j,i) = hessx(j,i) + term(1,j)*rediiv        */
/*                            hessy(j,i) = hessy(j,i) + term(2,j)*rediiv        */
/*                            hessz(j,i) = hessz(j,i) + term(3,j)*rediiv        */
/*                            hessx(j,k) = hessx(j,k) - term(1,j)*redivk        */
/*                            hessy(j,k) = hessy(j,k) - term(2,j)*redivk        */
/*                            hessz(j,k) = hessz(j,k) - term(3,j)*redivk        */
/*                            hessx(j,iv) = hessx(j,iv) + term(1,j)*rediv2      */
/*                            hessy(j,iv) = hessy(j,iv) + term(2,j)*rediv2      */
/*                            hessz(j,iv) = hessz(j,iv) + term(3,j)*rediv2      */
/*                            hessx(j,kv) = hessx(j,kv) - term(1,j)*redivkv     */
/*                            hessy(j,kv) = hessy(j,kv) - term(2,j)*redivkv     */
/*                            hessz(j,kv) = hessz(j,kv) - term(3,j)*redivkv     */
/*                         end do                                               */
/*                      end if                                                  */
/*                   end if                                                     */
/*                end if                                                        */      }
/*             end if                                                           */
/*          end do                                                              */  }
/// c                                                                           */
/// c     reset exclusion coefficients for connected atoms                      */
/// c                                                                           */
/*          do j = 1, n12(i)                                                    */
/*             vscale(i12(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n13(i)                                                    */
/*             vscale(i13(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n14(i)                                                    */
/*             vscale(i14(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n15(i)                                                    */
/*             vscale(i15(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*       end do                                                                 */
/// c                                                                           */
/// c     for periodic boundary conditions with large cutoffs                   */
/// c     neighbors must be found by the replicates method                      */
/// c                                                                           */
/*       if (.not. use_replica)  return                                         */
/// c                                                                           */
/// c     calculate interaction energy with other unit cells                    */
/// c                                                                           */
/*       do ii = 1, nlist                                                       */
/*          i = list(ii)                                                        */
/*          it = jvdw(i)                                                        */
/*          iv = ired(i)                                                        */
/*          redi = kred(i)                                                      */
/*          if (i .ne. iv) then                                                 */
/*             rediv = 1.0d0 - redi                                             */
/*             redi2 = redi * redi                                              */
/*             rediv2 = rediv * rediv                                           */
/*             rediiv = redi * rediv                                            */
/*          end if                                                              */
/*          xi = xred(i)                                                        */
/*          yi = yred(i)                                                        */
/*          zi = zred(i)                                                        */
/// c                                                                           */
/// c     set exclusion coefficients for connected atoms                        */
/// c                                                                           */
/*          do j = 1, n12(i)                                                    */
/*             vscale(i12(j,i)) = v2scale                                       */
/*          end do                                                              */
/*          do j = 1, n13(i)                                                    */
/*             vscale(i13(j,i)) = v3scale                                       */
/*          end do                                                              */
/*          do j = 1, n14(i)                                                    */
/*             vscale(i14(j,i)) = v4scale                                       */
/*             iv14(i14(j,i)) = i                                               */
/*          end do                                                              */
/*          do j = 1, n15(i)                                                    */
/*             vscale(i15(j,i)) = v5scale                                       */
/*          end do                                                              */
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          do kk = 1, nvdw                                                     */
/*             k = ivdw(kk)                                                     */
/*             kt = jvdw(k)                                                     */
/*             kv = ired(k)                                                     */
/*             proceed = .true.                                                 */
/*             if (use_group)  call groups (proceed,fgrp,i,k,0,0,0,0)           */
/// c                                                                           */
/// c     compute the Hessian elements for this interaction                     */
/// c                                                                           */
/*             if (proceed) then                                                */
/*                do jcell = 2, ncell                                           */
/*                   xr = xi - xred(k)                                          */
/*                   yr = yi - yred(k)                                          */
/*                   zr = zi - zred(k)                                          */
/*                   call imager (xr,yr,zr,jcell)                               */
/*                   rik2 = xr*xr + yr*yr + zr*zr                               */
/// c                                                                           */
/// c     check for an interaction distance less than the cutoff                */
/// c                                                                           */
/*                   if (rik2 .le. off2) then                                   */
/*                      rv = radmin(kt,it)                                      */
/*                      eps = epsilon(kt,it)                                    */
/*                      if (use_polymer) then                                   */
/*                         if (rik2 .le. polycut2) then                         */
/*                            if (iv14(k) .eq. i) then                          */
/*                               rv = radmin4(kt,it)                            */
/*                               eps = epsilon4(kt,it)                          */
/*                            end if                                            */
/*                            eps = eps * vscale(k)                             */
/*                         end if                                               */
/*                      end if                                                  */
/*                      rik = sqrt(rik2)                                        */
/*                      p6 = rv**6 / rik2**3                                    */
/*                      p12 = p6 * p6                                           */
/*                      de = eps * (p12-p6) * (-12.0d0/rik)                     */
/*                      d2e = eps * (13.0d0*p12-7.0d0*p6) * (12.0d0/rik2)       */
/// c                                                                           */
/// c     use energy switching if near the cutoff distance                      */
/// c                                                                           */
/*                      if (rik2 .gt. cut2) then                                */
/*                         e = eps * (p12-2.0d0*p6)                             */
/*                         rik3 = rik2 * rik                                    */
/*                         rik4 = rik2 * rik2                                   */
/*                         rik5 = rik2 * rik3                                   */
/*                         taper = c5*rik5 + c4*rik4 + c3*rik3                  */
/*      &                             + c2*rik2 + c1*rik + c0                   */
/*                         dtaper = 5.0d0*c5*rik4 + 4.0d0*c4*rik3               */
/*      &                           + 3.0d0*c3*rik2 + 2.0d0*c2*rik + c1         */
/*                         d2taper = 20.0d0*c5*rik3 + 12.0d0*c4*rik2            */
/*      &                             + 6.0d0*c3*rik + 2.0d0*c2                 */
/*                         d2e = e*d2taper + 2.0d0*de*dtaper + d2e*taper        */
/*                         de = e*dtaper + de*taper                             */
/*                      end if                                                  */
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*                      if (use_group) then                                     */
/*                         de = de * fgrp                                       */
/*                         d2e = d2e * fgrp                                     */
/*                      end if                                                  */
/// c                                                                           */
/// c     get chain rule terms for van der Waals Hessian elements               */
/// c                                                                           */
/*                      de = de / rik                                           */
/*                      d2e = (d2e-de) / rik2                                   */
/*                      d2edx = d2e * xr                                        */
/*                      d2edy = d2e * yr                                        */
/*                      d2edz = d2e * zr                                        */
/*                      term(1,1) = d2edx*xr + de                               */
/*                      term(1,2) = d2edx*yr                                    */
/*                      term(1,3) = d2edx*zr                                    */
/*                      term(2,1) = term(1,2)                                   */
/*                      term(2,2) = d2edy*yr + de                               */
/*                      term(2,3) = d2edy*zr                                    */
/*                      term(3,1) = term(1,3)                                   */
/*                      term(3,2) = term(2,3)                                   */
/*                      term(3,3) = d2edz*zr + de                               */
/// c                                                                           */
/// c     increment diagonal and off-diagonal Hessian elements                  */
/// c                                                                           */
/*                      if (i .eq. iatom) then                                  */
/*                         if (i.eq.iv .and. k.eq.kv) then                      */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)            */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)            */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)            */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)            */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)            */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)            */
/*                            end do                                            */
/*                         else if (k .eq. kv) then                             */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)*redi2      */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)*redi2      */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)*redi2      */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)*redi       */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)*redi       */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)*redi       */
/*                               hessx(j,iv) = hessx(j,iv)                      */
/*      &                                         + term(1,j)*rediiv            */
/*                               hessy(j,iv) = hessy(j,iv)                      */
/*      &                                         + term(2,j)*rediiv            */
/*                               hessz(j,iv) = hessz(j,iv)                      */
/*      &                                         + term(3,j)*rediiv            */
/*                            end do                                            */
/*                         else if (i .eq. iv) then                             */
/*                            redk = kred(k)                                    */
/*                            redkv = 1.0d0 - redk                              */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)            */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)            */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)            */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)*redk       */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)*redk       */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)*redk       */
/*                               hessx(j,kv) = hessx(j,kv)                      */
/*      &                                         - term(1,j)*redkv             */
/*                               hessy(j,kv) = hessy(j,kv)                      */
/*      &                                         - term(2,j)*redkv             */
/*                               hessz(j,kv) = hessz(j,kv)                      */
/*      &                                         - term(3,j)*redkv             */
/*                            end do                                            */
/*                         else                                                 */
/*                            redk = kred(k)                                    */
/*                            redkv = 1.0d0 - redk                              */
/*                            redik = redi * redk                               */
/*                            redikv = redi * redkv                             */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)*redi2      */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)*redi2      */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)*redi2      */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)*redik      */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)*redik      */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)*redik      */
/*                               hessx(j,iv) = hessx(j,iv)                      */
/*      &                                         + term(1,j)*rediiv            */
/*                               hessy(j,iv) = hessy(j,iv)                      */
/*      &                                         + term(2,j)*rediiv            */
/*                               hessz(j,iv) = hessz(j,iv)                      */
/*      &                                         + term(3,j)*rediiv            */
/*                               hessx(j,kv) = hessx(j,kv)                      */
/*      &                                         - term(1,j)*redikv            */
/*                               hessy(j,kv) = hessy(j,kv)                      */
/*      &                                         - term(2,j)*redikv            */
/*                               hessz(j,kv) = hessz(j,kv)                      */
/*      &                                         - term(3,j)*redikv            */
/*                            end do                                            */
/*                         end if                                               */
/*                      else if (iv .eq. iatom) then                            */
/*                         if (k .eq. kv) then                                  */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)*rediiv     */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)*rediiv     */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)*rediiv     */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)*rediv      */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)*rediv      */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)*rediv      */
/*                               hessx(j,iv) = hessx(j,iv)                      */
/*      &                                         + term(1,j)*rediv2            */
/*                               hessy(j,iv) = hessy(j,iv)                      */
/*      &                                         + term(2,j)*rediv2            */
/*                               hessz(j,iv) = hessz(j,iv)                      */
/*      &                                         + term(3,j)*rediv2            */
/*                            end do                                            */
/*                         else                                                 */
/*                            redk = kred(k)                                    */
/*                            redkv = 1.0d0 - redk                              */
/*                            redivk = rediv * redk                             */
/*                            redivkv = rediv * redkv                           */
/*                            do j = 1, 3                                       */
/*                               hessx(j,i) = hessx(j,i) + term(1,j)*rediiv     */
/*                               hessy(j,i) = hessy(j,i) + term(2,j)*rediiv     */
/*                               hessz(j,i) = hessz(j,i) + term(3,j)*rediiv     */
/*                               hessx(j,k) = hessx(j,k) - term(1,j)*redivk     */
/*                               hessy(j,k) = hessy(j,k) - term(2,j)*redivk     */
/*                               hessz(j,k) = hessz(j,k) - term(3,j)*redivk     */
/*                               hessx(j,iv) = hessx(j,iv)                      */
/*      &                                         + term(1,j)*rediv2            */
/*                               hessy(j,iv) = hessy(j,iv)                      */
/*      &                                         + term(2,j)*rediv2            */
/*                               hessz(j,iv) = hessz(j,iv)                      */
/*      &                                         + term(3,j)*rediv2            */
/*                               hessx(j,kv) = hessx(j,kv)                      */
/*      &                                         - term(1,j)*redivkv           */
/*                               hessy(j,kv) = hessy(j,kv)                      */
/*      &                                         - term(2,j)*redivkv           */
/*                               hessz(j,kv) = hessz(j,kv)                      */
/*      &                                         - term(3,j)*redivkv           */
/*                            end do                                            */
/*                         end if                                               */
/*                      end if                                                  */
/*                   end if                                                     */
/*                end do                                                        */
/*             end if                                                           */
/*          end do                                                              */
/// c                                                                           */
/// c     reset exclusion coefficients for connected atoms                      */
/// c                                                                           */
/*          do j = 1, n12(i)                                                    */
/*             vscale(i12(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n13(i)                                                    */
/*             vscale(i13(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n14(i)                                                    */
/*             vscale(i14(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n15(i)                                                    */
/*             vscale(i15(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*       end do                                                                 */
/// c                                                                           */
/// c     perform deallocation of some local arrays                             */
/// c                                                                           */
/*       deallocate (iv14)                                                      */
/*       deallocate (vscale)                                                    */
/*       return                                                                 */
/*       end                                                                    */
/// c                                                                           */
/// c                                                                           */
/// c     #################################################################     */
/// c     ##                                                             ##     */
/// c     ##  subroutine elj2b  --  Lennard-Jones Hessian for smoothing  ##     */
/// c     ##                                                             ##     */
/// c     #################################################################     */
/// c                                                                           */
/// c                                                                           */
/// c     "elj2b" calculates the Lennard-Jones 6-12 van der Waals second        */
/// c     derivatives via a Gaussian approximation for use with potential       */
/// c     energy smoothing                                                      */
/// c                                                                           */
/// c                                                                           */
/*       subroutine elj2b (i)                                                   */
/*       use math                                                               */
/*       use vdwpot                                                             */
/*       implicit none                                                          */
/*       integer i                                                              */
/// c                                                                           */
/// c                                                                           */
/// c     set coefficients for a two-Gaussian fit to Lennard-Jones              */
/// c                                                                           */
/*       ngauss = 2                                                             */
/*       igauss(1,1) = 14487.1d0                                                */
/*       igauss(2,1) = 9.05148d0 * twosix**2                                    */
/*       igauss(1,2) = -5.55338d0                                               */
/*       igauss(2,2) = 1.22536d0 * twosix**2                                    */
/// c                                                                           */
/// c     compute Gaussian approximation to Lennard-Jones potential             */
/// c                                                                           */
/*       call egauss2 (i)                                                       */
/*       return                                                                 */
/*       end                                                                    */
/// c                                                                           */
/// c                                                                           */
/// c     ###############################################################       */
/// c     ##                                                           ##       */
/// c     ##  subroutine elj2c  --  Lennard-Jones Hessian for stophat  ##       */
/// c     ##                                                           ##       */
/// c     ###############################################################       */
/// c                                                                           */
/// c                                                                           */
/// c     "elj2c" calculates the Lennard-Jones 6-12 van der Waals second        */
/// c     derivatives for use with stophat potential energy smoothing           */
/// c                                                                           */
/// c                                                                           */
/*       subroutine elj2c (iatom)                                               */
/*       use atomid                                                             */
/*       use atoms                                                              */
/*       use couple                                                             */
/*       use group                                                              */
/*       use hessn                                                              */
/*       use vdw                                                                */
/*       use vdwpot                                                             */
/*       use warp                                                               */
/*       implicit none                                                          */
/*       integer i,j,k,iatom                                                    */
/*       integer ii,it,iv                                                       */
/*       integer kk,kt,kv                                                       */
/*       integer nlist,list(5)                                                  */
/*       integer, allocatable :: iv14(:)                                        */
/*       real*8 de,d2e                                                          */
/*       real*8 fgrp,p6,denom                                                   */
/*       real*8 eps,rv,rdn                                                      */
/*       real*8 xi,yi,zi                                                        */
/*       real*8 xr,yr,zr                                                        */
/*       real*8 redi,rediv                                                      */
/*       real*8 redk,redkv                                                      */
/*       real*8 redi2,rediv2                                                    */
/*       real*8 rediiv                                                          */
/*       real*8 redik,redivk                                                    */
/*       real*8 redikv,redivkv                                                  */
/*       real*8 rik,rik2                                                        */
/*       real*8 rik3,rik4                                                       */
/*       real*8 rik5,rik6                                                       */
/*       real*8 rik7,rik8                                                       */
/*       real*8 width,width2                                                    */
/*       real*8 width3,width4                                                   */
/*       real*8 width5,width6                                                   */
/*       real*8 width7,width8                                                   */
/*       real*8 d2edx,d2edy,d2edz                                               */
/*       real*8 term(3,3)                                                       */
/*       real*8, allocatable :: vscale(:)                                       */
/*       logical proceed                                                        */
/// c                                                                           */
/// c                                                                           */
/// c     perform dynamic allocation of some local arrays                       */
/// c                                                                           */
/*       allocate (iv14(n))                                                     */
/*       allocate (vscale(n))                                                   */
/// c                                                                           */
/// c     set arrays needed to scale connected atom interactions                */
/// c                                                                           */
/*       do i = 1, n                                                            */
/*          vscale(i) = 1.0d0                                                   */
/*          iv14(i) = 0                                                         */
/*       end do                                                                 */
/// c                                                                           */
/// c     check to see if the atom of interest is a vdw site                    */
/// c                                                                           */
/*       nlist = 0                                                              */
/*       do k = 1, nvdw                                                         */
/*          if (ivdw(k) .eq. iatom) then                                        */
/*             nlist = nlist + 1                                                */
/*             list(nlist) = iatom                                              */
/*             goto 10                                                          */
/*          end if                                                              */
/*       end do                                                                 */
/*       return                                                                 */
/*    10 continue                                                               */
/// c                                                                           */
/// c     apply any reduction factor to the atomic coordinates                  */
/// c                                                                           */
/*       do k = 1, nvdw                                                         */
/*          i = ivdw(k)                                                         */
/*          iv = ired(i)                                                        */
/*          rdn = kred(i)                                                       */
/*          xred(i) = rdn*(x(i)-x(iv)) + x(iv)                                  */
/*          yred(i) = rdn*(y(i)-y(iv)) + y(iv)                                  */
/*          zred(i) = rdn*(z(i)-z(iv)) + z(iv)                                  */
/*       end do                                                                 */
/// c                                                                           */
/// c     determine the atoms involved via reduction factors                    */
/// c                                                                           */
/*       nlist = 1                                                              */
/*       list(nlist) = iatom                                                    */
/*       do k = 1, n12(iatom)                                                   */
/*          i = i12(k,iatom)                                                    */
/*          if (ired(i) .eq. iatom) then                                        */
/*             nlist = nlist + 1                                                */
/*             list(nlist) = i                                                  */
/*          end if                                                              */
/*       end do                                                                 */
/// c                                                                           */
/// c     set the extent of smoothing to be performed                           */
/// c                                                                           */
/*       width = deform * diffv                                                 */
/*       width2 = width * width                                                 */
/*       width3 = width2 * width                                                */
/*       width4 = width2 * width2                                               */
/*       width5 = width2 * width3                                               */
/*       width6 = width3 * width3                                               */
/*       width7 = width3 * width4                                               */
/*       width8 = width4 * width4                                               */
/// c                                                                           */
/// c     find van der Waals Hessian elements for involved atoms                */
/// c                                                                           */
/*       do ii = 1, nlist                                                       */
/*          i = list(ii)                                                        */
/*          it = jvdw(i)                                                        */
/*          iv = ired(i)                                                        */
/*          redi = kred(i)                                                      */
/*          if (i .ne. iv) then                                                 */
/*             rediv = 1.0d0 - redi                                             */
/*             redi2 = redi * redi                                              */
/*             rediv2 = rediv * rediv                                           */
/*             rediiv = redi * rediv                                            */
/*          end if                                                              */
/*          xi = xred(i)                                                        */
/*          yi = yred(i)                                                        */
/*          zi = zred(i)                                                        */
/// c                                                                           */
/// c     set exclusion coefficients for connected atoms                        */
/// c                                                                           */
/*          do j = 1, n12(i)                                                    */
/*             vscale(i12(j,i)) = v2scale                                       */
/*          end do                                                              */
/*          do j = 1, n13(i)                                                    */
/*             vscale(i13(j,i)) = v3scale                                       */
/*          end do                                                              */
/*          do j = 1, n14(i)                                                    */
/*             vscale(i14(j,i)) = v4scale                                       */
/*             iv14(i14(j,i)) = i                                               */
/*          end do                                                              */
/*          do j = 1, n15(i)                                                    */
/*             vscale(i15(j,i)) = v5scale                                       */
/*          end do                                                              */
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          do kk = 1, nvdw                                                     */
/*             k = ivdw(kk)                                                     */
/*             kt = jvdw(k)                                                     */
/*             kv = ired(k)                                                     */
/*             proceed = .true.                                                 */
/*             if (use_group)  call groups (proceed,fgrp,i,k,0,0,0,0)           */
/*             if (proceed)  proceed = (k .ne. i)                               */
/// c                                                                           */
/// c     compute the Hessian elements for this interaction                     */
/// c                                                                           */
/*             if (proceed) then                                                */
/*                xr = xi - xred(k)                                             */
/*                yr = yi - yred(k)                                             */
/*                zr = zi - zred(k)                                             */
/*                rik2 = xr*xr + yr*yr + zr*zr                                  */
/*                rv = radmin(kt,it)                                            */
/*                eps = epsilon(kt,it)                                          */
/*                if (iv14(k) .eq. i) then                                      */
/*                   rv = radmin4(kt,it)                                        */
/*                   eps = epsilon4(kt,it)                                      */
/*                end if                                                        */
/*                eps = eps * vscale(k)                                         */
/*                p6 = rv**6                                                    */
/*                rik = sqrt(rik2)                                              */
/*                rik3 = rik2 * rik                                             */
/*                rik4 = rik2 * rik2                                            */
/*                rik5 = rik2 * rik3                                            */
/*                rik6 = rik3 * rik3                                            */
/*                rik7 = rik3 * rik4                                            */
/*                rik8 = rik4 * rik4                                            */
/*                denom = rik * (rik+2.0d0*width)                               */
/*                denom = denom**10                                             */
/// c                                                                           */
/// c     transform the potential function via smoothing                        */
/// c                                                                           */
/*                de = rik5 * (5.0d0*rik8 + 65.0d0*rik7*width                   */
/*      &                 + 360.0d0*rik6*width2 + 1100.0d0*rik5*width3          */
/*      &                 + 2000.0d0*rik4*width4 + 2160.0d0*rik3*width5         */
/*      &                 + 1280.0d0*rik2*width6 + 320.0d0*rik*width7)          */
/*                de = de - p6 * (5.0d0*rik7 + 35.0d0*rik6*width                */
/*      &                 + 132.0d0*rik5*width2 + 310.0d0*rik4*width3           */
/*      &                 + 472.0d0*rik3*width4 + 456.0d0*rik2*width5           */
/*      &                 + 256.0d0*rik*width6 + 64.0d0*width7)                 */
/*                de = de*eps*p6*12.0d0 / (5.0d0*denom)                         */
/*                d2e = rik6 * (35.0d0*rik8 +  490.0d0*rik7*width               */
/*      &                  + 2980.0d0*rik6*width2 + 10280.0d0*rik5*width3       */
/*      &                  + 22000.0d0*rik4*width4 + 29920.0d0*rik3*width5      */
/*      &                  + 25280.0d0*rik2*width6 + 12160.0d0*rik*width7       */
/*      &                  + 2560.0d0*width8)                                   */
/*                d2e = d2e - p6 * (65.0d0*rik8 + 520.0d0*rik7*width            */
/*      &                  + 2260.0d0*rik6*width2 + 6280.0d0*rik5*width3        */
/*      &                  + 11744.0d0*rik4*width4 + 14816.0d0*rik3*width5      */
/*      &                  + 12160.0d0*rik2*width6 + 5888.0d0*rik*width7        */
/*      &                  + 1280.0d0*width8)                                   */
/*                d2e = -12.0d0*p6*eps*d2e                                      */
/*      &                  / (5.0d0*denom*rik*(rik+2.0d0*width))                */
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*                if (use_group) then                                           */
/*                   de = de * fgrp                                             */
/*                   d2e = d2e * fgrp                                           */
/*                end if                                                        */
/// c                                                                           */
/// c     get chain rule terms for van der Waals Hessian elements               */
/// c                                                                           */
/*                de = de / rik                                                 */
/*                d2e = (d2e-de) / rik2                                         */
/*                d2edx = d2e * xr                                              */
/*                d2edy = d2e * yr                                              */
/*                d2edz = d2e * zr                                              */
/*                term(1,1) = d2edx*xr + de                                     */
/*                term(1,2) = d2edx*yr                                          */
/*                term(1,3) = d2edx*zr                                          */
/*                term(2,1) = term(1,2)                                         */
/*                term(2,2) = d2edy*yr + de                                     */
/*                term(2,3) = d2edy*zr                                          */
/*                term(3,1) = term(1,3)                                         */
/*                term(3,2) = term(2,3)                                         */
/*                term(3,3) = d2edz*zr + de                                     */
/// c                                                                           */
/// c     increment diagonal and off-diagonal Hessian elements                  */
/// c                                                                           */
/*                if (i .eq. iatom) then                                        */
/*                   if (i.eq.iv .and. k.eq.kv) then                            */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)                  */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)                  */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)                  */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)                  */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)                  */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)                  */
/*                      end do                                                  */
/*                   else if (k .eq. kv) then                                   */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)*redi2            */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)*redi2            */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)*redi2            */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)*redi             */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)*redi             */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)*redi             */
/*                         hessx(j,iv) = hessx(j,iv) + term(1,j)*rediiv         */
/*                         hessy(j,iv) = hessy(j,iv) + term(2,j)*rediiv         */
/*                         hessz(j,iv) = hessz(j,iv) + term(3,j)*rediiv         */
/*                      end do                                                  */
/*                   else if (i .eq. iv) then                                   */
/*                      redk = kred(k)                                          */
/*                      redkv = 1.0d0 - redk                                    */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)                  */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)                  */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)                  */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)*redk             */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)*redk             */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)*redk             */
/*                         hessx(j,kv) = hessx(j,kv) - term(1,j)*redkv          */
/*                         hessy(j,kv) = hessy(j,kv) - term(2,j)*redkv          */
/*                         hessz(j,kv) = hessz(j,kv) - term(3,j)*redkv          */
/*                      end do                                                  */
/*                   else                                                       */
/*                      redk = kred(k)                                          */
/*                      redkv = 1.0d0 - redk                                    */
/*                      redik = redi * redk                                     */
/*                      redikv = redi * redkv                                   */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)*redi2            */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)*redi2            */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)*redi2            */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)*redik            */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)*redik            */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)*redik            */
/*                         hessx(j,iv) = hessx(j,iv) + term(1,j)*rediiv         */
/*                         hessy(j,iv) = hessy(j,iv) + term(2,j)*rediiv         */
/*                         hessz(j,iv) = hessz(j,iv) + term(3,j)*rediiv         */
/*                         hessx(j,kv) = hessx(j,kv) - term(1,j)*redikv         */
/*                         hessy(j,kv) = hessy(j,kv) - term(2,j)*redikv         */
/*                         hessz(j,kv) = hessz(j,kv) - term(3,j)*redikv         */
/*                      end do                                                  */
/*                   end if                                                     */
/*                else if (iv .eq. iatom) then                                  */
/*                   if (k .eq. kv) then                                        */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)*rediiv           */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)*rediiv           */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)*rediiv           */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)*rediv            */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)*rediv            */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)*rediv            */
/*                         hessx(j,iv) = hessx(j,iv) + term(1,j)*rediv2         */
/*                         hessy(j,iv) = hessy(j,iv) + term(2,j)*rediv2         */
/*                         hessz(j,iv) = hessz(j,iv) + term(3,j)*rediv2         */
/*                      end do                                                  */
/*                   else                                                       */
/*                      redk = kred(k)                                          */
/*                      redkv = 1.0d0 - redk                                    */
/*                      redivk = rediv * redk                                   */
/*                      redivkv = rediv * redkv                                 */
/*                      do j = 1, 3                                             */
/*                         hessx(j,i) = hessx(j,i) + term(1,j)*rediiv           */
/*                         hessy(j,i) = hessy(j,i) + term(2,j)*rediiv           */
/*                         hessz(j,i) = hessz(j,i) + term(3,j)*rediiv           */
/*                         hessx(j,k) = hessx(j,k) - term(1,j)*redivk           */
/*                         hessy(j,k) = hessy(j,k) - term(2,j)*redivk           */
/*                         hessz(j,k) = hessz(j,k) - term(3,j)*redivk           */
/*                         hessx(j,iv) = hessx(j,iv) + term(1,j)*rediv2         */
/*                         hessy(j,iv) = hessy(j,iv) + term(2,j)*rediv2         */
/*                         hessz(j,iv) = hessz(j,iv) + term(3,j)*rediv2         */
/*                         hessx(j,kv) = hessx(j,kv) - term(1,j)*redivkv        */
/*                         hessy(j,kv) = hessy(j,kv) - term(2,j)*redivkv        */
/*                         hessz(j,kv) = hessz(j,kv) - term(3,j)*redivkv        */
/*                      end do                                                  */
/*                   end if                                                     */
/*                end if                                                        */
/*             end if                                                           */
/*          end do                                                              */
/// c                                                                           */
/// c     reset exclusion coefficients for connected atoms                      */
/// c                                                                           */
/*          do j = 1, n12(i)                                                    */
/*             vscale(i12(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n13(i)                                                    */
/*             vscale(i13(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n14(i)                                                    */
/*             vscale(i14(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*          do j = 1, n15(i)                                                    */
/*             vscale(i15(j,i)) = 1.0d0                                         */
/*          end do                                                              */
/*       end do                                                                 */
/// c                                                                           */
/// c     perform deallocation of some local arrays                             */
/// c                                                                           */
/*       deallocate (iv14)                                                      */
/*       deallocate (vscale)                                                    */
/*       return                                                                 */
/*       end                                                                    */
            }
        }
    }
}
