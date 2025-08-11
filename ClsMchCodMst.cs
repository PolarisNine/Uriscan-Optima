// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ClsMchCodMst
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
  public class ClsMchCodMst : IDisposable
  {
    private OleDbConnection cn;

    public ClsMchCodMst()
    {
      this.cn = new OleDbConnection(Global.Cnstring);
      this.cn.Open();
    }

    public bool IsValid(string sMchCod, string tLabCod, string tLabSub) => !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new OleDbCommand()
    {
      CommandText = ("Select count(*) FROM [MchCodMst] WHERE MchCod ='" + sMchCod + "'  and MchLabCod ='" + tLabCod + "'  And MchLabGUP ='" + tLabSub + "'"),
      Connection = this.cn
    }.ExecuteScalar(), (object) 0, false);

    public bool RdMchCodMst(string tMchCod, string tTstCod, ref MchCodMstRec Rd)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT MchCod, MchTstCod, MchLabCod, MchPos, MchLabGup, MchLabNam, MchLabPlc,MchLabLow, MchLabHigh,MchLabFLow, MchLabFHigh" + " FROM [MchCodMst]" + " WHERE MchCod='" + tMchCod + "' and MchTstCod='" + tTstCod + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (!dataReader.Read())
        return false;
      Rd.MchCod = Conversions.ToString(dataReader[0]);
      Rd.TstCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
      Rd.LabCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[2])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[2])));
      Rd.MchPos = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[3])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[3])));
      Rd.LabGup = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[4])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[4])));
      Rd.LabNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[5])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[5])));
      Rd.LabPlc = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[6])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[6])));
      Rd.MchLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[7])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[7])));
      Rd.MchHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[8])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[8])));
      Rd.MchFLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[9])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[9])));
      Rd.MchFHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[10])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[10])));
      return true;
    }

    public bool MchCodMst(string MchCod, string TstCod, string LabNam, ref MchCodMstRec Mchdata)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT MchCod, MchTstCod, MchLabCod, MchPos, MchLabGup, MchLabNam, MchLabPlc, MchLabLow, MchLabHigh, MchLabFLow, MchLabFHigh" + " FROM [MchCodMst]" + " WHERE MchCod='" + MchCod + "' and MchTstCod='" + TstCod + "' and MchLabNam ='" + LabNam + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (!dataReader.Read())
        return false;
      Mchdata.MchCod = Conversions.ToString(dataReader[0]);
      Mchdata.TstCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
      Mchdata.LabCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[2])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[2])));
      Mchdata.MchPos = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[3])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[3])));
      Mchdata.LabGup = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[4])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[4])));
      Mchdata.LabNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[5])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[5])));
      Mchdata.LabPlc = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[6])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[6])));
      Mchdata.MchLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[7])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[7])));
      Mchdata.MchHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[8])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[8])));
      Mchdata.MchFLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[9])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[9])));
      Mchdata.MchFHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[10])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[10])));
      return true;
    }

    public bool Rd_CodMchMst(string tMchCod, string tLabCod, ref MchCodMstRec MchData)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT MchCod, MchTstCod, MchLabCod, MchPos, MchLabNam, MchLabPlc, MchLabUnt,MchLabLow, MchLabHigh,MchLabFLow, MchLabFHigh" + " FROM [MchCodMst]" + " WHERE MchCod='" + tMchCod + "' and MchLabCod='" + tLabCod + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (!dataReader.Read())
        return false;
      MchData.MchCod = Conversions.ToString(dataReader[0]);
      MchData.TstCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
      MchData.LabCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[2])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[2])));
      MchData.MchPos = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[3])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[3])));
      MchData.LabNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[4])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[4])));
      MchData.LabPlc = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[5])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[5])));
      MchData.LabUnt = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[6])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[6])));
      MchData.MchLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[7])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[7])));
      MchData.MchHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[8])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[8])));
      MchData.MchFLow = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[9])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[9])));
      MchData.MchFHgh = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[10])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[10])));
      return true;
    }

    public string RoadLabCodeList()
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str1 = "SELECT MchLabCod" + " FROM [MchCodMst]" + " WHERE MchCod='C'";
      oleDbCommand.CommandText = str1;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      string Left = "";
      while (dataReader.Read())
        Left = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "", false) == 0 ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) "'", dataReader[0]), (object) "'")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) (Left + ", '"), dataReader[0]), (object) "'"));
      string str2 = Left;
      dataReader.Close();
      return str2;
    }

    public string mchEquipLabCode(string EquipCode, string LabCodeName)
    {
      object objectValue = RuntimeHelpers.GetObjectValue(new OleDbCommand()
      {
        CommandText = ("SELECT DISTINCT MCHTSTCOD from [MchCodMst] where MchCod='" + EquipCode + "' and MchLabNam = '" + LabCodeName + "'"),
        Connection = this.cn
      }.ExecuteScalar());
      return !((object) objectValue.GetType() == (object) typeof (DBNull) | Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objectValue.ToString(), "", false) == 0) ? Conversions.ToString(objectValue) : "";
    }

    public string ResultPosition(string EquipCode, string LabCode)
    {
      object objectValue = RuntimeHelpers.GetObjectValue(new OleDbCommand()
      {
        CommandText = ("SELECT DISTINCT MCHLABPLC from [MchCodMst] where MchCod='" + EquipCode + "' and MchTstCod = '" + LabCode + "'"),
        Connection = this.cn
      }.ExecuteScalar());
      return !((object) objectValue.GetType() == (object) typeof (DBNull) | Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objectValue.ToString(), "", false) == 0) ? Conversions.ToString(objectValue) : "";
    }

    public string tUnit(object tmpitem)
    {
      object objectValue = RuntimeHelpers.GetObjectValue(new OleDbCommand()
      {
        CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) "select MchLabUnt from MchCodMst where MchLabCod = '", tmpitem), (object) "'")),
        Connection = this.cn
      }.ExecuteScalar());
      return !((object) objectValue.GetType() == (object) typeof (DBNull) | Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objectValue.ToString(), "", false) == 0) ? Conversions.ToString(objectValue) : "";
    }

    public string read_TMLST(string MchCod)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str1 = "SELECT MchLabCod" + " FROM [MchCodMst]" + " WHERE MchCod='" + MchCod + "'";
      oleDbCommand.CommandText = str1;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      string Left = "";
      while (dataReader.Read())
        Left = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "", false) == 0 ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) "'", dataReader[0]), (object) "'")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) (Left + ", '"), dataReader[0]), (object) "'"));
      string str2 = Left;
      dataReader.Close();
      return str2;
    }

    public string ReadDtlLabLst(string MchCod, string LabCodNam)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str1 = "SELECT MchLabCod" + " FROM [MchCodMst]" + " WHERE MchCod='" + MchCod + "' AND  MchLabNam= '" + LabCodNam + "'";
      oleDbCommand.CommandText = str1;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      string Left = "";
      while (dataReader.Read())
        Left = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "", false) == 0 ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) "검사ID = '", dataReader[0]), (object) "'")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject((object) (Left + " or 검사ID = '"), dataReader[0]), (object) "'"));
      string str2 = Left;
      dataReader.Close();
      return str2;
    }

    public DataSet Load_MchCodMst(string tMchCod)
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "SELECT MchCod, MchTstCod, MchLabCod, MchPos, MchLabNam, MchLabPlc, MchLabUnt, MchLabGup, MchLabLow, MchLabHigh, MchLabFLow, MchLabFHigh" + " FROM [MchCodMst]" + " WHERE MchCod='" + tMchCod + "'" + " ORDER BY MchPos";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet, "Mch");
      return dataSet;
    }

    public DataSet MchCodLst(string tmchCod)
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "select distinct MchPos, MchTstCod, MchLabNam from [MchCodMst]" + " where MchCod= '" + tmchCod + "'" + " order by MchPos";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet, "MchCodLSt");
      return dataSet;
    }

    public DataSet roadLabMst(string tmchCod)
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "select MchCod, MchLabCod, MchTstCod, MchLabNam, MchLabGup, MchPos, MchLabPlc, MchLabLow, MchLabHigh , MchLabFLow, MchLabFHigh from [MchCodMst]" + " where MchCod= '" + tmchCod + "'" + " order by MchPos";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet, "장비매칭테이블");
      return dataSet;
    }

    public void Save_MchCodMst(MchCodMstRec Mchdata)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      if (this.IsValid(Mchdata.MchCod, Mchdata.LabCod, Mchdata.LabGup))
      {
        string str = "UPDATE [MchCodMst] Set " + "MchTstCod ='" + Mchdata.TstCod + "', MchPos ='" + Mchdata.MchPos + "'" + ", MchLabNam ='" + Mchdata.LabNam + "', MchLabPlc ='" + Mchdata.LabPlc + "'" + ", MchLabUnt ='" + Mchdata.LabUnt + "', MchLabGup ='" + Mchdata.LabGup + "'" + ", MchLabLow ='" + Mchdata.MchLow + "', MchLabHigh ='" + Mchdata.MchHgh + "'" + ", MchLabFLow ='" + Mchdata.MchFLow + "', MchLabFHigh ='" + Mchdata.MchFHgh + "'" + " WHERE MchCod='" + Mchdata.MchCod + "' and MchLabCod ='" + Mchdata.LabCod + "' and MchLabGUP ='" + Mchdata.LabGup + "'";
        oleDbCommand.CommandText = str;
      }
      else
      {
        string str = "INSERT INTO [MchCodMst]" + "(Mchcod, MchTstCod, MchLabCod, MchPos, MchLabNam, MchLabPlc, MchLabUnt, MchLabGup, MchLabLow, MchLabHigh, MchLabFLow, MchLabFHigh)" + " VALUES ('" + Mchdata.MchCod + "','" + Mchdata.TstCod + "','" + Mchdata.LabCod + "','" + Mchdata.MchPos + "'" + ", '" + Mchdata.LabNam + "','" + Mchdata.LabPlc + "','" + Mchdata.LabUnt + "','" + Mchdata.LabGup + "','" + Mchdata.MchLow + "','" + Mchdata.MchHgh + "'" + ",'" + Mchdata.MchFLow + "','" + Mchdata.MchFHgh + "')";
        oleDbCommand.CommandText = str;
      }
      oleDbCommand.ExecuteNonQuery();
    }

    public void delete_MchCodMst(string sMchCod, string sLabCod, string sLabGup) => new OleDbCommand()
    {
      Connection = this.cn,
      CommandText = ("delete from [MchCodMst] WHERE  MchCod ='" + sMchCod + "'  and MchLabCod ='" + sLabCod + "' AND  MchLabGup ='" + sLabGup + "'")
    }.ExecuteNonQuery();

    public void Dispose() => this.cn.Close();
  }
}
