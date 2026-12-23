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
            public partial class ebnd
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
/// c     ################################################################       */
/// c     ##                                                            ##       */
/// c     ##  subroutine ebond1  --  bond stretch energy & derivatives  ##       */
/// c     ##                                                            ##       */
/// c     ################################################################       */
/// c                                                                            */
/// c                                                                            */
/// c     "ebond1" calculates the bond stretching energy and                     */
/// c     first derivatives with respect to Cartesian coordinates                */
/// c                                                                            */
/// c                                                                            */
/*       subroutine ebond1                                                      */  public static void ebond1
/*       use atoms                                                              */
/*       use bndpot                                                             */
/*       use bndstr                                                             */
/*       use bound                                                              */
/*       use deriv                                                              */
/*       use energi                                                             */
/*       use group                                                              */
/*       use usage                                                              */
/*       use virial                                                             */
/*       implicit none                                                          */      ( double[] coordi, double[] coordj, Tinker.Prm.Bond bond
/*                                                                              */      , ref SVector3 forci, ref SVector3 forcj, ref double enrg)
/*                                                                              */  {
/*                                                                              */      ebond1(coordi, coordj, bond.Kb, bond.b0, ref forci, ref forcj, ref enrg);
/*                                                                              */  }
/*                                                                              */  public static void ebond1
/*                                                                              */      ( double[] coordi, double[] coordj
/*                                                                              */      , double bond_Kb, double bond_b0
/*                                                                              */      , ref SVector3 forci, ref SVector3 forcj, ref double enrg)
/*                                                                              */  {
/*       integer i,ia,ib                                                        */
/*       real*8 e,ideal,force                                                   */      double e,ideal,force;
/*       real*8 expterm,bde,fgrp                                                */
/*       real*8 dt,dt2,deddt                                                    */      double dt,dt2,deddt;
/*       real*8 de,dedx,dedy,dedz                                               */      double de,dedx,dedy,dedz;
/*       real*8 xab,yab,zab,rab                                                 */      double xab,yab,zab,rab;
/*       real*8 vxx,vyy,vzz                                                     */
/*       real*8 vyx,vzx,vzy                                                     */
/*       logical proceed                                                        */
/// c                                                                            */
/// c                                                                            */
/// c     zero out the bond energy and first derivatives                         */
/// c                                                                            */
/*       eb = 0.0d0                                                             */
/*       do i = 1, n                                                            */
/*          deb(1,i) = 0.0d0                                                    */
/*          deb(2,i) = 0.0d0                                                    */
/*          deb(3,i) = 0.0d0                                                    */
/*       end do                                                                 */
/*       if (nbond .eq. 0)  return                                              */
/// c                                                                            */
/// c     OpenMP directives for the major loop structure                         */
/// c                                                                            */
/* !$OMP PARALLEL default(private) shared(nbond,ibnd,bl,bk,use,                 */
/* !$OMP& x,y,z,cbnd,qbnd,bndtyp,bndunit,use_group,use_polymer)                 */
/* !$OMP& shared(eb,deb,vir)                                                    */
/* !$OMP DO reduction(+:eb,deb,vir)                                             */
/// c                                                                            */
/// c     calculate the bond stretch energy and first derivatives                */
/// c                                                                            */
/*       do i = 1, nbond                                                        */
/*          ia = ibnd(1,i)                                                      */
/*          ib = ibnd(2,i)                                                      */
/*          ideal = bl(i)                                                       */      ideal = bond_b0;
/*          force = bk(i)                                                       */      force = bond_Kb;
/// c                                                                            */
/// c     decide whether to compute the current interaction                      */
/// c                                                                            */
/*          proceed = .true.                                                    */
/*          if (use_group)  call groups (proceed,fgrp,ia,ib,0,0,0,0)            */
/*          if (proceed)  proceed = (use(ia) .or. use(ib))                      */
/// c                                                                            */
/// c     compute the value of the bond length deviation                         */
/// c                                                                            */
/*          if (proceed) then                                                   */
/*             xab = x(ia) - x(ib)                                              */      xab = coordi[0] - coordj[0];
/*             yab = y(ia) - y(ib)                                              */      yab = coordi[1] - coordj[1];
/*             zab = z(ia) - z(ib)                                              */      zab = coordi[2] - coordj[2];
/*             if (use_polymer)  call image (xab,yab,zab)                       */
/*             rab = sqrt(xab*xab + yab*yab + zab*zab)                          */      rab = Math.Sqrt(xab*xab + yab*yab + zab*zab);
/*             dt = rab - ideal                                                 */      dt = rab - ideal;
/// c                                                                            */
/// c     harmonic potential uses Taylor expansion of Morse potential            */
/// c     through the fourth power of the bond length deviation                  */
/// c                                                                            */
/*             if (bndtyp .eq. 'HARMONIC') then                                 */
/*                dt2 = dt * dt                                                 */      dt2 = dt * dt;
/*                e = bndunit * force * dt2 * (1.0d0+cbnd*dt+qbnd*dt2)          */      e = bndunit * force * dt2 * (1.0+cbnd*dt+qbnd*dt2);
/*                deddt = 2.0d0 * bndunit * force * dt                          */      deddt = 2.0 * bndunit * force * dt
/*      &                    * (1.0d0+1.5d0*cbnd*dt+2.0d0*qbnd*dt2)             */                 * (1.0+1.5*cbnd*dt+2.0*qbnd*dt2);
/// c                                                                            */
/// c     Morse potential uses energy = BDE * (1 - e**(-alpha*dt))**2            */
/// c     with the approximations alpha = sqrt(ForceConst/BDE) = 2               */
/// c     and BDE = Bond Dissociation Energy = ForceConst/alpha**2               */
/// c                                                                            */
/*             else if (bndtyp .eq. 'MORSE') then                               */
/*                expterm = exp(-2.0d0*dt)                                      */
/*                bde = 0.25d0 * bndunit * force                                */
/*                e = bde * (1.0d0-expterm)**2                                  */
/*                deddt = 4.0d0 * bde * (1.0d0-expterm) * expterm               */
/*             end if                                                           */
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
/*             if (rab .eq. 0.0d0) then                                         */      if (rab == 0.0) {
/*                de = 0.0d0                                                    */         de = 0.0;
/*             else                                                             */      } else {
/*                de = deddt / rab                                              */         de = deddt / rab;
/*             end if                                                           */      }
/*             dedx = de * xab                                                  */      dedx = de * xab;
/*             dedy = de * yab                                                  */      dedy = de * yab;
/*             dedz = de * zab                                                  */      dedz = de * zab;
/// c                                                                            */
/// c     increment the total bond energy and first derivatives                  */
/// c                                                                            */
/*             eb = eb + e                                                      */      enrg = enrg + e;
/*             deb(1,ia) = deb(1,ia) + dedx                                     */      forci[1-1] = forci[1-1] + dedx;
/*             deb(2,ia) = deb(2,ia) + dedy                                     */      forci[2-1] = forci[2-1] + dedy;
/*             deb(3,ia) = deb(3,ia) + dedz                                     */      forci[3-1] = forci[3-1] + dedz;
/*             deb(1,ib) = deb(1,ib) - dedx                                     */      forcj[1-1] = forcj[1-1] - dedx;
/*             deb(2,ib) = deb(2,ib) - dedy                                     */      forcj[2-1] = forcj[2-1] - dedy;
/*             deb(3,ib) = deb(3,ib) - dedz                                     */      forcj[3-1] = forcj[3-1] - dedz;
/// c                                                                            */
/// c     increment the internal virial tensor components                        */
/// c                                                                            */
/*             vxx = xab * dedx                                                 */
/*             vyx = yab * dedx                                                 */
/*             vzx = zab * dedx                                                 */
/*             vyy = yab * dedy                                                 */
/*             vzy = zab * dedy                                                 */
/*             vzz = zab * dedz                                                 */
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
