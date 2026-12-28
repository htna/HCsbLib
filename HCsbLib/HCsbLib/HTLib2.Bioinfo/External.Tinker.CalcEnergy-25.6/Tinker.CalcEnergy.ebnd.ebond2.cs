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
                public static void ebond2
                    ( double[] coord_i, double[] coord_j
                    , Tinker.Prm.Bond bond
                    , ref SMatrix3x3 i_hess_i, ref SMatrix3x3 i_hess_j
                    , ref SMatrix3x3 j_hess_i, ref SMatrix3x3 j_hess_j
                    )
                {
                    ebond2(coord_i, coord_j, bond.Kb, bond.b0, ref i_hess_i, ref i_hess_j, ref j_hess_i, ref j_hess_j);
                }
                public static void ebond2
                    ( double[] coord_i, double[] coord_j
                    , double bond_Kb, double bond_b0
                    , ref SMatrix3x3 i_hess_i, ref SMatrix3x3 i_hess_j
                    , ref SMatrix3x3 j_hess_i, ref SMatrix3x3 j_hess_j
                    )
                {
                    SMatrix3x3 i0_hess_i0 = default, i0_hess_j0 = default;
                    ebond2(coord_i, coord_j, bond_Kb, bond_b0, ref i0_hess_i0, ref i0_hess_j0);
                    i_hess_i.UpdateByAdd(i0_hess_i0     );
                    i_hess_j.UpdateByAdd(i0_hess_j0     );
                    j_hess_i.UpdateByAdd(i0_hess_j0.Tr());
                    j_hess_j.UpdateByAdd(i0_hess_i0     );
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
/// c     ################################################################      */
/// c     ##                                                            ##      */
/// c     ##  subroutine ebond2  --  atom-by-atom bond stretch Hessian  ##      */
/// c     ##                                                            ##      */
/// c     ################################################################      */
/// c                                                                           */
/// c                                                                           */
/// c     "ebond2" calculates second derivatives of the bond                    */
/// c     stretching energy for a single atom at a time                         */
/// c                                                                           */
/// c                                                                           */
/*       subroutine ebond2 (i)                                                  */  public static void ebond2
/*       use atmlst                                                             */      ( double[] coord_i, double[] coord_j
/*       use atoms                                                              */      , double bond_Kb, double bond_b0
/*       use bndpot                                                             */      , ref SMatrix3x3 i_hess_i, ref SMatrix3x3 i_hess_j
/*       use bndstr                                                             */      )
/*       use bound                                                              */  {
/*                                                                              */      double x_ia = coord_i[0];
/*                                                                              */      double y_ia = coord_i[1];
/*       use couple                                                             */      double z_ia = coord_i[2];
/*       use group                                                              */      double x_ib = coord_j[0];
/*       use hessn                                                              */      double y_ib = coord_j[1];
/*       implicit none                                                          */      double z_ib = coord_j[2];
/*       integer i,j,k,ia,ib                                                    */
/*       real*8 ideal,force,fgrp                                                */      double ideal,force;
/*       real*8 xab,yab,zab                                                     */      double xab,yab,zab;
/*       real*8 rab,rab2                                                        */      double rab,rab2;
/*       real*8 expterm,bde                                                     */
/*       real*8 dt,dt2,term                                                     */      double dt,dt2,term;
/*       real*8 termx,termy,termz                                               */      double termx,termy,termz;
/*       real*8 de,deddt,d2eddt2                                                */      double de,deddt,d2eddt2;
/*       real*8 d2e(3,3)                                                        */      SMatrix3x3 d2e = default;
/*       logical proceed                                                        */
/// c                                                                           */
/// c                                                                           */
/// c     calculate the bond stretch interaction Hessian elements               */
/// c                                                                           */
/*       ia = i                                                                 */
/*       do k = 1, n12(ia)                                                      */
/*          j = bndlist(k,ia)                                                   */
/*          if (ibnd(1,j) .eq. ia) then                                         */
/*             ib = ibnd(2,j)                                                   */
/*          else                                                                */
/*             ib = ibnd(1,j)                                                   */
/*          end if                                                              */
/*          ideal = bl(j)                                                       */      ideal = bond_b0;
/*          force = bk(j)                                                       */      force = bond_Kb;
/// c                                                                           */
/// c     decide whether to compute the current interaction                     */
/// c                                                                           */
/*          proceed = .true.                                                    */
/*          if (use_group)  call groups (proceed,fgrp,ia,ib,0,0,0,0)            */
/// c                                                                           */
/// c     compute the value of the bond length deviation                        */
/// c                                                                           */
/*          if (proceed) then                                                   */
/*             xab = x(ia) - x(ib)                                              */      xab = x_ia - x_ib;
/*             yab = y(ia) - y(ib)                                              */      yab = y_ia - y_ib;
/*             zab = z(ia) - z(ib)                                              */      zab = z_ia - z_ib;
/*             if (use_polymer)  call image (xab,yab,zab)                       */
/*             rab2 = xab*xab + yab*yab + zab*zab                               */      rab2 = xab*xab + yab*yab + zab*zab;
/*             rab = sqrt(rab2)                                                 */      rab = sqrt(rab2);
/*             dt = rab - ideal                                                 */      dt = rab - ideal;
/// c                                                                           */
/// c     harmonic potential uses Taylor expansion of Morse potential           */
/// c     through the fourth power of the bond length deviation                 */
/// c                                                                           */
/*             if (bndtyp .eq. 'HARMONIC') then                                 */
/*                dt2 = dt * dt                                                 */      dt2 = dt * dt;
/*                deddt = 2.0d0 * bndunit * force * dt                          */      deddt = 2.0 * bndunit * force * dt
/*      &                    * (1.0d0+1.5d0*cbnd*dt+2.0d0*qbnd*dt2)             */                 * (1.0+1.5*cbnd*dt+2.0*qbnd*dt2);
/*                d2eddt2 = 2.0d0 * bndunit * force                             */      d2eddt2 = 2.0 * bndunit * force
/*      &                      * (1.0d0+3.0d0*cbnd*dt+6.0d0*qbnd*dt2)           */                   * (1.0+3.0*cbnd*dt+6.0*qbnd*dt2);
/// c                                                                           */
/// c     Morse potential uses energy = BDE * (1 - e**(-alpha*dt))**2           */
/// c     with the approximations alpha = sqrt(ForceConst/BDE) = 2              */
/// c     and BDE = Bond Dissociation Energy = ForceConst/alpha**2              */
/// c                                                                           */
/*             else if (bndtyp .eq. 'MORSE') then                               */
/*                expterm = exp(-2.0d0*dt)                                      */
/*                bde = 0.25d0 * bndunit * force                                */
/*                deddt = 4.0d0 * bde * (1.0d0-expterm) * expterm               */
/*                d2eddt2 = -8.0d0 * bde * (1.0d0-2.0d0*expterm) * expterm      */
/*             end if                                                           */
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
/*             if (rab2 .eq. 0.0d0) then                                        */      if (rab2 == 0.0) {
/*                de = 0.0d0                                                    */         de = 0.0;
/*                term = 0.0d0                                                  */         term = 0.0;
/*             else                                                             */      } else {
/*                de = deddt / rab                                              */         de = deddt / rab;
/*                term = (d2eddt2-de) / rab2                                    */         term = (d2eddt2-de) / rab2;
/*             end if                                                           */      }
/*             termx = term * xab                                               */      termx = term * xab;
/*             termy = term * yab                                               */      termy = term * yab;
/*             termz = term * zab                                               */      termz = term * zab;
/*             d2e(1,1) = termx*xab + de                                        */      d2e[1-1,1-1] = termx*xab + de;
/*             d2e(1,2) = termx*yab                                             */      d2e[1-1,2-1] = termx*yab;
/*             d2e(1,3) = termx*zab                                             */      d2e[1-1,3-1] = termx*zab;
/*             d2e(2,1) = d2e(1,2)                                              */      d2e[2-1,1-1] = d2e[1-1,2-1];
/*             d2e(2,2) = termy*yab + de                                        */      d2e[2-1,2-1] = termy*yab + de;
/*             d2e(2,3) = termy*zab                                             */      d2e[2-1,3-1] = termy*zab;
/*             d2e(3,1) = d2e(1,3)                                              */      d2e[3-1,1-1] = d2e[1-1,3-1];
/*             d2e(3,2) = d2e(2,3)                                              */      d2e[3-1,2-1] = d2e[2-1,3-1];
/*             d2e(3,3) = termz*zab + de                                        */      d2e[3-1,3-1] = termz*zab + de;
/// c                                                                           */
/// c     increment diagonal and off-diagonal Hessian elements                  */
/// c                                                                           */
/*             do j = 1, 3                                                      */      for(int j=0; j<3; j++) {
/*                hessx(j,ia) = hessx(j,ia) + d2e(1,j)                          */          i_hess_i[1-1,j] = i_hess_i[1-1,j] + d2e[1-1,j];
/*                hessy(j,ia) = hessy(j,ia) + d2e(2,j)                          */          i_hess_i[2-1,j] = i_hess_i[2-1,j] + d2e[2-1,j];
/*                hessz(j,ia) = hessz(j,ia) + d2e(3,j)                          */          i_hess_i[3-1,j] = i_hess_i[3-1,j] + d2e[3-1,j];
/*                hessx(j,ib) = hessx(j,ib) - d2e(1,j)                          */          i_hess_j[1-1,j] = i_hess_j[1-1,j] - d2e[1-1,j];
/*                hessy(j,ib) = hessy(j,ib) - d2e(2,j)                          */          i_hess_j[2-1,j] = i_hess_j[2-1,j] - d2e[2-1,j];
/*                hessz(j,ib) = hessz(j,ib) - d2e(3,j)                          */          i_hess_j[3-1,j] = i_hess_j[3-1,j] - d2e[3-1,j];
/*             end do                                                           */      }
/*          end if                                                              */
/*       end do                                                                 */
/*       return                                                                 */
/*       end                                                                    */  }
            }
        }
    }
}
