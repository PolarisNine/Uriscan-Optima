// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ClsMetro
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;

namespace CBC_BC3600_METRO_
{
  public class ClsMetro : IDisposable
  {
    private string squery;
    private string iresult;
    private SqlConnection cn;

    public ClsMetro()
    {
      this.cn = new SqlConnection(Global.CnSqlString);
      this.cn.Open();
    }

    public bool IsValid(string barNum, string LabCode, string transdate, string transtm) => !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new SqlCommand()
    {
      CommandText = ("SELECT  count(*)" + " FROM TC206" + " WHERE" + "   SPCNO = '" + barNum + "'" + " AND  transdt= '" + transdate + "'" + "AND  transtm = '" + transtm + "'" + " And TESTCD  = '" + LabCode + "'"),
      Connection = this.cn
    }.ExecuteScalar(), (object) 0, false);

    public bool IsValidCode(string barNum, string LabCode) => !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new SqlCommand()
    {
      CommandText = ("SELECT  count(*)" + " FROM tc301" + " WHERE" + "   SPCNO = '" + barNum + "'" + " And TESTCD  = '" + LabCode + "'"),
      Connection = this.cn
    }.ExecuteScalar(), (object) 0, false);

    public SqlDataReader ReadQuryPatient(string BarNum) => new SqlCommand("SELECT  A.SPCNO" + ", A.PTID" + ", PTNM" + ", B.SEX" + ", C.BTHDT" + ", ROOM" + ", A.TESTCD" + ", B.SPCCD" + ", A.RSTVAL" + ", A.REFERCHK" + ", B.RCVDT" + ", B.RCVTM" + ", A.VFYDT" + ", A.VFYTM" + ", A.STSCD" + " FROM TC301 A, TC201 B, VA01 C" + " WHERE  A.SPCNO = '" + BarNum + "'" + "  AND  A.SPCNO = B.SPCNO" + " And (A.TESTCD IN (" + Mod통신공통.SampleList + "))" + " AND  (A.CANCELFG != '1' OR A.CANCELFG IS NULL)" + "  AND  A.PTID = C.PID" + "  AND  B.PTID = C.PID", this.cn).ExecuteReader();

    public bool ReadPatient(string BarCode, ref PatLabCodRec patData)
    {
      SqlCommand sqlCommand = new SqlCommand();
      sqlCommand.Connection = this.cn;
      string str = "SELECT" + " RCVDT" + ", a.PTID" + ", A.PTNM" + ", A.SEX" + ", BTHDT" + ", ROOM" + ", SPCCD" + ", STSCD" + ", DEPTCD" + " From tc201 a With(INDEX(TC201_INDEX7),NOLOCK), VA01 b WITH(NOLOCK)" + " WHERE" + "  SPCNO = '" + BarCode + "'" + " And a.PtID=b.pid";
      sqlCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) sqlCommand.ExecuteReader();
      if (dataReader.Read())
      {
        patData.TstDte = Conversions.ToString(dataReader[0]);
        patData.Patcht = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
        patData.PatNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[2])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[2])));
        patData.PAtSex = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[3])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[3])));
        patData.PAtAge = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[4])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[4])));
        patData.PAtIO = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[5])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[5])));
        patData.PatSccd = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[6])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[6])));
        patData.PatTrans = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[7])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[7])));
        dataReader.Close();
        return true;
      }
      dataReader.Close();
      return false;
    }

    public DataSet QuryPatList(string BarNum, string YMD, string spccd)
    {
      SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
      DataSet dataSet = new DataSet();
      SqlCommand sqlCommand = new SqlCommand();
      string cmdText = "SELECT   A.SPCNO" + ", a.DEPTCD" + ", a.RCVDT" + ", A.PTID" + ", PTNM" + ", a.SEX" + ", D.BTHDT" + ", ROOM" + ", b.TESTCD" + ",c.rstval" + ", c.TRANSDT" + ", c.TRANSTM" + ", a.SPCCD" + ", A.STSCD" + " From tc201 a With(INDEX(TC201_INDEX7),NOLOCK)" + " inner Join tc301 b With(NOLOCK) ON A.spcno =b.spcno" + " inner Join  VA01 d WITH(NOLOCK) ON a.PtID =d.PID And b.PtID=d.pid" + " Left outer join tc206 c on  a.SpcNo=c.SpcNo And b.TestCd=c.TestCd And b.SpcNo=c.SpcNo" + " WHERE\ta.RCVDT\t ='" + YMD + "'" + "  AND  A.SPCNO = '" + BarNum + "'" + " And (b.TESTCD IN (" + Mod통신공통.SampleList + "))" + " AND  (b.CANCELFG != '1' OR b.CANCELFG IS NULL)";
      sqlCommand.Connection = this.cn;
      sqlDataAdapter.SelectCommand = new SqlCommand(cmdText, this.cn);
      sqlDataAdapter.Fill(dataSet, "Lab_List");
      return dataSet;
    }

    public DataSet Load_Lab_List(
      string startDate,
      string endDate,
      string patResultFlg,
      string patName,
      string spccd)
    {
      SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
      DataSet dataSet = new DataSet();
      SqlCommand sqlCommand = new SqlCommand();
      string str1 = "SELECT  DISTINCT A.SPCNO" + ", A.DEPTCD" + ", a.RCVDT" + ", A.PTID" + ", PTNM" + ", A.SEX" + ", D.BTHDT" + ", ROOM" + ", A.STSCD" + " From tc201 a With(INDEX(TC201_INDEX7),NOLOCK)" + " inner Join tc301 b With(NOLOCK) ON A.spcno =b.spcno" + " inner Join  VA01 d WITH(NOLOCK) ON a.PtID =d.PID And b.PtID=d.pid" + " Left outer join tc206 c on  a.SpcNo=c.SpcNo And b.TestCd=c.TestCd And b.SpcNo=c.SpcNo" + " WHERE\ta.RCVDT\t BETWEEN '" + startDate + "' AND  '" + endDate + "'" + " AND  (b.CANCELFG != '1' OR b.CANCELFG IS NULL)";
      string str2 = (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(patResultFlg, "Y", false) != 0 ? str1 + " AND (C.rstval  IS NULL)" : str1 + " AND (rtrim(C.rstval) != '')") + " And (b.TESTCD IN (" + Mod통신공통.SampleList + "))";
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(patName, "", false) != 0)
        str2 = !Versioned.IsNumeric((object) patName) ? str2 + "  And   PTNM Like '%" + patName.Trim() + "%'" : str2 + "  And PTID  = '" + patName + "'";
      string cmdText = str2 + " ORDER BY  A.SPCNO";
      sqlCommand.Connection = this.cn;
      sqlDataAdapter.SelectCommand = new SqlCommand(cmdText, this.cn);
      sqlDataAdapter.Fill(dataSet, "Lab");
      return dataSet;
    }

    public DataSet labResultInter(
      string startdate,
      string enddate,
      string spccd,
      string patResultFlg)
    {
      SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
      DataSet dataSet = new DataSet();
      SqlCommand sqlCommand = new SqlCommand();
      string str = "SELECT   A.SPCNO" + ", a.DEPTCD" + ", a.RCVDT" + ", A.PTID" + ", PTNM" + ", a.SEX" + ", D.BTHDT" + ", ROOM" + ", b.TESTCD" + ",c.rstval" + ", c.TRANSDT" + ", c.TRANSTM" + ", a.SPCCD" + ", A.STSCD" + " From tc201 a With(INDEX(TC201_INDEX7),NOLOCK)" + " inner Join tc301 b With(NOLOCK) ON A.spcno =b.spcno" + " inner Join  VA01 d WITH(NOLOCK) ON a.PtID =d.PID And b.PtID=d.pid" + " Left outer join tc206 c on  a.SpcNo=c.SpcNo And b.TestCd=c.TestCd And b.SpcNo=c.SpcNo" + " WHERE\ta.RCVDT\t BETWEEN '" + startdate + "' AND  '" + enddate + "'" + " AND  (b.CANCELFG != '1' OR b.CANCELFG IS NULL)";
      string cmdText = (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(patResultFlg, "Y", false) != 0 ? str + " AND (C.rstval IS NULL)" : str + " AND (rtrim(C.rstval) != '')" + " AND A.stscd >= '2' and A.stscd <= '6' ") + " And (b.TESTCD IN (" + Mod통신공통.SampleList + "))" + " ORDER BY  A.SPCNO";
      sqlCommand.Connection = this.cn;
      sqlDataAdapter.SelectCommand = new SqlCommand(cmdText, this.cn);
      sqlDataAdapter.Fill(dataSet, "Lab_List");
      return dataSet;
    }

    public DataSet labResultList(string startdate, string enddate, string Spccd)
    {
      SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
      DataSet dataSet = new DataSet();
      SqlCommand sqlCommand = new SqlCommand();
      string cmdText = "SELECT  A.SPCNO" + ", APPDT" + ", A.PTID" + ", PTNM" + ", B.SEX" + ", C.BTHDT" + ", ROOM" + ", A.TESTCD" + ", A.HEADTESTCD" + ", B.SPCCD" + ", A.RSTVAL" + ", A.REFERCHK" + ", B.RCVDT" + ", B.RCVTM" + ", A.VFYDT" + ", A.VFYTM" + ", A.STSCD" + " FROM TC301 A, TC201 B, VA01 C" + " WHERE\tRCVDT\t BETWEEN '" + startdate + "' AND  '" + enddate + "'" + " AND (rtrim(A.rstval) != '' OR isnull(a.footseq, 0) > 0)" + "  AND  A.SPCNO = B.SPCNO" + " And (A.TESTCD IN (" + Mod통신공통.SampleList + "))" + " AND  (A.CANCELFG != '1' OR A.CANCELFG IS NULL)" + "  AND  A.PTID = C.PID" + "  AND  B.PTID = C.PID" + " ORDER BY  A.SPCNO";
      sqlCommand.Connection = this.cn;
      sqlDataAdapter.SelectCommand = new SqlCommand(cmdText, this.cn);
      sqlDataAdapter.Fill(dataSet, "Lab_List");
      return dataSet;
    }

    public void SaveResult(string YMD, string BarNum, string LabCode, string LabResult)
    {
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(BarNum), "", false) == 0)
        Mod통신공통.Writelog("BC3600", "바코드없음");
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(LabCode), "", false) == 0)
        Mod통신공통.Writelog("BC3600", " 처방코드없음");
      else if (Conversions.ToDouble(Strings.Trim(LabResult)) < 0.0)
      {
        Mod통신공통.Writelog("BC3600", "결과이상" + LabResult);
      }
      else
      {
        if (Strings.InStr(LabResult, "*") != 0 || Strings.InStr(LabResult, "NaN") != 0 || Strings.InStr(LabResult, "--") != 0 || Strings.InStr(LabResult, "UNKNOWN") != 0 || Strings.InStr(LabResult, "REJECT") != 0 || !Versioned.IsNumeric((object) LabResult))
          return;
        SqlCommand sqlCommand = new SqlCommand();
        try
        {
          sqlCommand.Connection = this.cn;
          string barNum = BarNum;
          string LabCode1 = LabCode;
          string transdate = DateTime.Now.ToString("yyyyMMdd");
          DateTime now = DateTime.Now;
          string transtm = now.ToString("HHmmss");
          string str;
          if (!this.IsValid(barNum, LabCode1, transdate, transtm))
          {
            string[] strArray = new string[14]
            {
              "INSERT INTO [TC206]" + " (equipcd, spcno, testcd, transdt, transtm, rstval)",
              " VALUES ('",
              Mod통신공통.MDeviceCode,
              "','",
              BarNum,
              "','",
              LabCode,
              "','",
              null,
              null,
              null,
              null,
              null,
              null
            };
            now = DateTime.Now;
            strArray[8] = now.ToString("yyyyMMdd");
            strArray[9] = "','";
            now = DateTime.Now;
            strArray[10] = now.ToString("HHmmss");
            strArray[11] = "', '";
            strArray[12] = LabResult;
            strArray[13] = "')";
            str = string.Concat(strArray);
            sqlCommand.CommandText = str;
          }
          sqlCommand.CommandText = str;
          Mod통신공통.Writelog("BC3600", "[ERROR] : " + str);
          sqlCommand.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          int num = (int) Interaction.MsgBox((object) ex.Message);
          ProjectData.ClearProjectError();
        }
      }
    }

    public void Dispose() => this.cn.Close();
  }
}
