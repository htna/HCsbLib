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
/// c                                                                           */
/// c                                                                           */
/// c     ###################################################                   */
/// c     ##  COPYRIGHT (C)  1992  by  Jay William Ponder  ##                   */
/// c     ##              All Rights Reserved              ##                   */
/// c     ###################################################                   */
/// c                                                                           */
/// c     ##############################################################        */
/// c     ##                                                          ##        */
/// c     ##  potent.i  --  usage of each potential energy component  ##        */
/// c     ##                                                          ##        */
/// c     ##############################################################        */
/// c                                                                           */
/// c                                                                           */
/*/ c     use_bond    logical flag governing use of bond stretch potential      */  public static bool use_bond   = true;
/*/ c     use_angle   logical flag governing use of angle bend potential        */  public static bool use_angle  = true;
/*/ c     use_strbnd  logical flag governing use of stretch-bend potential      */
/*/ c     use_urey    logical flag governing use of Urey-Bradley potential      */  public static bool use_urey   = true;
/*/ c     use_angang  logical flag governing use of angle-angle cross term      */
/*/ c     use_opbend  logical flag governing use of out-of-plane bend term      */
/*/ c     use_opdist  logical flag governing use of out-of-plane distance       */
/*/ c     use_improp  logical flag governing use of improper dihedral term      */  public static bool use_improp = true;
/*/ c     use_imptor  logical flag governing use of improper torsion term       */
/*/ c     use_tors    logical flag governing use of torsional potential         */  public static bool use_tors   = true;
/*/ c     use_pitors  logical flag governing use of pi-orbital torsion term     */
/*/ c     use_strtor  logical flag governing use of stretch-torsion term        */
/*/ c     use_tortor  logical flag governing use of torsion-torsion term        */
/*/ c     use_vdw     logical flag governing use of vdw der Waals potential     */  public static bool use_vdw    = true;
/*/ c     use_charge  logical flag governing use of charge-charge potential     */  public static bool use_charge = true;
/*/ c     use_chgdpl  logical flag governing use of charge-dipole potential     */
/*/ c     use_dipole  logical flag governing use of dipole-dipole potential     */
/*/ c     use_mpole   logical flag governing use of multipole potential         */
/*/ c     use_polar   logical flag governing use of polarization term           */
/*/ c     use_rxnfld  logical flag governing use of reaction field term         */
/*/ c     use_solv    logical flag governing use of continuum solvation         */
/*/ c     use_metal   logical flag governing use of ligand field term           */
/*/ c     use_geom    logical flag governing use of geometric restraints        */
/*/ c     use_extra   logical flag governing use of extra potential term        */
/*/ c     use_born    logical flag governing use of Born radii values           */
/*/ c     use_orbit   logical flag governing use of pisystem computation        */
/*/ c                                                                           */
/*/ c                                                                           */
/*        logical use_bond,use_angle,use_strbnd                                 */
/*        logical use_urey,use_angang,use_opbend                                */
/*        logical use_opdist,use_improp,use_imptor                              */
/*        logical use_tors,use_pitors,use_strtor                                */
/*        logical use_tortor,use_vdw,use_charge                                 */
/*        logical use_chgdpl,use_dipole,use_mpole                               */
/*        logical use_polar,use_rxnfld,use_solv                                 */
/*        logical use_metal,use_geom,use_extra                                  */
/*        logical use_born,use_orbit                                            */
/*        common /potent/ use_bond,use_angle,use_strbnd,use_urey,use_angang,    */
/*       &                use_opbend,use_opdist,use_improp,use_imptor,          */
/*       &                use_tors,use_pitors,use_strtor,use_tortor,use_vdw,    */
/*       &                use_charge,use_chgdpl,use_dipole,use_mpole,           */
/*       &                use_polar,use_rxnfld,use_solv,use_metal,use_geom,     */
/*       &                use_extra,use_born,use_orbit                          */
        }
    }
}
