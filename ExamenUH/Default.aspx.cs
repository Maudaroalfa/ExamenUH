using System;

namespace ExamenUH
{
    // Pagina de entrada del sitio: manda al login
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/CapaPresentacion/Login.aspx");
        }
    }
}
