using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

//Us_ID
//Us_Nome
//Us_Login
//Dep_ID
//Us_Senha
//Us_Mudar_Senha
//Us_Endereco
//Us_Num
//Us_Complemento
//Us_Telefone
//Us_Bairro
//Us_Cidade
//Us_Estado
//Us_EMail
//Us_Rg
//Us_CPF
//Us_Admissao
//Us_Celular
//Us_Cep
//Us_Matricula
//Cargo_Id
//Us_Dt_ExpiraSenha
//Us_Nova_Senha
//Us_Ultima_Senha
//Us_Penultima_Senha
//Us_Tentativas

namespace chatOrcozol.BusinessLayer
{
    public class CobnetDb
    {
        public DataTable validaUsuario(string sLogin, string sSenha)
        {
            DataTable dt = new DataTable();
            string StrConn = System.Configuration.ConfigurationManager.ConnectionStrings["CobNetDataBaseConnectionString"].ConnectionString.ToString();
            SqlCommand CmdSenha = new SqlCommand();
            using (CmdSenha.Connection = new SqlConnection(StrConn))
            {
                CmdSenha.Connection.Open();
                //CmdSenha.CommandText = "SELECT Us_ID, Us_Nome,Us_Login, Dep_ID,Us_CPF,Us_Matricula,Us_EMail FROM Tb_Usuario (NOLOCK) WHERE Us_Login = '" + sLogin + "' AND PWDCOMPARE('" + sSenha + "', Us_Nova_Senha) = 1";
                CmdSenha.CommandText = "SELECT Us_ID, Us_Nome,Us_Login, Dep_ID,Us_CPF,Us_Matricula,Us_EMail FROM Tb_Usuario (NOLOCK) WHERE Us_Login = '" + sLogin + "'";
                
                SqlDataAdapter da = new SqlDataAdapter(CmdSenha);
                da.Fill(dt);
                CmdSenha.Connection.Close();
            }
            return dt;
        }
    }
}