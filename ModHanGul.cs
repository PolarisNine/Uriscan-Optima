// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ModHanGul
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;

namespace CBC_BC3600_METRO_
{
  [StandardModule]
  internal sealed class ModHanGul
  {
    private const double HAN_FIRST = 44032.0;
    private static string[] strArrChoseong;
    private static string[] strArrJungseong;
    private static string[] strArrJongseong;

    private static void LoadHangulTable()
    {
    }

    public static string HanDivPas(string strHangul)
    {
      string[] strArray1 = new string[19]
      {
        "ㄱ",
        "ㄲ",
        "ㄴ",
        "ㄷ",
        "ㄸ",
        "ㄹ",
        "ㅁ",
        "ㅂ",
        "ㅃ",
        "ㅅ",
        "ㅆ",
        "ㅇ",
        "ㅈ",
        "ㅉ",
        "ㅊ",
        "ㅋ",
        "ㅌ",
        "ㅍ",
        "ㅎ"
      };
      string[] strArray2 = new string[21]
      {
        "ㅏ",
        "ㅐ",
        "ㅑ",
        "ㅒ",
        "ㅓ",
        "ㅔ",
        "ㅕ",
        "ㅖ",
        "ㅗ",
        "ㅘ",
        "ㅙ",
        "ㅚ",
        "ㅛ",
        "ㅜ",
        "ㅝ",
        "ㅞ",
        "ㅟ",
        "ㅠ",
        "ㅡ",
        "ㅢ",
        "ㅣ"
      };
      string[] strArray3 = new string[28]
      {
        "",
        "ㄱ",
        "ㄲ",
        "ㄳ",
        "ㄴ",
        "ㄵ",
        "ㄶ",
        "ㄷ",
        "ㄹ",
        "ㄺ",
        "ㄻ",
        "ㄼ",
        "ㄽ",
        "ㄾ",
        "ㄿ",
        "ㅀ",
        "ㅁ",
        "ㅂ",
        "ㅄ",
        "ㅅ",
        "ㅆ",
        "ㅇ",
        "ㅈ",
        "ㅊ",
        "ㅋ",
        "ㅌ",
        "ㅍ",
        "ㅎ"
      };
      double num1 = Conversions.ToDouble("&h" + Conversion.Hex(Strings.AscW(strHangul)));
      string str1;
      if (num1 < 44032.0)
      {
        if (num1 > 64.0 | num1 < 91.0 | num1 > 96.0 | num1 < 123.0 | num1 > 47.0 | num1 < 58.0)
        {
          str1 = strHangul;
          goto label_6;
        }
        else
        {
          int num2 = (int) Interaction.MsgBox((object) "성명입력오류입니다");
        }
      }
      double num3 = num1 - 44032.0;
      int index1 = checked ((int) Math.Round(Conversion.Int(unchecked (num3 / 588.0))));
      double num4 = num3 % 588.0;
      int index2 = checked ((int) Math.Round(Conversion.Int(unchecked (num4 / 28.0))));
      int index3 = checked ((int) Math.Round(unchecked (num4 % 28.0)));
      if (!(index1 > 18 | index2 > 20 | index3 > 27))
      {
        string cChoSeong = strArray1[index1];
        string cJungSeong = strArray2[index2];
        string str2 = strArray3[index3];
        str1 = Conversions.ToInteger(Interaction.IIf(Operators.CompareString(str2, "", false) != 0, (object) 3, (object) 2)) != 3 ? Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(ModHanGul.sChoseong(cChoSeong)), ModHanGul.sJungseong(cJungSeong))) : Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(Operators.ConcatenateObject((object) Conversions.ToString(ModHanGul.sChoseong(cChoSeong)), ModHanGul.sJungseong(cJungSeong))), ModHanGul.sJongseong(str2)));
      }
label_6:
      return str1;
    }

    public static object sChoseong(string cChoSeong)
    {
      string str1 = "";
      string str2 = cChoSeong;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(str2))
      {
        case 824459107:
          if (Operators.CompareString(str2, "ㄴ", false) == 0)
          {
            str1 = "N";
            break;
          }
          break;
        case 841236726:
          if (Operators.CompareString(str2, "ㄷ", false) == 0)
          {
            str1 = "D";
            break;
          }
          break;
        case 874791964:
          if (Operators.CompareString(str2, "ㄱ", false) == 0)
          {
            str1 = "G";
            break;
          }
          break;
        case 925124821:
          if (Operators.CompareString(str2, "ㄲ", false) == 0)
          {
            str1 = "Gg";
            break;
          }
          break;
        case 1009012916:
          if (Operators.CompareString(str2, "ㄹ", false) == 0)
          {
            str1 = "L";
            break;
          }
          break;
        case 1025790535:
          if (Operators.CompareString(str2, "ㄸ", false) == 0)
          {
            str1 = "Dd";
            break;
          }
          break;
        case 3223555456:
          if (Operators.CompareString(str2, "ㅅ", false) == 0)
          {
            str1 = "S";
            break;
          }
          break;
        case 3257110694:
          if (Operators.CompareString(str2, "ㅇ", false) == 0)
          {
            str1 = "";
            break;
          }
          break;
        case 3273888313:
          if (Operators.CompareString(str2, "ㅆ", false) == 0)
          {
            str1 = "Ss";
            break;
          }
          break;
        case 3290665932:
          if (Operators.CompareString(str2, "ㅁ", false) == 0)
          {
            str1 = "M";
            break;
          }
          break;
        case 3324221170:
          if (Operators.CompareString(str2, "ㅃ", false) == 0)
          {
            str1 = "Bb";
            break;
          }
          break;
        case 3340998789:
          if (Operators.CompareString(str2, "ㅂ", false) == 0)
          {
            str1 = "B";
            break;
          }
          break;
        case 3357776408:
          if (Operators.CompareString(str2, "ㅍ", false) == 0)
          {
            str1 = "P";
            break;
          }
          break;
        case 3374554027:
          if (Operators.CompareString(str2, "ㅌ", false) == 0)
          {
            str1 = "T";
            break;
          }
          break;
        case 3408109265:
          if (Operators.CompareString(str2, "ㅎ", false) == 0)
          {
            str1 = "H";
            break;
          }
          break;
        case 3424886884:
          if (Operators.CompareString(str2, "ㅉ", false) == 0)
          {
            str1 = "Jj";
            break;
          }
          break;
        case 3441664503:
          if (Operators.CompareString(str2, "ㅈ", false) == 0)
          {
            str1 = "J";
            break;
          }
          break;
        case 3458442122:
          if (Operators.CompareString(str2, "ㅋ", false) == 0)
          {
            str1 = "K";
            break;
          }
          break;
        case 3475219741:
          if (Operators.CompareString(str2, "ㅊ", false) == 0)
          {
            str1 = "Ch";
            break;
          }
          break;
      }
      return (object) str1;
    }

    public static object sJungseong(string cJungSeong)
    {
      string str1 = "";
      string str2 = cJungSeong;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(str2))
      {
        case 3391331646:
          if (Operators.CompareString(str2, "ㅏ", false) == 0)
          {
            str1 = "a";
            break;
          }
          break;
        case 3491997360:
          if (Operators.CompareString(str2, "ㅕ", false) == 0)
          {
            str1 = "yeo";
            break;
          }
          break;
        case 3508774979:
          if (Operators.CompareString(str2, "ㅔ", false) == 0)
          {
            str1 = "e";
            break;
          }
          break;
        case 3525552598:
          if (Operators.CompareString(str2, "ㅗ", false) == 0)
          {
            str1 = "o";
            break;
          }
          break;
        case 3542330217:
          if (Operators.CompareString(str2, "ㅖ", false) == 0)
          {
            str1 = "ye";
            break;
          }
          break;
        case 3559107836:
          if (Operators.CompareString(str2, "ㅑ", false) == 0)
          {
            str1 = "ya";
            break;
          }
          break;
        case 3575885455:
          if (Operators.CompareString(str2, "ㅐ", false) == 0)
          {
            str1 = "ae";
            break;
          }
          break;
        case 3592663074:
          if (Operators.CompareString(str2, "ㅓ", false) == 0)
          {
            str1 = "eo";
            break;
          }
          break;
        case 3609440693:
          if (Operators.CompareString(str2, "ㅒ", false) == 0)
          {
            str1 = "yae";
            break;
          }
          break;
        case 3626218312:
          if (Operators.CompareString(str2, "ㅝ", false) == 0)
          {
            str1 = "weo";
            break;
          }
          break;
        case 3642995931:
          if (Operators.CompareString(str2, "ㅜ", false) == 0)
          {
            str1 = "u";
            break;
          }
          break;
        case 3659773550:
          if (Operators.CompareString(str2, "ㅟ", false) == 0)
          {
            str1 = "wi";
            break;
          }
          break;
        case 3676551169:
          if (Operators.CompareString(str2, "ㅞ", false) == 0)
          {
            str1 = "we";
            break;
          }
          break;
        case 3693328788:
          if (Operators.CompareString(str2, "ㅙ", false) == 0)
          {
            str1 = "wae";
            break;
          }
          break;
        case 3710106407:
          if (Operators.CompareString(str2, "ㅘ", false) == 0)
          {
            str1 = "wa";
            break;
          }
          break;
        case 3726884026:
          if (Operators.CompareString(str2, "ㅛ", false) == 0)
          {
            str1 = "yo";
            break;
          }
          break;
        case 3743661645:
          if (Operators.CompareString(str2, "ㅚ", false) == 0)
          {
            str1 = "oe";
            break;
          }
          break;
        case 3827549740:
          if (Operators.CompareString(str2, "ㅡ", false) == 0)
          {
            str1 = "eu";
            break;
          }
          break;
        case 3844327359:
          if (Operators.CompareString(str2, "ㅠ", false) == 0)
          {
            str1 = "yu";
            break;
          }
          break;
        case 3861104978:
          if (Operators.CompareString(str2, "ㅣ", false) == 0)
          {
            str1 = "i";
            break;
          }
          break;
        case 3877882597:
          if (Operators.CompareString(str2, "ㅢ", false) == 0)
          {
            str1 = "eui";
            break;
          }
          break;
      }
      return (object) str1;
    }

    public static object sJongseong(string cJongSeong)
    {
      string str1 = "";
      string str2 = cJongSeong;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(str2))
      {
        case 824459107:
          if (Operators.CompareString(str2, "ㄴ", false) == 0)
          {
            str1 = "n";
            break;
          }
          break;
        case 841236726:
          if (Operators.CompareString(str2, "ㄷ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 858014345:
          if (Operators.CompareString(str2, "ㄶ", false) == 0)
          {
            str1 = "n";
            break;
          }
          break;
        case 874791964:
          if (Operators.CompareString(str2, "ㄱ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 908347202:
          if (Operators.CompareString(str2, "ㄳ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 925124821:
          if (Operators.CompareString(str2, "ㄲ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 941902440:
          if (Operators.CompareString(str2, "ㄽ", false) == 0)
          {
            str1 = "l";
            break;
          }
          break;
        case 958680059:
          if (Operators.CompareString(str2, "ㄼ", false) == 0)
          {
            str1 = "b";
            break;
          }
          break;
        case 992235297:
          if (Operators.CompareString(str2, "ㄾ", false) == 0)
          {
            str1 = "l";
            break;
          }
          break;
        case 992367196:
          if (Operators.CompareString(str2, "ㄿ:", false) == 0)
          {
            str1 = "l";
            break;
          }
          break;
        case 1009012916:
          if (Operators.CompareString(str2, "ㄹ", false) == 0)
          {
            str1 = "l";
            break;
          }
          break;
        case 1042568154:
          if (Operators.CompareString(str2, "ㄻ", false) == 0)
          {
            str1 = "m";
            break;
          }
          break;
        case 1059345773:
          if (Operators.CompareString(str2, "ㄺ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 3004004190:
          if (Operators.CompareString(str2, "ㄵ:", false) == 0)
          {
            str1 = "n";
            break;
          }
          break;
        case 3223555456:
          if (Operators.CompareString(str2, "ㅅ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 3240333075:
          if (Operators.CompareString(str2, "ㅄ", false) == 0)
          {
            str1 = "b";
            break;
          }
          break;
        case 3257110694:
          if (Operators.CompareString(str2, "ㅇ", false) == 0)
          {
            str1 = "ng";
            break;
          }
          break;
        case 3273888313:
          if (Operators.CompareString(str2, "ㅆ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 3290665932:
          if (Operators.CompareString(str2, "ㅁ", false) == 0)
          {
            str1 = "m";
            break;
          }
          break;
        case 3307443551:
          if (Operators.CompareString(str2, "ㅀ", false) == 0)
          {
            str1 = "l";
            break;
          }
          break;
        case 3340998789:
          if (Operators.CompareString(str2, "ㅂ", false) == 0)
          {
            str1 = "b";
            break;
          }
          break;
        case 3357776408:
          if (Operators.CompareString(str2, "ㅍ", false) == 0)
          {
            str1 = "p";
            break;
          }
          break;
        case 3374554027:
          if (Operators.CompareString(str2, "ㅌ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 3408109265:
          if (Operators.CompareString(str2, "ㅎ", false) == 0)
          {
            str1 = "h";
            break;
          }
          break;
        case 3441664503:
          if (Operators.CompareString(str2, "ㅈ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 3458442122:
          if (Operators.CompareString(str2, "ㅋ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 3475219741:
          if (Operators.CompareString(str2, "ㅊ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
      }
      return (object) str1;
    }

    public static object sSeong(string cSeong)
    {
      string str1 = "";
      string str2 = cSeong;
      // ISSUE: reference to a compiler-generated method
      switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(str2))
      {
        case 824459107:
          if (Operators.CompareString(str2, "ㄴ", false) == 0)
          {
            str1 = "n";
            break;
          }
          break;
        case 841236726:
          if (Operators.CompareString(str2, "ㄷ", false) == 0)
          {
            str1 = "d";
            break;
          }
          break;
        case 874791964:
          if (Operators.CompareString(str2, "ㄱ", false) == 0)
          {
            str1 = "g";
            break;
          }
          break;
        case 925124821:
          if (Operators.CompareString(str2, "ㄲ", false) == 0)
          {
            str1 = "gg";
            break;
          }
          break;
        case 1009012916:
          if (Operators.CompareString(str2, "ㄹ", false) == 0)
          {
            str1 = "r";
            break;
          }
          break;
        case 1025790535:
          if (Operators.CompareString(str2, "ㄸ", false) == 0)
          {
            str1 = "dd";
            break;
          }
          break;
        case 3223555456:
          if (Operators.CompareString(str2, "ㅅ", false) == 0)
          {
            str1 = "s";
            break;
          }
          break;
        case 3257110694:
          if (Operators.CompareString(str2, "ㅇ", false) == 0)
          {
            str1 = "";
            break;
          }
          break;
        case 3273888313:
          if (Operators.CompareString(str2, "ㅆ", false) == 0)
          {
            str1 = "ss";
            break;
          }
          break;
        case 3290665932:
          if (Operators.CompareString(str2, "ㅁ", false) == 0)
          {
            str1 = "m";
            break;
          }
          break;
        case 3324221170:
          if (Operators.CompareString(str2, "ㅃ", false) == 0)
          {
            str1 = "bb";
            break;
          }
          break;
        case 3340998789:
          if (Operators.CompareString(str2, "ㅂ", false) == 0)
          {
            str1 = "b";
            break;
          }
          break;
        case 3357776408:
          if (Operators.CompareString(str2, "ㅍ", false) == 0)
          {
            str1 = "p";
            break;
          }
          break;
        case 3374554027:
          if (Operators.CompareString(str2, "ㅌ", false) == 0)
          {
            str1 = "t";
            break;
          }
          break;
        case 3408109265:
          if (Operators.CompareString(str2, "ㅎ", false) == 0)
          {
            str1 = "h";
            break;
          }
          break;
        case 3424886884:
          if (Operators.CompareString(str2, "ㅉ", false) == 0)
          {
            str1 = "jj";
            break;
          }
          break;
        case 3441664503:
          if (Operators.CompareString(str2, "ㅈ", false) == 0)
          {
            str1 = "j";
            break;
          }
          break;
        case 3458442122:
          if (Operators.CompareString(str2, "ㅋ", false) == 0)
          {
            str1 = "k";
            break;
          }
          break;
        case 3475219741:
          if (Operators.CompareString(str2, "ㅊ", false) == 0)
          {
            str1 = "ch";
            break;
          }
          break;
      }
      return (object) str1;
    }

    public static object ConvertCurrencyToHangul(string NumberText, ref ModHanGul.EngPatRec tmpSql)
    {
      int length = NumberText.Length;
      int Start = 1;
      while (Start <= length)
      {
        string strHangul = Strings.Mid(NumberText, Start, 1);
        if (Start == 1)
          tmpSql.EngPatFst = ModHanGul.HanDivPas(strHangul);
        else
          tmpSql.EngPatSnd = tmpSql.EngPatSnd + ModHanGul.HanDivPas(strHangul) + " ";
        checked { ++Start; }
      }
      object hangul;
      return hangul;
    }

    public struct EngPatRec
    {
      public string EngPatFst;
      public string EngPatSnd;

      public EngPatRec(string PatFst, string PatSnd)
        : this()
      {
        this.EngPatFst = PatFst;
        this.EngPatSnd = PatSnd;
      }
    }
  }
}
