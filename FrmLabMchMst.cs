// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.FrmLabMchMst
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using FarPoint.Win.Spread;
using FarPoint.Win.Spread.CellType;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace CBC_BC3600_METRO_
{
  [DesignerGenerated]
  public class FrmLabMchMst : Form
  {
    private IContainer components;
    private static Hashtable htDbPty;
    private static Hashtable htDbBit = new Hashtable();
    private string sParity;
    private string sStopBit;
    private DictionaryEntry dePTY;
    private DictionaryEntry deBit;

    public FrmLabMchMst()
    {
      this.Load += new EventHandler(this.Form1_Load);
      this.InitializeComponent();
    }

    [DebuggerNonUserCode]
    protected override void Dispose(bool disposing)
    {
      try
      {
        if (!disposing || this.components == null)
          return;
        this.components.Dispose();
      }
      finally
      {
        base.Dispose(disposing);
      }
    }

    [DebuggerStepThrough]
    private void InitializeComponent()
    {
      this.BtnDel = new Button();
      this.GrdLabMch = new FpSpread();
      this.GrdLabMch_Sheet1 = new SheetView();
      this.BtnSave = new Button();
      this.BtnSearch = new Button();
      this.TabControl1 = new TabControl();
      this.TabPage1 = new TabPage();
      this.GroupBox2 = new GroupBox();
      this.Label4 = new Label();
      this.txtMchRmk = new TextBox();
      this.Label3 = new Label();
      this.TxtUidCod = new TextBox();
      this.Label2 = new Label();
      this.TxtShtNam = new TextBox();
      this.Label1 = new Label();
      this.TxtMchNam = new TextBox();
      this.Label7 = new Label();
      this.Label8 = new Label();
      this.Label9 = new Label();
      this.Label10 = new Label();
      this.Label11 = new Label();
      this.TxtMchCod = new TextBox();
      this.Label12 = new Label();
      this.CboStopBit = new ComboBox();
      this.CboParity = new ComboBox();
      this.CboData = new ComboBox();
      this.CboBit = new ComboBox();
      this.CboPort = new ComboBox();
      ((ISupportInitialize) this.GrdLabMch).BeginInit();
      ((ISupportInitialize) this.GrdLabMch_Sheet1).BeginInit();
      this.TabControl1.SuspendLayout();
      this.TabPage1.SuspendLayout();
      this.GroupBox2.SuspendLayout();
      this.SuspendLayout();
      this.BtnDel.Location = new Point(182, 9);
      this.BtnDel.Name = "BtnDel";
      this.BtnDel.Size = new Size(69, 38);
      this.BtnDel.TabIndex = 5;
      this.BtnDel.Text = "삭제(&D)";
      this.BtnDel.UseVisualStyleBackColor = true;
      ((Control) this.GrdLabMch).AccessibleDescription = "";
      ((Control) this.GrdLabMch).Location = new Point(12, 55);
      this.GrdLabMch.Name = "GrdLabMch";
      this.GrdLabMch.Sheets.AddRange(new SheetView[1]
      {
        this.GrdLabMch_Sheet1
      });
      ((Control) this.GrdLabMch).Size = new Size(890, 258);
      ((Control) this.GrdLabMch).TabIndex = 6;
      this.GrdLabMch_Sheet1.Reset();
      this.GrdLabMch_Sheet1.SheetName = "Sheet1";
      this.BtnSave.Location = new Point(97, 9);
      this.BtnSave.Name = "BtnSave";
      this.BtnSave.Size = new Size(79, 39);
      this.BtnSave.TabIndex = 8;
      this.BtnSave.Text = "저장(&S)";
      this.BtnSave.UseVisualStyleBackColor = true;
      this.BtnSearch.Location = new Point(22, 9);
      this.BtnSearch.Name = "BtnSearch";
      this.BtnSearch.Size = new Size(69, 40);
      this.BtnSearch.TabIndex = 7;
      this.BtnSearch.Text = "조회(&F)";
      this.BtnSearch.UseVisualStyleBackColor = true;
      this.TabControl1.Controls.Add((Control) this.TabPage1);
      this.TabControl1.Location = new Point(12, 319);
      this.TabControl1.Name = "TabControl1";
      this.TabControl1.SelectedIndex = 0;
      this.TabControl1.Size = new Size(890, 236);
      this.TabControl1.TabIndex = 9;
      this.TabPage1.Controls.Add((Control) this.GroupBox2);
      this.TabPage1.Location = new Point(4, 22);
      this.TabPage1.Name = "TabPage1";
      this.TabPage1.Padding = new Padding(3);
      this.TabPage1.Size = new Size(882, 210);
      this.TabPage1.TabIndex = 0;
      this.TabPage1.Text = "포트설정";
      this.TabPage1.UseVisualStyleBackColor = true;
      this.GroupBox2.Controls.Add((Control) this.Label4);
      this.GroupBox2.Controls.Add((Control) this.txtMchRmk);
      this.GroupBox2.Controls.Add((Control) this.Label3);
      this.GroupBox2.Controls.Add((Control) this.TxtUidCod);
      this.GroupBox2.Controls.Add((Control) this.Label2);
      this.GroupBox2.Controls.Add((Control) this.TxtShtNam);
      this.GroupBox2.Controls.Add((Control) this.Label1);
      this.GroupBox2.Controls.Add((Control) this.TxtMchNam);
      this.GroupBox2.Controls.Add((Control) this.Label7);
      this.GroupBox2.Controls.Add((Control) this.Label8);
      this.GroupBox2.Controls.Add((Control) this.Label9);
      this.GroupBox2.Controls.Add((Control) this.Label10);
      this.GroupBox2.Controls.Add((Control) this.Label11);
      this.GroupBox2.Controls.Add((Control) this.TxtMchCod);
      this.GroupBox2.Controls.Add((Control) this.Label12);
      this.GroupBox2.Controls.Add((Control) this.CboStopBit);
      this.GroupBox2.Controls.Add((Control) this.CboParity);
      this.GroupBox2.Controls.Add((Control) this.CboData);
      this.GroupBox2.Controls.Add((Control) this.CboBit);
      this.GroupBox2.Controls.Add((Control) this.CboPort);
      this.GroupBox2.Location = new Point(13, 6);
      this.GroupBox2.Name = "GroupBox2";
      this.GroupBox2.Size = new Size(843, 193);
      this.GroupBox2.TabIndex = 0;
      this.GroupBox2.TabStop = false;
      this.Label4.BackColor = Color.MistyRose;
      this.Label4.BorderStyle = BorderStyle.Fixed3D;
      this.Label4.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label4.Location = new Point(6, 153);
      this.Label4.Name = "Label4";
      this.Label4.Size = new Size(162, 24);
      this.Label4.TabIndex = 281;
      this.Label4.Text = "비고";
      this.Label4.TextAlign = ContentAlignment.MiddleCenter;
      this.txtMchRmk.Location = new Point(173, 153);
      this.txtMchRmk.Name = "txtMchRmk";
      this.txtMchRmk.Size = new Size(182, 21);
      this.txtMchRmk.TabIndex = 280;
      this.txtMchRmk.Text = "txtMchRmk";
      this.Label3.BackColor = Color.MistyRose;
      this.Label3.BorderStyle = BorderStyle.Fixed3D;
      this.Label3.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label3.Location = new Point(6, 122);
      this.Label3.Name = "Label3";
      this.Label3.Size = new Size(162, 24);
      this.Label3.TabIndex = 279;
      this.Label3.Text = "담당자";
      this.Label3.TextAlign = ContentAlignment.MiddleCenter;
      this.TxtUidCod.Location = new Point(173, 125);
      this.TxtUidCod.Name = "TxtUidCod";
      this.TxtUidCod.Size = new Size(182, 21);
      this.TxtUidCod.TabIndex = 278;
      this.TxtUidCod.Text = "TxtUidCod";
      this.Label2.BackColor = Color.MistyRose;
      this.Label2.BorderStyle = BorderStyle.Fixed3D;
      this.Label2.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label2.Location = new Point(6, 90);
      this.Label2.Name = "Label2";
      this.Label2.Size = new Size(162, 24);
      this.Label2.TabIndex = 277;
      this.Label2.Text = "약식명";
      this.Label2.TextAlign = ContentAlignment.MiddleCenter;
      this.TxtShtNam.Location = new Point(173, 93);
      this.TxtShtNam.Name = "TxtShtNam";
      this.TxtShtNam.Size = new Size(182, 21);
      this.TxtShtNam.TabIndex = 276;
      this.TxtShtNam.Text = "TxtShtNam";
      this.Label1.BackColor = Color.MistyRose;
      this.Label1.BorderStyle = BorderStyle.Fixed3D;
      this.Label1.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label1.Location = new Point(6, 53);
      this.Label1.Name = "Label1";
      this.Label1.Size = new Size(162, 24);
      this.Label1.TabIndex = 275;
      this.Label1.Text = "장비명";
      this.Label1.TextAlign = ContentAlignment.MiddleCenter;
      this.TxtMchNam.Location = new Point(173, 56);
      this.TxtMchNam.Name = "TxtMchNam";
      this.TxtMchNam.Size = new Size(182, 21);
      this.TxtMchNam.TabIndex = 274;
      this.TxtMchNam.Text = "TxtMchNam";
      this.Label7.BackColor = Color.MistyRose;
      this.Label7.BorderStyle = BorderStyle.Fixed3D;
      this.Label7.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label7.Location = new Point(6, 17);
      this.Label7.Name = "Label7";
      this.Label7.Size = new Size(162, 24);
      this.Label7.TabIndex = 273;
      this.Label7.Text = "장비코드";
      this.Label7.TextAlign = ContentAlignment.MiddleCenter;
      this.Label8.BackColor = Color.MistyRose;
      this.Label8.BorderStyle = BorderStyle.Fixed3D;
      this.Label8.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label8.Location = new Point(382, 150);
      this.Label8.Name = "Label8";
      this.Label8.Size = new Size(162, 24);
      this.Label8.TabIndex = 272;
      this.Label8.Text = "정지 비트(StopBit)";
      this.Label8.TextAlign = ContentAlignment.MiddleCenter;
      this.Label9.BackColor = Color.MistyRose;
      this.Label9.BorderStyle = BorderStyle.Fixed3D;
      this.Label9.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label9.Location = new Point(382, 118);
      this.Label9.Name = "Label9";
      this.Label9.Size = new Size(162, 24);
      this.Label9.TabIndex = 271;
      this.Label9.Text = "패리티(Parity Bit)";
      this.Label9.TextAlign = ContentAlignment.MiddleCenter;
      this.Label10.BackColor = Color.MistyRose;
      this.Label10.BorderStyle = BorderStyle.Fixed3D;
      this.Label10.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label10.Location = new Point(382, 85);
      this.Label10.Name = "Label10";
      this.Label10.Size = new Size(162, 24);
      this.Label10.TabIndex = 270;
      this.Label10.Text = "데이터 비트(Data Bit)";
      this.Label10.TextAlign = ContentAlignment.MiddleCenter;
      this.Label11.BackColor = Color.MistyRose;
      this.Label11.BorderStyle = BorderStyle.Fixed3D;
      this.Label11.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label11.Location = new Point(382, 52);
      this.Label11.Name = "Label11";
      this.Label11.Size = new Size(162, 24);
      this.Label11.TabIndex = 269;
      this.Label11.Text = "비트/초(BaudRate)";
      this.Label11.TextAlign = ContentAlignment.MiddleCenter;
      this.TxtMchCod.Location = new Point(173, 20);
      this.TxtMchCod.Name = "TxtMchCod";
      this.TxtMchCod.Size = new Size(182, 21);
      this.TxtMchCod.TabIndex = 268;
      this.TxtMchCod.Text = "TxtMchCod";
      this.Label12.BackColor = Color.MistyRose;
      this.Label12.BorderStyle = BorderStyle.Fixed3D;
      this.Label12.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label12.Location = new Point(382, 20);
      this.Label12.Name = "Label12";
      this.Label12.Size = new Size(162, 24);
      this.Label12.TabIndex = 266;
      this.Label12.Text = "통신포트(COMPORT)";
      this.Label12.TextAlign = ContentAlignment.MiddleCenter;
      this.CboStopBit.FormattingEnabled = true;
      this.CboStopBit.Location = new Point(550, 153);
      this.CboStopBit.Name = "CboStopBit";
      this.CboStopBit.Size = new Size(184, 20);
      this.CboStopBit.TabIndex = 4;
      this.CboStopBit.Text = "1";
      this.CboParity.FormattingEnabled = true;
      this.CboParity.Location = new Point(552, 122);
      this.CboParity.Name = "CboParity";
      this.CboParity.Size = new Size(182, 20);
      this.CboParity.TabIndex = 3;
      this.CboParity.Text = "없음";
      this.CboData.FormattingEnabled = true;
      this.CboData.Items.AddRange(new object[4]
      {
        (object) "8",
        (object) "5",
        (object) "6",
        (object) "7"
      });
      this.CboData.Location = new Point(551, 89);
      this.CboData.Name = "CboData";
      this.CboData.Size = new Size(183, 20);
      this.CboData.TabIndex = 2;
      this.CboData.Text = "8";
      this.CboBit.FormattingEnabled = true;
      this.CboBit.Items.AddRange(new object[8]
      {
        (object) "9600",
        (object) "19200",
        (object) "38400",
        (object) "57600",
        (object) "115200",
        (object) "230400",
        (object) "460800",
        (object) "921600"
      });
      this.CboBit.Location = new Point(551, 56);
      this.CboBit.Name = "CboBit";
      this.CboBit.Size = new Size(183, 20);
      this.CboBit.TabIndex = 1;
      this.CboBit.Text = "9600";
      this.CboPort.FormattingEnabled = true;
      this.CboPort.Items.AddRange(new object[9]
      {
        (object) "COM1",
        (object) "COM2",
        (object) "COM3",
        (object) "COM4",
        (object) "COM5",
        (object) "COM6",
        (object) "COM7",
        (object) "COM8",
        (object) "COM9"
      });
      this.CboPort.Location = new Point(552, 23);
      this.CboPort.Name = "CboPort";
      this.CboPort.Size = new Size(182, 20);
      this.CboPort.TabIndex = 0;
      this.CboPort.Text = "COM1";
      this.AutoScaleDimensions = new SizeF(7f, 12f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(912, 558);
      this.Controls.Add((Control) this.TabControl1);
      this.Controls.Add((Control) this.BtnSave);
      this.Controls.Add((Control) this.BtnSearch);
      this.Controls.Add((Control) this.GrdLabMch);
      this.Controls.Add((Control) this.BtnDel);
      this.Name = nameof (FrmLabMchMst);
      this.Text = "검사장비설정";
      ((ISupportInitialize) this.GrdLabMch).EndInit();
      ((ISupportInitialize) this.GrdLabMch_Sheet1).EndInit();
      this.TabControl1.ResumeLayout(false);
      this.TabPage1.ResumeLayout(false);
      this.GroupBox2.ResumeLayout(false);
      this.GroupBox2.PerformLayout();
      this.ResumeLayout(false);
    }

    internal virtual Button BtnDel
    {
      get => this._BtnDel;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.Button4_Click);
        Button btnDel1 = this._BtnDel;
        if (btnDel1 != null)
          btnDel1.Click -= eventHandler;
        this._BtnDel = value;
        Button btnDel2 = this._BtnDel;
        if (btnDel2 == null)
          return;
        btnDel2.Click += eventHandler;
      }
    }

    internal virtual FpSpread GrdLabMch
    {
      get => this._GrdLabMch;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler1 = new CellClickEventHandler((object) this, __methodptr(GrdLabMch_CellDoubleClick));
        LeaveCellEventHandler cellEventHandler = new LeaveCellEventHandler((object) this, __methodptr(GrdLabMch_LeaveCell));
        CellClickEventHandler clickEventHandler2 = new CellClickEventHandler((object) this, __methodptr(GrdLabMch_CellClick));
        FpSpread grdLabMch1 = this._GrdLabMch;
        if (grdLabMch1 != null)
        {
          grdLabMch1.CellDoubleClick -= clickEventHandler1;
          grdLabMch1.LeaveCell -= cellEventHandler;
          grdLabMch1.CellClick -= clickEventHandler2;
        }
        this._GrdLabMch = value;
        FpSpread grdLabMch2 = this._GrdLabMch;
        if (grdLabMch2 == null)
          return;
        grdLabMch2.CellDoubleClick += clickEventHandler1;
        grdLabMch2.LeaveCell += cellEventHandler;
        grdLabMch2.CellClick += clickEventHandler2;
      }
    }

    [field: AccessedThroughProperty("GrdLabMch_Sheet1")]
    internal virtual SheetView GrdLabMch_Sheet1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual Button BtnSave
    {
      get => this._BtnSave;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnSave_Click);
        Button btnSave1 = this._BtnSave;
        if (btnSave1 != null)
          btnSave1.Click -= eventHandler;
        this._BtnSave = value;
        Button btnSave2 = this._BtnSave;
        if (btnSave2 == null)
          return;
        btnSave2.Click += eventHandler;
      }
    }

    internal virtual Button BtnSearch
    {
      get => this._BtnSearch;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnSearch_Click);
        Button btnSearch1 = this._BtnSearch;
        if (btnSearch1 != null)
          btnSearch1.Click -= eventHandler;
        this._BtnSearch = value;
        Button btnSearch2 = this._BtnSearch;
        if (btnSearch2 == null)
          return;
        btnSearch2.Click += eventHandler;
      }
    }

    [field: AccessedThroughProperty("TabControl1")]
    internal virtual TabControl TabControl1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("TabPage1")]
    internal virtual TabPage TabPage1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("GroupBox2")]
    internal virtual GroupBox GroupBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label4")]
    internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox txtMchRmk
    {
      get => this._txtMchRmk;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        TextBox txtMchRmk1 = this._txtMchRmk;
        if (txtMchRmk1 != null)
        {
          txtMchRmk1.Enter -= eventHandler1;
          txtMchRmk1.Leave -= eventHandler2;
        }
        this._txtMchRmk = value;
        TextBox txtMchRmk2 = this._txtMchRmk;
        if (txtMchRmk2 == null)
          return;
        txtMchRmk2.Enter += eventHandler1;
        txtMchRmk2.Leave += eventHandler2;
      }
    }

    [field: AccessedThroughProperty("Label3")]
    internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox TxtUidCod
    {
      get => this._TxtUidCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        TextBox txtUidCod1 = this._TxtUidCod;
        if (txtUidCod1 != null)
        {
          txtUidCod1.Enter -= eventHandler1;
          txtUidCod1.Leave -= eventHandler2;
        }
        this._TxtUidCod = value;
        TextBox txtUidCod2 = this._TxtUidCod;
        if (txtUidCod2 == null)
          return;
        txtUidCod2.Enter += eventHandler1;
        txtUidCod2.Leave += eventHandler2;
      }
    }

    [field: AccessedThroughProperty("Label2")]
    internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox TxtShtNam
    {
      get => this._TxtShtNam;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        TextBox txtShtNam1 = this._TxtShtNam;
        if (txtShtNam1 != null)
        {
          txtShtNam1.Enter -= eventHandler1;
          txtShtNam1.Leave -= eventHandler2;
        }
        this._TxtShtNam = value;
        TextBox txtShtNam2 = this._TxtShtNam;
        if (txtShtNam2 == null)
          return;
        txtShtNam2.Enter += eventHandler1;
        txtShtNam2.Leave += eventHandler2;
      }
    }

    [field: AccessedThroughProperty("Label1")]
    internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox TxtMchNam
    {
      get => this._TxtMchNam;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        TextBox txtMchNam1 = this._TxtMchNam;
        if (txtMchNam1 != null)
        {
          txtMchNam1.Enter -= eventHandler1;
          txtMchNam1.Leave -= eventHandler2;
        }
        this._TxtMchNam = value;
        TextBox txtMchNam2 = this._TxtMchNam;
        if (txtMchNam2 == null)
          return;
        txtMchNam2.Enter += eventHandler1;
        txtMchNam2.Leave += eventHandler2;
      }
    }

    [field: AccessedThroughProperty("Label7")]
    internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label8")]
    internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label9")]
    internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label10")]
    internal virtual Label Label10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label11")]
    internal virtual Label Label11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox TxtMchCod
    {
      get => this._TxtMchCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_TextChanged);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler3 = new EventHandler(this.TxtMchCod_leave);
        TextBox txtMchCod1 = this._TxtMchCod;
        if (txtMchCod1 != null)
        {
          txtMchCod1.TextChanged -= eventHandler1;
          txtMchCod1.Enter -= eventHandler2;
          txtMchCod1.Leave -= eventHandler3;
        }
        this._TxtMchCod = value;
        TextBox txtMchCod2 = this._TxtMchCod;
        if (txtMchCod2 == null)
          return;
        txtMchCod2.TextChanged += eventHandler1;
        txtMchCod2.Enter += eventHandler2;
        txtMchCod2.Leave += eventHandler3;
      }
    }

    [field: AccessedThroughProperty("Label12")]
    internal virtual Label Label12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual ComboBox CboStopBit
    {
      get => this._CboStopBit;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        ComboBox cboStopBit1 = this._CboStopBit;
        if (cboStopBit1 != null)
        {
          cboStopBit1.Enter -= eventHandler1;
          cboStopBit1.Leave -= eventHandler2;
        }
        this._CboStopBit = value;
        ComboBox cboStopBit2 = this._CboStopBit;
        if (cboStopBit2 == null)
          return;
        cboStopBit2.Enter += eventHandler1;
        cboStopBit2.Leave += eventHandler2;
      }
    }

    internal virtual ComboBox CboParity
    {
      get => this._CboParity;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        ComboBox cboParity1 = this._CboParity;
        if (cboParity1 != null)
        {
          cboParity1.Enter -= eventHandler1;
          cboParity1.Leave -= eventHandler2;
        }
        this._CboParity = value;
        ComboBox cboParity2 = this._CboParity;
        if (cboParity2 == null)
          return;
        cboParity2.Enter += eventHandler1;
        cboParity2.Leave += eventHandler2;
      }
    }

    internal virtual ComboBox CboData
    {
      get => this._CboData;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        ComboBox cboData1 = this._CboData;
        if (cboData1 != null)
        {
          cboData1.Enter -= eventHandler1;
          cboData1.Leave -= eventHandler2;
        }
        this._CboData = value;
        ComboBox cboData2 = this._CboData;
        if (cboData2 == null)
          return;
        cboData2.Enter += eventHandler1;
        cboData2.Leave += eventHandler2;
      }
    }

    internal virtual ComboBox CboBit
    {
      get => this._CboBit;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        ComboBox cboBit1 = this._CboBit;
        if (cboBit1 != null)
        {
          cboBit1.Enter -= eventHandler1;
          cboBit1.Leave -= eventHandler2;
        }
        this._CboBit = value;
        ComboBox cboBit2 = this._CboBit;
        if (cboBit2 == null)
          return;
        cboBit2.Enter += eventHandler1;
        cboBit2.Leave += eventHandler2;
      }
    }

    internal virtual ComboBox CboPort
    {
      get => this._CboPort;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_leave);
        ComboBox cboPort1 = this._CboPort;
        if (cboPort1 != null)
        {
          cboPort1.Enter -= eventHandler1;
          cboPort1.Leave -= eventHandler2;
        }
        this._CboPort = value;
        ComboBox cboPort2 = this._CboPort;
        if (cboPort2 == null)
          return;
        cboPort2.Enter += eventHandler1;
        cboPort2.Leave += eventHandler2;
      }
    }

    static FrmLabMchMst()
    {
      FrmLabMchMst.htDbBit.Add((object) "None", (object) "0");
      FrmLabMchMst.htDbBit.Add((object) "One", (object) "1");
      FrmLabMchMst.htDbBit.Add((object) "OnePointFive", (object) "1.5");
      FrmLabMchMst.htDbBit.Add((object) "Two", (object) "2");
      FrmLabMchMst.htDbPty = new Hashtable();
      FrmLabMchMst.htDbPty.Add((object) "Even", (object) "짝수");
      FrmLabMchMst.htDbPty.Add((object) "Mark", (object) "표시");
      FrmLabMchMst.htDbPty.Add((object) "None", (object) "없음");
      FrmLabMchMst.htDbPty.Add((object) "Odd", (object) "홀수");
      FrmLabMchMst.htDbPty.Add((object) "Space", (object) "공백");
    }

    private void BtnSearch_Click(object sender, EventArgs e) => this.Load_LabMchData();

    private void Load_LabMchData()
    {
      try
      {
        ClsLabMchMst clsLabMchMst = new ClsLabMchMst();
        DataTable dataTable = new DataTable();
        DataSet dataSet1 = new DataSet();
        DataSet dataSet2 = clsLabMchMst.Road_MchMst();
        DataTable table = dataSet2.Tables[0];
        clsLabMchMst.Dispose();
        this.GrdLabMch.Sheets[0].RowCount = dataSet2.Tables[0].Rows.Count;
        int num1 = checked (table.Rows.Count - 1);
        int num2 = 0;
        while (num2 <= num1)
        {
          SheetView sheet = this.GrdLabMch.Sheets[0];
          int index;
          sheet.SetValue(num2, 0, RuntimeHelpers.GetObjectValue(table.Rows[index]["LabMchCod"]));
          sheet.SetValue(num2, 1, (object) table.Rows[index]["LabMchNam"].ToString());
          sheet.SetValue(num2, 2, (object) table.Rows[index]["LabMchShtNam"].ToString());
          sheet.SetValue(num2, 3, (object) table.Rows[index]["LabMchUidCod"].ToString());
          sheet.SetValue(num2, 4, (object) table.Rows[index]["LabMchDev"].ToString());
          sheet.SetValue(num2, 5, (object) table.Rows[index]["LabMchBps"].ToString());
          sheet.SetValue(num2, 6, (object) table.Rows[index]["LabMchDat"].ToString());
          this.dePTY.Key = (object) table.Rows[index]["LabMchPar"].ToString();
          string str1 = Conversions.ToString(FrmLabMchMst.htDbPty[RuntimeHelpers.GetObjectValue(this.dePTY.Key)]);
          sheet.SetValue(num2, 7, (object) str1);
          this.deBit.Key = (object) table.Rows[index]["LabMchsto"].ToString();
          string str2 = Conversions.ToString(FrmLabMchMst.htDbBit[(object) table.Rows[index]["LabMchSto"].ToString()]);
          sheet.SetValue(num2, 8, (object) str2);
          sheet.SetValue(num2, 9, (object) table.Rows[index]["LabMchRmk"].ToString());
          checked { ++index; }
          checked { ++num2; }
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
        ProjectData.ClearProjectError();
      }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
      if (!this.InputBox_Check())
        return;
      try
      {
        ClsLabMchMst clsLabMchMst = new ClsLabMchMst();
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) MessageBox.Show(Strings.Trim(this.TxtMchNam.Text.Trim()) + "저장하시겠습니까?", "검사장비등록", MessageBoxButtons.YesNo, MessageBoxIcon.Question), (object) MsgBoxResult.No, false))
        {
          this.TxtMchCod.Focus();
        }
        else
        {
          this.dePTY.Value = (object) this.CboParity.Text;
          foreach (object obj in FrmLabMchMst.htDbPty)
          {
            this.dePTY = obj != null ? (DictionaryEntry) obj : new DictionaryEntry();
            if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(this.dePTY.Value, (object) this.CboParity.Text, false))
              this.sParity = Conversions.ToString(this.dePTY.Key);
          }
          this.deBit.Value = (object) this.CboStopBit.Text;
          foreach (object obj in FrmLabMchMst.htDbBit)
          {
            this.deBit = obj != null ? (DictionaryEntry) obj : new DictionaryEntry();
            if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(this.deBit.Value, (object) this.CboStopBit.Text, false))
              this.sStopBit = Conversions.ToString(this.deBit.Key);
          }
          clsLabMchMst.Save_LabMchMst(this.LabMchInfo);
          this.Load_LabMchData();
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private bool InputBox_Check()
    {
      bool flag = false;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(this.TxtMchCod.Text), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "장비코드를 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtMchCod.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(this.TxtMchNam.Text), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "장비명을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtMchNam.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.CboPort.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "통신포트를 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.CboPort.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.CboBit.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "통신비트을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.CboBit.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.CboData.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "통신데이타을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.CboData.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.CboStopBit.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "정지비트를 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.CboStopBit.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.CboParity.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "패리티를 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.CboParity.Focus();
      }
      else
        flag = true;
      return flag;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      this.BaseInitLabMchSpread();
      this.Clear_txtList();
      foreach (object obj in FrmLabMchMst.htDbPty)
      {
        this.dePTY = obj != null ? (DictionaryEntry) obj : new DictionaryEntry();
        this.CboParity.Items.Add(RuntimeHelpers.GetObjectValue(this.dePTY.Value));
      }
      foreach (object obj in FrmLabMchMst.htDbBit)
      {
        this.deBit = obj != null ? (DictionaryEntry) obj : new DictionaryEntry();
        this.CboStopBit.Items.Add(RuntimeHelpers.GetObjectValue(this.deBit.Value));
      }
      this.Load_LabMchData();
    }

    private void GrdLabMch_CellDoubleClick(object sender, CellClickEventArgs e)
    {
      if (e.ColumnHeader)
        return;
      this.Clear_txtList();
      SheetView sheet = this.GrdLabMch.Sheets[0];
      this.TxtMchCod.Text = sheet.Cells[e.Row, 0].Text.Trim();
      this.TxtMchNam.Text = sheet.Cells[e.Row, 1].Text.Trim();
      this.TxtShtNam.Text = sheet.Cells[e.Row, 2].Text.Trim();
      this.TxtUidCod.Text = sheet.Cells[e.Row, 3].Text.Trim();
      this.txtMchRmk.Text = sheet.Cells[e.Row, 9].Text.Trim();
      this.CboPort.Text = sheet.Cells[e.Row, 4].Text.Trim();
      this.CboBit.Text = sheet.Cells[e.Row, 5].Text.Trim();
      this.CboData.Text = sheet.Cells[e.Row, 6].Text.Trim();
      this.CboParity.Text = sheet.Cells[e.Row, 7].Text.Trim();
      this.CboStopBit.Text = sheet.Cells[e.Row, 8].Text.Trim();
    }

    private void Clear_txtList()
    {
      this.TxtMchCod.Clear();
      this.TxtMchNam.Clear();
      this.TxtShtNam.Clear();
      this.TxtUidCod.Clear();
      this.txtMchRmk.Clear();
    }

    public LabMchMstRec LabMchInfo
    {
      get => new LabMchMstRec(Strings.Trim(this.TxtMchCod.Text), Strings.Trim(this.TxtMchNam.Text), Strings.Trim(this.TxtShtNam.Text), Strings.Trim(this.TxtUidCod.Text), Strings.Trim(this.CboPort.Text), Strings.Trim(this.CboBit.Text), Strings.Trim(this.sParity), Strings.Trim(this.CboData.Text), Strings.Trim(this.sStopBit), Strings.Trim(this.txtMchRmk.Text));
      set
      {
        this.TxtMchCod.Text = value.MchCod;
        this.TxtMchNam.Text = value.MchNam;
        this.TxtShtNam.Text = value.MchShtNam;
        this.TxtUidCod.Text = value.MchUidCod;
        this.CboPort.Text = value.MchDev;
        this.CboBit.Text = value.MchBps;
        this.sParity = value.MchPar;
        this.CboData.Text = value.MchDat;
        this.sStopBit = value.MchSto;
        this.txtMchRmk.Text = value.MchRmk;
      }
    }

    public void BaseInitLabMchSpread()
    {
      StyleInfo styleInfo = new StyleInfo();
      DefaultSkins.GetAt(14).Apply(this.GrdLabMch.Sheets[0]);
      this.GrdLabMch.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.GrdLabMch.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      SheetView sheet = this.GrdLabMch.Sheets[0];
      sheet.AlternatingRows[0].BackColor = Color.White;
      sheet.ColumnCount = 10;
      sheet.OperationMode = (OperationMode) 2;
      styleInfo.Reset();
      styleInfo.Font = new Font("맑은 고딕", 12f);
      styleInfo.CellType = (ICellType) new TextCellType();
      sheet.Columns[0].Label = "장비코드";
      sheet.Columns[0].Width = 80f;
      sheet.Columns[0].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[0].AllowAutoSort = true;
      sheet.Columns[0].BackColor = Color.Linen;
      sheet.Columns[1].Label = "장비명";
      sheet.Columns[1].Width = 150f;
      sheet.Columns[1].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[1].AllowAutoSort = true;
      sheet.Columns[1].BackColor = Color.Linen;
      sheet.Columns[2].Label = "약식명";
      sheet.Columns[2].Width = 80f;
      sheet.Columns[2].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[2].AllowAutoSort = true;
      sheet.Columns[3].Label = "담당자";
      sheet.Columns[3].Width = 50f;
      sheet.Columns[3].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[4].Label = "통신포트";
      sheet.Columns[4].Width = 80f;
      sheet.Columns[4].HorizontalAlignment = (CellHorizontalAlignment) 3;
      sheet.Columns[5].Label = "비트/초";
      sheet.Columns[5].Width = 80f;
      sheet.Columns[5].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[6].Label = "데이타비트";
      sheet.Columns[6].Width = 80f;
      sheet.Columns[6].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[7].Label = "패리티";
      sheet.Columns[7].Width = 80f;
      sheet.Columns[7].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[8].Label = "정지비트";
      sheet.Columns[8].Width = 70f;
      sheet.Columns[8].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[9].Label = "비고";
      sheet.Columns[9].Width = 80f;
      sheet.Columns[9].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[9].BackColor = Color.Azure;
    }

    private void Button4_Click(object sender, EventArgs e)
    {
      try
      {
        ClsLabMchMst clsLabMchMst = new ClsLabMchMst();
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) MessageBox.Show(Strings.Trim(this.TxtMchNam.Text.Trim()) + "삭제하시겠습니까?", "검사장비등록", MessageBoxButtons.YesNo, MessageBoxIcon.Question), (object) MsgBoxResult.No, false))
        {
          this.TxtMchCod.Focus();
        }
        else
        {
          clsLabMchMst.del_LabMchMst(this.TxtMchCod.Text.Trim());
          this.Load_LabMchData();
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
    }

    private void GrdLabMch_LeaveCell(object sender, LeaveCellEventArgs e) => ModFarPoint4vb.ChangeFont(this.GrdLabMch.ActiveSheet, e.Row, e.NewRow);

    private void GrdLabMch_CellClick(object sender, CellClickEventArgs e)
    {
    }

    private void TxtMchCod_TextChanged(object sender, EventArgs e)
    {
    }

    private void TxtMchCod_Enter(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.LightYellow
    }, (string[]) null, (Type[]) null);

    private void TxtMchCod_leave(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.White
    }, (string[]) null, (Type[]) null);
  }
}
