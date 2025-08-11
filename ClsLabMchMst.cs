// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ClsLabMchMst
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace CBC_BC3600_METRO_
{
  public class ClsLabMchMst : IDisposable
  {
    private OleDbConnection cn;

    public ClsLabMchMst()
    {
      this.cn = new OleDbConnection(Global.Cnstring);
      this.cn.Open();
    }

    public bool RdLabMchMst(string tMchCod, ref LabMchMstRec LabMchData)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT LabMchNam, LabMchShtNam, LabMchUidCod, LabMchDev, LabMchBps, LabMchPar, LabMchDat, LabMchSto, LabMchRmk" + " FROM [LabMchMst]" + "WHERE LabMchCod='" + tMchCod + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (!dataReader.Read())
        return false;
      LabMchData.MchNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[0])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[0])));
      LabMchData.MchShtNam = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
      LabMchData.MchUidCod = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[2])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[2])));
      LabMchData.MchDev = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[3])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[3])));
      LabMchData.MchBps = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[4])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[4])));
      LabMchData.MchPar = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[5])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[5])));
      LabMchData.MchDat = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[6])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[6])));
      LabMchData.MchSto = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[7])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[7])));
      LabMchData.MchRmk = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[8])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[8])));
      return true;
    }

    public bool Read_MchCod(string tMchNam, ref LabMchMstRec Rd)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      string str = "SELECT LabMchCod, LabMchRmk" + " FROM [LabMchMst]" + "WHERE LabMchNam='" + tMchNam + "'";
      oleDbCommand.CommandText = str;
      IDataReader dataReader = (IDataReader) oleDbCommand.ExecuteReader();
      if (!dataReader.Read())
        return false;
      Rd.MchCod = Conversions.ToString(dataReader[0]);
      Rd.MchRmk = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataReader[1])), (object) "", RuntimeHelpers.GetObjectValue(dataReader[1])));
      return true;
    }

    public void CboSearch(ComboBox C, string[] sMchCod, string[] sAcpCod)
    {
      IDataReader dataReader = (IDataReader) new OleDbCommand("Select LabMchCod,LabMchNam,LabMchShtNam FROM [LabMchMst]", this.cn).ExecuteReader();
      C.Items.Clear();
      int num = 0;
      C.Items.Add((object) "선택");
      int index = checked (num + 1);
      while (dataReader.Read())
      {
        sMchCod[index] = Conversions.ToString(dataReader[0]);
        C.Items.Add(RuntimeHelpers.GetObjectValue(dataReader[1]));
        sAcpCod[index] = Conversions.ToString(dataReader[2]);
        checked { ++index; }
      }
      dataReader.Close();
    }

    public DataSet CboMchNam()
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "SELECT LabMchCod, LabMchNam FROM [LabMchMst]";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet);
      return dataSet;
    }

    public void ChkLstMchNam(CheckedListBox c)
    {
      try
      {
        IDataReader dataReader = (IDataReader) new OleDbCommand("SELECT LabMchCod,LabMchNam FROM [LabMchMst]", this.cn).ExecuteReader();
        c.Items.Clear();
        while (dataReader.Read())
          c.Items.Add(RuntimeHelpers.GetObjectValue(dataReader[0]), CheckState.Checked);
        dataReader.Close();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        ProjectData.ClearProjectError();
      }
    }

    public bool IsValid(string sMchCod) => !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(new OleDbCommand()
    {
      CommandText = ("Select count(*) FROM [LabMchMst] WHERE LabMchCod= '" + sMchCod + "'"),
      Connection = this.cn
    }.ExecuteScalar(), (object) 0, false);

    public void CboLabMch(ComboBox C)
    {
      IDataReader dataReader = (IDataReader) new OleDbCommand("Select LabMchCod, LabMchNam FROM [LabMchMst]", this.cn).ExecuteReader();
      C.Items.Clear();
      while (dataReader.Read())
        C.Items.Add(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataReader[0], (object) "_"), dataReader[1]));
      dataReader.Close();
    }

    public DataSet Road_MchMst()
    {
      OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
      DataSet dataSet = new DataSet();
      OleDbCommand oleDbCommand = new OleDbCommand();
      string cmdText = "Select LabMchCod, LabMchNam, LabMchShtNam, LabMchUidCod, LabMchDev" + ", LabMchBps, LabMchPar, LabMchDat, LabMchSto, LabMchRmk" + " FROM [LabMchMst]";
      oleDbCommand.Connection = this.cn;
      oleDbDataAdapter.SelectCommand = new OleDbCommand(cmdText, this.cn);
      oleDbDataAdapter.Fill(dataSet, "LabMchMst");
      return dataSet;
    }

    public void Save_LabMchMst(LabMchMstRec MchData)
    {
      OleDbCommand oleDbCommand = new OleDbCommand();
      oleDbCommand.Connection = this.cn;
      if (this.IsValid(MchData.MchCod))
      {
        string str = "UPDATE LabMchMst Set" + " LabMchNam = '" + MchData.MchNam + "', LabMchShtNam ='" + MchData.MchShtNam + "', LabMchUidCod ='" + MchData.MchUidCod + "', LabMchDev ='" + MchData.MchDev + "', LabMchBps ='" + MchData.MchBps + "'" + ", LabMchPar = '" + MchData.MchPar + "', LabMchDat ='" + MchData.MchDat + "', LabMchSto ='" + MchData.MchSto + "', LabMchRmk ='" + MchData.MchRmk + "'" + " where (LabMchCod = '" + MchData.MchCod + "')";
        oleDbCommand.CommandText = str;
      }
      else
      {
        string str = "INSERT INTO [LabMchMst]" + "(LabMchCod, LabMchNam, LabMchShtNam, LabMchUidCod, LabMchDev" + ", LabMchBps, LabMchPar, LabMchDat, LabMchSto, LabMchRmk)" + "VALUES ('" + MchData.MchCod + "','" + MchData.MchNam + "','" + MchData.MchShtNam + "','" + MchData.MchUidCod + "','" + MchData.MchDev + "'" + ",'" + MchData.MchBps + "','" + MchData.MchPar + "','" + MchData.MchDat + "','" + MchData.MchSto + "'" + ",'" + MchData.MchRmk + "')";
        oleDbCommand.CommandText = str;
      }
      oleDbCommand.ExecuteNonQuery();
    }

    public void del_LabMchMst(string sMchCod) => new OleDbCommand()
    {
      Connection = this.cn,
      CommandText = ("delete FROM [LabMchMst] WHERE LabMchCod= '" + sMchCod + "'")
    }.ExecuteNonQuery();

    public void Dispose() => this.cn.Close();
  }
}
