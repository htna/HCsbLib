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
                                                                            /// c
                                                                            /// c
                                                                            /// c     ################################################################
                                                                            /// c     ##  COPYRIGHT (C) 2006 by Michael Schnieders & Jay W. Ponder  ##
                                                                            /// c     ##                     All Rights Reserved                    ##
                                                                            /// c     ################################################################
                                                                            /// c
                                                                            /// c     #############################################################
                                                                            /// c     ##                                                         ##
                                                                            /// c     ##  npolar.i  --  nonpolar cavity & dispersion parameters  ##
                                                                            /// c     ##                                                         ##
                                                                            /// c     #############################################################
                                                                            /// c
                                                                            /// c
            public static double epso=0.1100;                               /// c     epso      water oxygen eps for implicit dispersion term
            public static double epsh=0.0135;                               /// c     epsh      water hydrogen eps for implicit dispersion term
            public static double rmino=1.7025;                              /// c     rmino     water oxygen Rmin for implicit dispersion term
            public static double rminh=1.3275;                              /// c     rminh     water hydrogen Rmin for implicit dispersion term
            public static double awater=0.033428;                           /// c     awater    water number density at standard temp & pressure
            public static double slevy=1.0;                                 /// c     slevy     enthalpy-to-free energy scale factor for dispersion
                                                                            /// c
            public static double solvprs;                                   /// c     solvprs   limiting microscopic solvent pressure value
            public static double surften;                                   /// c     surften   limiting macroscopic surface tension value
            public static double spcut  ;                                   /// c     spcut     starting radius for solvent pressure tapering
            public static double spoff  ;                                   /// c     spoff     cutoff radius for solvent pressure tapering
            public static double stcut  ;                                   /// c     stcut     starting radius for surface tension tapering
            public static double stoff  ;                                   /// c     stoff     cutoff radius for surface tension tapering
            public static double rcav   ;                                   /// c     rcav      atomic radius of each atom for cavitation energy
            public static double rdisp  ;                                   /// c     rdisp     atomic radius of each atom for dispersion energy
            public static double cdisp  ;                                   /// c     cdisp     maximum dispersion energy for each atom
                                                                            /// c
                                                                            /// c
                                                                            //        real*8 epso,epsh
                                                                            //        real*8 rmino,rminh
                                                                            //        real*8 awater,slevy
                                                                            //        parameter (epso=0.1100d0)
                                                                            //        parameter (epsh=0.0135d0)
                                                                            //        parameter (rmino=1.7025d0)
                                                                            //        parameter (rminh=1.3275d0)
                                                                            //        parameter (awater=0.033428d0)
                                                                            //        parameter (slevy=1.0d0)
                                                                            //        real*8 solvprs,surften
                                                                            //        real*8 spcut,spoff
                                                                            //        real*8 stcut,stoff
                                                                            //        real*8 rcav,rdisp,cdisp
                                                                            //        common /npolar/ solvprs,surften,spcut,spoff,stcut,stoff,
                                                                            //       &                rcav(maxatm),rdisp(maxatm),cdisp(maxatm)
                                                                            //  
        }
    }
}
