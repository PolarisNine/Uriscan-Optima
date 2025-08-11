// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.LabMchMstRec
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

namespace CBC_BC3600_METRO_
{
  public struct LabMchMstRec
  {
    public string MchCod;
    public string MchNam;
    public string MchShtNam;
    public string MchUidCod;
    public string MchDev;
    public string MchBps;
    public string MchPar;
    public string MchDat;
    public string MchSto;
    public string MchRmk;

    public LabMchMstRec(
      string LabMchCod,
      string LabMchNam,
      string LabMchShtNam,
      string LabMchUidCod,
      string LabMchDev,
      string LabMchBps,
      string LabMchPar,
      string LabMchDat,
      string LabMchSto,
      string LabMchRmk)
      : this()
    {
      this.MchCod = LabMchCod;
      this.MchNam = LabMchNam;
      this.MchShtNam = LabMchShtNam;
      this.MchUidCod = LabMchUidCod;
      this.MchDev = LabMchDev;
      this.MchBps = LabMchBps;
      this.MchPar = LabMchPar;
      this.MchDat = LabMchDat;
      this.MchSto = LabMchSto;
      this.MchRmk = LabMchRmk;
    }
  }
}
