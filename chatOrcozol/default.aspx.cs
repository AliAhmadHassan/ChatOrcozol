using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using chatOrcozol.BusinessLayer;
using System.Data;


namespace chatOrcozol
{
    public partial class _default : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {

            Cs_User ObjCs_User = new Cs_User()
            {
                UserName = txtUser.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };
            
            DataTable dt = new CobnetDb().validaUsuario(txtUser.Text.Trim(), txtPassword.Text.Trim());

            if (dt.Rows.Count > 0)
            {
                ObjCs_User.FirstName = dt.Rows[0]["Us_Nome"].ToString();

                ObjCs_User.UserID = Convert.ToInt32(dt.Rows[0]["Us_ID"]);
                Cs_CommonFunction.SetUserSession(ObjCs_User);
                

                cUsuario u = new cUsuario();
                u.dtEntrada = DateTime.Now;
                u.idUsuario = ObjCs_User.UserID;
                u.nomeUsuario = ObjCs_User.UserName;
                u.sala = 0;
                u.tipo = tipoUsuario.usuario;
                cUsuario.logarUsuario(u);


                Response.Redirect("~/Index.aspx");
            }
            else
            {
                Alerta("Usuario não encontrado.");
            }
        }
    }
}