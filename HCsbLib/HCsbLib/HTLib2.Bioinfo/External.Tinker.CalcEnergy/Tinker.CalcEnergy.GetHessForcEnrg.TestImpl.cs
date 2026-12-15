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
                public static bool TestHessForcEnrg
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    bool checkOnlyBondterm    = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyBondterm   ( config_cachebase, prot_solv, prm ); if(checkOnlyBondterm    == false) return false;
                    bool checkOnlyAngleterm   = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyAngleterm  ( config_cachebase, prot_solv, prm ); if(checkOnlyAngleterm   == false) return false;
                    bool checkOnlyUreyterm    = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyUreyterm   ( config_cachebase, prot_solv, prm ); if(checkOnlyUreyterm    == false) return false;
                    bool checkOnlyTorsionterm = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyTorsionterm( config_cachebase, prot_solv, prm ); if(checkOnlyTorsionterm == false) return false;
                    bool checkOnlyImpropterm  = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyImpropterm ( config_cachebase, prot_solv, prm ); if(checkOnlyImpropterm  == false) return false;
                    bool checkOnlyVdwterm     = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyVdwterm    ( config_cachebase, prot_solv, prm ); if(checkOnlyVdwterm     == false) return false;
                    bool checkOnlyChargeterm  = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_OnlyChargeterm ( config_cachebase, prot_solv, prm ); if(checkOnlyChargeterm  == false) return false;
                    bool checkCombined        = Tinker_6_2_06.CalcEnergy.CGetHessForcEnrg.TestHessForcEnrg_Combined       ( config_cachebase, prot_solv, prm ); if(checkCombined        == false) return false;
                    return true;
                }

                public static bool TestHessForcEnrg_OnlyBondterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_bondterm_only   = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "BONDTERM ONLY"   }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        bool luse_bond = use_bond;
                        use_bond = true;
                        UpdateTinkerHessForcEnrg_Bonds
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , hessforc_validate:_hessforcinfo_bondterm_only
                            , pwforc:pwforc
                            );
                        use_bond = luse_bond;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_bondterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;

                            HDebug.Assert(forc.Length == _hessforcinfo_bondterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_bondterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_bondterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_bondterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyAngleterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_angleterm_only  = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "ANGLETERM ONLY"  }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        bool luse_angle = use_angle;
                        use_angle = true;
                        UpdateTinkerHessForcEnrg_Angles
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , pwforc:pwforc
                            );
                        use_angle = luse_angle;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_angleterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;
                        
                            HDebug.Assert(forc.Length == _hessforcinfo_angleterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_angleterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_angleterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_angleterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyUreyterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_ureyterm_only   = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "UREYTERM ONLY"   }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        bool luse_urey = use_urey;
                        use_urey = true;
                        UpdateTinkerHessForcEnrg_UreyBradley
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , hessforc_validate:_hessforcinfo_ureyterm_only
                            , pwforc:pwforc
                            );
                        use_urey = luse_urey;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_ureyterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;

                            HDebug.Assert(forc.Length == _hessforcinfo_ureyterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_ureyterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_ureyterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_ureyterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyTorsionterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_torsionterm_only= GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "TORSIONTERM ONLY"}, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        bool luse_tors = use_tors;
                        use_tors = true;
                        UpdateTinkerHessForcEnrg_Torsional
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , pwforc:pwforc
                            );
                        use_tors = luse_tors;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_torsionterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;

                            HDebug.Assert(forc.Length == _hessforcinfo_torsionterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_torsionterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_torsionterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_torsionterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyImpropterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_impropterm_only = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "IMPROPTERM ONLY" }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        bool luse_improp = use_improp;
                        use_improp = true;
                        UpdateTinkerHessForcEnrg_ImproperDihedral
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , pwforc:pwforc
                            );
                        use_improp = luse_improp;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_impropterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;

                            HDebug.Assert(forc.Length == _hessforcinfo_impropterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_impropterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_impropterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_impropterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyChargeterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_chargeterm_only = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "CHARGETERM ONLY" }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);
                        //Tinker.Prm.Charge[] pchs   = atoms.HEnumPrmCharge(prm).ToArray();

                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        Tinker_6_2_06.CalcEnergy.InitCharmm(null, null, "DIGITS 16", "HESS-CUTOFF 0.000001");
                        bool luse_charge = use_charge;
                        use_charge = true;
                        UpdateTinkerHessForcEnrg_NonBonded
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , collect_elj:false, collect_echarge:true
                            , hessforc_validate:_hessforcinfo_chargeterm_only
                            , pwforc:pwforc
                            );
                        use_charge = luse_charge;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_chargeterm_only.hess);
                            if(maxabsdiff > 0.00000001)
                                return false;

                            HDebug.Assert(forc.Length == _hessforcinfo_chargeterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_chargeterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_chargeterm_only.enrg.Value) > 0.0000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_chargeterm_only.enrg.Value) > 0.0000001) return false;
                        }
                    }
                    return true;
                }
                public static bool TestHessForcEnrg_OnlyVdwterm
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo _hessforcinfo_vdwterm_only    = GetHessForceByRunTinker( config_cachebase, prot_solv, prm, new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001", "VDWTERM ONLY"    }, filename_prot_solv_testhesssparse_hess: null, filename_prot_solv_testgrad_output_txt: null );
                    {
                        Tinker.Xyz.Atom[] atoms  = prot_solv.atoms;
                        Vector[]          coords = atoms.HListCoords();
                        Universe univ = Universe.BuilderTinker.Build(prot_solv, prm);

                        Tinker.Prm.Vdw   [] vdws   = atoms.HEnumPrmVdw  (prm).ToArray();
                        Tinker.Prm.Vdw14 [] vdw14s = atoms.HEnumPrmVdw14(prm).ToArray();
                
                        HessMatrix hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                        Vector[]   forc = new Vector[atoms.Length];
                        for(int i=0; i<forc.Length; i++)
                        {
                            hess.SetBlock(i, i, new double[3,3]);
                            forc[i] = new double[3];
                        }
                        double     enrg = 0;
                        double     enrg_withforc = 0;
                        Vector[][] pwforc = new Vector[atoms.Length][];
                        for(int i=0; i<atoms.Length; i++)
                            pwforc[i] = new Vector[atoms.Length];

                        Tinker_6_2_06.CalcEnergy.InitCharmm(null, null, "DIGITS 16", "HESS-CUTOFF 0.000001");
                        bool luse_vdw = use_vdw;
                        use_vdw = true;
                        UpdateTinkerHessForcEnrg_NonBonded
                            ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg
                            , collect_elj:true, collect_echarge:false
                            , hessforc_validate:_hessforcinfo_vdwterm_only
                            , pwforc:pwforc
                            );
                        use_vdw = luse_vdw;

                        {
                            //hess = hess.CorrectHessDiag();
                            double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, _hessforcinfo_vdwterm_only.hess);
                            if(maxabsdiff > 0.000001)
                                return false;
                
                            HDebug.Assert(forc.Length == _hessforcinfo_vdwterm_only.forc.Length);
                            for(int i=0; i<forc.Length; i++)
                            {
                                double absmaxdiff = (forc[i], _hessforcinfo_vdwterm_only.forc[i]).HAbsMaxDiffWith();
                                if(absmaxdiff > 0.00000001)
                                    return false;

                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                if(absmaxdiff_pwforc > 0.00000001)
                                    return false;
                            }
                            if(Math.Abs(enrg          - _hessforcinfo_vdwterm_only.enrg.Value) > 0.00000001) return false;
                            if(Math.Abs(enrg_withforc - _hessforcinfo_vdwterm_only.enrg.Value) > 0.00000001) return false;
                        }
                    }
                    return true;
                }
                public static void GetHessForcEnrg
                    ( Tinker.Xyz xyz
                    , Tinker.Prm prm
                    , double? cutoff    //=null
                    , double? taper     //=null
                    , Vector[][] pwforc //=null
                    , out HessMatrix hess
                    , out Vector[]   forc
                    , out double     enrg
                    , out Universe   univ
                    , params string[] keys
                    )
                {
                    Tinker.Xyz.Atom[] atoms  = xyz.atoms;
                    Vector[]          coords = atoms.HListCoords();

                    univ = Universe.BuilderTinker.Build(xyz, prm);
                    hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                    forc = new Vector[atoms.Length];
                    for(int i=0; i<atoms.Length; i++)
                    {
                        hess.SetBlock(i, i, new double[3,3]);
                        forc[i] = new double[3];
                    }
                    enrg = 0;

                    double enrg_withforc  = 0;
                    Tinker_6_2_06.CalcEnergy.InitCharmm(cutoff, taper, keys);
                    UpdateTinkerHessForcEnrg_Bonds           ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc                                         );
                    UpdateTinkerHessForcEnrg_Angles          ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc                                         );
                    UpdateTinkerHessForcEnrg_UreyBradley     ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc                                         );
                    UpdateTinkerHessForcEnrg_Torsional       ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc                                         );
                    UpdateTinkerHessForcEnrg_ImproperDihedral( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc                                         );
                    UpdateTinkerHessForcEnrg_NonBonded       ( univ, coords, ref hess, ref forc, ref enrg_withforc, ref enrg, pwforc:pwforc , collect_elj:null, collect_echarge:null);
                    //hess = hess.CorrectHessDiag();

                    if(HDebug.IsDebuggerAttached)
                    {
                        if(pwforc != null)
                        {
                            for(int i=0; i<forc.Length; i++)
                            {
                                Vector pwforc_i = new double[3];
                                foreach(var pwforc_ij in pwforc[i])
                                    if(pwforc_ij != null)
                                        pwforc_i.UpdateAdd(pwforc_ij, 1);
                                double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                                HDebug.Assert(absmaxdiff_pwforc < 0.00000001);
                            }
                        }
                    }

                    HDebug.Assert(Math.Abs(enrg - enrg_withforc) < 0.00000001);
                }
                public static bool TestHessForcEnrg_Combined
                    ( string config_cachebase
                    , Tinker.Xyz xyz
                    , Tinker.Prm prm
                    )
                {
                    HessForcInfo hessforcinfo
                        = GetHessForceByRunTinker
                        ( config_cachebase, xyz, prm
                        , new string[] { "DIGITS 16", "HESS-CUTOFF 0.000001" }
                        , filename_prot_solv_testhesssparse_hess: null
                        , filename_prot_solv_testgrad_output_txt: null
                        );

                    HessMatrix hess;
                    Vector[]   forc;
                    double     enrg;
                    Universe   univ;
                    int atoms_Length = xyz.atoms.Length;
                    Vector[][] pwforc = new Vector[atoms_Length][];
                    for(int i=0; i<atoms_Length; i++)
                        pwforc[i] = new Vector[atoms_Length];
                    GetHessForcEnrg
                        ( xyz, prm
                        , cutoff: null
                        , taper : null
                        , pwforc: pwforc
                        , hess  : out hess
                        , forc  : out forc
                        , enrg  : out enrg
                        , univ  : out univ
                        , "DIGITS 16", "HESS-CUTOFF 0.000001"
                        );

                    {
                        double maxabsdiff = IHessMatrix.HAbsMaxDiff(hess, hessforcinfo.hess);
                        if(maxabsdiff > 0.000001)
                            return false;

                        HDebug.Assert(forc.Length == hessforcinfo.forc.Length);
                        for(int i=0; i<forc.Length; i++)
                        {
                            double absmaxdiff = (forc[i], hessforcinfo.forc[i]).HAbsMaxDiffWith();
                            if(absmaxdiff > 0.00000001)
                                return false;

                            Vector pwforc_i = new double[3];
                            foreach(var pwforc_ij in pwforc[i])
                                if(pwforc_ij != null)
                                    pwforc_i.UpdateAdd(pwforc_ij, 1);
                            double absmaxdiff_pwforc = (forc[i], pwforc_i).HAbsMaxDiffWith();
                            if(absmaxdiff_pwforc > 0.00000001)
                                return false;
                        }

                        if(Math.Abs(enrg - hessforcinfo.enrg.Value) > 0.00001)
                            return false;
                    }
                    return true;
                }
            }
        }
    }
}
