using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HTLib2;
using HTLib2.Bioinfo;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_25_6
    {
        public partial class CalcEnergy
        {
            public static partial class CGetEnrgGradHess
            {
                // Scalar pair Hessians return Hii and Hij. The partner blocks are
                // Hji = Hij.Tr() and Hjj = Hii, as in the 25.6 four-block wrappers.
                // pwgrad follows the 6.2.06 convention: pair terms off diagonal;
                // angle/torsion/improper terms on the diagonal. Row sums give grad.
                public static void UpdateTinkerEnrgGradHess_Bonds
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , Vector[][]     pwgrad            = null
                    )
                {
                    foreach(var bond in univ.bonds)
                    {
                        if(use_bond == false)
                        {
                            continue;
                        }
                        int i0 = bond.atoms[0].ID; var coord_0 = coords[i0];
                        int i1 = bond.atoms[1].ID; var coord_1 = coords[i1];
                        SMatrix3x3 _dhii = default, _dhij = default;
                        SMatrix3x3 _dhji = default, _dhjj = default;
                        Tinker_25_6.CalcEnergy.ebnd.ebond2
                            ( coord_0, coord_1, bond.Kb, bond.b0
                            , ref _dhii, ref _dhij
                            , ref _dhji, ref _dhjj
                            );
                        if(hess.HasBlock(i0,i1) == false) hess.SetBlock(i0, i1, new double[3,3]);
                        if(hess.HasBlock(i1,i0) == false) hess.SetBlock(i1, i0, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(ref _dhii, 1);
                        hess.GetBlock(i0, i1).UpdateAdd(ref _dhij, 1);
                        hess.GetBlock(i1, i0).UpdateAdd(ref _dhji, 1);
                        hess.GetBlock(i1, i1).UpdateAdd(ref _dhjj, 1);

                        SVector3 grad_0 = default;
                        SVector3 grad_1 = default;
                        Tinker_25_6.CalcEnergy.ebnd.ebond1
                            ( coord_0, coord_1, bond.Kb, bond.b0
                            , ref grad_0, ref grad_1, ref enrg_withgrad
                            );
                        HDebug.Assert((grad_0+grad_1).MaxAbs() < 0.00000001);
                        grad[i0].UpdateAdd(ref grad_0, 1);
                        grad[i1].UpdateAdd(ref grad_1, 1);
                        if(pwgrad != null)
                        {
                            if(pwgrad[i0][i1] == null) pwgrad[i0][i1] = new double[3];      pwgrad[i0][i1].UpdateAdd(ref grad_0, 1);
                            if(pwgrad[i1][i0] == null) pwgrad[i1][i0] = new double[3];      pwgrad[i1][i0].UpdateAdd(ref grad_1, 1);
                        }

                        enrg += Tinker_25_6.CalcEnergy.ebnd.ebond(coord_0, coord_1, bond.Kb, bond.b0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                    }
                }
                public static void UpdateTinkerEnrgGradHess_Angles
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , Vector[][]     pwgrad            = null
                    )
                {
                    if(use_angle == false)
                        return;

                    foreach(var angle in univ.angles)
                    {
                        int i0 = angle.atoms[0].ID; var coord_0 = coords[i0];
                        int i1 = angle.atoms[1].ID; var coord_1 = coords[i1];
                        int i2 = angle.atoms[2].ID; var coord_2 = coords[i2];

                        SMatrix3x3 a_hess_a = default, a_hess_b = default, a_hess_c = default;
                        SMatrix3x3 b_hess_a = default, b_hess_b = default, b_hess_c = default;
                        SMatrix3x3 c_hess_a = default, c_hess_b = default, c_hess_c = default;
                        Tinker_25_6.CalcEnergy.eang.eangle2
                            ( coord_0, coord_1, coord_2, angle.Ktheta, angle.Theta0
                            , ref a_hess_a, ref a_hess_b, ref a_hess_c
                            , ref b_hess_a, ref b_hess_b, ref b_hess_c
                            , ref c_hess_a, ref c_hess_b, ref c_hess_c
                            );
                        if(hess.HasBlock(i0,i1) == false) hess.SetBlock(i0, i1, new double[3,3]);
                        if(hess.HasBlock(i0,i2) == false) hess.SetBlock(i0, i2, new double[3,3]);
                        if(hess.HasBlock(i1,i0) == false) hess.SetBlock(i1, i0, new double[3,3]);
                        if(hess.HasBlock(i1,i2) == false) hess.SetBlock(i1, i2, new double[3,3]);
                        if(hess.HasBlock(i2,i0) == false) hess.SetBlock(i2, i0, new double[3,3]);
                        if(hess.HasBlock(i2,i1) == false) hess.SetBlock(i2, i1, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(ref a_hess_a, 1);
                        hess.GetBlock(i0, i1).UpdateAdd(ref a_hess_b, 1);
                        hess.GetBlock(i0, i2).UpdateAdd(ref a_hess_c, 1);
                        hess.GetBlock(i1, i0).UpdateAdd(ref b_hess_a, 1);
                        hess.GetBlock(i1, i1).UpdateAdd(ref b_hess_b, 1);
                        hess.GetBlock(i1, i2).UpdateAdd(ref b_hess_c, 1);
                        hess.GetBlock(i2, i0).UpdateAdd(ref c_hess_a, 1);
                        hess.GetBlock(i2, i1).UpdateAdd(ref c_hess_b, 1);
                        hess.GetBlock(i2, i2).UpdateAdd(ref c_hess_c, 1);

                        SVector3 grad_0 = default;
                        SVector3 grad_1 = default;
                        SVector3 grad_2 = default;
                        Tinker_25_6.CalcEnergy.eang.eangle1
                            ( coord_0, coord_1, coord_2, angle.Ktheta, angle.Theta0
                            , ref grad_0, ref grad_1, ref grad_2, ref enrg_withgrad
                            );
                        HDebug.Assert((grad_0+grad_1+grad_2).MaxAbs() < 0.00000001);
                        grad[i0].UpdateAdd(ref grad_0, 1);
                        grad[i1].UpdateAdd(ref grad_1, 1);
                        grad[i2].UpdateAdd(ref grad_2, 1);
                        if(pwgrad != null)
                        {
                            /// it is difficult to decompose (3-atom angle-gradient) to (2-atom pairwise gradient).
                            /// So, put them into each atom's gradient itself (pwgrad[a,a] and pwgrad[b,b] and pwgrad[c,c])
                            /// rather than moving them to pairwise gradient  (pwgrad[a,b],pwgrad[b,a] and pwgrad[a,c],pwgrad[c,a] and pwgrad[b,c],pwgrad[c,b]).
                            /// pwgrad[a,a] = pwgrad[a,b] + pwgrad[a,c]
                            /// pwgrad[b,b] = pwgrad[b,a] + pwgrad[b,c]
                            /// pwgrad[c,c] = pwgrad[c,a] + pwgrad[c,b]
                            if(pwgrad[i0][i0] == null) pwgrad[i0][i0] = new double[3];      pwgrad[i0][i0].UpdateAdd(ref grad_0, 1);
                            if(pwgrad[i1][i1] == null) pwgrad[i1][i1] = new double[3];      pwgrad[i1][i1].UpdateAdd(ref grad_1, 1);
                            if(pwgrad[i2][i2] == null) pwgrad[i2][i2] = new double[3];      pwgrad[i2][i2].UpdateAdd(ref grad_2, 1);
                        }

                        enrg += Tinker_25_6.CalcEnergy.eang.eangle(coord_0, coord_1, coord_2, angle.Ktheta, angle.Theta0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                    }
                }
                public static void UpdateTinkerEnrgGradHess_UreyBradley
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , Vector[][]     pwgrad            = null
                    )
                {
                    foreach(var angle in univ.angles)
                    {
                        if(use_urey == false)
                        {
                            continue;
                        }
                        if(angle.Kub == 0)
                            continue;
                        int i0 = angle.atoms[0].ID; var coord_0 = coords[i0];
                        int i2 = angle.atoms[2].ID; var coord_2 = coords[i2];
                        SMatrix3x3 a_hess_a = default, a_hess_c = default;
                        SMatrix3x3 c_hess_a = default, c_hess_c = default;
                        Tinker_25_6.CalcEnergy.eury.eurey2
                            ( coord_0, coord_2, angle.Kub, angle.S0
                            , ref a_hess_a, ref a_hess_c
                            , ref c_hess_a, ref c_hess_c
                            );
                        if(hess.HasBlock(i0, i2) == false) hess.SetBlock(i0, i2, new double[3,3]);
                        if(hess.HasBlock(i2, i0) == false) hess.SetBlock(i2, i0, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(ref a_hess_a, 1);
                        hess.GetBlock(i0, i2).UpdateAdd(ref a_hess_c, 1);
                        hess.GetBlock(i2, i0).UpdateAdd(ref c_hess_a, 1);
                        hess.GetBlock(i2, i2).UpdateAdd(ref c_hess_c, 1);

                        SVector3 grad_0 = default;
                        SVector3 grad_2 = default;
                        Tinker_25_6.CalcEnergy.eury.eurey1
                            ( coord_0, coord_2, angle.Kub, angle.S0
                            , ref grad_0, ref grad_2, ref enrg_withgrad
                            );
                        HDebug.Assert((grad_0+grad_2).MaxAbs() < 0.00000001);
                        grad[i0].UpdateAdd(ref grad_0, 1);
                        grad[i2].UpdateAdd(ref grad_2, 1);
                        if(pwgrad != null)
                        {
                            if(pwgrad[i0][i2] == null) pwgrad[i0][i2] = new double[3];      pwgrad[i0][i2].UpdateAdd(ref grad_0, 1);
                            if(pwgrad[i2][i0] == null) pwgrad[i2][i0] = new double[3];      pwgrad[i2][i0].UpdateAdd(ref grad_2, 1);
                        }

                        enrg += Tinker_25_6.CalcEnergy.eury.eurey(coord_0, coord_2, angle.Kub, angle.S0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                    }
                }
                public static void UpdateTinkerEnrgGradHess_Torsional
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , Vector[][]     pwgrad            = null
                    )
                {
                    if(use_tors == false)
                        return;

                    foreach(var dihedral in univ.dihedrals)
                    {
                        int i0 = dihedral.atoms[0].ID; var coord_0 = coords[i0];
                        int i1 = dihedral.atoms[1].ID; var coord_1 = coords[i1];
                        int i2 = dihedral.atoms[2].ID; var coord_2 = coords[i2];
                        int i3 = dihedral.atoms[3].ID; var coord_3 = coords[i3];

                        SMatrix3x3 a_hess_a = default, a_hess_b = default, a_hess_c = default, a_hess_d = default;
                        SMatrix3x3 b_hess_a = default, b_hess_b = default, b_hess_c = default, b_hess_d = default;
                        SMatrix3x3 c_hess_a = default, c_hess_b = default, c_hess_c = default, c_hess_d = default;
                        SMatrix3x3 d_hess_a = default, d_hess_b = default, d_hess_c = default, d_hess_d = default;

                        Tinker_25_6.CalcEnergy.etor.etors2
                            ( coord_0, coord_1, coord_2, coord_3, dihedral.Kchi, dihedral.delta, (int)dihedral.n
                            , ref a_hess_a, ref a_hess_b, ref a_hess_c, ref a_hess_d
                            , ref b_hess_a, ref b_hess_b, ref b_hess_c, ref b_hess_d
                            , ref c_hess_a, ref c_hess_b, ref c_hess_c, ref c_hess_d
                            , ref d_hess_a, ref d_hess_b, ref d_hess_c, ref d_hess_d
                            );

                        if(hess.HasBlock(i0,i1) == false) hess.SetBlock(i0, i1, new double[3,3]);
                        if(hess.HasBlock(i0,i2) == false) hess.SetBlock(i0, i2, new double[3,3]);
                        if(hess.HasBlock(i0,i3) == false) hess.SetBlock(i0, i3, new double[3,3]);
                        if(hess.HasBlock(i1,i0) == false) hess.SetBlock(i1, i0, new double[3,3]);
                        if(hess.HasBlock(i1,i2) == false) hess.SetBlock(i1, i2, new double[3,3]);
                        if(hess.HasBlock(i1,i3) == false) hess.SetBlock(i1, i3, new double[3,3]);
                        if(hess.HasBlock(i2,i0) == false) hess.SetBlock(i2, i0, new double[3,3]);
                        if(hess.HasBlock(i2,i1) == false) hess.SetBlock(i2, i1, new double[3,3]);
                        if(hess.HasBlock(i2,i3) == false) hess.SetBlock(i2, i3, new double[3,3]);
                        if(hess.HasBlock(i3,i0) == false) hess.SetBlock(i3, i0, new double[3,3]);
                        if(hess.HasBlock(i3,i1) == false) hess.SetBlock(i3, i1, new double[3,3]);
                        if(hess.HasBlock(i3,i2) == false) hess.SetBlock(i3, i2, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(ref a_hess_a, 1);
                        hess.GetBlock(i0, i1).UpdateAdd(ref a_hess_b, 1);
                        hess.GetBlock(i0, i2).UpdateAdd(ref a_hess_c, 1);
                        hess.GetBlock(i0, i3).UpdateAdd(ref a_hess_d, 1);
                        hess.GetBlock(i1, i0).UpdateAdd(ref b_hess_a, 1);
                        hess.GetBlock(i1, i1).UpdateAdd(ref b_hess_b, 1);
                        hess.GetBlock(i1, i2).UpdateAdd(ref b_hess_c, 1);
                        hess.GetBlock(i1, i3).UpdateAdd(ref b_hess_d, 1);
                        hess.GetBlock(i2, i0).UpdateAdd(ref c_hess_a, 1);
                        hess.GetBlock(i2, i1).UpdateAdd(ref c_hess_b, 1);
                        hess.GetBlock(i2, i2).UpdateAdd(ref c_hess_c, 1);
                        hess.GetBlock(i2, i3).UpdateAdd(ref c_hess_d, 1);
                        hess.GetBlock(i3, i0).UpdateAdd(ref d_hess_a, 1);
                        hess.GetBlock(i3, i1).UpdateAdd(ref d_hess_b, 1);
                        hess.GetBlock(i3, i2).UpdateAdd(ref d_hess_c, 1);
                        hess.GetBlock(i3, i3).UpdateAdd(ref d_hess_d, 1);

                        SVector3 grad_0 = default;
                        SVector3 grad_1 = default;
                        SVector3 grad_2 = default;
                        SVector3 grad_3 = default;
                        Tinker_25_6.CalcEnergy.etor.etors1
                            ( coord_0, coord_1, coord_2, coord_3, dihedral.Kchi, dihedral.delta, (int)dihedral.n
                            , ref grad_0, ref grad_1, ref grad_2, ref grad_3, ref enrg_withgrad
                            );
                        HDebug.Assert((grad_0+grad_1+grad_2+grad_3).MaxAbs() < 0.00000001);
                        grad[i0].UpdateAdd(ref grad_0, 1);
                        grad[i1].UpdateAdd(ref grad_1, 1);
                        grad[i2].UpdateAdd(ref grad_2, 1);
                        grad[i3].UpdateAdd(ref grad_3, 1);
                        if(pwgrad != null)
                        {
                            /// it is difficult to decompose (4-atom torsional-gradient) to (2-atom pairwise gradient).
                            /// So, put them into each atom's gradient itself (pwgrad[a,a] and pwgrad[b,b] and pwgrad[c,c] and pwgrad[d,d])
                            /// rather than moving them to pairwise gradient  (pwgrad[a,b],pwgrad[b,a] and pwgrad[a,c],pwgrad[c,a] and pwgrad[b,c],pwgrad[c,b], ..).
                            /// pwgrad[a,a] = pwgrad[a,b] + pwgrad[a,c] + pwgrad[a,d]
                            /// pwgrad[b,b] = pwgrad[b,a] + pwgrad[b,c] + pwgrad[b,d]
                            /// pwgrad[c,c] = pwgrad[c,a] + pwgrad[c,b] + pwgrad[c,d]
                            /// pwgrad[d,d] = pwgrad[d,a] + pwgrad[d,b] + pwgrad[d,c]
                            if(pwgrad[i0][i0] == null) pwgrad[i0][i0] = new double[3];      pwgrad[i0][i0].UpdateAdd(ref grad_0, 1);
                            if(pwgrad[i1][i1] == null) pwgrad[i1][i1] = new double[3];      pwgrad[i1][i1].UpdateAdd(ref grad_1, 1);
                            if(pwgrad[i2][i2] == null) pwgrad[i2][i2] = new double[3];      pwgrad[i2][i2].UpdateAdd(ref grad_2, 1);
                            if(pwgrad[i3][i3] == null) pwgrad[i3][i3] = new double[3];      pwgrad[i3][i3].UpdateAdd(ref grad_3, 1);
                        }

                        enrg += Tinker_25_6.CalcEnergy.etor.etors(coord_0, coord_1, coord_2, coord_3, dihedral.Kchi, dihedral.delta, (int)dihedral.n);
                        HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                    }
                }
                public static void UpdateTinkerEnrgGradHess_ImproperDihedral
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , Vector[][]     pwgrad            = null
                    )
                {
                    if(use_improp == false)
                        return;

                    foreach(var improper in univ.impropers)
                    {
                        int i0 = improper.atoms[0].ID; var coord_0 = coords[i0]; var uatom0 = univ.atoms[i0];
                        int i1 = improper.atoms[1].ID; var coord_1 = coords[i1]; var uatom1 = univ.atoms[i1];
                        int i2 = improper.atoms[2].ID; var coord_2 = coords[i2]; var uatom2 = univ.atoms[i2];
                        int i3 = improper.atoms[3].ID; var coord_3 = coords[i3]; var uatom3 = univ.atoms[i3];
                        var prmatom0 = uatom0.sources_ListType<Tinker.Prm.Atom>().First();
                        var prmatom1 = uatom1.sources_ListType<Tinker.Prm.Atom>().First();
                        var prmatom2 = uatom2.sources_ListType<Tinker.Prm.Atom>().First();
                        var prmatom3 = uatom3.sources_ListType<Tinker.Prm.Atom>().First();

                        (int cls, double[] coord) symm_0 = (prmatom0.Class,coord_0);
                        (int cls, double[] coord) symm_1 = (prmatom1.Class,coord_1);
                        (int cls, double[] coord) symm_2 = (prmatom2.Class,coord_2);
                        (int cls, double[] coord) symm_3 = (prmatom3.Class,coord_3);

                        SMatrix3x3 a_hess_a = default, a_hess_b = default, a_hess_c = default, a_hess_d = default;
                        SMatrix3x3 b_hess_a = default, b_hess_b = default, b_hess_c = default, b_hess_d = default;
                        SMatrix3x3 c_hess_a = default, c_hess_b = default, c_hess_c = default, c_hess_d = default;
                        SMatrix3x3 d_hess_a = default, d_hess_b = default, d_hess_c = default, d_hess_d = default;

                        Tinker_25_6.CalcEnergy.etor.eimprop2_symm
                            ( symm_0, symm_1, symm_2, symm_3
                            , improper.Kpsi, improper.psi0
                            , ref a_hess_a, ref a_hess_b, ref a_hess_c, ref a_hess_d
                            , ref b_hess_a, ref b_hess_b, ref b_hess_c, ref b_hess_d
                            , ref c_hess_a, ref c_hess_b, ref c_hess_c, ref c_hess_d
                            , ref d_hess_a, ref d_hess_b, ref d_hess_c, ref d_hess_d
                            );

                        if(hess.HasBlock(i0,i1) == false) hess.SetBlock(i0, i1, new double[3,3]);
                        if(hess.HasBlock(i0,i2) == false) hess.SetBlock(i0, i2, new double[3,3]);
                        if(hess.HasBlock(i0,i3) == false) hess.SetBlock(i0, i3, new double[3,3]);
                        if(hess.HasBlock(i1,i0) == false) hess.SetBlock(i1, i0, new double[3,3]);
                        if(hess.HasBlock(i1,i2) == false) hess.SetBlock(i1, i2, new double[3,3]);
                        if(hess.HasBlock(i1,i3) == false) hess.SetBlock(i1, i3, new double[3,3]);
                        if(hess.HasBlock(i2,i0) == false) hess.SetBlock(i2, i0, new double[3,3]);
                        if(hess.HasBlock(i2,i1) == false) hess.SetBlock(i2, i1, new double[3,3]);
                        if(hess.HasBlock(i2,i3) == false) hess.SetBlock(i2, i3, new double[3,3]);
                        if(hess.HasBlock(i3,i0) == false) hess.SetBlock(i3, i0, new double[3,3]);
                        if(hess.HasBlock(i3,i1) == false) hess.SetBlock(i3, i1, new double[3,3]);
                        if(hess.HasBlock(i3,i2) == false) hess.SetBlock(i3, i2, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(ref a_hess_a, 1);
                        hess.GetBlock(i0, i1).UpdateAdd(ref a_hess_b, 1);
                        hess.GetBlock(i0, i2).UpdateAdd(ref a_hess_c, 1);
                        hess.GetBlock(i0, i3).UpdateAdd(ref a_hess_d, 1);
                        hess.GetBlock(i1, i0).UpdateAdd(ref b_hess_a, 1);
                        hess.GetBlock(i1, i1).UpdateAdd(ref b_hess_b, 1);
                        hess.GetBlock(i1, i2).UpdateAdd(ref b_hess_c, 1);
                        hess.GetBlock(i1, i3).UpdateAdd(ref b_hess_d, 1);
                        hess.GetBlock(i2, i0).UpdateAdd(ref c_hess_a, 1);
                        hess.GetBlock(i2, i1).UpdateAdd(ref c_hess_b, 1);
                        hess.GetBlock(i2, i2).UpdateAdd(ref c_hess_c, 1);
                        hess.GetBlock(i2, i3).UpdateAdd(ref c_hess_d, 1);
                        hess.GetBlock(i3, i0).UpdateAdd(ref d_hess_a, 1);
                        hess.GetBlock(i3, i1).UpdateAdd(ref d_hess_b, 1);
                        hess.GetBlock(i3, i2).UpdateAdd(ref d_hess_c, 1);
                        hess.GetBlock(i3, i3).UpdateAdd(ref d_hess_d, 1);

                        SVector3 grad_0 = default;
                        SVector3 grad_1 = default;
                        SVector3 grad_2 = default;
                        SVector3 grad_3 = default;
                        Tinker_25_6.CalcEnergy.etor.eimprop1_symm
                            ( symm_0, symm_1, symm_2, symm_3
                            , improper.Kpsi, improper.psi0
                            , ref grad_0, ref grad_1, ref grad_2, ref grad_3, ref enrg_withgrad
                            );
                        HDebug.Assert((grad_0+grad_1+grad_2+grad_3).MaxAbs() < 0.00000001);
                        grad[i0].UpdateAdd(ref grad_0, 1);
                        grad[i1].UpdateAdd(ref grad_1, 1);
                        grad[i2].UpdateAdd(ref grad_2, 1);
                        grad[i3].UpdateAdd(ref grad_3, 1);
                        if(pwgrad != null)
                        {
                            /// it is difficult to decompose (4-atom improper-torsional-gradient) to (2-atom pairwise gradient).
                            /// So, put them into each atom's gradient itself (pwgrad[a,a] and pwgrad[b,b] and pwgrad[c,c] and pwgrad[d,d])
                            /// rather than moving them to pairwise gradient  (pwgrad[a,b],pwgrad[b,a] and pwgrad[a,c],pwgrad[c,a] and pwgrad[b,c],pwgrad[c,b], ..).
                            /// pwgrad[a,a] = pwgrad[a,b] + pwgrad[a,c] + pwgrad[a,d]
                            /// pwgrad[b,b] = pwgrad[b,a] + pwgrad[b,c] + pwgrad[b,d]
                            /// pwgrad[c,c] = pwgrad[c,a] + pwgrad[c,b] + pwgrad[c,d]
                            /// pwgrad[d,d] = pwgrad[d,a] + pwgrad[d,b] + pwgrad[d,c]
                            if(pwgrad[i0][i0] == null) pwgrad[i0][i0] = new double[3];      pwgrad[i0][i0].UpdateAdd(ref grad_0, 1);
                            if(pwgrad[i1][i1] == null) pwgrad[i1][i1] = new double[3];      pwgrad[i1][i1].UpdateAdd(ref grad_1, 1);
                            if(pwgrad[i2][i2] == null) pwgrad[i2][i2] = new double[3];      pwgrad[i2][i2].UpdateAdd(ref grad_2, 1);
                            if(pwgrad[i3][i3] == null) pwgrad[i3][i3] = new double[3];      pwgrad[i3][i3].UpdateAdd(ref grad_3, 1);
                        }

                        enrg += Tinker_25_6.CalcEnergy.etor.eimprop_symm(symm_0, symm_1, symm_2, symm_3, improper.Kpsi, improper.psi0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                    }
                }
                public static void UpdateTinkerEnrgGradHess_NonBonded
                    ( Universe       univ
                    , Vector[]       coords
                    , ref double     enrg
                    , ref Vector[]   grad
                    , ref HessMatrix hess
                    , ref double     enrg_withgrad
                    , bool?          collect_elj       = null
                    , bool?          collect_echarge   = null
                    , Vector[][]     pwgrad            = null
                    )
                {
                    bool lcollect_elj     = (collect_elj     != null) ? collect_elj    .Value : use_vdw   ;
                    bool lcollect_echarge = (collect_echarge != null) ? collect_echarge.Value : use_charge;
                    if(lcollect_elj == false && lcollect_echarge == false)
                        return;

                    int atoms_Length = univ.atoms.Count;
                    for(int i=0; i<atoms_Length; i++)
                    {
                        var    i_uatom    = univ.atoms[i];
                        var    i_coord    = coords    [i];
                        double i_pch      = i_uatom.Charge  ;
                        double i_rmin2    = i_uatom.Rmin2   ;
                        double i_epsilon  = i_uatom.epsilon ;
                        double i_rmin2_14 = (double.IsNaN(i_uatom.Rmin2_14) ? i_uatom.Rmin2   : i_uatom.Rmin2_14);
                        double i_eps_14   = (double.IsNaN(i_uatom.eps_14  ) ? i_uatom.epsilon : i_uatom.eps_14  );

                        HashSet<Universe.Atom> inter12 = i_uatom.Inter12;
                        HashSet<Universe.Atom> inter13 = Enumerable.Except(i_uatom.Inter123, i_uatom.Inter12).HToHashSet();
                        HashSet<Universe.Atom> inter14 = i_uatom.Inter14;

                        for(int j=i+1; j<atoms_Length; j++)
                        {
                            var    j_uatom    = univ.atoms[j];
                            var    j_coord    = coords    [j];
                            double j_pch      = j_uatom.Charge  ;
                            double j_rmin2    = j_uatom.Rmin2   ;
                            double j_epsilon  = j_uatom.epsilon ;
                            double j_rmin2_14 = (double.IsNaN(j_uatom.Rmin2_14) ? j_uatom.Rmin2   : j_uatom.Rmin2_14);
                            double j_eps_14   = (double.IsNaN(j_uatom.eps_14  ) ? j_uatom.epsilon : j_uatom.eps_14  );

                            Tinker_25_6.CalcEnergy.InterType intertype;
                            if     (inter12.Contains(j_uatom)) intertype = Tinker_25_6.CalcEnergy.InterType.i12;
                            else if(inter13.Contains(j_uatom)) intertype = Tinker_25_6.CalcEnergy.InterType.i13;
                            else if(inter14.Contains(j_uatom)) intertype = Tinker_25_6.CalcEnergy.InterType.i14;
                            else                               intertype = Tinker_25_6.CalcEnergy.InterType.nbnd;

                            SMatrix3x3 i_hess_i = default, i_hess_j = default;
                            SMatrix3x3 j_hess_i = default, j_hess_j = default;
                            bool has_hess_echarge = false;
                            if(lcollect_echarge)
                                has_hess_echarge = Tinker_25_6.CalcEnergy.echg.echarge2
                                    ( i_coord, i_pch
                                    , j_coord, j_pch
                                    , intertype
                                    , ref i_hess_i, ref i_hess_j
                                    , ref j_hess_i, ref j_hess_j
                                    );
                            bool has_hess_elj = false;
                            if(lcollect_elj)
                                has_hess_elj = Tinker_25_6.CalcEnergy.evdw.elj2
                                    ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                    , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                    , intertype
                                    , ref i_hess_i, ref i_hess_j
                                    , ref j_hess_i, ref j_hess_j
                                    );

                            if(has_hess_echarge || has_hess_elj)
                            {
                                if(hess.HasBlock(i,j) == false) hess.SetBlock(i, j, new double[3,3]);
                                if(hess.HasBlock(j,i) == false) hess.SetBlock(j, i, new double[3,3]);
                                hess.GetBlock(i, i).UpdateAdd(ref i_hess_i, 1);
                                hess.GetBlock(i, j).UpdateAdd(ref i_hess_j, 1);
                                hess.GetBlock(j, i).UpdateAdd(ref j_hess_i, 1);
                                hess.GetBlock(j, j).UpdateAdd(ref j_hess_j, 1);
                            }

                            SVector3 grad_0 = default;
                            SVector3 grad_1 = default;
                            bool has_grad_echarge = false;
                            bool has_grad_elj = false;
                            if(lcollect_echarge)
                                has_grad_echarge = Tinker_25_6.CalcEnergy.echg.echarge1
                                    ( i_coord, i_pch
                                    , j_coord, j_pch
                                    , intertype
                                    , ref grad_0, ref grad_1, ref enrg_withgrad
                                    );
                            if(lcollect_elj)
                                has_grad_elj = Tinker_25_6.CalcEnergy.evdw.elj1
                                    ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                    , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                    , intertype
                                    , ref grad_0, ref grad_1, ref enrg_withgrad
                                    );
                            HDebug.Assert((grad_0+grad_1).MaxAbs() < 0.00000001);
                            if(has_grad_echarge || has_grad_elj)
                            {
                                grad[i].UpdateAdd(ref grad_0, 1);
                                grad[j].UpdateAdd(ref grad_1, 1);
                                if(pwgrad != null)
                                {
                                    if(pwgrad[i][j] == null) pwgrad[i][j] = new double[3];      pwgrad[i][j].UpdateAdd(ref grad_0, 1);
                                    if(pwgrad[j][i] == null) pwgrad[j][i] = new double[3];      pwgrad[j][i].UpdateAdd(ref grad_1, 1);
                                }
                            }

                            if(lcollect_echarge)
                                enrg += Tinker_25_6.CalcEnergy.echg.echarge
                                    ( i_coord, i_pch
                                    , j_coord, j_pch
                                    , intertype
                                    );
                            if(lcollect_elj)
                                enrg += Tinker_25_6.CalcEnergy.evdw.elj
                                    ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                    , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                    , intertype
                                    );
                            HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                        }
                    }
                }
            }
        }
    }
}
