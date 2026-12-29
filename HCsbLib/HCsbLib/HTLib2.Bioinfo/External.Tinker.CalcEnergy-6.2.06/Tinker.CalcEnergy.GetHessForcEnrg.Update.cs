using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HTLib2;
using HTLib2.Bioinfo;

namespace HTLib2.Bioinfo
{
    using HessForcInfo = HessForc.HessForcInfo;

    public partial class Tinker_6_2_06
    {
        public partial class CalcEnergy
        {
            public static partial class CGetHessForcEnrg
            {
                public static void UpdateTinkerHessForcEnrg_Bonds
                    ( Universe       univ
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , HessForcInfo   hessforc_validate = null
                    , Vector[][]     pwforc            = null
                    )
                {
                    foreach(var bond in univ.bonds)
                    {
                        if(use_bond == false)
                        {
                            if(hessforc_validate != null)
                            {
                                MatrixByArr hij0 = hessforc_validate.hess.GetBlock
                                    ( bond.atoms[0].ID
                                    , bond.atoms[1].ID
                                    );
                                double maxabsdiff = hij0.HAbsMax();
                                HDebug.Assert(Math.Abs(maxabsdiff) < 0.00000001);
                            }
                            continue;
                        }
                        int i0 = bond.atoms[0].ID; var coord0 = coords[i0];
                        int i1 = bond.atoms[1].ID; var coord1 = coords[i1];
                        SMatrix3x3 _dhij = default;
                        Tinker_6_2_06.CalcEnergy.ebnd.ebond2(coord0, coord1, bond.Kb, bond.b0, ref _dhij);
                        if(hessforc_validate != null)
                        {
                            MatrixByArr hij0 = hessforc_validate.hess.GetBlock(i0,i1);
                            double maxabsdiff = (hij0, _dhij).HAbsMaxDiffWith();
                            HDebug.Assert(Math.Abs(maxabsdiff) < 0.00000001);
                        }
                        if(hess.HasBlock(i0,i1) == false) hess.SetBlock(i0, i1, new double[3,3]);
                        if(hess.HasBlock(i1,i0) == false) hess.SetBlock(i1, i0, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(_dhij     ,-1);
                        hess.GetBlock(i0, i1).UpdateAdd(_dhij     , 1);
                        hess.GetBlock(i1, i0).UpdateAdd(_dhij.Tr(), 1);
                        hess.GetBlock(i1, i1).UpdateAdd(_dhij.Tr(),-1);

                        SVector3 f0 = default;
                        SVector3 f1 = default;
                        Tinker_6_2_06.CalcEnergy.ebnd.ebond1(coord0, coord1, bond.Kb, bond.b0, ref f0, ref f1, ref enrg_withforc);
                        HDebug.Assert((f0+f1).MaxAbs() < 0.00000001);
                        forc[i0].UpdateAdd(ref f0, 1);
                        forc[i1].UpdateAdd(ref f1, 1);
                        if(pwforc != null)
                        {
                            if(pwforc[i0][i1] == null) pwforc[i0][i1] = new double[3];      pwforc[i0][i1].UpdateAdd(ref f0, 1);
                            if(pwforc[i1][i0] == null) pwforc[i1][i0] = new double[3];      pwforc[i1][i0].UpdateAdd(ref f1, 1);
                        }

                        enrg += Tinker_6_2_06.CalcEnergy.ebnd.ebond(coord0, coord1, bond.Kb, bond.b0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                    }
                }
                public static void UpdateTinkerHessForcEnrg_Angles
                    ( Universe univ
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , Vector[][]     pwforc            = null
                    )
                {
                    if(use_angle == false)
                        return;

                    SMatrix3x3[,] dhij = new SMatrix3x3[3,3];
                    foreach(var angle in univ.angles)
                    {
                        int i0 = angle.atoms[0].ID; var coord0 = coords[i0];
                        int i1 = angle.atoms[1].ID; var coord1 = coords[i1];
                        int i2 = angle.atoms[2].ID; var coord2 = coords[i2];

                        for(int i=0; i<3; i++)
                            for(int j=0; j<3; j++)
                                dhij[i,j] = default;

                        Tinker_6_2_06.CalcEnergy.eang.eangle2
                            ( coord0, coord1, coord2, angle.Ktheta, angle.Theta0
                            , ref dhij[0,0], ref dhij[0,1], ref dhij[0,2]
                            , ref dhij[1,0], ref dhij[1,1], ref dhij[1,2]
                            , ref dhij[2,0], ref dhij[2,1], ref dhij[2,2]
                            );
                        for(int i=0; i<3; i++)
                        {
                            for(int j=0; j<3; j++)
                            {
                                int bi = angle.atoms[i].ID;
                                int bj = angle.atoms[j].ID;
                                if(bi != bj && hess.HasBlock(bi,bj) == false)
                                    hess.SetBlock(bi, bj, new double[3,3]);
                                hess.GetBlock(bi,bj).UpdateAdd(dhij[i,j], 1);
                            }
                        }

                        SVector3 f0 = default;
                        SVector3 f1 = default;
                        SVector3 f2 = default;
                        Tinker_6_2_06.CalcEnergy.eang.eangle1(coord0, coord1, coord2, angle.Ktheta, angle.Theta0, ref f0, ref f1, ref f2, ref enrg_withforc);
                        HDebug.Assert((f0+f1+f2).MaxAbs() < 0.00000001);
                        forc[i0].UpdateAdd(ref f0, 1);
                        forc[i1].UpdateAdd(ref f1, 1);
                        forc[i2].UpdateAdd(ref f2, 1);
                        if(pwforc != null)
                        {
                            /// it is difficult to decompose (3-atom angle-force) to (2-atom pairwise force).
                            /// So, put them into each atom's force itself (pwforc[a,a] and pwforc[b,b] and pwforc[c,c])
                            /// rather than moving them to pairwise force  (pwforc[a,b],pwforc[b,a] and pwforc[a,c],pwforc[c,a] and pwforc[b,c],pwforc[c,b]).
                            /// pwforc[a,a] = pwforc[a,b] + pwforc[a,c]
                            /// pwforc[b,b] = pwforc[b,a] + pwforc[b,c]
                            /// pwforc[c,c] = pwforc[c,a] + pwforc[c,b]
                            if(pwforc[i0][i0] == null) pwforc[i0][i0] = new double[3];      pwforc[i0][i0].UpdateAdd(ref f0, 1);
                            if(pwforc[i1][i1] == null) pwforc[i1][i1] = new double[3];      pwforc[i1][i1].UpdateAdd(ref f1, 1);
                            if(pwforc[i2][i2] == null) pwforc[i2][i2] = new double[3];      pwforc[i2][i2].UpdateAdd(ref f2, 1);
                        }

                        enrg += Tinker_6_2_06.CalcEnergy.eang.eangle(coord0, coord1, coord2, angle.Ktheta, angle.Theta0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                    }
                }
                public static void UpdateTinkerHessForcEnrg_UreyBradley
                    ( Universe univ
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , HessForcInfo   hessforc_validate = null
                    , Vector[][]     pwforc            = null
                    )
                {
                    foreach(var angle in univ.angles)
                    {
                        if(use_urey == false)
                        {
                            if(hessforc_validate != null)
                            {
                                MatrixByArr hik0 = hessforc_validate.hess.GetBlock
                                    ( angle.atoms[0].ID
                                    , angle.atoms[2].ID
                                    );
                                double maxabsdiff = hik0.HAbsMax();
                                HDebug.Assert(Math.Abs(maxabsdiff) < 0.00000001);
                            }
                            continue;
                        }
                        if(angle.Kub == 0)
                            continue;
                        int i0 = angle.atoms[0].ID; var coord0 = coords[i0];
                        int i2 = angle.atoms[2].ID; var coord2 = coords[i2];
                        SMatrix3x3 _dhij = default;
                        Tinker_6_2_06.CalcEnergy.eury.eurey2( coord0, coord2, angle.Kub, angle.S0, ref _dhij );
                        if(hessforc_validate != null)
                        {
                            MatrixByArr hik0 = hessforc_validate.hess.GetBlock(i0,i2);
                            double maxabsdiff = (hik0, _dhij).HAbsMaxDiffWith();
                            HDebug.Assert(Math.Abs(maxabsdiff) < 0.00000001);
                        }
                        if(hess.HasBlock(i0, i2) == false) hess.SetBlock(i0, i2, new double[3,3]);
                        if(hess.HasBlock(i2, i0) == false) hess.SetBlock(i2, i0, new double[3,3]);
                        hess.GetBlock(i0, i0).UpdateAdd(_dhij     ,-1);
                        hess.GetBlock(i0, i2).UpdateAdd(_dhij     , 1);
                        hess.GetBlock(i2, i0).UpdateAdd(_dhij.Tr(), 1);
                        hess.GetBlock(i2, i2).UpdateAdd(_dhij.Tr(),-1);

                        SVector3 f0 = default;
                        SVector3 f2 = default;
                        Tinker_6_2_06.CalcEnergy.eury.eurey1(coord0, coord2, angle.Kub, angle.S0, ref f0, ref f2, ref enrg_withforc);
                        HDebug.Assert((f0+f2).MaxAbs() < 0.00000001);
                        forc[i0].UpdateAdd(ref f0, 1);
                        forc[i2].UpdateAdd(ref f2, 1);
                        if(pwforc != null)
                        {
                            if(pwforc[i0][i2] == null) pwforc[i0][i2] = new double[3];      pwforc[i0][i2].UpdateAdd(ref f0, 1);
                            if(pwforc[i2][i0] == null) pwforc[i2][i0] = new double[3];      pwforc[i2][i0].UpdateAdd(ref f2, 1);
                        }

                        enrg += Tinker_6_2_06.CalcEnergy.eury.eurey(coord0, coord2, angle.Kub, angle.S0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                    }
                }
                public static void UpdateTinkerHessForcEnrg_Torsional
                    ( Universe univ
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , Vector[][]     pwforc            = null
                    )
                {
                    if(use_tors == false)
                        return;

                    SMatrix3x3[,] dhij = new SMatrix3x3[4,4];
                    foreach(var dihedral in univ.dihedrals)
                    {
                        int i0 = dihedral.atoms[0].ID; var coord0 = coords[i0];
                        int i1 = dihedral.atoms[1].ID; var coord1 = coords[i1];
                        int i2 = dihedral.atoms[2].ID; var coord2 = coords[i2];
                        int i3 = dihedral.atoms[3].ID; var coord3 = coords[i3];

                        for(int i=0; i<4; i++)
                            for(int j=0; j<4; j++)
                                dhij[i,j] = default;

                        Tinker_6_2_06.CalcEnergy.etor.etors2
                            ( coord0, coord1, coord2, coord3, dihedral.Kchi, dihedral.delta, (int)dihedral.n
                            , ref dhij[0,0], ref dhij[0,1], ref dhij[0,2], ref dhij[0,3]
                            , ref dhij[1,0], ref dhij[1,1], ref dhij[1,2], ref dhij[1,3]
                            , ref dhij[2,0], ref dhij[2,1], ref dhij[2,2], ref dhij[2,3]
                            , ref dhij[3,0], ref dhij[3,1], ref dhij[3,2], ref dhij[3,3]
                            );

                        for(int i=0; i<4; i++)
                        {
                            for(int j=0; j<4; j++)
                            {
                                int bi = dihedral.atoms[i].ID;
                                int bj = dihedral.atoms[j].ID;
                                if(bi != bj && hess.HasBlock(bi,bj) == false)
                                    hess.SetBlock(bi, bj, new double[3,3]);
                                hess.GetBlock(bi,bj).UpdateAdd(dhij[i,j], 1);
                            }
                        }

                        SVector3 f0 = default;
                        SVector3 f1 = default;
                        SVector3 f2 = default;
                        SVector3 f3 = default;
                        Tinker_6_2_06.CalcEnergy.etor.etors1(coord0, coord1, coord2, coord3, dihedral.Kchi, dihedral.delta, (int)dihedral.n, ref f0, ref f1, ref f2, ref f3, ref enrg_withforc);
                        HDebug.Assert((f0+f1+f2+f3).MaxAbs() < 0.00000001);
                        forc[i0].UpdateAdd(ref f0, 1);
                        forc[i1].UpdateAdd(ref f1, 1);
                        forc[i2].UpdateAdd(ref f2, 1);
                        forc[i3].UpdateAdd(ref f3, 1);
                        if(pwforc != null)
                        {
                            /// it is difficult to decompose (4-atom torsional-force) to (2-atom pairwise force).
                            /// So, put them into each atom's force itself (pwforc[a,a] and pwforc[b,b] and pwforc[c,c] and pwforc[d,d])
                            /// rather than moving them to pairwise force  (pwforc[a,b],pwforc[b,a] and pwforc[a,c],pwforc[c,a] and pwforc[b,c],pwforc[c,b], ..).
                            /// pwforc[a,a] = pwforc[a,b] + pwforc[a,c] + pwforc[a,d]
                            /// pwforc[b,b] = pwforc[b,a] + pwforc[b,c] + pwforc[b,d]
                            /// pwforc[c,c] = pwforc[c,a] + pwforc[c,b] + pwforc[c,d]
                            /// pwforc[d,d] = pwforc[d,a] + pwforc[d,b] + pwforc[d,c]
                            if(pwforc[i0][i0] == null) pwforc[i0][i0] = new double[3];      pwforc[i0][i0].UpdateAdd(ref f0, 1);
                            if(pwforc[i1][i1] == null) pwforc[i1][i1] = new double[3];      pwforc[i1][i1].UpdateAdd(ref f1, 1);
                            if(pwforc[i2][i2] == null) pwforc[i2][i2] = new double[3];      pwforc[i2][i2].UpdateAdd(ref f2, 1);
                            if(pwforc[i3][i3] == null) pwforc[i3][i3] = new double[3];      pwforc[i3][i3].UpdateAdd(ref f3, 1);
                        }

                        enrg += Tinker_6_2_06.CalcEnergy.etor.etors(coord0, coord1, coord2, coord3, dihedral.Kchi, dihedral.delta, (int)dihedral.n);
                        HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                    }
                }
                public static void UpdateTinkerHessForcEnrg_ImproperDihedral
                    ( Universe univ
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , Vector[][]     pwforc            = null
                    )
                {
                    if(use_improp == false)
                        return;

                    SMatrix3x3[,] dhij = new SMatrix3x3[4,4];
                    foreach(var improper in univ.impropers)
                    {
                        int i0 = improper.atoms[0].ID; var coord0 = coords[i0]; var uatom0 = univ.atoms[i0];
                        int i1 = improper.atoms[1].ID; var coord1 = coords[i1]; var uatom1 = univ.atoms[i1];
                        int i2 = improper.atoms[2].ID; var coord2 = coords[i2]; var uatom2 = univ.atoms[i2];
                        int i3 = improper.atoms[3].ID; var coord3 = coords[i3]; var uatom3 = univ.atoms[i3];
                        var xyzatom0 = uatom0.sources_ListType<Tinker.Xyz.Atom>().First();  var prmatom0 = uatom0.sources_ListType<Tinker.Prm.Atom>().First();
                        var xyzatom1 = uatom1.sources_ListType<Tinker.Xyz.Atom>().First();  var prmatom1 = uatom1.sources_ListType<Tinker.Prm.Atom>().First();
                        var xyzatom2 = uatom2.sources_ListType<Tinker.Xyz.Atom>().First();  var prmatom2 = uatom2.sources_ListType<Tinker.Prm.Atom>().First();
                        var xyzatom3 = uatom3.sources_ListType<Tinker.Xyz.Atom>().First();  var prmatom3 = uatom3.sources_ListType<Tinker.Prm.Atom>().First();

                        (int cls, double[] coord) symm0 = (prmatom0.Class,coord0);
                        (int cls, double[] coord) symm1 = (prmatom1.Class,coord1);
                        (int cls, double[] coord) symm2 = (prmatom2.Class,coord2);
                        (int cls, double[] coord) symm3 = (prmatom3.Class,coord3);

                        for(int i=0; i<4; i++)
                            for(int j=0; j<4; j++)
                                dhij[i,j] = default;

                        Tinker_6_2_06.CalcEnergy.etor.eimprop2_symm
                            ( symm0, symm1, symm2, symm3
                            , improper.Kpsi, improper.psi0
                            , ref dhij[0,0], ref dhij[0,1], ref dhij[0,2], ref dhij[0,3]
                            , ref dhij[1,0], ref dhij[1,1], ref dhij[1,2], ref dhij[1,3]
                            , ref dhij[2,0], ref dhij[2,1], ref dhij[2,2], ref dhij[2,3]
                            , ref dhij[3,0], ref dhij[3,1], ref dhij[3,2], ref dhij[3,3]
                            );

                        for(int i=0; i<4; i++)
                        {
                            for(int j=0; j<4; j++)
                            {
                                int bi = improper.atoms[i].ID;
                                int bj = improper.atoms[j].ID;
                                if(bi != bj && hess.HasBlock(bi,bj) == false)
                                    hess.SetBlock(bi, bj, new double[3,3]);
                                hess.GetBlock(bi,bj).UpdateAdd(dhij[i,j], 1);
                            }
                        }

                        SVector3 f0 = default;
                        SVector3 f1 = default;
                        SVector3 f2 = default;
                        SVector3 f3 = default;
                        Tinker_6_2_06.CalcEnergy.etor.eimprop1_symm(symm0, symm1, symm2, symm3, improper.Kpsi, improper.psi0, ref f0, ref f1, ref f2, ref f3, ref enrg_withforc);
                        HDebug.Assert((f0+f1+f2+f3).MaxAbs() < 0.00000001);
                        forc[i0].UpdateAdd(ref f0, 1);
                        forc[i1].UpdateAdd(ref f1, 1);
                        forc[i2].UpdateAdd(ref f2, 1);
                        forc[i3].UpdateAdd(ref f3, 1);
                        if(pwforc != null)
                        {
                            /// it is difficult to decompose (4-atom improper-torsional-force) to (2-atom pairwise force).
                            /// So, put them into each atom's force itself (pwforc[a,a] and pwforc[b,b] and pwforc[c,c] and pwforc[d,d])
                            /// rather than moving them to pairwise force  (pwforc[a,b],pwforc[b,a] and pwforc[a,c],pwforc[c,a] and pwforc[b,c],pwforc[c,b], ..).
                            /// pwforc[a,a] = pwforc[a,b] + pwforc[a,c] + pwforc[a,d]
                            /// pwforc[b,b] = pwforc[b,a] + pwforc[b,c] + pwforc[b,d]
                            /// pwforc[c,c] = pwforc[c,a] + pwforc[c,b] + pwforc[c,d]
                            /// pwforc[d,d] = pwforc[d,a] + pwforc[d,b] + pwforc[d,c]
                            if(pwforc[i0][i0] == null) pwforc[i0][i0] = new double[3];      pwforc[i0][i0].UpdateAdd(ref f0, 1);
                            if(pwforc[i1][i1] == null) pwforc[i1][i1] = new double[3];      pwforc[i1][i1].UpdateAdd(ref f1, 1);
                            if(pwforc[i2][i2] == null) pwforc[i2][i2] = new double[3];      pwforc[i2][i2].UpdateAdd(ref f2, 1);
                            if(pwforc[i3][i3] == null) pwforc[i3][i3] = new double[3];      pwforc[i3][i3].UpdateAdd(ref f3, 1);
                        }

                        enrg += Tinker_6_2_06.CalcEnergy.etor.eimprop_symm(symm0, symm1, symm2, symm3, improper.Kpsi, improper.psi0);
                        HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                    }
                }
                public static void UpdateTinkerHessForcEnrg_NonBonded
                    ( Universe univ
                    //, Tinker.Xyz.Atom[] atoms
                    //, Tinker.Prm     prm
                    , Vector[]       coords
                    , ref HessMatrix hess
                    , ref Vector[]   forc
                    , ref double     enrg_withforc
                    , ref double     enrg
                    , bool?          collect_elj       = null
                    , bool?          collect_echarge   = null
                    , HessForcInfo   hessforc_validate = null
                    , Vector[][]     pwforc            = null
                    )
                {
                    bool lcollect_elj     = (collect_elj     != null) ? collect_elj    .Value : use_vdw   ;
                    bool lcollect_echarge = (collect_echarge != null) ? collect_echarge.Value : use_charge;
                    if(lcollect_elj == false && lcollect_echarge == false && hessforc_validate == null)
                        return;

                    //Tinker.Prm.Charge[] pchs   = atoms.HEnumPrmCharge(prm).ToArray();
                    //Tinker.Prm.Vdw   [] vdws   = atoms.HEnumPrmVdw  (prm).ToArray();
                    //Tinker.Prm.Vdw14 [] vdw14s = atoms.HEnumPrmVdw14(prm).ToArray();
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
                        //HDebug.Assert(i_pch      ==    pchs[i].pch                                            );
                        //HDebug.Assert(i_rmin2    ==    vdws[i].Rmin2                                          );
                        //HDebug.Assert(i_epsilon  ==    vdws[i].Epsilon                                        );
                        //HDebug.Assert(i_rmin2_14 == (vdw14s[i] == null ? vdws[i].Rmin2   : vdw14s[i].Rmin2_14));
                        //HDebug.Assert(i_eps_14   == (vdw14s[i] == null ? vdws[i].Epsilon : vdw14s[i].Eps_14  ));

                        HashSet<Universe.Atom> inter12 = i_uatom.Inter12;
                        HashSet<Universe.Atom> inter13 = Enumerable.Except(i_uatom.Inter123, i_uatom.Inter12).HToHashSet();
                        HashSet<Universe.Atom> inter14 = i_uatom.Inter14;

                        for(int j=i+1; j<atoms_Length; j++)
                        {
                            if(lcollect_elj == false && lcollect_echarge == false)
                            {
                                if(hessforc_validate != null)
                                {
                                    MatrixByArr hij0 = hessforc_validate.hess.GetBlock(i,j);
                                    if(hij0 == null)
                                    {
                                    }
                                    else
                                    {
                                        double maxabsdiff = hij0.HAbsMax();
                                        HDebug.Assert(Math.Abs(maxabsdiff) < 0.000001);
                                    }
                                }
                                continue;
                            }
                            var    j_uatom    = univ.atoms[j];
                            var    j_coord    = coords    [j];
                            double j_pch      = j_uatom.Charge  ;
                            double j_rmin2    = j_uatom.Rmin2   ;
                            double j_epsilon  = j_uatom.epsilon ;
                            double j_rmin2_14 = (double.IsNaN(j_uatom.Rmin2_14) ? j_uatom.Rmin2   : j_uatom.Rmin2_14);
                            double j_eps_14   = (double.IsNaN(j_uatom.eps_14  ) ? j_uatom.epsilon : j_uatom.eps_14  );
                            //HDebug.Assert(j_pch      ==    pchs[j].pch                                            );
                            //HDebug.Assert(j_rmin2    ==    vdws[j].Rmin2                                          );
                            //HDebug.Assert(j_epsilon  ==    vdws[j].Epsilon                                        );
                            //HDebug.Assert(j_rmin2_14 == (vdw14s[j] == null ? vdws[j].Rmin2   : vdw14s[j].Rmin2_14));
                            //HDebug.Assert(j_eps_14   == (vdw14s[j] == null ? vdws[j].Epsilon : vdw14s[j].Eps_14  ));

                            Tinker_6_2_06.CalcEnergy.InterType intertype;
                                    if(inter12.Contains(j_uatom)) intertype = Tinker_6_2_06.CalcEnergy.InterType.i12;
                            else if(inter13.Contains(j_uatom)) intertype = Tinker_6_2_06.CalcEnergy.InterType.i13;
                            else if(inter14.Contains(j_uatom)) intertype = Tinker_6_2_06.CalcEnergy.InterType.i14;
                            else                              intertype = Tinker_6_2_06.CalcEnergy.InterType.nbnd;

                            SMatrix3x3 _dhij = default;
                            if(lcollect_echarge)
                                Tinker_6_2_06.CalcEnergy.echg.echarge2
                                ( i_coord, j_coord
                                , i_pch, j_pch
                                , intertype
                                , ref _dhij
                                );
                            if(lcollect_elj)
                                Tinker_6_2_06.CalcEnergy.evdw.elj2
                                ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                , intertype
                                , ref _dhij
                                );

                            if(hessforc_validate != null)
                            {
                                MatrixByArr hij0 = hessforc_validate.hess.GetBlock(i,j);
                                if(hij0 == null)
                                {
                                    double maxabs = _dhij.HAbsMax();
                                    HDebug.Assert(Math.Abs(maxabs) < 0.000001);
                                }
                                else
                                {
                                    double maxabsdiff = (hij0, _dhij).HAbsMaxDiffWith();
                                    HDebug.Assert(Math.Abs(maxabsdiff) < 0.000001);
                                }
                            }

                            if(_dhij.IsZeros() == false)
                            {
                                if(hess.HasBlock(i,j) == false) hess.SetBlock(i, j, new double[3,3]);
                                if(hess.HasBlock(j,i) == false) hess.SetBlock(j, i, new double[3,3]);
                                hess.GetBlock(i, i).UpdateAdd(_dhij     ,-1);
                                hess.GetBlock(i, j).UpdateAdd(_dhij     , 1);
                                hess.GetBlock(j, i).UpdateAdd(_dhij.Tr(), 1);
                                hess.GetBlock(j, j).UpdateAdd(_dhij.Tr(),-1);
                            }

                            SVector3 f0 = default;
                            SVector3 f1 = default;
                            if(lcollect_echarge)
                                Tinker_6_2_06.CalcEnergy.echg.echarge1
                                ( i_coord, j_coord
                                , i_pch, j_pch
                                , intertype, ref f0, ref f1, ref enrg_withforc
                                );
                            if(lcollect_elj)
                                Tinker_6_2_06.CalcEnergy.evdw.elj1
                                ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                , intertype, ref f0, ref f1, ref enrg_withforc);
                            HDebug.Assert((f0+f1).MaxAbs() < 0.00000001);
                            if(f0.IsZeros() == false || f1.IsZeros() == false)
                            {
                                forc[i].UpdateAdd(ref f0, 1);
                                forc[j].UpdateAdd(ref f1, 1);
                                if(pwforc != null)
                                {
                                    if(pwforc[i][j] == null) pwforc[i][j] = new double[3];      pwforc[i][j].UpdateAdd(ref f0, 1);
                                    if(pwforc[j][i] == null) pwforc[j][i] = new double[3];      pwforc[j][i].UpdateAdd(ref f1, 1);
                                }
                            }
                            if(HDebug.IsDebuggerAttached)
                            {
                                if(_dhij.MaxAbs() == 0) HDebug.Assert((f0.MaxAbs() == 0) && (f1.MaxAbs() == 0));
                                else                    HDebug.Assert((f0.MaxAbs() != 0) && (f1.MaxAbs() != 0));
                            }

                            if(lcollect_echarge)
                                enrg += Tinker_6_2_06.CalcEnergy.echg.echarge
                                ( i_coord, j_coord
                                , i_pch, j_pch
                                , intertype);
                            if(lcollect_elj)
                                enrg += Tinker_6_2_06.CalcEnergy.evdw.elj
                                ( i_coord, i_rmin2, i_epsilon, i_rmin2_14, i_eps_14
                                , j_coord, j_rmin2, j_epsilon, j_rmin2_14, j_eps_14
                                , intertype);
                            HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                        }
                    }
                }
            }
        }
    }
}
