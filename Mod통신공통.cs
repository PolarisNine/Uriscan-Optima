// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.Mod통신공통
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Data;
using System.Globalization;
using System.IO;

namespace CBC_BC3600_METRO_
{
  [StandardModule]
  internal sealed class Mod통신공통
  {
    public const char FR1 = '\u0001';
    public const char STX = '\u0002';
    public const char ETX = '\u0003';
    public const char EOT = '\u0004';
    public const char ENQ = '\u0005';
    public const char ACK = '\u0006';
    public const char BEL = '\a';
    public const char BS = '\b';
    public const char HT = '\t';
    public const char LF = '\n';
    public const char VT = '\v';
    public const char FF = '\f';
    public const char CR = '\r';
    public const char SO = '\u000E';
    public const char SI = '\u000F';
    public const char DEL = '\u0010';
    public const char NAK = '\u0015';
    public const char ETB = '\u0017';
    public const char CAN = '\u0018';
    public const char EM = '\u0019';
    public const char sSUB = '\u001A';
    public const char ESC = '\u001B';
    public const char FS = '\u001C';
    public const char GS = '\u001D';
    public const char RS = '\u001E';
    public const char US = '\u001F';
    public const char 느낌표 = '!';
    public const char 언더바 = '_';
    public const char SB = '\v';
    public const char EB = '\u001C';
    public static DataTable LabMstdt = new DataTable();
    public static string hospitalName;
    public static string hospitalCode;
    public static string ubcareInPath;
    public static string ubcareOutPath;
    public static string myCompanyName;
    public static string myCompanyphone;
    public static string backupLogPath;
    public static string kdbPlace;
    public const string Chemi = "생화학";
    public const string Blood = "혈액학";
    public static int tmrPatListInterval;
    public static string 접수장소;
    public static string MydbPlace;
    public static string 결과상태;
    public static string NeodbPlace;
    public static string gridwidth;
    public static string userName;
    public static string userID;
    public static string Delaytime;
    public static string ServerIP;
    public static string ServerPort;
    public static string DeviceIP;
    public static string DevicePort;
    public static string 대기자옵션;
    public const string DeviceCode = "C";
    public static string MDeviceCode = "C";
    public const string DeviceName = "BC3600";
    public static string SeqNumber;
    public static string excelpath = "";
    public static string AutoSave;
    public static string SampleList;
    public static string ConnectType;
    public static string PortInterval;

    public static void getEquipInfo()
    {
      ClsWin32API clsWin32Api = new ClsWin32API();
      clsWin32Api.AppName = "METRO";
      clsWin32Api.FileName = "D:\\DONGHUIT\\OCS.INI";
      Mod통신공통.tmrPatListInterval = Conversions.ToInteger(clsWin32Api.GetProfileString("PatListInterval", Conversions.ToString(0)));
      if (Mod통신공통.tmrPatListInterval == 0)
      {
        Mod통신공통.tmrPatListInterval = Conversions.ToInteger("60000");
        clsWin32Api.SetProfileString("PatListInterval", Conversions.ToString(Mod통신공통.tmrPatListInterval));
      }
      Mod통신공통.ServerIP = clsWin32Api.GetProfileString("SERVERIP", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.ServerIP, "", false) == 0)
      {
        Mod통신공통.ServerIP = "127.0.0.1";
        clsWin32Api.SetProfileString("SERVERIP", Mod통신공통.ServerIP);
      }
      Mod통신공통.ServerPort = clsWin32Api.GetProfileString("SERVERPORT", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.ServerPort, "", false) == 0)
      {
        Mod통신공통.ServerPort = "5150";
        clsWin32Api.SetProfileString("SERVERPORT", Mod통신공통.ServerPort);
      }
      Mod통신공통.DeviceIP = clsWin32Api.GetProfileString("TCPIP", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.DeviceIP, "", false) == 0)
      {
        Mod통신공통.DeviceIP = "127.0.0.1";
        clsWin32Api.SetProfileString("TCPIP", Mod통신공통.DeviceIP);
      }
      Mod통신공통.DevicePort = clsWin32Api.GetProfileString("PORT", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.DevicePort, "", false) == 0)
      {
        Mod통신공통.DevicePort = "5150";
        clsWin32Api.SetProfileString("PORT", Mod통신공통.DevicePort);
      }
      Mod통신공통.MDeviceCode = clsWin32Api.GetProfileString("장비코드", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.MDeviceCode, "", false) == 0)
      {
        Mod통신공통.MDeviceCode = "B01";
        clsWin32Api.SetProfileString("장비코드", Mod통신공통.MDeviceCode);
      }
      Mod통신공통.hospitalName = clsWin32Api.GetProfileString("HspNam", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.hospitalName, "", false) == 0)
      {
        Mod통신공통.hospitalName = "DongHu  Hospital";
        clsWin32Api.SetProfileString("HspNam", Mod통신공통.hospitalName);
      }
      Mod통신공통.hospitalCode = clsWin32Api.GetProfileString("HspCod", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.hospitalCode, "", false) == 0)
      {
        Mod통신공통.hospitalCode = "1";
        clsWin32Api.SetProfileString("HspCod", Mod통신공통.hospitalCode);
      }
      Mod통신공통.myCompanyName = clsWin32Api.GetProfileString("ComNam", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.myCompanyName, "", false) == 0)
      {
        Mod통신공통.myCompanyName = "동후IT";
        clsWin32Api.SetProfileString("ComNam", Mod통신공통.myCompanyName);
      }
      Mod통신공통.myCompanyphone = clsWin32Api.GetProfileString("Phone", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.myCompanyphone, "", false) == 0)
      {
        Mod통신공통.myCompanyphone = "010-2285-0708";
        clsWin32Api.SetProfileString("Phone", Mod통신공통.myCompanyName);
      }
      Mod통신공통.kdbPlace = clsWin32Api.GetProfileString("METRODB경로", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.kdbPlace, "", false) == 0)
      {
        Mod통신공통.kdbPlace = "server=192.168.1.206;database='MEDIPLUS';uid=interface_base;pwd=int_!jj1m";
        clsWin32Api.SetProfileString("METRODB경로", Mod통신공통.kdbPlace);
      }
      Mod통신공통.backupLogPath = clsWin32Api.GetProfileString("백업경로", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.backupLogPath, "", false) == 0)
      {
        Mod통신공통.backupLogPath = "C:\\DONGHUIT\\BACKUP\\";
        clsWin32Api.SetProfileString("백업경로", Mod통신공통.backupLogPath);
      }
      Mod통신공통.접수장소 = clsWin32Api.GetProfileString("접수장소", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.접수장소, "", false) == 0)
      {
        Mod통신공통.접수장소 = "56";
        clsWin32Api.SetProfileString("접수장소", Mod통신공통.접수장소);
      }
      Mod통신공통.결과상태 = clsWin32Api.GetProfileString("결과상태", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.결과상태, "", false) == 0)
      {
        Mod통신공통.결과상태 = "2";
        clsWin32Api.SetProfileString("결과상태", Mod통신공통.결과상태);
      }
      Mod통신공통.MydbPlace = clsWin32Api.GetProfileString("MyDB경로", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.MydbPlace, "", false) == 0)
      {
        Mod통신공통.MydbPlace = "server=OCS;database='DonghuIT';uid=sa;pwd=!ddsoft@";
        clsWin32Api.SetProfileString("MyDB경로", Mod통신공통.MydbPlace);
      }
      Mod통신공통.Delaytime = clsWin32Api.GetProfileString("Delaytime", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.Delaytime, "", false) == 0)
      {
        Mod통신공통.Delaytime = "100";
        clsWin32Api.SetProfileString("Delaytime", Mod통신공통.Delaytime);
      }
      Mod통신공통.gridwidth = clsWin32Api.GetProfileString("칼럼넓이BC3600", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.gridwidth, "", false) == 0)
      {
        Mod통신공통.gridwidth = "40";
        clsWin32Api.SetProfileString("칼럼넓이BC3600", Mod통신공통.gridwidth);
      }
      Mod통신공통.userName = Strings.Trim(clsWin32Api.GetProfileString("USERNAME", ""));
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.userName, "", false) == 0)
      {
        Mod통신공통.userName = "LAB";
        clsWin32Api.SetProfileString("USERNAME", Mod통신공통.userName);
      }
      Mod통신공통.userID = Strings.Trim(clsWin32Api.GetProfileString("USERID", ""));
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.userID, "", false) == 0)
      {
        Mod통신공통.userID = "LAB";
        clsWin32Api.SetProfileString("USERID", Mod통신공통.userID);
      }
      Mod통신공통.대기자옵션 = clsWin32Api.GetProfileString("대기자옵션", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "", false) == 0)
      {
        Mod통신공통.대기자옵션 = "N";
        clsWin32Api.SetProfileString("대기자옵션", Mod통신공통.대기자옵션);
      }
      Mod통신공통.excelpath = clsWin32Api.GetProfileString("BC3600EXCELPATH", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.excelpath, "", false) == 0)
      {
        Mod통신공통.excelpath = "C:\\장비인터페이스결과\\BC3600[BC3600]";
        clsWin32Api.SetProfileString("BC3600EXCELPATH", Mod통신공통.excelpath);
      }
      Mod통신공통.ConnectType = Strings.Trim(clsWin32Api.GetProfileString("BC3600통신방식", ""));
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.ConnectType, "", false) == 0)
      {
        Mod통신공통.ConnectType = "SERIAL";
        clsWin32Api.SetProfileString("BC3600통신방식", Mod통신공통.ConnectType);
      }
      Mod통신공통.PortInterval = clsWin32Api.GetProfileString("PortInterval", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.PortInterval, "", false) == 0)
      {
        Mod통신공통.PortInterval = "100";
        clsWin32Api.SetProfileString("PortInterval", Mod통신공통.PortInterval);
      }
      Mod통신공통.AutoSave = clsWin32Api.GetProfileString("autosaveBC3600", "");
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.AutoSave, "", false) == 0)
      {
        Mod통신공통.AutoSave = "Y";
        clsWin32Api.SetProfileString("autosaveBC3600", Mod통신공통.AutoSave);
      }
      Mod통신공통.SeqNumber = Strings.Trim(clsWin32Api.GetProfileString("sampleNumber", ""));
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.SeqNumber, "", false) == 0)
      {
        clsWin32Api.SetProfileString("sampleNumber", Mod통신공통.SeqNumber);
      }
      else
      {
        DateTime dateTime = DateAndTime.Now;
        dateTime = dateTime.Date;
        string Right = dateTime.ToString("yyyyMMdd");
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.SeqNumber.ToString().Substring(0, 8), Right, false) != 0)
        {
          Mod통신공통.SeqNumber = Right + "001";
          clsWin32Api.SetProfileString("sampleNumber", Mod통신공통.SeqNumber);
        }
      }
    }

    public static void Writelog(string Equip, string sMsg)
    {
      StreamWriter streamWriter = new StreamWriter(Mod통신공통.backupLogPath + Equip + "_" + Strings.Format((object) DateAndTime.Now, "yyyyMMdd") + ".lOG", true);
      streamWriter.WriteLine(Conversions.ToString(DateTime.Now) + " : " + sMsg);
      streamWriter.Close();
    }

    public static string ChgRlt(string tmpitem, string SRlt)
    {
      NumberFormatInfo numberFormat = new CultureInfo("en-US").NumberFormat;
      string str;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SRlt, "", false) != 0 & Versioned.IsNumeric((object) tmpitem))
      {
        numberFormat.NumberDecimalDigits = Conversions.ToInteger(tmpitem);
        str = string.Format(Conversions.ToDecimal(SRlt).ToString("N", (IFormatProvider) numberFormat)).Replace(",", "");
      }
      else
        str = SRlt;
      return str;
    }

    public static string setChkSum(string strSource, int intMaxLen = 2)
    {
      long num = (long) Strings.Len(strSource);
      long Start = 1;
      long Number;
      while (Start <= num)
      {
        checked { Number += (long) Strings.Asc(Strings.Mid(strSource, (int) Start, 1)); }
        checked { ++Start; }
      }
      if (intMaxLen == 0)
        intMaxLen = 2;
      return Strings.Right("0" + Conversion.Hex(Number), intMaxLen);
    }

    public static string Get_CHKSUM(string A)
    {
      string str = A;
      long num1 = 0;
      long length = (long) str.Length;
      long Start = 1;
      while (Start <= length)
      {
        long num2 = (long) Strings.Asc(Strings.Mid(str, checked ((int) Start), 1));
        checked { num1 += num2; }
        checked { ++Start; }
      }
      Mod통신공통.Writelog("BC3600", "SUM : " + Conversions.ToString(num1));
      return Conversion.Hex(num1 % 256L);
    }

    public struct LabResRec
    {
      public string m_resultDate;
      public string m_resultTime;
      public string m_Identification;
      public string sident;
      public string m_SequenceNumber;
      public string m_Position;
      public string sPatNam;
      public string sChtNum;
      public string BarCod;
      public string[] m_EquipLabCode;
      public string[] m_EquipResult;
      public string[] m_EquipOpinion;
    }

    public struct RecordRec
    {
      public Mod통신공통.HeaderRec Header;
      public Mod통신공통.PatientRec Patient;
      public Mod통신공통.PidRec Pid;
      public Mod통신공통.ObrRec Obr;
      public Mod통신공통.QrdRec Qrd;
      public Mod통신공통.OrcRec Orc;
      public Mod통신공통.QrfRec Qrf;
      public Mod통신공통.ObxRec Obx;
    }

    public struct HeaderRec
    {
      public string HeadTyp;
      public string HeadDel;
      public string HeadDmn;
      public string HeadSID;
      public string HeadRev;
      public string HeadPro;
      public string HeadVer;
      public string HeadDtm;
      public string HeadKind;
    }

    public struct PatientRec
    {
      public string PatTypNam;
      public string PatSeqNum;
      public string PatPraSng;
      public string PatBarCod;
      public string PatPatNam;
      public string PatBidDte;
      public string PatSexNam;
      public string PatPhyId;
      public string PatLocNam;
    }

    public struct OrcRec
    {
      public string OrcTyp;
      public string OrcPropty;
      public string OrcResBcd;
      public string OrcAnyBcd;
      public string OrcIP;
    }

    public struct QrdRec
    {
      public string QrdTyp;
      public string QrdDtm;
      public string QrdForCod;
      public string QrdProty;
      public string QrdSamID;
      public string QrdResTyp;
      public string QrdResDtm;
      public string QrdQunLmt;
      public string QrdBarCod;
      public string QrdWhtSub;
      public string QrdDepCod;
      public string QrdResQul;
      public string QrdRltLvl;
    }

    public struct QrfRec
    {
      public string QrfTyp;
      public string QrfDtm;
      public string QrfStrDtm;
      public string QrfEndDtm;
      public string QrfUsrQul;
      public string QrfOthQry;
      public string QrfQulDtm;
      public string QrfStuQul;
      public string QrfSelDtm;
      public string QrfQntQul;
    }

    public struct PidRec
    {
      public string PidTyp;
      public string PidQryTyp;
      public string PidPidId;
      public string PidLst;
      public string PidBedNo;
      public string PidPatNam;
      public string PidPatMom;
      public string PidDtmBth;
      public string PidSex;
      public string PidBlood;
      public string PidRace;
      public string PidPatAdr;
      public string PidPosCod;
      public string PidHomPhn;
      public string PidBusPhn;
      public string PidLangug;
      public string PidMartal;
      public string PidRelgon;
      public string PidPatAct;
      public string PidSsnNum;
      public string PidDrvNum;
      public string PidMother;
      public string PidEthGrp;
      public string PidBthPlc;
      public string PidmulBth;
      public string PidStuQul;
      public string PidCommnt;
      public string PidMilty;
      public string PidNation;
      public string PidDthDtm;
      public string PidDthRev;
    }

    public struct ObrRec
    {
      public string ObrTyp;
      public string ObrObrID;
      public string ObrSamNum;
      public string ObrBarCod;
      public string ObrSvcID;
      public string ObrPrity;
      public string ObrResDtm;
      public string ObrObsDtm;
      public string ObrEndDtm;
      public string ObrColVol;
      public string ObrColRev;
      public string ObrSpmCod;
      public string ObrDngCod;
      public string ObrClnDig;
      public string ObrSpmDtm;
      public string ObrSpmSoc;
      public string ObrOrdSnd;
      public string ObrCalNum;
      public string ObrPlcFld;
      public string ObrBlood;
      public string ObrDoctor;
      public string ObrDepArt;
      public string ObrRltDtm;
      public string ObrChgRev;
      public string ObrDigNos;
      public string ObrRltStu;
      public string ObrRatRlt;
      public string ObrQntDtm;
      public string ObrRltCpy;
      public string ObrPrtOdr;
      public string ObrTrsMod;
      public string ObrResSty;
      public string ObrPrlRlt;
      public string ObrAstRlt;
      public string ObrTchRev;
      public string ObrTrsRes;
      public string ObrSchDtm;
      public string ObrNumSam;
      public string ObrTrsLog;
      public string ObrTrsAry;
      public string ObrTrsRev;
      public string ObrEctReq;
      public string ObrPnlPat;
      public string ObrNamPlc;
      public string ObrAdrPlc;
      public string ObrPhnNum;
      public string ObrPlcAdr;
    }

    public struct ObxRec
    {
      public string ObxTyp;
      public string ObxId;
      public string ObxValTyp;
      public string[] ObxSamID;
      public string ObxSamNam;
      public string[] ObxSamRlt;
      public string ObxSamUnt;
      public string ObxRltReg;
      public string[] ObxRltFlg;
      public string ObxRevPro;
      public string ObxResAbl;
      public string ObxObsRlt;
      public string ObxLstObs;
      public string ObxDfnAcc;
      public string ObxTstDtm;
      public string ObxProID;
      public string ObxUsrNam;
      public string ObxObsMth;
    }
  }
}
