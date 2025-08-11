// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.PatLabCodRec
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

namespace CBC_BC3600_METRO_
{
  public struct PatLabCodRec
  {
    public string TstDte;
    public string Patcht;
    public string PatNam;
    public string PAtIO;
    public string PAtAge;
    public string PAtSex;
    public string PatSccd;
    public string PatTrans;

    public PatLabCodRec(
      string ChTstDte,
      string ChPatcht,
      string ChPatNam,
      string ChPatIo,
      string ChPatAge,
      string ChPatsex,
      string ChSccd,
      string ChPattrans)
      : this()
    {
      this.TstDte = ChTstDte;
      this.Patcht = ChPatcht;
      this.PatNam = ChPatNam;
      this.PAtIO = ChPatIo;
      this.PAtAge = ChPatAge;
      this.PAtSex = ChPatsex;
      this.PatSccd = ChSccd;
      this.PatTrans = ChPattrans;
    }
  }
}
