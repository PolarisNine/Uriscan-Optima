// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.ModFarPoint4vb
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using FarPoint.Win.Spread;
using FarPoint.Win.Spread.Model;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Drawing;

namespace CBC_BC3600_METRO_
{
  [StandardModule]
  internal sealed class ModFarPoint4vb
  {
    public static ISheetDataModel dm;
    private static ISheetDataModel xST;

    public static void ChangeFont(SheetView sv, int oldRow, int newRow)
    {
      if (newRow >= sv.Rows.Count)
        return;
      StyleInfo styleInfo = new StyleInfo();
      styleInfo.Reset();
      sv.Models.Style.GetDirectInfo(oldRow, -1, styleInfo);
      styleInfo.Font = new Font("맑은 고딕", 10f);
      sv.Models.Style.SetDirectInfo(oldRow, -1, styleInfo);
      sv.Models.Style.GetDirectInfo(newRow, -1, styleInfo);
      styleInfo.Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
      sv.Models.Style.SetDirectInfo(newRow, -1, styleInfo);
    }

    public static void AddaLLColNullSet(SheetView sv)
    {
      StyleInfo styleInfo = new StyleInfo();
      ModFarPoint4vb.dm = sv.Models.Data;
      SheetView sheetView = sv;
      int num1 = checked (sheetView.RowCount - 1);
      int num2 = 0;
      while (num2 <= num1)
      {
        int num3 = checked (sheetView.Columns.Count - 1);
        int num4 = 0;
        while (num4 <= num3)
        {
          ModFarPoint4vb.dm.SetValue(num2, num4, (object) "");
          styleInfo.Reset();
          styleInfo.BackColor = Color.White;
          sheetView.Models.Style.SetDirectInfo(num2, num4, styleInfo);
          checked { ++num4; }
        }
        checked { ++num2; }
      }
    }

    public static void fpsHeadCellClickAllChecked(SheetView item, CellClickEventArgs e)
    {
    }

    public static int Get_SprRow(object xSpr, long pCol, string pCode)
    {
      ModFarPoint4vb.xST = (ISheetDataModel) NewLateBinding.LateGet(NewLateBinding.LateGet(xSpr, (Type) null, "Models", new object[0], (string[]) null, (Type[]) null, (bool[]) null), (Type) null, "Data", new object[0], (string[]) null, (Type[]) null, (bool[]) null);
      int sprRow = 0;
      long rowCount = (long) ModFarPoint4vb.xST.RowCount;
      long num = 0;
      while (num <= rowCount)
      {
        if (Operators.ConditionalCompareObjectEqual((object) Strings.UCase(pCode), NewLateBinding.LateGet((object) null, typeof (Strings), "UCase", new object[1]
        {
          ModFarPoint4vb.xST.GetValue(checked ((int) num), 1)
        }, (string[]) null, (Type[]) null, (bool[]) null), false))
        {
          sprRow = checked ((int) num);
          break;
        }
        checked { ++num; }
      }
      return sprRow;
    }
  }
}
