// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.Modcommon
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;

namespace CBC_BC3600_METRO_
{
  [StandardModule]
  internal sealed class Modcommon
  {
    [SpecialName]
    private static string \u0024STATIC\u0024piece\u002403EEE8\u0024OldBuf;
    [SpecialName]
    private static int \u0024STATIC\u0024piece\u002403EEE8\u0024OldCnt;
    [SpecialName]
    private static int \u0024STATIC\u0024piece\u002403EEE8\u0024OldPFrom;
    [SpecialName]
    private static int \u0024STATIC\u0024piece\u002403EEE8\u0024OldPTo;

    public static string AgeBirth(string Bday)
    {
      DateTime now = DateTime.Now;
      string str;
      if (Bday.Length != 8)
      {
        str = "";
      }
      else
      {
        DateTime date = Conversions.ToDate(Strings.Format((object) Conversions.ToInteger(Strings.Left(Bday, 8)), "####-##-##"));
        if (!Information.IsDate((object) date))
        {
          str = "";
        }
        else
        {
          DateTime Expression = date;
          str = !Information.IsDate((object) Expression) ? "" : Conversions.ToString(DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateAndTime.DateSerial(DateAndTime.Year(now), Expression.Month, Expression.Day))), now) <= 0 ? checked ((int) DateAndTime.DateDiff("yyyy", (object) date, (object) now)) : checked ((int) (DateAndTime.DateDiff("yyyy", (object) date, (object) now) - 1L)));
        }
      }
      return str;
    }

    public static string Read_Age(string jumin, string jumin2, string B_date)
    {
      string str = "";
      double num = Conversion.Val(Strings.Mid(jumin2, 1, 1));
      if (num == 0.0 || num == 9.0)
        str = "18";
      else if (num == 1.0 || num == 2.0 || num == 5.0 || num == 6.0)
        str = "19";
      else if (num == 3.0 || num == 4.0 || num == 7.0 || num == 8.0)
        str = "20";
      DateTime date = Conversions.ToDate(Strings.Format((object) Conversions.ToInteger(str + Strings.Left(jumin, 6)), "####-##-##"));
      return Conversions.ToString(DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateAndTime.DateSerial(DateAndTime.Year(Conversions.ToDate(B_date)), date.Month, date.Day))), Conversions.ToDate(B_date)) <= 0 ? checked ((int) DateAndTime.DateDiff("yyyy", (object) date, (object) B_date)) : checked ((int) (DateAndTime.DateDiff("yyyy", (object) date, (object) B_date) - 1L)));
    }

    public static string Read_Sex(string jumin2)
    {
      double num = Conversion.Val(Strings.Mid(jumin2, 1, 1));
      return num != 1.0 && num != 3.0 && num != 5.0 && num != 7.0 && num != 9.0 ? (num != 2.0 && num != 4.0 && num != 6.0 && num != 8.0 && num != 0.0 ? "U" : "F") : "M";
    }

    public static string CalcAge(string jumin)
    {
      string str1;
      if (jumin.Length < 6)
      {
        str1 = "";
      }
      else
      {
        DateTime now = DateTime.Now;
        string str2 = jumin.Substring(0, 8).Replace("-", "").Trim();
        if (!Versioned.IsNumeric((object) str2))
        {
          str1 = "";
        }
        else
        {
          string str3 = "";
          double num = Conversion.Val(str2.ToString().Substring(6, 1));
          if (num == 0.0 || num == 9.0)
            str3 = "18";
          else if (num == 1.0 || num == 2.0 || num == 5.0 || num == 6.0)
            str3 = "19";
          else if (num == 3.0 || num == 4.0 || num == 7.0 || num == 8.0)
            str3 = "20";
          string Expression = Strings.Format((object) Conversions.ToInteger(str3 + Strings.Left(str2, 6)), "####-##-##");
          if (!Information.IsDate((object) Expression))
          {
            str1 = "";
          }
          else
          {
            DateTime date = Conversions.ToDate(Expression);
            str1 = Conversions.ToString(DateTime.Compare(Conversions.ToDate(Conversions.ToString(DateAndTime.DateSerial(DateAndTime.Year(now), date.Month, date.Day))), now) <= 0 ? checked ((int) DateAndTime.DateDiff("yyyy", (object) date, (object) now)) : checked ((int) (DateAndTime.DateDiff("yyyy", (object) date, (object) now) - 1L)));
          }
        }
      }
      return str1;
    }

    public static string GetBirth(string jumin)
    {
      string birth;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(jumin, "0000000", false) == 0)
        birth = "";
      else if (jumin.Length < 6)
      {
        birth = "";
      }
      else
      {
        string str1 = jumin.Replace("-", "").Trim();
        string str2 = "";
        double num = Conversion.Val(str1.ToString().Substring(6, 1));
        if (num == 0.0 || num == 9.0)
          str2 = "18";
        else if (num == 1.0 || num == 2.0 || num == 5.0 || num == 6.0)
          str2 = "19";
        else if (num == 3.0 || num == 4.0 || num == 7.0 || num == 8.0)
          str2 = "20";
        birth = Strings.Format((object) Conversions.ToInteger(str2 + Strings.Left(str1, 6)), "####-##-##");
      }
      return birth;
    }

    public static string Barcode(string orderdate, string Chartnum)
    {
      int length = Chartnum.Length;
      string str1;
      if (length < 3)
      {
        string str2 = Strings.Space(checked (3 - length)).Replace(" ", "0");
        str1 = orderdate.ToString() + str2 + "^" + Chartnum;
      }
      else
        str1 = orderdate.ToString() + "^" + Chartnum;
      return str1;
    }

    public static string GetDteyyMMdd(string pDate, string pType)
    {
      if (pDate.Length != 8)
        return pDate;
      string str1 = pDate.Substring(2, 2);
      string str2 = pDate.Substring(4, 2);
      string str3 = pDate.Substring(6, 2);
      return str1 + pType + str2 + pType + str3;
    }

    public static string GetSexName(string jumin)
    {
      string sexName;
      if (jumin.Length < 9)
      {
        sexName = "";
      }
      else
      {
        string Expression = jumin.Substring(0, 8).Replace("-", "").Trim();
        if (!Versioned.IsNumeric((object) Expression))
        {
          sexName = "";
        }
        else
        {
          string Left = Expression.ToString().Substring(6, 1);
          sexName = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(1), false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(3), false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(9), false) != 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(2), false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(4), false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, Conversions.ToString(0), false) != 0 ? "" : "F") : "M";
        }
      }
      return sexName;
    }

    public static string GetSexNameEng(string SEX)
    {
      string Left = SEX;
      return Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "남", false) == 0 ? "male" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "여", false) == 0 ? "female" : "");
    }

    public static string GetSexNameEquip(string SEX)
    {
      string Left = SEX;
      return Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "male", false) == 0 ? "M" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "female", false) == 0 ? "F" : "");
    }

    public static string GetSexNameHangul(string Sex)
    {
      string Left = Sex;
      return Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "M", false) == 0 ? "남" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "F", false) == 0 ? "여" : "");
    }

    public static string GetIOname(string Io)
    {
      string Left = Io;
      return Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "0", false) == 0 ? "O" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "1", false) == 0 ? "I" : "");
    }

    public static string Getstat(string stat)
    {
      string Left = stat;
      return Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "0", false) == 0 ? "접수" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "1", false) == 0 ? "시행" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "2", false) == 0 ? "장비" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "3", false) == 0 ? "보류" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "4", false) == 0 ? "사용자" : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "5", false) == 0 ? "완료" : "처치")))));
    }

    public static string Read_Birth(string jumin, string jumin2)
    {
      string str = "";
      double num = Conversion.Val(Strings.Mid(jumin2, 1, 1));
      if (num == 0.0 || num == 9.0)
        str = "18";
      else if (num == 1.0 || num == 2.0 || num == 5.0 || num == 6.0)
        str = "19";
      else if (num == 3.0 || num == 4.0 || num == 7.0 || num == 8.0)
        str = "20";
      return Conversions.ToString(Conversions.ToDate(Strings.Format((object) Conversions.ToInteger(str + Strings.Left(jumin, 6)), "####-##-##")));
    }

    public static string GetDateyyyyMMdd(string pDate, string pType)
    {
      if (pDate.Length != 8)
        return pDate;
      string str1 = pDate.Substring(0, 4);
      string str2 = pDate.Substring(4, 2);
      string str3 = pDate.Substring(6, 2);
      return str1 + pType + str2 + pType + str3;
    }

    public static string GetDateMMddyyyy(string pDate, string pType)
    {
      if (pDate.Length != 8)
        return pDate;
      string str1 = pDate.Substring(4, 4);
      string str2 = pDate.Substring(0, 2);
      string str3 = pDate.Substring(2, 2);
      return str1 + pType + str2 + pType + str3;
    }

    public static string GetDateyyyyMMddhhmmss(string pDate, string pType)
    {
      if (pDate.Length != 14)
        return pDate;
      string str1 = pDate.Substring(2, 2);
      string str2 = pDate.Substring(4, 2);
      string str3 = pDate.Substring(6, 2);
      string str4 = pDate.Substring(8, 2);
      string str5 = pDate.Substring(10, 2);
      string str6 = pDate.Substring(12, 2);
      return str1 + pType + str2 + pType + str3 + " " + str4 + ":" + str5 + ":" + str6;
    }

    public static string GetDateyyyyMMddhhmm(string pDate, string pType)
    {
      if (pDate.Length != 12)
        return pDate;
      string str1 = pDate.Substring(2, 2);
      string str2 = pDate.Substring(4, 2);
      string str3 = pDate.Substring(6, 2);
      string str4 = pDate.Substring(8, 2);
      string str5 = pDate.Substring(10, 2);
      return str1 + pType + str2 + pType + str3 + " " + str4 + ":" + str5;
    }

    public static string piece(string sPrmBuf, string Delimeter, int Cnt)
    {
      string str1 = "";
      string str2 = sPrmBuf + Modcommon.Replicate(Delimeter, 10);
      int num1 = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldBuf, str2, false) != 0 ? 0 : -1;
      int num2;
      int Start;
      if (num1 == 0 | Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldCnt > Cnt)
      {
        num2 = checked (1 - Strings.Len(Delimeter));
        int num3 = Cnt;
        int num4 = 1;
        while (num4 <= num3)
        {
          Start = checked (num2 + Strings.Len(Delimeter));
          num2 = Strings.InStr(Start, str2, Delimeter);
          checked { ++num4; }
        }
      }
      else
      {
        num2 = Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldPTo;
        Start = Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldPFrom;
        int num5 = checked (Cnt - Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldCnt);
        int num6 = 1;
        while (num6 <= num5)
        {
          Start = checked (num2 + Strings.Len(Delimeter));
          num2 = Strings.InStr(Start, str2, Delimeter);
          checked { ++num6; }
        }
      }
      Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldCnt = Cnt;
      if (num2 != 0)
      {
        int Length = checked (num2 - Start);
        str1 = Strings.Mid(str2, Start, Length);
        if (num1 == 0)
          Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldBuf = str2;
        Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldPFrom = Start;
        Modcommon.\u0024STATIC\u0024piece\u002403EEE8\u0024OldPTo = num2;
      }
      return str1;
    }

    public static string Replicate(string sPrmChr, int iPrmLen)
    {
      string str = "";
      int num1 = iPrmLen;
      int num2 = 1;
      while (num2 <= num1)
      {
        str += sPrmChr;
        checked { ++num2; }
      }
      return str;
    }

    public static string GetStrDteyyMMdd(string pDate, string pType)
    {
      if (pDate.Length != 8)
        return pDate;
      string str1 = pDate.Substring(2, 2);
      string str2 = pDate.Substring(4, 2);
      string str3 = pDate.Substring(6, 2);
      return str1 + pType + str2 + pType + str3;
    }

    public static string examLowHigh(string sex, string labCode, string LabResult)
    {
      string str;
      if (!Versioned.IsNumeric((object) LabResult))
      {
        str = "";
      }
      else
      {
        DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MchLabCod = '" + labCode + "'");
        str = dataRowArray.Length != 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sex, "F", false) == 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowArray[0]["MchLabFLow"].ToString(), "", false) == 0 || (double) Conversions.ToSingle(LabResult) >= (double) Conversions.ToSingle(dataRowArray[0]["MchLabFLow"].ToString()) ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowArray[0]["MchLabFHigh"].ToString(), "", false) == 0 || (double) Conversions.ToSingle(LabResult) <= (double) Conversions.ToSingle(dataRowArray[0]["MchLabFHigh"].ToString()) ? "" : "H") : "L") : (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowArray[0]["MchLabLow"].ToString(), "", false) == 0 || (double) Conversions.ToSingle(LabResult) >= (double) Conversions.ToSingle(dataRowArray[0]["MchLabLow"].ToString()) ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRowArray[0]["MchLabHigh"].ToString(), "", false) == 0 || (double) Conversions.ToSingle(LabResult) <= (double) Conversions.ToSingle(dataRowArray[0]["MchLabHigh"].ToString()) ? "" : "H") : "L")) : "";
      }
      return str;
    }

    public static string SplitGetString(string pString, string pdelimit, int pPos)
    {
      string str = pString.Replace(pdelimit, "$");
      try
      {
        string[] source = str.Split('$');
        int num = ((IEnumerable<string>) source).Count<string>();
        return pPos == 0 || num < pPos ? "" : source[checked (pPos - 1)];
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        throw ex;
      }
    }
  }
}
