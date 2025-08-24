using System.Web;
using System.Web.Mvc;

namespace ASPDOTNET_MVC_HOME
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
