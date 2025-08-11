// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ClsWin32API
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using System.Runtime.InteropServices;

namespace CBC_BC3600_METRO_
{
  public class ClsWin32API
  {
    private string m_sAppName;
    private string m_sFileName;

    [DllImport("kernel32", EntryPoint = "GetPrivateProfileStringA", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern int GetPrivateProfileString(
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpApplicationName,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpKeyName,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDefault,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpReturnedString,
      int nSize,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

    [DllImport("kernel32", EntryPoint = "WritePrivateProfileStringA", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern int WritePrivateProfileStringkey(
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpApplicationName,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpKeyName,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpString,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

    [DllImport("kernel32", EntryPoint = "GetPrivateProfileSectionA", CharSet = CharSet.Ansi, SetLastError = true)]
    private static extern int GetPrivateProfileSection(
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpAppName,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpReturnstring,
      long nSize,
      [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

    public string AppName
    {
      get => this.m_sAppName;
      set => this.m_sAppName = value;
    }

    public string FileName
    {
      get => this.m_sFileName;
      set => this.m_sFileName = value;
    }

    public string GetProfileString(string a_sKeyName, string a_sDefault)
    {
      string str1 = Strings.Space(200);
      ref string local1 = ref this.m_sAppName;
      ref string local2 = ref a_sKeyName;
      string str2 = "";
      ref string local3 = ref str2;
      ref string local4 = ref str1;
      ref string local5 = ref this.m_sFileName;
      long privateProfileString = (long) ClsWin32API.GetPrivateProfileString(ref local1, ref local2, ref local3, ref local4, 200, ref local5);
      string Expression = Strings.Trim(str1);
      return Strings.Trim(Expression.Substring(0, checked (Strings.Len(Expression) - 1)));
    }

    public long SetProfileString(string a_sKeyName, string a_sValue) => (long) ClsWin32API.WritePrivateProfileStringkey(ref this.m_sAppName, ref a_sKeyName, ref a_sValue, ref this.m_sFileName);
  }
}
