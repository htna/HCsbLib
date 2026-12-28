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
            public partial class eury
            {
                public static void eurey2
                    ( double[] coord_a, double[] coord_c
                    , Tinker.Prm.Ureybrad ureybrad
                    , ref SMatrix3x3 a_hess_a, ref SMatrix3x3 a_hess_c
                    , ref SMatrix3x3 c_hess_a, ref SMatrix3x3 c_hess_c
                    )
                {
                    eurey2( coord_a, coord_c, ureybrad.Kub, ureybrad.S0, ref a_hess_a, ref a_hess_c, ref c_hess_a, ref c_hess_c);
                }
                public static void eurey2
                    ( double[] coord_a, double[] coord_c
                    , double ureybrad_Kub, double ureybrad_S0
                    , ref SMatrix3x3 a_hess_a, ref SMatrix3x3 a_hess_c
                    , ref SMatrix3x3 c_hess_a, ref SMatrix3x3 c_hess_c
                    )
                {
                    SMatrix3x3 a0_hess_a0 = default, a0_hess_c0 = default;
                    eurey2(coord_a, coord_c, ureybrad_Kub, ureybrad_S0, ref a0_hess_a0, ref a0_hess_c0);
                    a_hess_a.UpdateByAdd(a0_hess_a0     );
                    a_hess_c.UpdateByAdd(a0_hess_c0     );
                    c_hess_a.UpdateByAdd(a0_hess_c0.Tr());
                    c_hess_c.UpdateByAdd(a0_hess_a0     );
                }
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1993  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ################################################################      */
/// c     ##                                                            ##      */
/// c     ##  subroutine eurey2  --  atom-by-atom Urey-Bradley Hessian  ##      */
/// c     ##                                                            ##      */
/// c     ################################################################      */
/// c                                                                           */
/// c                                                                           */
/// c     "eurey2" calculates second derivatives of the Urey-Bradley            */
/// c     interaction energy for a single atom at a time                        */
/// c                                                                           */
/// c                                                                           */
/*       subroutine eurey2 (i)                                                  */  public static void eurey2
/*       use atoms                                                              */      ( double[] coord_a, double[] coord_c, double ureybrad_Kub, double ureybrad_S0
/*       use bound                                                              */      , ref SMatrix3x3 a_hess_a, ref SMatrix3x3 a_hess_c
/*       use couple                                                             */      )
/*       use group                                                              */  {
/*                                                                              */      double x_ia = coord_a[0];
/*                                                                              */      double y_ia = coord_a[1];
/*       use hessn                                                              */      double z_ia = coord_a[2];
/*       use urey                                                               */      double x_ic = coord_c[0];
/*       use urypot                                                             */      double y_ic = coord_c[1];
/*       implicit none                                                          */      double z_ic = coord_c[2];
/*       integer i,j,ia,ic,iurey                                                */
/*       real*8 ideal,force,fgrp                                                */      double ideal,force;
/*       real*8 xac,yac,zac                                                     */      double xac,yac,zac;
/*       real*8 rac,rac2                                                        */      double rac,rac2;
/*       real*8 dt,dt2,term                                                     */      double dt,dt2,term;
/*       real*8 termx,termy,termz                                               */      double termx,termy,termz;
/*       real*8 de,deddt,d2eddt2                                                */      double de,deddt,d2eddt2;
/*       real*8 d2e(3,3)                                                        */      SMatrix3x3 d2e = default;
/*       logical proceed                                                        */
/// c                                                                           */
/// c                                                                           */
/// c     calculate the Urey-Bradley interaction Hessian elements               */
/// c                                                                           */
/*       do iurey = 1, nurey                                                    */
/*          ia = iury(1,iurey)                                                  */
/*          ic = iury(3,iurey)                                                  */
/*          ideal = ul(iurey)                                                   */      ideal = ureybrad_S0 ;
/*          force = uk(iurey)                                                   */      force = ureybrad_Kub;
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          proceed = (i.eq.ia .or. i.eq.ic)                                    */
/*          if (proceed .and. use_group)                                        */
/*      &      call groups (proceed,fgrp,ia,ic,0,0,0,0)                         */
/// c                                                                           */
/// c     compute the value of the 1-3 distance deviation                       */
/// c                                                                           */
/*          if (proceed) then                                                   */
/*             if (i .eq. ic) then                                              */
/*                ic = ia                                                       */
/*                ia = i                                                        */
/*             end if                                                           */
/*             xac = x(ia) - x(ic)                                              */      xac = x_ia - x_ic;
/*             yac = y(ia) - y(ic)                                              */      yac = y_ia - y_ic;
/*             zac = z(ia) - z(ic)                                              */      zac = z_ia - z_ic;
/*             if (use_polymer)  call image (xac,yac,zac)                       */
/*             rac2 = xac*xac + yac*yac + zac*zac                               */      rac2 = xac*xac + yac*yac + zac*zac;
/*             rac = sqrt(rac2)                                                 */      rac = sqrt(rac2);
/*             dt = rac - ideal                                                 */      dt = rac - ideal;
/*             dt2 = dt * dt                                                    */      dt2 = dt * dt   ;
/*             deddt = 2.0d0 * ureyunit * force * dt                            */      deddt = 2.0 * ureyunit * force * dt
/*      &                 * (1.0d0+1.5d0*cury*dt+2.0d0*qury*dt2)                */                 * (1.0+1.5*cury*dt+2.0*qury*dt2);
/*             d2eddt2 = 2.0d0 * ureyunit * force                               */      d2eddt2 = 2.0 * ureyunit * force
/*      &                   * (1.0d0+3.0d0*cury*dt+6.0d0*qury*dt2)              */                   * (1.0+3.0*cury*dt+6.0*qury*dt2);
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*             if (use_group) then                                              */
/*                deddt = deddt * fgrp                                          */
/*                d2eddt2 = d2eddt2 * fgrp                                      */
/*             end if                                                           */
/// c                                                                           */
/// c     set the chain rule terms for the Hessian elements                     */
/// c                                                                           */
/*             de = deddt / rac                                                 */      de = deddt / rac          ;
/*             term = (d2eddt2-de) / rac2                                       */      term = (d2eddt2-de) / rac2;
/*             termx = term * xac                                               */      termx = term * xac        ;
/*             termy = term * yac                                               */      termy = term * yac        ;
/*             termz = term * zac                                               */      termz = term * zac        ;
/*             d2e(1,1) = termx*xac + de                                        */      d2e[1-1,1-1] = termx*xac + de ;
/*             d2e(1,2) = termx*yac                                             */      d2e[1-1,2-1] = termx*yac      ;
/*             d2e(1,3) = termx*zac                                             */      d2e[1-1,3-1] = termx*zac      ;
/*             d2e(2,1) = d2e(1,2)                                              */      d2e[2-1,1-1] = d2e[1-1,2-1]   ;
/*             d2e(2,2) = termy*yac + de                                        */      d2e[2-1,2-1] = termy*yac + de ;
/*             d2e(2,3) = termy*zac                                             */      d2e[2-1,3-1] = termy*zac      ;
/*             d2e(3,1) = d2e(1,3)                                              */      d2e[3-1,1-1] = d2e[1-1,3-1]   ;
/*             d2e(3,2) = d2e(2,3)                                              */      d2e[3-1,2-1] = d2e[2-1,3-1]   ;
/*             d2e(3,3) = termz*zac + de                                        */      d2e[3-1,3-1] = termz*zac + de ;
/// c                                                                           */
/// c     increment diagonal and off-diagonal Hessian elements                  */
/// c                                                                           */
/*             do j = 1, 3                                                      */      for(int j=0; j<3; j++) {
/*                hessx(j,ia) = hessx(j,ia) + d2e(1,j)                          */          a_hess_a[1-1,j] = a_hess_a[1-1,j] + d2e[1-1,j];
/*                hessy(j,ia) = hessy(j,ia) + d2e(2,j)                          */          a_hess_a[2-1,j] = a_hess_a[2-1,j] + d2e[2-1,j];
/*                hessz(j,ia) = hessz(j,ia) + d2e(3,j)                          */          a_hess_a[3-1,j] = a_hess_a[3-1,j] + d2e[3-1,j];
/*                hessx(j,ic) = hessx(j,ic) - d2e(1,j)                          */          a_hess_c[1-1,j] = a_hess_c[1-1,j] - d2e[1-1,j];
/*                hessy(j,ic) = hessy(j,ic) - d2e(2,j)                          */          a_hess_c[2-1,j] = a_hess_c[2-1,j] - d2e[2-1,j];
/*                hessz(j,ic) = hessz(j,ic) - d2e(3,j)                          */          a_hess_c[3-1,j] = a_hess_c[3-1,j] - d2e[3-1,j];
/*             end do                                                           */      }
/*          end if                                                              */
/*       end do                                                                 */
/*       return                                                                 */
/*       end                                                                    */  }
            }
        }
    }
}
