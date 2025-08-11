// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.MediRec
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

namespace CBC_BC3600_METRO_
{
  public struct MediRec
  {
    public string GUBUN;
    public string STATE;
    public string CHAMID;
    public string INDATE;
    public string BARCOD;
    public string ChtNum;
    public string PatNam;
    public string PatSex;
    public string PatAge;
    public string LabNam;
    public string LabCod;
    public string LabSeq;
    public string LabRLt;
    public string LabLowHigh;
    public string OdrDat;
    public string SndDat;
    public string Inout;
    public string Memo;
    public string CupNo;
    public string Modify;
    public string BIGO1;

    public MediRec(
      string INTER_GUBUN,
      string INTER_STATE,
      string INTER_CHAM_ID,
      string INTER_BARCODE,
      string INTER_DATE,
      string INTER_PID,
      string INTER_PNAME,
      string INTER_PSEX,
      string INTER_PAGE,
      string INTER_LABNAM,
      string INTER_LABCOD,
      string INTER_LABSEQ,
      string INTER_LABRLT,
      string INTER_LOWHIGH,
      string INTER_ORDT,
      string INTER_SNDDT,
      string INTER_INOUTTYPE,
      string INTER_MEMO,
      string INTER_NO,
      string INTER_Modify,
      string INTER_BIGO1)
      : this()
    {
      this.GUBUN = INTER_GUBUN;
      this.STATE = INTER_STATE;
      this.CHAMID = INTER_CHAM_ID;
      this.BARCOD = INTER_BARCODE;
      this.INDATE = INTER_DATE;
      this.ChtNum = INTER_PID;
      this.PatNam = INTER_PNAME;
      this.PatSex = INTER_PSEX;
      this.PatAge = INTER_PAGE;
      this.LabNam = INTER_LABNAM;
      this.LabCod = INTER_LABCOD;
      this.LabSeq = INTER_LABSEQ;
      this.LabRLt = INTER_LABRLT;
      this.LabLowHigh = INTER_LOWHIGH;
      this.OdrDat = INTER_ORDT;
      this.SndDat = INTER_SNDDT;
      this.Inout = INTER_INOUTTYPE;
      this.Memo = INTER_MEMO;
      this.CupNo = INTER_NO;
      this.Modify = INTER_Modify;
      this.BIGO1 = INTER_BIGO1;
    }
  }
}
