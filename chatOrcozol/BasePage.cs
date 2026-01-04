using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Web;
using System.Configuration;
using System.Net.Mail;
using System.Net;
using System.Web.Security;
using System.Reflection;
using System.Data;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;


/// <summary>
/// Summary description for BasePage
/// </summary>
public class BasePage : System.Web.UI.Page
{
    public BasePage()
    {

    }

    public bool ValidateEmail(string email)
    {
        email = email.Trim();
        Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
        Match match = regex.Match(email);
        if (match.Success)
            return true;
        else
            return false;
    }

    /// <summary>
    /// Exibe um alerta de JavaScript
    /// </summary>
    /// <param name="mensagem">Mensagem a ser exibida</param>
    public void Alerta(String mensagem)
    {
        string strScript = "<script> alert('" + mensagem + "')</script>";

        if (ExisteScriptManager())
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), mensagem, strScript, false);
        }
        else
        {
            ClientScript.RegisterStartupScript(typeof(String), mensagem, strScript, false);
        }
    }


    public void Confirm(String mensagem)
    {
        string strScript = "<script> return confirm('" + mensagem + "')</script>";

        ClientScript.RegisterStartupScript(typeof(String), mensagem, strScript, false);

    }


    public Boolean ExisteScriptManager()
    {
        return (ScriptManager.GetCurrent(this) != null);
    }


    public bool isNumeric(string valor)
    {
        try
        {
            long lValor = 0;
            bool eNumero = long.TryParse(valor, out lValor);
            return eNumero;
        }
        catch
        {
            return false;
        }
    }

    public static void logOutSala(int id)
    {
        using (chatOrcozol.dbChatDataContext db = new chatOrcozol.dbChatDataContext())
        {
            var salas = (from p in db.tbSalas
                         where p.ativo == true
                         && p.idCliente == id
                         select p).ToList();
            for (int i = 0; i < salas.Count; i++)
            {
                chatOrcozol.tbSala s = salas[i];
                s.ativo = false;
                s.dtDesativacao = DateTime.Now;
                db.SubmitChanges();
            }
        }
    }

    public static void logOut()
    {
        FormsAuthentication.SignOut();
        chatOrcozol.BusinessLayer.Cs_CommonFunction.RemoveClientOnLine(chatOrcozol.BusinessLayer.cUsuario.IdUsuario);

    }




    public static string RemoveAcentos(string texto)
    {
        string textor = "";

        for (int i = 0; i < texto.Length; i++)
        {
            if (texto[i].ToString() == "ã") textor += "a";
            else if (texto[i].ToString() == "á") textor += "a";
            else if (texto[i].ToString() == "à") textor += "a";
            else if (texto[i].ToString() == "â") textor += "a";
            else if (texto[i].ToString() == "ä") textor += "a";
            else if (texto[i].ToString() == "é") textor += "e";
            else if (texto[i].ToString() == "è") textor += "e";
            else if (texto[i].ToString() == "ê") textor += "e";
            else if (texto[i].ToString() == "ë") textor += "e";
            else if (texto[i].ToString() == "í") textor += "i";
            else if (texto[i].ToString() == "ì") textor += "i";
            else if (texto[i].ToString() == "ï") textor += "i";
            else if (texto[i].ToString() == "õ") textor += "o";
            else if (texto[i].ToString() == "ó") textor += "o";
            else if (texto[i].ToString() == "ò") textor += "o";
            else if (texto[i].ToString() == "ö") textor += "o";
            else if (texto[i].ToString() == "ú") textor += "u";
            else if (texto[i].ToString() == "ù") textor += "u";
            else if (texto[i].ToString() == "ü") textor += "u";
            else if (texto[i].ToString() == "ç") textor += "c";
            else if (texto[i].ToString() == "Ã") textor += "A";
            else if (texto[i].ToString() == "Á") textor += "A";
            else if (texto[i].ToString() == "À") textor += "A";
            else if (texto[i].ToString() == "Â") textor += "A";
            else if (texto[i].ToString() == "Ä") textor += "A";
            else if (texto[i].ToString() == "É") textor += "E";
            else if (texto[i].ToString() == "È") textor += "E";
            else if (texto[i].ToString() == "Ê") textor += "E";
            else if (texto[i].ToString() == "Ë") textor += "E";
            else if (texto[i].ToString() == "Í") textor += "I";
            else if (texto[i].ToString() == "Ì") textor += "I";
            else if (texto[i].ToString() == "Ï") textor += "I";
            else if (texto[i].ToString() == "Õ") textor += "O";
            else if (texto[i].ToString() == "Ó") textor += "O";
            else if (texto[i].ToString() == "Ò") textor += "O";
            else if (texto[i].ToString() == "Ö") textor += "O";
            else if (texto[i].ToString() == "Ú") textor += "U";
            else if (texto[i].ToString() == "Ù") textor += "U";
            else if (texto[i].ToString() == "Ü") textor += "U";
            else if (texto[i].ToString() == "Ç") textor += "C";
            else textor += texto[i];
        }
        return textor;
    }

    public static string RemoveCaracteres(string texto)
    {
        string textor = "";

        textor = texto.Replace("'", "").Replace("!", "").Replace("@", "").Replace("#", "").Replace("$", "").Replace("%", "").Replace("¨", "").Replace("&", "").Replace("*", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("_", "").Replace("=", "").Replace("+", "").Replace("{", "").Replace("}", "").Replace("[", "").Replace("]", "").Replace("?", "").Replace("/", "").Replace("\\", "").Replace("|", "").Replace("<", "").Replace(">", "").Replace(".", "").Replace(",", "").Replace(";", "").Replace(":", "").Replace(" ", "");

        return textor;
    }

    public void ExecutarScript(String script)
    {
        string strScript = "<script>" + script + "</script>";
        if (ExisteScriptManager())
        {
            ScriptManager.RegisterClientScriptBlock(Page, Page.GetType(), script, strScript, false);
        }
        else
        {
            ClientScript.RegisterClientScriptBlock(typeof(String), script, strScript, false);
        }
    }



    public static string MesReferente(int intMes)
    {
        string sMes = string.Empty;
        if (intMes == 1)
            sMes = "Janeiro";
        if (intMes == 2)
            sMes = "Fevereiro";
        if (intMes == 3)
            sMes = "Março";
        if (intMes == 4)
            sMes = "Abril";
        if (intMes == 5)
            sMes = "Maio";
        if (intMes == 6)
            sMes = "Junho";
        if (intMes == 7)
            sMes = "Julho";
        if (intMes == 8)
            sMes = "Agosto";
        if (intMes == 9)
            sMes = "Setembro";
        if (intMes == 10)
            sMes = "Outubro";
        if (intMes == 11)
            sMes = "Novembro";
        if (intMes == 12)
            sMes = "Dezembro";

        return sMes;
    }

    public bool ValidaCnpj(string cnpj)
    {
        int[] multiplicador1 = new int[12] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int soma;
        int resto;
        string digito;
        string tempCnpj;

        cnpj = cnpj.Trim();
        cnpj = cnpj.Replace(".", "").Replace("-", "").Replace("/", "");

        if (cnpj.Length != 14)
            return false;

        tempCnpj = cnpj.Substring(0, 12);

        soma = 0;
        for (int i = 0; i < 12; i++)
            soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];

        resto = (soma % 11);
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = resto.ToString();

        tempCnpj = tempCnpj + digito;
        soma = 0;
        for (int i = 0; i < 13; i++)
            soma += int.Parse(tempCnpj[i].ToString()) * multiplicador2[i];

        resto = (soma % 11);
        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = digito + resto.ToString();

        return cnpj.EndsWith(digito);
    }

    public bool ValidaCPF(string cpf)
    {
        if (cpf.Contains("111111") || cpf.Contains("000000") || cpf.Contains("222222") || cpf.Contains("333333") || cpf.Contains("444444") || cpf.Contains("555555") || cpf.Contains("666666") || cpf.Contains("777777") || cpf.Contains("888888") || cpf.Contains("999999"))
            return false;

        int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        string tempCpf;

        string digito;

        int soma;

        int resto;

        cpf = cpf.Trim();

        cpf = cpf.Replace(".", "").Replace("-", "");

        if (cpf.Length != 11)
            return false;

        tempCpf = cpf.Substring(0, 9);

        soma = 0;

        for (int i = 0; i < 9; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

        resto = soma % 11;

        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = resto.ToString();

        tempCpf = tempCpf + digito;

        soma = 0;

        for (int i = 0; i < 10; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

        resto = soma % 11;

        if (resto < 2)
            resto = 0;
        else
            resto = 11 - resto;

        digito = digito + resto.ToString();

        return cpf.EndsWith(digito);
    }
    //public static string disparaEmail(string assunto, string enderecoEmail, string mensagem)
    //{
    //    try
    //    {
    //        MailMessage email = new MailMessage();
    //        SmtpClient Smtp = new SmtpClient();

    //        NetworkCredential Cr = new NetworkCredential();
    //        string Host, Usuario, Senha, Port;
    //        //Port = "587";
    //        //Usuario = "cargaitauauto@uol.com.br";
    //        //Senha = "mfdy15";
    //        //Host = "smtps.uol.com.br";
    //        Port = "25";
    //        Usuario = "cobnet@orcozol.com.br";
    //        Senha = "cobn123";
    //        Host = "smtp.orcozol.com.br";

    //        Cr.UserName = Usuario;
    //        Cr.Password = Senha;

    //        Smtp.Credentials = Cr;


    //        //****************************************************************************************************
    //        // Enviando E-Mail
    //        //****************************************************************************************************
    //        email.From = new MailAddress(Usuario);
    //        email.Subject = assunto;
    //        email.To.Add(enderecoEmail);
    //        email.IsBodyHtml = false;

    //        // texto do email
    //        email.Body = mensagem;

    //        Smtp.Host = Host;
    //        Smtp.Port = Convert.ToInt32(Port);

    //        Smtp.Send(email);
    //        return "Envio de email com sucesso!";
    //    }
    //    catch (Exception erro)
    //    {
    //        throw new Exception(erro.Message);
    //    }
    //}





    public static bool ValidaData(string sData)
    {
        try
        {
            bool eData = false;
            DateTime dt = new DateTime();
            eData = DateTime.TryParse(sData, out dt);
            if (eData == true)
            {
                if (dt <= Convert.ToDateTime("1800-01-01"))
                    return false;
                else
                    return true;
            }
            else
                return false;
        }
        catch
        {
            return false;
        }
    }


    public static DateTime RetornaData(string sData)
    {
        try
        {
            bool eData = false;
            DateTime dt = new DateTime();
            eData = DateTime.TryParse(sData, out dt);
            if (eData == true)
            {
                if (dt <= Convert.ToDateTime("01-01-1890"))
                    throw new Exception("Erro em data!");
                else
                    return dt;
            }
            else
                return dt;
        }
        catch
        {
            return new DateTime();
        }
    }




    public static void exportaDataTableToCsv(DataTable formattedDataTable, string filename)
    {
        //HttpContext.Current.Response.ContentEncoding = Encoding.ASCII;
        HttpContext.Current.Response.ContentEncoding = Encoding.Unicode;
        HttpContext.Current.Response.Charset = "";

        DataTable toExcel = formattedDataTable.Copy();

        HttpContext context = HttpContext.Current;
        context.Response.Clear();


        string[] arr = new String[formattedDataTable.Columns.Count];
        for (int i = 0; i < formattedDataTable.Columns.Count; i++)
        {
            arr[i] = formattedDataTable.Columns[i].ColumnName;
            arr[i] = GetWriteableValue(arr[i]);
        }
        context.Response.Write(string.Join(";", arr));


        context.Response.Write(Environment.NewLine);


        for (int j = 0; j < formattedDataTable.Rows.Count; j++)
        {
            string[] dataArr = new String[formattedDataTable.Columns.Count];
            for (int i = 0; i < formattedDataTable.Columns.Count; i++)
            {
                object o = formattedDataTable.Rows[j][i];
                dataArr[i] = GetWriteableValue(o);
            }
            context.Response.Write(string.Join(";", dataArr));
            context.Response.Write(Environment.NewLine);
        }

        context.Response.ContentType = "text/csv";
        context.Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + ".csv");
        context.Response.End();
    }

    private static string GetWriteableValue(object o)
    {
        if (o == null || o == Convert.DBNull)
            return "";
        else if (o.ToString().IndexOf(",") == -1)
            return o.ToString();
        else
            return "\"" + o.ToString() + "\"";

    }




}

