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
                public static HessForcInfo GetHessForceByRunTinker
                    ( string config_cachebase
                    , Tinker.Xyz prot_solv
                    , Tinker.Prm prm
                    , string[] keys
                    , string filename_prot_solv_testhesssparse_hess      //= "prot_solv_testhesssparse.hess"
                    , string filename_prot_solv_testgrad_output_txt      //= "prot_solv_testgrad_output.txt"
                    )
                {
                    string cachebase = config_cachebase;

                    Hess.HessInfo xyz_hessinfo;
                    Tinker.Run.CTestgrad xyz_testgrad;
                    HessForcInfo hessforcinfo;
                    {
                        xyz_hessinfo = GetHessInfo
                            ( prot_solv
                            , prm
                            //, xyzhesspath_output_txt: cachebase + "prot_solv_testhesssparse_output.txt"
                            , xyzhesspath_bin: ((filename_prot_solv_testhesssparse_hess == null) ? null : cachebase + filename_prot_solv_testhesssparse_hess)
                            , keys: keys
                            );

                        xyz_testgrad = GetGrad
                            ( prot_solv
                            , prm
                            , xyzgradpath_txt: ((filename_prot_solv_testgrad_output_txt == null) ? null : cachebase + filename_prot_solv_testgrad_output_txt)
                            , keys: keys
                            );

                        hessforcinfo = HessForcInfo.From(xyz_hessinfo);
                        hessforcinfo.forc = xyz_testgrad.anlyts.GetForces(prot_solv.atoms);
                        hessforcinfo.enrg = xyz_testgrad.potential;
                    }

                    return hessforcinfo;
                }

                public static string tinkerpath_testhesssparse = "\""+@"C:\Tinker\bin-win64-8.2.1\testhesssparse-htna.exe"+"\"";
                public static string tinkerpath                = "\""+@"C:\Tinker\bin-win64-8.9.1\";
                public static string tinkerpath_testgrad       = "\""+@"C:\Tinker\bin-win64-8.9.1\testgrad.exe"   +"\"";
                public static string tinkerpath_testhess       = "\""+@"C:\Tinker\bin-win64-8.9.1\testhess.exe"   +"\"";
                public static string tinkerpath_newton         = "\""+@"C:\Tinker\bin-win64-8.9.1\newton.exe"     +"\"";
                public static string tinkerpath_minimize       = "\""+@"C:\Tinker\bin-win64-8.9.1\minimize.exe"   +"\"";
                public static string tinkerpath_dynamic        = "\""+@"C:\Tinker\bin-win64-8.9.1\dynamic.exe"    +"\"";
                public static string tempbase = @"C:\temp\";

                //public static partial class Program_htna_20180225
                public static Tinker.Run.CTestgrad GetGrad
                    ( Tinker.Xyz xyz
                    , Tinker.Prm prm
                    , string xyzgradpath_txt //= cachebase + "prot_solv_testgrad_output.txt";
                    , string[] keys
                    )
                {
                    var testgrad = Tinker.Run.TestgradCached
                    ( xyz
                    , prm
                    , keys
                    , xyzgradpath_txt
                    , tinkerpath_testgrad
                    , tempbase
                    );

                    return testgrad;
                }

                //public static partial class Program_htna_20180225
                public static Hess.HessInfo GetHessInfo
                    ( Tinker.Xyz xyz
                    , Tinker.Prm prm
                    //, string xyzhesspath_output_txt //= cachebase + "prot_solv_testhesssparse_output.txt";
                    //, string xyzhesspath_txt //= cachebase + "prot_solv_testhesssparse_output.txt";
                    , string xyzhesspath_bin //= cachebase + "prot_solv_testhesssparse.hess";
                    , string[] keys
                    )
                {
                    if(xyzhesspath_bin == null)
                    {
                        HessMatrix hess = RunTesthess(xyz, prm, keys);
                        return Hess.HessInfo.FromTinker(xyz, prm, hess);
                    }
                    else
                    {
                        HessMatrix hess_calc = null;
                        if(HFile.Exists(xyzhesspath_bin) == false)
                        {
                            hess_calc = RunTesthess(xyz, prm, keys);
                            HSerialize.SerializeBinary(xyzhesspath_bin, hess_calc);
                        }
                        HessMatrix hess_load = null;
                        HSerialize.DeserializeBinary(xyzhesspath_bin, out hess_load);

                        if(HDebug.IsDebuggerAttached && (hess_calc != null))
                            HDebug.Assert(HessMatrixStatic.HessMatrixEqual(hess_calc, hess_load) == true);

                        return Hess.HessInfo.FromTinker(xyz, prm, hess_load);
                    }

                    ////////////////////////////////////////////////////////////////////////////////
                    static HessMatrix HessMatrixZeros(int colsize, int rowsize)
                    {
                        return HessMatrix.Zeros(colsize, rowsize);
                    }
                    static HessMatrix RunTesthess
                        ( Tinker.Xyz xyz
                        , Tinker.Prm prm
                        , string[] keys
                        )
                    {
                        Dictionary<string, string[]> optOutSource = null;   //new Dictionary<string, string[]>();

                        Tinker.Run.CTesthess testhess = Tinker.Run.Testhess(tinkerpath_testhesssparse, xyz, prm, tempbase, keys
                            , optOutSource: optOutSource
                            , HessMatrixZeros: HessMatrixZeros
                            );

                        //HFile.WriteAllLines(xyzhesspath_output_txt, optOutSource["output.txt"]);
                        //HFile.WriteAllLines("test.hes", optOutSource["test.hes"]);
                        //var testhess = Tinker.Run.ReadHess(xyz, xyzhesspath_output_txt, null
                        //    , HessMatrixZeros: HessMatrixZeros
                        //    );

                        return testhess.hess;
                    }
                }
            }
        }
    }
}
