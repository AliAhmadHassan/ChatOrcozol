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
    public partial class devedor : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }


        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (validaCliente())
                logarCliente();
            else
                Alerta("Favor verificar dados informados!");
            
        }

        private bool validaCliente()
        {
            try
            {
                if (!ValidaCPF(txtCpf.Text.Trim().Replace(".","").Replace("/","").Replace("-","")))
                    if (!ValidaCnpj(txtCpf.Text.Trim().Replace(".", "").Replace("/", "").Replace("-", "")))
                        return false;
                if (!ValidateEmail(txtEmail.Text.Trim()))
                    return false;
                if (string.IsNullOrEmpty(txtNome.Text.Trim()))
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void logarCliente()
        {
            try
            {
                using (dbChatDataContext db = new dbChatDataContext())
                {
                    string sCpf = RemoveCaracteres(txtCpf.Text.Trim());
                    tbCliente cliente = db.tbClientes.Where(x => x.cpf == sCpf).SingleOrDefault();
                    if (cliente == null)
                    {
                        cliente = new tbCliente();
                        cliente.cliente = txtNome.Text.Trim();
                        cliente.cpf = RemoveCaracteres(txtCpf.Text.Trim());
                        cliente.email = txtEmail.Text.Trim();
                        cliente.dt = DateTime.Now;
                        db.tbClientes.InsertOnSubmit(cliente);
                        db.SubmitChanges();
                    }

                    Cs_Sala sala = new Cs_Sala();
                    sala.ativo = true;
                    sala.idCliente = cliente.idCliente;
                    Cs_CommonFunction.RemoveClientOnLine(cliente.idCliente);
                    sala.nomeCliente = cliente.cliente;
                    sala.salaDt = DateTime.Now;

                    sala.idSala = sala.insereSala(sala);
                    Cs_CommonFunction.InsereClienteSala(sala);

                    Cs_CommonFunction.SetClientSession(cliente);

                    cUsuario u = new cUsuario();
                    u.dtEntrada = DateTime.Now;
                    u.idUsuario = cliente.idCliente;
                    u.nomeUsuario = cliente.cliente;
                    u.sala = sala.idSala;
                    u.tipo = tipoUsuario.cliente;
                    u.sCpf = cliente.cpf;
                    u.sEmail = txtEmail.Text.Trim();
                    cUsuario.logarUsuario(u);

                    Response.Redirect("~/chatCliente.aspx");

                }
            }
            catch
            {
                Alerta("Erro");
            }
        }
    }
}