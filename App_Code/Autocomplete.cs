using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;

/// <summary>
/// Autocomplete 的摘要描述
/// </summary>
public class Autocomplete
{
    string DMGTPCvSQLConnectionString = ExtentionMethod.DMGTPCvSQLConnectionString();

    public DataTable GetAutocomplete(string FN)
    {
        StringBuilder sb = new StringBuilder();
        SqlDataAdapter ada = new SqlDataAdapter("", DMGTPCvSQLConnectionString);

        sb.Append("SELECT LNNAME FROM FLNAME WHERE LNNAME LIKE @LNNAME ");

        ada.SelectCommand.CommandText = sb.ToString();
        ada.SelectCommand.Parameters.Add("@LNNAME", SqlDbType.VarChar, 254).Value = "%" + FN + "%";
        DataTable dt = new DataTable();
        ada.Fill(dt);

        sb.Clear();
        sb.Append("SELECT LONAMES FROM FLNAME WHERE LONAMES LIKE @LNNAME ");

        ada.SelectCommand.CommandText = sb.ToString();
        DataTable dtHis = new DataTable();
        ada.Fill(dtHis);
        int index = 0;
        foreach (DataRow item in dtHis.Rows)
        {
            string InputString = item["LONAMES"].ToString();
            while (InputString != "")
            {
                index = InputString.IndexOf("\r\n");
                if (index == -1) index = InputString.Length;

                DataRow dr = dt.NewRow();
                dr["LNNAME"] = InputString.Substring(0, index);
                dt.Rows.Add(dr);

                if (index == InputString.Length) break;
                InputString = InputString.Substring(index + 2, InputString.Length - index - 2);
            }
        }
        DataTable dtTop6 = null;
        try
        {
            dtTop6 = dt.Rows.Cast<DataRow>().Take(6).CopyToDataTable();
            for (int i = 0; i < 6; i++)
            {
                dtTop6.Rows[i]["LNNAME"] = dt.Select("1 = 1", "LNNAME ASC")[i]["LNNAME"].ToString();
            }
        }
        catch (Exception ex) { }


        return dtTop6;
    }
}