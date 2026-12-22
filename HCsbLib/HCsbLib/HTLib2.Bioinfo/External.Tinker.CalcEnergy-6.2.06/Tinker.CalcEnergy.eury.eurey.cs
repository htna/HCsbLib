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
            public partial class eury
            {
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
/*        subroutine eurey                                                      */  public static double eurey
/*        implicit none                                                         */      ( double[] coord_a, double[] coord_c, Tinker.Prm.Ureybrad ureybrad )
/*        include 'sizes.i'                                                     */  {
/*        include 'atoms.i'                                                     */      return eurey(coord_a, coord_c, ureybrad.Kub, ureybrad.S0);
/*        include 'bound.i'                                                     */  }
/*        include 'energi.i'                                                    */
/*        include 'group.i'                                                     */  public static double eurey
/*        include 'urey.i'                                                      */      ( double[] coord_a, double[] coord_c
/*        include 'urypot.i'                                                    */      , double ureybrad_Kub, double ureybrad_S0
/*        include 'usage.i'                                                     */      )
/*        integer i,ia,ic                                                       */  {
/*        real*8 e,ideal,force                                                  */      double e,ideal,force;
/*        real*8 dt,dt2,fgrp                                                    */      double dt,dt2;
/*        real*8 xac,yac,zac,rac                                                */      double xac,yac,zac,rac;
/*        logical proceed                                                       */
/// c                                                                           */
/// c                                                                           */
/// c     zero out the Urey-Bradley interaction energy                          */
/// c                                                                           */
/*        eub = 0.0d0                                                           */
/// c                                                                           */
/// c     calculate the Urey-Bradley 1-3 energy term                            */
/// c                                                                           */
/*        do i = 1, nurey                                                       */
/*           ia = iury(1,i)                                                     */
/*           ic = iury(3,i)                                                     */
/*           ideal = ul(i)                                                      */      ideal = ureybrad_S0 ;
/*           force = uk(i)                                                      */      force = ureybrad_Kub;
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*           proceed = .true.                                                   */
/*           if (use_group)  call groups (proceed,fgrp,ia,ic,0,0,0,0)           */
/*           if (proceed)  proceed = (use(ia) .or. use(ic))                     */
/// c                                                                           */
/// c     compute the value of the 1-3 distance deviation                       */
/// c                                                                           */
/*           if (proceed) then                                                  */
/*              xac = x(ia) - x(ic)                                             */      xac = coord_a[0] - coord_c[0];
/*              yac = y(ia) - y(ic)                                             */      yac = coord_a[1] - coord_c[1];
/*              zac = z(ia) - z(ic)                                             */      zac = coord_a[2] - coord_c[2];
/*              if (use_polymer)  call image (xac,yac,zac)                      */
/*              rac = sqrt(xac*xac + yac*yac + zac*zac)                         */      rac = sqrt(xac*xac + yac*yac + zac*zac);
/*              dt = rac - ideal                                                */      dt = rac - ideal;
/*              dt2 = dt * dt                                                   */      dt2 = dt * dt   ;
/// c                                                                           */
/// c     calculate the Urey-Bradley energy for this interaction                */
/// c                                                                           */
/*              e = ureyunit * force * dt2 * (1.0d0+cury*dt+qury*dt2)           */      e = ureyunit * force * dt2 * (1.0+cury*dt+qury*dt2);
/// c                                                                           */
/// c     scale the interaction based on its group membership                   */
/// c                                                                           */
/*              if (use_group)  e = e * fgrp                                    */
/// c                                                                           */
/// c     increment the total Urey-Bradley energy                               */
/// c                                                                           */
/*              eub = eub + e                                                   */
/*           end if                                                             */
/*        end do                                                                */
/*        return                                                                */      return e;
/*        end                                                                   */  }
            }
        }
    }
}
