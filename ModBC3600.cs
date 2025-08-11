// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ModBC3600
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace CBC_BC3600_METRO_
{
  [StandardModule]
  internal sealed class ModBC3600
  {
    public static void Bc3600(string Buf, ref Mod통신공통.RecordRec Bs220ResultData)
    {
      if (Operators.CompareString(Buf, "", false) == 0)
        return;
      ModBC3600.Bs220ResultParse(Buf, ref Bs220ResultData);
    }

    public static void Bs220HeaderRecordParse(
      string StxEtxBuf,
      ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Header.HeadTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Header.HeadDel = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Header.HeadDtm = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Header.HeadPro = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Header.HeadSID = Modcommon.piece(StxEtxBuf, "|", 10);
      Bs220ResultData.Header.HeadRev = Modcommon.piece(StxEtxBuf, "|", 11);
      Bs220ResultData.Header.HeadVer = Modcommon.piece(StxEtxBuf, "|", 12);
    }

    public static void Bs220QrdRecordParse(string StxEtxBuf, ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Qrd.QrdTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Qrd.QrdDtm = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Qrd.QrdForCod = Modcommon.piece(StxEtxBuf, "|", 3);
      Bs220ResultData.Qrd.QrdProty = Modcommon.piece(StxEtxBuf, "|", 4);
      Bs220ResultData.Qrd.QrdSamID = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Qrd.QrdResTyp = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Qrd.QrdResDtm = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Qrd.QrdQunLmt = Modcommon.piece(StxEtxBuf, "|", 8);
      Bs220ResultData.Qrd.QrdBarCod = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Qrd.QrdWhtSub = Modcommon.piece(StxEtxBuf, "|", 10);
      Bs220ResultData.Qrd.QrdDepCod = Modcommon.piece(StxEtxBuf, "|", 11);
      Bs220ResultData.Qrd.QrdResQul = Modcommon.piece(StxEtxBuf, "|", 12);
      Bs220ResultData.Qrd.QrdRltLvl = Modcommon.piece(StxEtxBuf, "|", 13);
    }

    public static void Bs220QrfRecordParse(string StxEtxBuf, ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Qrf.QrfTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Qrf.QrfDtm = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Qrf.QrfStrDtm = Modcommon.piece(StxEtxBuf, "|", 3);
      Bs220ResultData.Qrf.QrfEndDtm = Modcommon.piece(StxEtxBuf, "|", 4);
      Bs220ResultData.Qrf.QrfUsrQul = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Qrf.QrfOthQry = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Qrf.QrfQulDtm = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Qrf.QrfStuQul = Modcommon.piece(StxEtxBuf, "|", 8);
      Bs220ResultData.Qrf.QrfSelDtm = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Qrf.QrfQntQul = Modcommon.piece(StxEtxBuf, "|", 10);
    }

    public static void Bs220PidRecordParse(string StxEtxBuf, ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Pid.PidTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Pid.PidQryTyp = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Pid.PidPidId = Modcommon.piece(StxEtxBuf, "|", 3);
      Bs220ResultData.Pid.PidLst = Modcommon.piece(StxEtxBuf, "|", 4);
      Bs220ResultData.Pid.PidBedNo = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Pid.PidPatNam = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Pid.PidPatMom = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Pid.PidDtmBth = Modcommon.piece(StxEtxBuf, "|", 8);
      Bs220ResultData.Pid.PidSex = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Pid.PidBlood = Modcommon.piece(StxEtxBuf, "|", 10);
      Bs220ResultData.Pid.PidRace = Modcommon.piece(StxEtxBuf, "|", 11);
      Bs220ResultData.Pid.PidPatAdr = Modcommon.piece(StxEtxBuf, "|", 12);
      Bs220ResultData.Pid.PidPosCod = Modcommon.piece(StxEtxBuf, "|", 13);
      Bs220ResultData.Pid.PidHomPhn = Modcommon.piece(StxEtxBuf, "|", 14);
      Bs220ResultData.Pid.PidBusPhn = Modcommon.piece(StxEtxBuf, "|", 15);
      Bs220ResultData.Pid.PidLangug = Modcommon.piece(StxEtxBuf, "|", 16);
      Bs220ResultData.Pid.PidMartal = Modcommon.piece(StxEtxBuf, "|", 17);
      Bs220ResultData.Pid.PidRelgon = Modcommon.piece(StxEtxBuf, "|", 18);
      Bs220ResultData.Pid.PidPatAct = Modcommon.piece(StxEtxBuf, "|", 19);
      Bs220ResultData.Pid.PidSsnNum = Modcommon.piece(StxEtxBuf, "|", 20);
      Bs220ResultData.Pid.PidDrvNum = Modcommon.piece(StxEtxBuf, "|", 21);
      Bs220ResultData.Pid.PidMother = Modcommon.piece(StxEtxBuf, "|", 22);
      Bs220ResultData.Pid.PidEthGrp = Modcommon.piece(StxEtxBuf, "|", 23);
      Bs220ResultData.Pid.PidBthPlc = Modcommon.piece(StxEtxBuf, "|", 24);
      Bs220ResultData.Pid.PidmulBth = Modcommon.piece(StxEtxBuf, "|", 25);
      Bs220ResultData.Pid.PidStuQul = Modcommon.piece(StxEtxBuf, "|", 26);
      Bs220ResultData.Pid.PidCommnt = Modcommon.piece(StxEtxBuf, "|", 27);
      Bs220ResultData.Pid.PidMilty = Modcommon.piece(StxEtxBuf, "|", 28);
      Bs220ResultData.Pid.PidNation = Modcommon.piece(StxEtxBuf, "|", 29);
      Bs220ResultData.Pid.PidDthDtm = Modcommon.piece(StxEtxBuf, "|", 30);
      Bs220ResultData.Pid.PidDthRev = Modcommon.piece(StxEtxBuf, "|", 31);
    }

    public static void Bs220ObrRecordParse(string StxEtxBuf, ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Obr.ObrTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Obr.ObrObrID = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Obr.ObrSamNum = Modcommon.piece(StxEtxBuf, "|", 3);
      Bs220ResultData.Obr.ObrBarCod = Modcommon.piece(StxEtxBuf, "|", 4);
      Bs220ResultData.Obr.ObrSvcID = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Obr.ObrPrity = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Obr.ObrResDtm = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Obr.ObrObsDtm = Modcommon.piece(StxEtxBuf, "|", 8);
      Bs220ResultData.Obr.ObrEndDtm = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Obr.ObrColVol = Modcommon.piece(StxEtxBuf, "|", 10);
      Bs220ResultData.Obr.ObrColRev = Modcommon.piece(StxEtxBuf, "|", 11);
      Bs220ResultData.Obr.ObrSpmCod = Modcommon.piece(StxEtxBuf, "|", 12);
      Bs220ResultData.Obr.ObrDngCod = Modcommon.piece(StxEtxBuf, "|", 13);
      Bs220ResultData.Obr.ObrClnDig = Modcommon.piece(StxEtxBuf, "|", 14);
      Bs220ResultData.Obr.ObrSpmDtm = Modcommon.piece(StxEtxBuf, "|", 15);
      Bs220ResultData.Obr.ObrSpmSoc = Modcommon.piece(StxEtxBuf, "|", 16);
      Bs220ResultData.Obr.ObrOrdSnd = Modcommon.piece(StxEtxBuf, "|", 17);
      Bs220ResultData.Obr.ObrCalNum = Modcommon.piece(StxEtxBuf, "|", 18);
      Bs220ResultData.Obr.ObrPlcFld = Modcommon.piece(StxEtxBuf, "|", 19);
      Bs220ResultData.Obr.ObrBlood = Modcommon.piece(StxEtxBuf, "|", 20);
      Bs220ResultData.Obr.ObrDoctor = Modcommon.piece(StxEtxBuf, "|", 21);
      Bs220ResultData.Obr.ObrDepArt = Modcommon.piece(StxEtxBuf, "|", 22);
      Bs220ResultData.Obr.ObrRltDtm = Modcommon.piece(StxEtxBuf, "|", 23);
      Bs220ResultData.Obr.ObrChgRev = Modcommon.piece(StxEtxBuf, "|", 24);
      Bs220ResultData.Obr.ObrDigNos = Modcommon.piece(StxEtxBuf, "|", 25);
      Bs220ResultData.Obr.ObrRltStu = Modcommon.piece(StxEtxBuf, "|", 26);
      Bs220ResultData.Obr.ObrRatRlt = Modcommon.piece(StxEtxBuf, "|", 27);
      Bs220ResultData.Obr.ObrQntDtm = Modcommon.piece(StxEtxBuf, "|", 28);
      Bs220ResultData.Obr.ObrRltCpy = Modcommon.piece(StxEtxBuf, "|", 29);
      Bs220ResultData.Obr.ObrPrtOdr = Modcommon.piece(StxEtxBuf, "|", 30);
      Bs220ResultData.Obr.ObrTrsMod = Modcommon.piece(StxEtxBuf, "|", 31);
      Bs220ResultData.Obr.ObrResSty = Modcommon.piece(StxEtxBuf, "|", 32);
      Bs220ResultData.Obr.ObrPrlRlt = Modcommon.piece(StxEtxBuf, "|", 33);
      Bs220ResultData.Obr.ObrAstRlt = Modcommon.piece(StxEtxBuf, "|", 34);
      Bs220ResultData.Obr.ObrTchRev = Modcommon.piece(StxEtxBuf, "|", 35);
      Bs220ResultData.Obr.ObrTrsRes = Modcommon.piece(StxEtxBuf, "|", 36);
      Bs220ResultData.Obr.ObrSchDtm = Modcommon.piece(StxEtxBuf, "|", 37);
      Bs220ResultData.Obr.ObrNumSam = Modcommon.piece(StxEtxBuf, "|", 38);
      Bs220ResultData.Obr.ObrTrsLog = Modcommon.piece(StxEtxBuf, "|", 39);
      Bs220ResultData.Obr.ObrTrsAry = Modcommon.piece(StxEtxBuf, "|", 40);
      Bs220ResultData.Obr.ObrTrsRev = Modcommon.piece(StxEtxBuf, "|", 41);
      Bs220ResultData.Obr.ObrEctReq = Modcommon.piece(StxEtxBuf, "|", 42);
      Bs220ResultData.Obr.ObrPnlPat = Modcommon.piece(StxEtxBuf, "|", 43);
      Bs220ResultData.Obr.ObrNamPlc = Modcommon.piece(StxEtxBuf, "|", 44);
      Bs220ResultData.Obr.ObrAdrPlc = Modcommon.piece(StxEtxBuf, "|", 45);
      Bs220ResultData.Obr.ObrPhnNum = Modcommon.piece(StxEtxBuf, "|", 46);
      Bs220ResultData.Obr.ObrPlcAdr = Modcommon.piece(StxEtxBuf, "|", 47);
    }

    public static void Bs220ObxRecordParse(
      string StxEtxBuf,
      string sampleCount,
      ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Obx.ObxTyp = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Obx.ObxId = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Obx.ObxValTyp = Modcommon.piece(StxEtxBuf, "|", 3);
      Bs220ResultData.Obx.ObxSamID[Conversions.ToInteger(sampleCount)] = Modcommon.SplitGetString(Modcommon.piece(StxEtxBuf, "|", 4), "^", 2);
      Bs220ResultData.Obx.ObxSamRlt[Conversions.ToInteger(sampleCount)] = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Obx.ObxRltFlg[Conversions.ToInteger(sampleCount)] = Modcommon.piece(StxEtxBuf, "|", 8).Replace("-", ",");
      Bs220ResultData.Obx.ObxSamNam = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Obx.ObxSamUnt = Modcommon.piece(StxEtxBuf, "|", 7);
      Bs220ResultData.Obx.ObxRltReg = "";
      Bs220ResultData.Obx.ObxRevPro = Modcommon.piece(StxEtxBuf, "|", 10);
      Bs220ResultData.Obx.ObxResAbl = Modcommon.piece(StxEtxBuf, "|", 11);
      Bs220ResultData.Obx.ObxObsRlt = Modcommon.piece(StxEtxBuf, "|", 12);
      Bs220ResultData.Obx.ObxLstObs = Modcommon.piece(StxEtxBuf, "|", 13);
      Bs220ResultData.Obx.ObxDfnAcc = Modcommon.piece(StxEtxBuf, "|", 14);
      Bs220ResultData.Obx.ObxTstDtm = Modcommon.piece(StxEtxBuf, "|", 15);
      Bs220ResultData.Obx.ObxProID = Modcommon.piece(StxEtxBuf, "|", 16);
      Bs220ResultData.Obx.ObxUsrNam = Modcommon.piece(StxEtxBuf, "|", 17);
      Bs220ResultData.Obx.ObxObsMth = Modcommon.piece(StxEtxBuf, "|", 18);
    }

    public static void Bs220PatientRecordParse(
      string StxEtxBuf,
      ref Mod통신공통.RecordRec Bs220ResultData)
    {
      Bs220ResultData.Patient.PatTypNam = Modcommon.piece(StxEtxBuf, "|", 1);
      Bs220ResultData.Patient.PatSeqNum = Modcommon.piece(StxEtxBuf, "|", 2);
      Bs220ResultData.Patient.PatPraSng = Modcommon.piece(StxEtxBuf, "|", 5);
      Bs220ResultData.Patient.PatPatNam = Modcommon.piece(StxEtxBuf, "|", 6);
      Bs220ResultData.Patient.PatBidDte = Modcommon.piece(StxEtxBuf, "|", 8);
      Bs220ResultData.Patient.PatSexNam = Modcommon.piece(StxEtxBuf, "|", 9);
      Bs220ResultData.Patient.PatPhyId = Modcommon.piece(StxEtxBuf, "|", 14);
      Bs220ResultData.Patient.PatLocNam = Modcommon.piece(StxEtxBuf, "|", 26);
    }

    public static void Bs220ResultParse(string StxEtxBuf, ref Mod통신공통.RecordRec Bs220Data)
    {
      string[] strArray1 = StxEtxBuf.Replace("\v", "").Split('\r');
      int index1 = 0;
      Bs220Data.Obx.ObxSamID = new string[checked (strArray1.Length + 1)];
      Bs220Data.Obx.ObxRltFlg = new string[checked (strArray1.Length + 1)];
      Bs220Data.Obx.ObxSamRlt = new string[checked (strArray1.Length + 1)];
      string[] strArray2 = strArray1;
      int index2 = 0;
      while (index2 < strArray2.Length)
      {
        string str = strArray2[index2];
        string Left = Modcommon.piece(str, "|", 1);
        if (Operators.CompareString(Left, "MSH", false) != 0)
        {
          if (Operators.CompareString(Left, "QRD", false) != 0)
          {
            if (Operators.CompareString(Left, "QRF", false) != 0)
            {
              if (Operators.CompareString(Left, "PID", false) != 0)
              {
                if (Operators.CompareString(Left, "OBR", false) != 0)
                {
                  if (Operators.CompareString(Left, "OBX", false) == 0)
                  {
                    checked { ++index1; }
                    ModBC3600.Bs220ObxRecordParse(str, Conversions.ToString(index1), ref Bs220Data);
                    if (Strings.InStr(Bs220Data.Obx.ObxSamID[index1], "PLCR") > 0)
                    {
                      Mod통신공통.Writelog("BC3600", "PLCR 빠져나가기");
                      break;
                    }
                  }
                }
                else
                  ModBC3600.Bs220ObrRecordParse(str, ref Bs220Data);
              }
              else
                ModBC3600.Bs220PidRecordParse(str, ref Bs220Data);
            }
            else
              ModBC3600.Bs220QrfRecordParse(str, ref Bs220Data);
          }
          else
            ModBC3600.Bs220QrdRecordParse(str, ref Bs220Data);
        }
        else
          ModBC3600.Bs220HeaderRecordParse(str, ref Bs220Data);
        checked { ++index2; }
      }
    }
  }
}
