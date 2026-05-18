using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace CRUDASPX6376115
{
    public partial class WebForm1 : System.Web.UI.Page
    {

        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\rodri\OneDrive\Documents\Indel636115accdb.accdb");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            RadioButtonList1.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("insert into Estudiantes values('"+TextBox1.Text+"','"+TextBox2.Text+"','"+RadioButtonList1.Text+"','"+TextBox3.Text+"','"+TextBox4.Text+"')", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos Guardados');", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("delete from Estudiantes where Id='"+TextBox1.Text+"'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Student Deleted');", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Estudiantes", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();

        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            bool temp = false;
            con.Open();
            OleDbCommand cmd = new OleDbCommand("select * from Estudiantes where Id='"+TextBox1.Text.Trim()+"'", con);
            OleDbDataReader dr = cmd.ExecuteReader();
            while(dr.Read())
            {
                
               TextBox2.Text=dr.GetString(1);
                RadioButtonList1.Text=dr.GetString(2);
                TextBox3.Text=dr.GetString(3);
                TextBox4.Text=dr.GetString(4);
                temp = true;
            }

            if(temp==false)
            {
                Label1.Text = "Student Not Found";
                // Se puede implementar con un alter tambien: ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Student Not Found');", true);

            }

            con.Close();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("Update Estudiantes set Nombre='"+TextBox2.Text+"',Genero='"+RadioButtonList1.Text+"', Email='"+TextBox3.Text+"', Ciudad='"+TextBox4.Text+"' where Id='"+TextBox1.Text+"'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Student updated');", true);
        }
    }
}