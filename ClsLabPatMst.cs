// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ClsLabPatMst
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;

namespace CBC_BC3600_METRO_
{
  public class ClsLabPatMst : IDisposable
  {
    private string squery;
    private string iresult;
    private OleDbConnection cn;

    public ClsLabPatMst()
    {
      this.cn = new OleDbConnection(Global.Cnstring);
      this.cn.Open();
    }

    public bool IsValid(
      string Gubun,
      string chamID,
      string BarCode,
      string chartnum,
      string INDate,
      string LabCode)
    {
      return !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new OleDbCommand()
      {
        CommandText = ("Select count(*) FROM  [LabPatMst] where INTER_GUBUN = '" + Gubun + " ' and INTER_CHAM_ID = '" + chamID + "' AND INTER_BARCODE = '" + BarCode + "'  AND INTER_PID = '" + chartnum + "' AND CONVERT(varchar(30), INTER_DATE, 20) = '" + INDate + "'  AND INTER_LABCOD = '" + LabCode + "'"),
        Connection = this.cn
      }.ExecuteScalar(), (object) 0, false);
    }

    public bool IsValidLabCod(
      string ChamID,
      string OrdrDate,
      string BarCode,
      string LabCode,
      string LabSubCod)
    {
      return !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new OleDbCommand()
      {
        CommandText = ("Select count(*) FROM  [LabPatMst] where INTER_GUBUN = 'C ' AND INTER_CHAM_ID = '" + ChamID + " ' and INTER_ORDT  = '" + OrdrDate + "'   AND INTER_BARCODE = '" + BarCode + "'   AND INTER_LABCOD = '" + LabCode + "'  AND INTER_SUBCOD = '" + LabSubCod + "'"),
        Connection = this.cn
      }.ExecuteScalar(), (object) 0, false);
    }

    public DataSet labResultList(string startdate, string enddate)
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "SELECT FORMAT(INTER_DATE, 'yyyy/mm/dd') AS  INDATE" + ", INTER_DATE" + ", INTER_BARCODE" + ", INTER_ORDT" + ", INTER_SENDDATE" + ", INTER_STATE" + ", INTER_NO" + ", INTER_CHAM_ID" + ", INTER_PID" + ", INTER_PNAME" + ", INTER_PSEX" + ", INTER_PAGE" + ", INTER_LABNAM" + ", INTER_LABCOD" + ", INTER_SUBCOD" + ", INTER_LABRLT" + ", INTER_LOWHIGH" + ", INTER_INOUTTYPE" + ", INTER_Modify" + " FROM [LABPATMST] " + " WHERE  ( INTER_DATE BETWEEN  #" + startdate + "# AND  #" + enddate + "#)" + " AND INTER_GUBUN= 'C'" + " ORDER BY 1,  INTER_CHAM_ID,INTER_PID";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet, "Lab_List");
      return dataSet;
    }

    public string LoadEquipSeqNum(string Gubun, string orderdate, string chartnumber)
    {
      object objectValue = RuntimeHelpers.GetObjectValue(new OleDbCommand()
      {
        CommandText = ("SELECT INTER_CHAM_ID from [LabPatMst] where INTER_GUBUN ='" + Gubun + "' AND INTER_ORDT = '" + orderdate + "' AND INTER_PID = '" + chartnumber + "' "),
        Connection = this.cn
      }.ExecuteScalar());
      return objectValue != null ? Conversions.ToString(objectValue) : "";
    }

    public bool LoadCupSeqData(
      string Gubun,
      string orderdate,
      string chartnumber,
      ref MediRec LabData)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT INTER_CHAM_ID, INTER_NO" + " FROM [LabPatMst]" + " where INTER_GUBUN ='" + Gubun + "' AND INTER_ORDT = '" + orderdate + "' AND INTER_PID = '" + chartnumber + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (dataReader.Read())
      {
        LabData.CHAMID = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[0])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[0])));
        LabData.CupNo = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
        dataReader.Close();
        return true;
      }
      dataReader.Close();
      return false;
    }

    public void Save_LabPatMst(MediRec Labdata)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      if (this.IsValidLabCod(Labdata.CHAMID, Labdata.OdrDat, Labdata.BARCOD, Labdata.LabCod, Labdata.LabSeq))
      {
        string str = "UPDATE [LabPatMst] Set" + " INTER_STATE = '" + Labdata.STATE + "', INTER_PNAME ='" + Labdata.PatNam + "'" + ", INTER_PSEX ='" + Labdata.PatSex + "', INTER_PAGE ='" + Labdata.PatAge + "'" + ", INTER_LABNAM ='" + Labdata.LabNam + "'" + ", INTER_LABCOD ='" + Labdata.LabCod + "', INTER_SUBCOD = '" + Labdata.LabSeq + "', INTER_LABRLT ='" + Labdata.LabRLt + "'" + ", INTER_LOWHIGH ='" + Labdata.LabLowHigh + "', INTER_NO ='" + Labdata.CupNo + "'" + ", INTER_INOUTTYPE ='" + Labdata.Inout + "', INTER_MODIFY ='" + Labdata.Modify + "'" + ", INTER_PID ='" + Labdata.ChtNum + "', INTER_SENDDATE ='" + Labdata.SndDat + "'" + ", INTER_DATE = #" + Labdata.INDATE + "#" + " WHERE INTER_GUBUN ='C' and INTER_CHAM_ID  ='" + Labdata.CHAMID + "' and INTER_BARCODE ='" + Labdata.BARCOD + "' AND INTER_LABCOD = '" + Labdata.LabCod + "' AND INTER_ORDT =  '" + Labdata.OdrDat + "'";
        oleDbCommand.CommandText = str;
      }
      else
      {
        string str = "INSERT INTO [LabPatMst]" + "(INTER_DATE, INTER_GUBUN, INTER_STATE, INTER_CHAM_ID, INTER_BARCODE" + ", INTER_PID, INTER_PNAME, INTER_PSEX, INTER_PAGE, INTER_ORDT, INTER_SENDDATE" + ", INTER_LABNAM, INTER_LABCOD,  INTER_SUBCOD, INTER_LABRLT, INTER_LOWHIGH, INTER_NO" + ", INTER_INOUTTYPE, INTER_MODIFY, INTER_BIGO1)" + " VALUES (#" + Labdata.INDATE + "#,'C','" + Labdata.STATE + "','" + Labdata.CHAMID + "','" + Labdata.BARCOD + "'" + ",'" + Labdata.ChtNum + "','" + Labdata.PatNam + "', '" + Labdata.PatSex + "','" + Labdata.PatAge + "','" + Labdata.OdrDat + "','" + Labdata.SndDat + "'" + ",'" + Labdata.LabNam + "','" + Labdata.LabCod + "','" + Labdata.LabSeq + "', '" + Labdata.LabRLt + "','" + Labdata.LabLowHigh + "', '" + Labdata.CupNo + "'" + ",'" + Labdata.Inout + "','" + Labdata.Modify + "','" + Labdata.BIGO1 + "')";
        oleDbCommand.CommandText = str;
      }
      oleDbCommand.ExecuteNonQuery();
    }

    public void delete_PatMst(string seqNumber, string chartnum, string indate) => new OleDbCommand()
    {
      Connection = this.cn,
      CommandText = ("delete from [LabPatMst] WHERE INTER_GUBUN ='C' and INTER_CHAM_ID  ='" + seqNumber + "'  and INTER_PID  ='" + chartnum + "' AND INTER_DATE = #" + indate + "#")
    }.ExecuteNonQuery();

    public void Dispose() => this.cn.Close();
  }
}
