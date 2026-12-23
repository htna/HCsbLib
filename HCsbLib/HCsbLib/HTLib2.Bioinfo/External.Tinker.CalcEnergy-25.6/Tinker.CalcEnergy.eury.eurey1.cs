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
                // Tinker 25.6: single-interaction calculation; Fortran reference retained below.
                // As in the 6.2.06 port, other Fortran branches remain reference comments.
                // The forc arguments accumulate the energy gradient (+dE/dx), as in Tinker.
/// c                                                                            */
/// c                                                                            */
/// c     ###################################################                    */
/// c     ##  COPYRIGHT (C)  1993  by  Jay William Ponder  ##                    */
/// c     ##              All Rights Reserved              ##                    */
/// c     ###################################################                    */
/// c                                                                            */
/// c     ################################################################       */
/// c     ##                                                            ##       */
/// c     ##  subroutine eurey1  --  bond stretch energy & derivatives  ##       */
/// c     ##                                                            ##       */
/// c     ################################################################       */
/// c                                                                            */
/// c                                                                            */
/// c     "eurey1" calculates the Urey-Bradley interaction energy and            */
/// c     its first derivatives with respect to Cartesian coordinates            */
/// c                                                                            */
/// c                                                                            */
/*       subroutine eurey1                                                      */  public static void eurey1
/*       use atoms                                                              */
/*       use bound                                                              */
/*       use deriv                                                              */
/*       use energi                                                             */
/*       use group                                                              */
/*       use urey                                                               */
/*       use urypot                                                             */
/*       use usage                                                              */
/*       use virial                                                             */
/*       implicit none                                                          */      ( double[] coord_a, double[] coord_c, Tinker.Prm.Ureybrad ureybrad
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_c, ref double enrg)
/*                                                                              */  {
/*                                                                              */      eurey1(coord_a, coord_c, ureybrad.Kub, ureybrad.S0, ref forc_a, ref forc_c, ref enrg);
/*                                                                              */  }
/*                                                                              */  public static void eurey1
/*                                                                              */      ( double[] coord_a, double[] coord_c
/*                                                                              */      , double ureybrad_Kub, double ureybrad_S0
/*                                                                              */      , ref SVector3 forc_a, ref SVector3 forc_c, ref double enrg)
/*                                                                              */  {
/*       integer i,ia,ic                                                        */
/*                                                                              */      double e,de,ideal,force;
/*       real*8 e,de                                                            */
/*       real*8 ideal,force                                                     */
/*       real*8 dt,dt2,deddt,fgrp                                               */      double dt,dt2,deddt;
/*       real*8 dedx,dedy,dedz                                                  */      double dedx,dedy,dedz;
/*       real*8 xac,yac,zac,rac                                                 */
/*       real*8 vxx,vyy,vzz                                                     */
/*       real*8 vyx,vzx,vzy                                                     */
/*                                                                              */      double xac,yac,zac,rac;
/*       logical proceed                                                        */
/// c                                                                            */
/// c                                                                            */
/// c     zero out the Urey-Bradley energy and first derivatives                 */
/// c                                                                            */
/*       eub = 0.0d0                                                            */
/*       do i = 1, n                                                            */
/*          deub(1,i) = 0.0d0                                                   */
/*          deub(2,i) = 0.0d0                                                   */
/*          deub(3,i) = 0.0d0                                                   */
/*       end do                                                                 */
/*       if (nurey .eq. 0)  return                                              */
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP PARALLEL default(private) shared(nurey,iury,ul,uk,                     */
/* !$OMP& use,x,y,z,cury,qury,ureyunit,use_group,use_polymer)                   */
/* !$OMP& shared(eub,deub,vir)                                                  */
/* !$OMP DO reduction(+:eub,deub,vir)                                           */
/// c                                                                            */
/// c     calculate the Urey-Bradley 1-3 energy and first derivatives            */
/// c                                                                            */
/*       do i = 1, nurey                                                        */
/*          ia = iury(1,i)                                                      */
/*          ic = iury(3,i)                                                      */
/*          ideal = ul(i)                                                       */      ideal = ureybrad_S0 ;
/*          force = uk(i)                                                       */      force = ureybrad_Kub;
/// c                                                                            */
/// c     decide whether to compute the current interaction                      */
/// c                                                                            */
/*          proceed = .true.                                                    */
/*          if (use_group)  call groups (proceed,fgrp,ia,ic,0,0,0,0)            */
/*          if (proceed)  proceed = (use(ia) .or. use(ic))                      */
/// c                                                                            */
/// c     compute the value of the 1-3 distance deviation                        */
/// c                                                                            */
/*          if (proceed) then                                                   */
/*             xac = x(ia) - x(ic)                                              */      xac = coord_a[0] - coord_c[0];
/*             yac = y(ia) - y(ic)                                              */      yac = coord_a[1] - coord_c[1];
/*             zac = z(ia) - z(ic)                                              */      zac = coord_a[2] - coord_c[2];
/*             if (use_polymer)  call image (xac,yac,zac)                       */
/*             rac = sqrt(xac*xac + yac*yac + zac*zac)                          */      rac = sqrt(xac*xac + yac*yac + zac*zac);
/*             dt = rac - ideal                                                 */      dt = rac - ideal;
/*             dt2 = dt * dt                                                    */      dt2 = dt * dt   ;
/*             e = ureyunit * force * dt2 * (1.0d0+cury*dt+qury*dt2)            */      e = ureyunit * force * dt2 * (1.0+cury*dt+qury*dt2);
/*             deddt = 2.0d0 * ureyunit * force * dt                            */      deddt = 2.0 * ureyunit * force * dt
/*      &                 * (1.0d0+1.5d0*cury*dt+2.0d0*qury*dt2)                */                 * (1.0+1.5*cury*dt+2.0*qury*dt2);
/// c                                                                            */
/// c     scale the interaction based on its group membership                    */
/// c                                                                            */
/*             if (use_group) then                                              */
/*                e = e * fgrp                                                  */
/*                deddt = deddt * fgrp                                          */
/*             end if                                                           */
/// c                                                                            */
/// c     compute chain rule terms needed for derivatives                        */
/// c                                                                            */
/*             de = deddt / rac                                                 */      de = deddt / rac;
/*             dedx = de * xac                                                  */      dedx = de * xac ;
/*             dedy = de * yac                                                  */      dedy = de * yac ;
/*             dedz = de * zac                                                  */      dedz = de * zac ;
/// c                                                                            */
/// c     increment the total Urey-Bradley energy and first derivatives          */
/// c                                                                            */
/*             eub = eub + e                                                    */      enrg = enrg + e                 ;
/*             deub(1,ia) = deub(1,ia) + dedx                                   */      forc_a[1-1] = forc_a[1-1] + dedx;
/*             deub(2,ia) = deub(2,ia) + dedy                                   */      forc_a[2-1] = forc_a[2-1] + dedy;
/*             deub(3,ia) = deub(3,ia) + dedz                                   */      forc_a[3-1] = forc_a[3-1] + dedz;
/*             deub(1,ic) = deub(1,ic) - dedx                                   */      forc_c[1-1] = forc_c[1-1] - dedx;
/*             deub(2,ic) = deub(2,ic) - dedy                                   */      forc_c[2-1] = forc_c[2-1] - dedy;
/*             deub(3,ic) = deub(3,ic) - dedz                                   */      forc_c[3-1] = forc_c[3-1] - dedz;
/// c                                                                            */
/// c     increment the internal virial tensor components                        */
/// c                                                                            */
/*             vxx = xac * dedx                                                 */
/*             vyx = yac * dedx                                                 */
/*             vzx = zac * dedx                                                 */
/*             vyy = yac * dedy                                                 */
/*             vzy = zac * dedy                                                 */
/*             vzz = zac * dedz                                                 */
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
