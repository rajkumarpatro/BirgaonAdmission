using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class DownloadMeritList : System.Web.UI.Page
{
    SqlParameter[] sp = null;
    UIHelper uiHelper = new UIHelper();
    sql_operations op = new sql_operations();
    SendMsg msg = new SendMsg();
    HtmlGenericControl control = new HtmlGenericControl();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            GetYear();
            //GetData();
        }
    }

    protected void GetYear()
    {
        try
        {
            string str_query = "SELECT [YEAR_ID],[YEAR_VALUE],[YEAR_ENABLE] FROM [dbo].[TBL_YEAR] order by YEAR_VALUE DESC";

            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query);

            ddl_year.DataSource = dt_data;
            ddl_year.DataTextField = "YEAR_VALUE";
            ddl_year.DataValueField = "YEAR_VALUE";
            ddl_year.DataBind();
        }
        catch (Exception ee)
        {

        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        GetData();
    }

    protected void GetData()
    {
        string str_table = "";
        try
        {
            string adyear=ddl_year.SelectedValue;

            string str_query = @"SELECT COURSE_ID,COURSE_NAME,PART FROM TBL_ADMISSION_FEES WHERE COURSE_TYPE=@CourseType ORDER BY COURSE_NAME,PART";

            sp=new SqlParameter[1];

            sp[0]=new SqlParameter("@CourseType",SqlDbType.VarChar,10);
            sp[0].Value=ddl_admissionclasstype.SelectedValue;
                
            DataTable dt_data = SqlHelper.ExecuteDataTable(Connection.My_Connection(), CommandType.Text, str_query,sp);

            int st_m = 0,st_f=0,sc_m=0, sc_f=0,obc_m=0,obc_f=0,gen_m=0,gen_f=0;
            for (int i = 0; i < dt_data.Rows.Count; i++)
            {
                int rowtotal = 0;
                string str_sc_m,str_st_m,str_obc_m,str_gen_m, str_sc_f, str_st_f, str_obc_f, str_gen_f ;
                int courseid = Convert.ToInt32(dt_data.Rows[i]["COURSE_ID"].ToString());
                int part = Convert.ToInt32(dt_data.Rows[i]["PART"].ToString());


                str_gen_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'GENERAL' and GENDER='MALE'").ToString();
                str_gen_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'GENERAL' and GENDER='FEMALE'").ToString();
                
                str_sc_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'SC' and GENDER='MALE'").ToString();
                str_sc_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'SC' and GENDER='FEMALE'").ToString();

                str_st_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'ST' and GENDER='MALE'").ToString();
                str_st_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'ST' and GENDER='FEMALE'").ToString();

                str_obc_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'OBC' and GENDER='MALE'").ToString();
                str_obc_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, "Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and CATEGORY=N'OBC' and GENDER='FEMALE'").ToString();



                str_table += "<tr>";
                str_table += "<td class='text-capitalize'>" + dt_data.Rows[i]["COURSE_NAME"].ToString() + "</td>";
                str_table += "<td class='text-capitalize'>" + part + "</td>";
                str_table += "<td class='text-capitalize'>" + str_gen_m + "</td>";
                str_table += "<td class='text-capitalize'>" + str_gen_f + "</td>";
                
                str_table += "<td class='text-capitalize'>" + str_sc_m + "</td>";
                str_table += "<td class='text-capitalize'>" + str_sc_f + "</td>";

                str_table += "<td class='text-capitalize'>" + str_st_m + "</td>";
                str_table += "<td class='text-capitalize'>" + str_sc_f + "</td>";

                str_table += "<td class='text-capitalize'>" + str_obc_m + "</td>";
                str_table += "<td class='text-capitalize'>" + str_obc_f + "</td>";


                gen_m += Convert.ToInt32(str_gen_m);
                sc_m += Convert.ToInt32(str_sc_m);
                st_m += Convert.ToInt32(str_st_m);
                obc_m += Convert.ToInt32(str_obc_m);

                gen_f += Convert.ToInt32(str_gen_f);
                sc_f += Convert.ToInt32(str_sc_f);
                st_f += Convert.ToInt32(str_st_f);
                obc_f += Convert.ToInt32(str_obc_f);


                string str_ph_m = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and PHYSICALLY='Yes' and GENDER='MALE'";
                string ph_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_ph_m).ToString();
                str_table += "<td class='text-capitalize'>" + ph_m + "</td>";

                string str_ph_f = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and PHYSICALLY='Yes' and GENDER='FEMALE'";
                string ph_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_ph_f).ToString();
                str_table += "<td class='text-capitalize'>" + ph_f + "</td>";

                string str_min_m = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and MINORITY='Yes' and GENDER='MALE'";
                string min_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_min_m).ToString();
                str_table += "<td class='text-capitalize'>" + min_m + "</td>";

                string str_min_f = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where COURSE=" + courseid + " and PART= " + part + "  AND FEES_PAID='Yes' and REGISTRATION_YEAR="+adyear+" and MINORITY='Yes' and GENDER='FEMALE'";
                string min_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_min_f).ToString();
                str_table += "<td class='text-capitalize'>" + min_f + "</td>";

                rowtotal = Convert.ToInt32(str_gen_m) + Convert.ToInt32(str_sc_m) + Convert.ToInt32(str_st_m) + Convert.ToInt32(str_obc_m) + Convert.ToInt32(ph_m) + Convert.ToInt32(min_m)+ Convert.ToInt32(str_gen_f) + Convert.ToInt32(str_sc_f) + Convert.ToInt32(str_st_f) + Convert.ToInt32(str_obc_f) + Convert.ToInt32(ph_f) + Convert.ToInt32(min_f);

                str_table += "<td class='text-capitalize'>" + rowtotal.ToString() + "";
                str_table += "</td>";
                str_table += "</tr>";
            }

            //grid_product.FooterRow.Cells[1].Text = dt_data.Compute("Sum(BOYS)", "").ToString();

            str_table += "<tr style='background-color:#eeeeee; font-weight:bold;'>";
            str_table += "<td class='text-capitalize'>Total</td>";
            str_table += "<td class='text-capitalize'>&nbsp;</td>";
            str_table += "<td class='text-capitalize'>" + gen_m.ToString() + "</td>";
            str_table += "<td class='text-capitalize'>" + gen_f.ToString() + "</td>";

            str_table += "<td class='text-capitalize'>" + sc_m.ToString() + "</td>";
            str_table += "<td class='text-capitalize'>" + sc_f.ToString() + "</td>";

            str_table += "<td class='text-capitalize'>" + st_m.ToString() + "</td>";
            str_table += "<td class='text-capitalize'>" + st_f.ToString() + "</td>";
            
            str_table += "<td class='text-capitalize'>" + obc_m.ToString() + "</td>";
            str_table += "<td class='text-capitalize'>" + obc_f.ToString() + "</td>";

            string str_totalph_m = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where REGISTRATION_YEAR="+adyear+"  AND FEES_PAID='Yes' and PHYSICALLY='Yes' and REGISTRATION_TYPE='" + ddl_admissionclasstype.SelectedValue + "' and GENDER='MALE'";
            string totalph_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_totalph_m).ToString();
            str_table += "<td class='text-capitalize'>" + totalph_m + "</td>";

            string str_totalph_f = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where REGISTRATION_YEAR="+adyear+"  AND FEES_PAID='Yes' and PHYSICALLY='Yes' and REGISTRATION_TYPE='" + ddl_admissionclasstype.SelectedValue + "' and GENDER='FEMALE'";
            string totalph_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_totalph_f).ToString();
            str_table += "<td class='text-capitalize'>" + totalph_f + "</td>";

            string str_totalmin_m = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where REGISTRATION_YEAR="+adyear+"  AND FEES_PAID='Yes' and MINORITY='Yes' and REGISTRATION_TYPE='" + ddl_admissionclasstype.SelectedValue + "' and GENDER='MALE'";
            string totalmin_m = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_totalmin_m).ToString();
            str_table += "<td class='text-capitalize'>" + totalmin_m + "</td>";

            string str_totalmin_f = @"Select count(REGISTRATION_ID) from TBL_REGISTRATION where REGISTRATION_YEAR="+adyear+"  AND FEES_PAID='Yes' and MINORITY='Yes' and REGISTRATION_TYPE='" + ddl_admissionclasstype.SelectedValue + "' and GENDER='FEMALE'";
            string totalmin_f = SqlHelper.ExecuteScalar(Connection.My_Connection(), CommandType.Text, str_totalmin_f).ToString();
            str_table += "<td class='text-capitalize'>" + totalmin_f + "</td>";

            int alltotal = gen_m + sc_m + st_m + obc_m + Convert.ToInt32(totalph_m) + Convert.ToInt32(totalmin_m)+ gen_f + sc_f + st_f + obc_f + Convert.ToInt32(totalph_f) + Convert.ToInt32(totalmin_f);


            str_table += "<td class='text-capitalize'>" + alltotal.ToString() + "";
            str_table += "</td>";
            str_table += "</tr>";
           

           

            control.InnerHtml = str_table;
            CasteTable.Controls.Add(control);

        }
        catch (Exception ee)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "", "alert('" + ee.Message + "')", true);
        }
    }
    
}