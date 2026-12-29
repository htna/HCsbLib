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
            public static partial class CGetEnrgGradHess
            {
                public static void GetEnrgGradHess
                    ( Tinker.Xyz     xyz
                    , Tinker.Prm     prm
                    , double?        cutoff //=null
                    , double?        taper  //=null
                    , Vector[][]     pwgrad //=null
                    , out double     enrg
                    , out Vector[]   grad
                    , out HessMatrix hess
                    , out Universe   univ
                    , params string[] keys
                    )
                {
                    Tinker.Xyz.Atom[] atoms  = xyz.atoms;
                    Vector[]          coords = atoms.HListCoords();

                    univ = Universe.BuilderTinker.Build(xyz, prm);
                    hess = HessMatrix.Zeros(atoms.Length*3, atoms.Length*3);
                    grad = new Vector[atoms.Length];
                    for(int i=0; i<atoms.Length; i++)
                    {
                        hess.SetBlock(i, i, new double[3,3]);
                        grad[i] = new double[3];
                    }
                    enrg = 0;

                    // pwgrad is an optional output matrix supplied by the caller.
                    // Allocate missing rows and clear previous entries for this evaluation.
                    if(HDebug.IsDebuggerAttached)
                    {
                        if(pwgrad != null)
                        {
                            HDebug.Assert(pwgrad.Length == atoms.Length); // pwgrad must have one row per atom
                            foreach(Vector[] pwgrad_i in pwgrad)
                            {
                                HDebug.Assert(pwgrad_i.Length == atoms.Length); // pwgrad must have one column per atom
                                foreach(Vector pwgrad_ij in pwgrad_i)
                                {
                                    if(pwgrad_ij != null)
                                    {
                                        HDebug.Assert(pwgrad_ij.Size == 3);
                                        HDebug.Assert(pwgrad_ij[0] == 0);
                                        HDebug.Assert(pwgrad_ij[1] == 0);
                                        HDebug.Assert(pwgrad_ij[2] == 0);
                                    }
                                }
                            }
                        }
                    }

                    double enrg_withgrad  = 0;
                    Tinker_25_6.CalcEnergy.InitCharmm(cutoff, taper, keys);
                    /// pwgrad includes off-diagonal terms with the pair-wise grads for pair potentials (Bonds, UreyBradley, NonBonded),
                    ///             and     diagonal terms with the grads for >=3 body potentials (Angles, Torsional, ImproperDihedral).
                    UpdateTinkerEnrgGradHess_Bonds           ( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad                                         );
                    UpdateTinkerEnrgGradHess_Angles          ( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad                                         );
                    UpdateTinkerEnrgGradHess_UreyBradley     ( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad                                         );
                    UpdateTinkerEnrgGradHess_Torsional       ( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad                                         );
                    UpdateTinkerEnrgGradHess_ImproperDihedral( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad                                         );
                    UpdateTinkerEnrgGradHess_NonBonded       ( univ, coords, ref enrg, ref grad, ref hess, ref enrg_withgrad, pwgrad:pwgrad , collect_elj:null, collect_echarge:null);

                    if(HDebug.IsDebuggerAttached)
                    {
                        if(pwgrad != null)
                        {
                            for(int i=0; i<grad.Length; i++)
                            {
                                Vector pwgrad_i = new double[3];
                                foreach(var pwgrad_ij in pwgrad[i])
                                    if(pwgrad_ij != null)
                                        pwgrad_i.UpdateAdd(pwgrad_ij, 1);
                                double absmaxdiff_pwgrad = (grad[i], pwgrad_i).HAbsMaxDiffWith();
                                HDebug.Assert(absmaxdiff_pwgrad < 0.00000001);
                            }
                        }
                    }

                    HDebug.Assert(Math.Abs(enrg - enrg_withgrad) < 0.00000001);
                }
            }
        }
    }
}
