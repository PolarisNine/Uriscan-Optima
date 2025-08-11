// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.MchCodMstRec
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

namespace CBC_BC3600_METRO_
{
  public struct MchCodMstRec
  {
    public string MchCod;
    public string TstCod;
    public string LabCod;
    public string MchPos;
    public string LabNam;
    public string LabPlc;
    public string LabUnt;
    public string LabGup;
    public string MchLow;
    public string MchHgh;
    public string MchFLow;
    public string MchFHgh;

    public MchCodMstRec(
      string tMchCod,
      string MchTstCod,
      string MchLabCod,
      string tPos,
      string tLabNam,
      string tlabPlc,
      string tlabUnt,
      string tlabGup,
      string tMchLow,
      string tMchHgh,
      string tMchFLow,
      string tMchFHgh)
      : this()
    {
      this.MchCod = tMchCod;
      this.TstCod = MchTstCod;
      this.LabCod = MchLabCod;
      this.MchPos = tPos;
      this.LabNam = tLabNam;
      this.LabPlc = tlabPlc;
      this.LabUnt = tlabUnt;
      this.LabGup = tlabGup;
      this.MchLow = tMchLow;
      this.MchHgh = tMchHgh;
      this.MchFLow = tMchFLow;
      this.MchFHgh = tMchFHgh;
    }
  }
}
