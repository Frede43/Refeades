using Website.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Website.Imp
{
    public interface IParamettreSite
    {
        int ID();
        void afficherDetails(ParamettreSite_Class pr);
        int edit(ParamettreSite_Class cl, int id, string code);

    }
}
