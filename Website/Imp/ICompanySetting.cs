
using Website.Model;
using Website.Class;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace Website.Imp
{
   public interface ICompanySetting
    {
        int ID();
        void afficherDetails(CompanySetting_Class pr);
        int edit(CompanySetting_Class cl, int id, string code);

    }
}
