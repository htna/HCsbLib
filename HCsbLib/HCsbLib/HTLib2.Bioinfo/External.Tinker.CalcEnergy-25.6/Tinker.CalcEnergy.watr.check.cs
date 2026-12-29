using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace HTLib2.Bioinfo
{
    public partial class Tinker_25_6
    {
        public partial class CalcEnergy
        {
            public static class TIP4P_const
            {
                public const double dist_OH  = 0.9572; // Angstrom
                public const double dist_OM  = 0.1546; // Angstrom
                public const double angl_HOH = 104.52; // degree
                public const double hterm    = 0.1319377681915463; // hterm = dist_OM / (2 * dist_OH * Math.Cos( (angl_HOH / 2) * (Math.PI / 180) ));
                public const double oterm    = 0.7361244636169074; // oterm = 1 - 2 * hterm;
            }

            // Check M placement only; tolerance is the allowed 3D distance in coordinate units.
            // O/H1/H2/M must use a consistent periodic image. Coordinates are not modified.
            public static bool watfour_check
                ( double[] coord_o, double[] coord_h1, double[] coord_h2, double[] coord_m
                , double tolerance = 1e-9
                , double hterm     = TIP4P_const.hterm
                , double oterm     = TIP4P_const.oterm
                )
            {
                if(double.IsNaN(tolerance) || double.IsInfinity(tolerance) || tolerance < 0)
                    throw new ArgumentOutOfRangeException(nameof(tolerance));

                SVector3 coord_m_calc = watfour(coord_o, coord_h1, coord_h2, oterm, hterm);
                double dx = coord_m[0] - coord_m_calc.v0;
                double dy = coord_m[1] - coord_m_calc.v1;
                double dz = coord_m[2] - coord_m_calc.v2;
                double dist = Math.Sqrt(dx*dx + dy*dy + dz*dz);
                return (dist <= tolerance);
            }
        }
    }
}
