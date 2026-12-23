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
                public static double eurey
                    ( double[] coord_a, double[] coord_c, Tinker.Prm.Ureybrad ureybrad )
                {
                    return eurey(coord_a, coord_c, ureybrad.Kub, ureybrad.S0);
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
/// c     ###########################################################           */
/// c     ##                                                       ##           */
/// c     ##  subroutine eurey  --  Urey-Bradley potential energy  ##           */
/// c     ##                                                       ##           */
/// c     ###########################################################           */
/// c                                                                           */
/// c                                                                           */
/// c     "eurey" calculates the Urey-Bradley 1-3 interaction energy            */
/// c                                                                           */
/// c                                                                           */
/*       subroutine eurey                                                       */  public static double eurey
/*       use atoms                                                              */      ( double[] coord_a, double[] coord_c
/*       use bound                                                              */      , double ureybrad_Kub, double ureybrad_S0
/*       use energi                                                             */      )
/*       use group                                                              */  {
/*                                                                              */      double x_ia = coord_a[0];
/*                                                                              */      double y_ia = coord_a[1];
/*                                                                              */      double z_ia = coord_a[2];
/*                                                                              */      double x_ic = coord_c[0];
/*                                                                              */      double y_ic = coord_c[1];
/*                                                                              */      double z_ic = coord_c[2];
/*       use urey                                                               */
/*       use urypot                                                             */
/*       use usage                                                              */
/*       implicit none                                                          */
/*       integer i,ia,ic                                                        */
/*       real*8 e,ideal,force                                                   */      double e,ideal,force;
/*       real*8 dt,dt2,fgrp                                                     */      double dt,dt2;
/*       real*8 xac,yac,zac,rac                                                 */      double xac,yac,zac,rac;
/*       logical proceed                                                        */
/// c                                                                           */
/// c                                                                           */
/// c     zero out the Urey-Bradley interaction energy                          */
/// c                                                                           */
/*       eub = 0.0d0                                                            */
/*       if (nurey .eq. 0)  return                                              */
/// c                                                                           */
/// c     OpenMP directives for the major loop structure                        */
/// c                                                                           */
/* !$OMP PARALLEL default(private) shared(nurey,iury,ul,uk,                     */
/* !$OMP& use,x,y,z,cury,qury,ureyunit,use_group,use_polymer)                   */
/* !$OMP& shared(eub)                                                           */
/* !$OMP DO reduction(+:eub)                                                    */
/// c                                                                           */
/// c     calculate the Urey-Bradley 1-3 energy term                            */
/// c                                                                           */
/*       do i = 1, nurey                                                        */
/*          ia = iury(1,i)                                                      */
/*          ic = iury(3,i)                                                      */
/*          ideal = ul(i)                                                       */      ideal = ureybrad_S0 ;
/*          force = uk(i)                                                       */      force = ureybrad_Kub;
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          proceed = .true.                                                    */
/*          if (use_group)  call groups (proceed,fgrp,ia,ic,0,0,0,0)            */
/*          if (proceed)  proceed = (use(ia) .or. use(ic))                      */
/// c                                                                           */
/// c     compute the value of the 1-3 distance deviation                       */
/// c                                                                           */
/*          if (proceed) then                                                   */
/*             xac = x(ia) - x(ic)                                              */      xac = x_ia - x_ic;
/*             yac = y(ia) - y(ic)                                              */      yac = y_ia - y_ic;
/*             zac = z(ia) - z(ic)                                              */      zac = z_ia - z_ic;
/*             if (use_polymer)  call image (xac,yac,zac)                       */
/*             rac = sqrt(xac*xac + yac*yac + zac*zac)                          */      rac = sqrt(xac*xac + yac*yac + zac*zac);
/*             dt = rac - ideal                                                 */      dt = rac - ideal;
/*             dt2 = dt * dt                                                    */      dt2 = dt * dt   ;
/// c                                                                           */
/// c     calculate the Urey-Bradley energy for this interaction                */
/// c                                                                           */
/*             e = ureyunit * force * dt2 * (1.0d0+cury*dt+qury*dt2)            */      e = ureyunit * force * dt2 * (1.0+cury*dt+qury*dt2);
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*             if (use_group)  e = e * fgrp                                     */
/// c                                                                           */
/// c     increment the total Urey-Bradley energy                               */
/// c                                                                           */
/*             eub = eub + e                                                    */
/*          end if                                                              */
/*       end do                                                                 */
/// c                                                                           */
/// c     OpenMP directives for the major loop structure                        */
/// c                                                                           */
/* !$OMP END DO                                                                 */
/* !$OMP END PARALLEL                                                           */
/*       return                                                                 */      return e;
/*       end                                                                    */  }
            }
        }
    }
}
