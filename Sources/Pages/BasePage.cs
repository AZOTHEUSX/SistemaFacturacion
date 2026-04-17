using System.Configuration;
using System.Data.SqlClient;

namespace Finalp.Sources.Pages
{
    public class BasePage : System.Web.UI.Page
    {
        protected SqlConnection BaseCon()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);
        }
    }
}