// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.FrmMchCodMst
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using FarPoint.Win.Spread;
using FarPoint.Win.Spread.CellType;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace CBC_BC3600_METRO_
{
  [DesignerGenerated]
  public class FrmMchCodMst : Form
  {
    private IContainer components;
    private string sCLabMch;

    public FrmMchCodMst()
    {
      this.Load += new EventHandler(this.FrmMchCodMst_Load);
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
      this.Label9 = new Label();
      this.CboLabMch = new ComboBox();
      this.BtnSave = new Button();
      this.BtnSearch = new Button();
      this.BtnDel = new Button();
      this.GrdMchCod = new FpSpread();
      this.GrdMchCod_Sheet1 = new SheetView();
      this.SplitContainer1 = new SplitContainer();
      this.Label12 = new Label();
      this.Label13 = new Label();
      this.txtMchFHigh = new TextBox();
      this.txtMchFLow = new TextBox();
      this.Label10 = new Label();
      this.Label11 = new Label();
      this.txtMchHigh = new TextBox();
      this.txtMchLow = new TextBox();
      this.Label8 = new Label();
      this.Label5 = new Label();
      this.Label6 = new Label();
      this.Label4 = new Label();
      this.Label3 = new Label();
      this.Label2 = new Label();
      this.Label1 = new Label();
      this.Label7 = new Label();
      this.TxtLabGup = new TextBox();
      this.TxtLabUnt = new TextBox();
      this.txtLabPlc = new TextBox();
      this.TxtLabNam = new TextBox();
      this.TxtMchPos = new TextBox();
      this.TxtTstCod = new TextBox();
      this.TxtLabCod = new TextBox();
      this.TxtMchCod = new TextBox();
      ((ISupportInitialize) this.GrdMchCod).BeginInit();
      ((ISupportInitialize) this.GrdMchCod_Sheet1).BeginInit();
      this.SplitContainer1.BeginInit();
      this.SplitContainer1.Panel1.SuspendLayout();
      this.SplitContainer1.Panel2.SuspendLayout();
      this.SplitContainer1.SuspendLayout();
      this.SuspendLayout();
      this.Label9.BackColor = Color.MistyRose;
      this.Label9.BorderStyle = BorderStyle.Fixed3D;
      this.Label9.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label9.Location = new Point(22, 17);
      this.Label9.Name = "Label9";
      this.Label9.Size = new Size(73, 24);
      this.Label9.TabIndex = 291;
      this.Label9.Text = "장비코드";
      this.Label9.TextAlign = ContentAlignment.MiddleCenter;
      this.CboLabMch.Font = new Font("굴림", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      this.CboLabMch.FormattingEnabled = true;
      this.CboLabMch.Location = new Point(101, 19);
      this.CboLabMch.Name = "CboLabMch";
      this.CboLabMch.Size = new Size(129, 24);
      this.CboLabMch.TabIndex = 287;
      this.CboLabMch.Text = "**선택**";
      this.BtnSave.Location = new Point(322, 9);
      this.BtnSave.Name = "BtnSave";
      this.BtnSave.Size = new Size(80, 40);
      this.BtnSave.TabIndex = 288;
      this.BtnSave.Text = "저장(&S)";
      this.BtnSave.UseVisualStyleBackColor = true;
      this.BtnSearch.Location = new Point(236, 9);
      this.BtnSearch.Name = "BtnSearch";
      this.BtnSearch.Size = new Size(80, 40);
      this.BtnSearch.TabIndex = 289;
      this.BtnSearch.Text = "조회(&F)";
      this.BtnSearch.UseVisualStyleBackColor = true;
      this.BtnDel.Location = new Point(408, 9);
      this.BtnDel.Name = "BtnDel";
      this.BtnDel.Size = new Size(80, 40);
      this.BtnDel.TabIndex = 290;
      this.BtnDel.TabStop = false;
      this.BtnDel.Text = "삭제(&D)";
      this.BtnDel.UseVisualStyleBackColor = true;
      ((Control) this.GrdMchCod).AccessibleDescription = "";
      ((Control) this.GrdMchCod).Dock = DockStyle.Top;
      ((Control) this.GrdMchCod).Location = new Point(0, 0);
      this.GrdMchCod.Name = "GrdMchCod";
      this.GrdMchCod.Sheets.AddRange(new SheetView[1]
      {
        this.GrdMchCod_Sheet1
      });
      ((Control) this.GrdMchCod).Size = new Size(984, 439);
      ((Control) this.GrdMchCod).TabIndex = 292;
      this.GrdMchCod_Sheet1.Reset();
      this.GrdMchCod_Sheet1.SheetName = "Sheet1";
      this.SplitContainer1.Dock = DockStyle.Fill;
      this.SplitContainer1.Location = new Point(0, 0);
      this.SplitContainer1.Name = "SplitContainer1";
      this.SplitContainer1.Orientation = Orientation.Horizontal;
      this.SplitContainer1.Panel1.Controls.Add((Control) this.Label9);
      this.SplitContainer1.Panel1.Controls.Add((Control) this.BtnDel);
      this.SplitContainer1.Panel1.Controls.Add((Control) this.BtnSearch);
      this.SplitContainer1.Panel1.Controls.Add((Control) this.CboLabMch);
      this.SplitContainer1.Panel1.Controls.Add((Control) this.BtnSave);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label12);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label13);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.txtMchFHigh);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.txtMchFLow);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label10);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label11);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.txtMchHigh);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.txtMchLow);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label8);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label5);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label6);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label4);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label3);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label2);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label1);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.Label7);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtLabGup);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtLabUnt);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.txtLabPlc);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtLabNam);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtMchPos);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtTstCod);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtLabCod);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.TxtMchCod);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.GrdMchCod);
      this.SplitContainer1.Size = new Size(984, 654);
      this.SplitContainer1.SplitterDistance = 53;
      this.SplitContainer1.TabIndex = 293;
      this.Label12.BackColor = Color.LightGreen;
      this.Label12.BorderStyle = BorderStyle.Fixed3D;
      this.Label12.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label12.Location = new Point(635, 545);
      this.Label12.Name = "Label12";
      this.Label12.Size = new Size(116, 24);
      this.Label12.TabIndex = 318;
      this.Label12.Text = "참고치여하이";
      this.Label12.TextAlign = ContentAlignment.MiddleCenter;
      this.Label13.BackColor = Color.LightGreen;
      this.Label13.BorderStyle = BorderStyle.Fixed3D;
      this.Label13.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label13.Location = new Point(635, 515);
      this.Label13.Name = "Label13";
      this.Label13.Size = new Size(116, 24);
      this.Label13.TabIndex = 317;
      this.Label13.Text = "참고치여로우";
      this.Label13.TextAlign = ContentAlignment.MiddleCenter;
      this.txtMchFHigh.Location = new Point(757, 547);
      this.txtMchFHigh.Name = "txtMchFHigh";
      this.txtMchFHigh.Size = new Size(132, 21);
      this.txtMchFHigh.TabIndex = 316;
      this.txtMchFLow.Location = new Point(757, 517);
      this.txtMchFLow.Name = "txtMchFLow";
      this.txtMchFLow.Size = new Size(132, 21);
      this.txtMchFLow.TabIndex = 315;
      this.Label10.BackColor = Color.MistyRose;
      this.Label10.BorderStyle = BorderStyle.Fixed3D;
      this.Label10.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label10.Location = new Point(635, 488);
      this.Label10.Name = "Label10";
      this.Label10.Size = new Size(116, 24);
      this.Label10.TabIndex = 314;
      this.Label10.Text = "참고치하이";
      this.Label10.TextAlign = ContentAlignment.MiddleCenter;
      this.Label11.BackColor = Color.MistyRose;
      this.Label11.BorderStyle = BorderStyle.Fixed3D;
      this.Label11.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label11.Location = new Point(635, 458);
      this.Label11.Name = "Label11";
      this.Label11.Size = new Size(116, 24);
      this.Label11.TabIndex = 313;
      this.Label11.Text = "참고치로우";
      this.Label11.TextAlign = ContentAlignment.MiddleCenter;
      this.txtMchHigh.Location = new Point(757, 490);
      this.txtMchHigh.Name = "txtMchHigh";
      this.txtMchHigh.Size = new Size(132, 21);
      this.txtMchHigh.TabIndex = 312;
      this.txtMchLow.Location = new Point(757, 460);
      this.txtMchLow.Name = "txtMchLow";
      this.txtMchLow.Size = new Size(132, 21);
      this.txtMchLow.TabIndex = 311;
      this.Label8.BackColor = Color.MistyRose;
      this.Label8.BorderStyle = BorderStyle.Fixed3D;
      this.Label8.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label8.Location = new Point(344, 485);
      this.Label8.Name = "Label8";
      this.Label8.Size = new Size(116, 24);
      this.Label8.TabIndex = 310;
      this.Label8.Text = "결과단위";
      this.Label8.TextAlign = ContentAlignment.MiddleCenter;
      this.Label5.BackColor = Color.MistyRose;
      this.Label5.BorderStyle = BorderStyle.Fixed3D;
      this.Label5.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label5.Location = new Point(344, 545);
      this.Label5.Name = "Label5";
      this.Label5.Size = new Size(116, 24);
      this.Label5.TabIndex = 309;
      this.Label5.Text = "그룹코드(OCS)";
      this.Label5.TextAlign = ContentAlignment.MiddleCenter;
      this.Label6.BackColor = Color.MistyRose;
      this.Label6.BorderStyle = BorderStyle.Fixed3D;
      this.Label6.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label6.Location = new Point(34, 542);
      this.Label6.Name = "Label6";
      this.Label6.Size = new Size(116, 24);
      this.Label6.TabIndex = 308;
      this.Label6.Text = "검사명칭";
      this.Label6.TextAlign = ContentAlignment.MiddleCenter;
      this.Label4.BackColor = Color.MistyRose;
      this.Label4.BorderStyle = BorderStyle.Fixed3D;
      this.Label4.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label4.Location = new Point(344, 458);
      this.Label4.Name = "Label4";
      this.Label4.Size = new Size(116, 24);
      this.Label4.TabIndex = 307;
      this.Label4.Text = "결과순서";
      this.Label4.TextAlign = ContentAlignment.MiddleCenter;
      this.Label3.BackColor = Color.MistyRose;
      this.Label3.BorderStyle = BorderStyle.Fixed3D;
      this.Label3.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label3.Location = new Point(34, 482);
      this.Label3.Name = "Label3";
      this.Label3.Size = new Size(116, 24);
      this.Label3.TabIndex = 306;
      this.Label3.Text = "검사코드(OCS)";
      this.Label3.TextAlign = ContentAlignment.MiddleCenter;
      this.Label2.BackColor = Color.MistyRose;
      this.Label2.BorderStyle = BorderStyle.Fixed3D;
      this.Label2.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label2.Location = new Point(344, 515);
      this.Label2.Name = "Label2";
      this.Label2.Size = new Size(116, 24);
      this.Label2.TabIndex = 305;
      this.Label2.Text = "결과자리수";
      this.Label2.TextAlign = ContentAlignment.MiddleCenter;
      this.Label1.BackColor = Color.MistyRose;
      this.Label1.BorderStyle = BorderStyle.Fixed3D;
      this.Label1.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label1.Location = new Point(34, 512);
      this.Label1.Name = "Label1";
      this.Label1.Size = new Size(116, 24);
      this.Label1.TabIndex = 304;
      this.Label1.Text = "검사코드(장비)";
      this.Label1.TextAlign = ContentAlignment.MiddleCenter;
      this.Label7.BackColor = Color.MistyRose;
      this.Label7.BorderStyle = BorderStyle.Fixed3D;
      this.Label7.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.Label7.Location = new Point(34, 455);
      this.Label7.Name = "Label7";
      this.Label7.Size = new Size(116, 24);
      this.Label7.TabIndex = 303;
      this.Label7.Text = "장비코드";
      this.Label7.TextAlign = ContentAlignment.MiddleCenter;
      this.TxtLabGup.Location = new Point(466, 545);
      this.TxtLabGup.Name = "TxtLabGup";
      this.TxtLabGup.Size = new Size(163, 21);
      this.TxtLabGup.TabIndex = 301;
      this.TxtLabGup.Text = "txtLabGup";
      this.TxtLabUnt.Location = new Point(466, 488);
      this.TxtLabUnt.Name = "TxtLabUnt";
      this.TxtLabUnt.Size = new Size(163, 21);
      this.TxtLabUnt.TabIndex = 299;
      this.TxtLabUnt.Text = "txtLabUnt";
      this.txtLabPlc.Location = new Point(466, 515);
      this.txtLabPlc.Name = "txtLabPlc";
      this.txtLabPlc.Size = new Size(163, 21);
      this.txtLabPlc.TabIndex = 300;
      this.txtLabPlc.Text = "txtLabPlc";
      this.TxtLabNam.Location = new Point(156, 545);
      this.TxtLabNam.Name = "TxtLabNam";
      this.TxtLabNam.Size = new Size(182, 21);
      this.TxtLabNam.TabIndex = 297;
      this.TxtLabNam.Text = "txtLabNam";
      this.TxtMchPos.Location = new Point(466, 458);
      this.TxtMchPos.Name = "TxtMchPos";
      this.TxtMchPos.Size = new Size(163, 21);
      this.TxtMchPos.TabIndex = 298;
      this.TxtMchPos.Text = "TxtMchPos";
      this.TxtTstCod.Location = new Point(156, 512);
      this.TxtTstCod.Name = "TxtTstCod";
      this.TxtTstCod.Size = new Size(182, 21);
      this.TxtTstCod.TabIndex = 295;
      this.TxtTstCod.Text = "TxtTstCod";
      this.TxtLabCod.Location = new Point(156, 485);
      this.TxtLabCod.Name = "TxtLabCod";
      this.TxtLabCod.Size = new Size(182, 21);
      this.TxtLabCod.TabIndex = 296;
      this.TxtLabCod.Text = "TxtLabCod";
      this.TxtMchCod.Location = new Point(156, 458);
      this.TxtMchCod.Name = "TxtMchCod";
      this.TxtMchCod.Size = new Size(182, 21);
      this.TxtMchCod.TabIndex = 302;
      this.TxtMchCod.TabStop = false;
      this.TxtMchCod.Text = "TxtMchCod";
      this.AutoScaleDimensions = new SizeF(7f, 12f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(984, 654);
      this.Controls.Add((Control) this.SplitContainer1);
      this.Name = nameof (FrmMchCodMst);
      this.Text = "검사코드매칭";
      ((ISupportInitialize) this.GrdMchCod).EndInit();
      ((ISupportInitialize) this.GrdMchCod_Sheet1).EndInit();
      this.SplitContainer1.Panel1.ResumeLayout(false);
      this.SplitContainer1.Panel2.ResumeLayout(false);
      this.SplitContainer1.Panel2.PerformLayout();
      this.SplitContainer1.EndInit();
      this.SplitContainer1.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    [field: AccessedThroughProperty("Label9")]
    internal virtual Label Label9 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual ComboBox CboLabMch
    {
      get => this._CboLabMch;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.CboLabMch_SelectedIndexChanged);
        ComboBox cboLabMch1 = this._CboLabMch;
        if (cboLabMch1 != null)
          cboLabMch1.SelectedIndexChanged -= eventHandler;
        this._CboLabMch = value;
        ComboBox cboLabMch2 = this._CboLabMch;
        if (cboLabMch2 == null)
          return;
        cboLabMch2.SelectedIndexChanged += eventHandler;
      }
    }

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

    internal virtual Button BtnDel
    {
      get => this._BtnDel;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnDel_Click);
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

    internal virtual FpSpread GrdMchCod
    {
      get => this._GrdMchCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler = new CellClickEventHandler((object) this, __methodptr(FpSpread1_CellDoubleClick));
        LeaveCellEventHandler cellEventHandler = new LeaveCellEventHandler((object) this, __methodptr(GrdMchCod_LeaveCell));
        FpSpread grdMchCod1 = this._GrdMchCod;
        if (grdMchCod1 != null)
        {
          grdMchCod1.CellDoubleClick -= clickEventHandler;
          grdMchCod1.LeaveCell -= cellEventHandler;
        }
        this._GrdMchCod = value;
        FpSpread grdMchCod2 = this._GrdMchCod;
        if (grdMchCod2 == null)
          return;
        grdMchCod2.CellDoubleClick += clickEventHandler;
        grdMchCod2.LeaveCell += cellEventHandler;
      }
    }

    [field: AccessedThroughProperty("GrdMchCod_Sheet1")]
    internal virtual SheetView GrdMchCod_Sheet1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("SplitContainer1")]
    internal virtual SplitContainer SplitContainer1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label12")]
    internal virtual Label Label12 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label13")]
    internal virtual Label Label13 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("txtMchFHigh")]
    internal virtual TextBox txtMchFHigh { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("txtMchFLow")]
    internal virtual TextBox txtMchFLow { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label10")]
    internal virtual Label Label10 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label11")]
    internal virtual Label Label11 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("txtMchHigh")]
    internal virtual TextBox txtMchHigh { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("txtMchLow")]
    internal virtual TextBox txtMchLow { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label8")]
    internal virtual Label Label8 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label5")]
    internal virtual Label Label5 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label6")]
    internal virtual Label Label6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label4")]
    internal virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label3")]
    internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label2")]
    internal virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label1")]
    internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label7")]
    internal virtual Label Label7 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TextBox TxtLabGup
    {
      get => this._TxtLabGup;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtLabGup1 = this._TxtLabGup;
        if (txtLabGup1 != null)
        {
          txtLabGup1.Enter -= eventHandler1;
          txtLabGup1.Leave -= eventHandler2;
        }
        this._TxtLabGup = value;
        TextBox txtLabGup2 = this._TxtLabGup;
        if (txtLabGup2 == null)
          return;
        txtLabGup2.Enter += eventHandler1;
        txtLabGup2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtLabUnt
    {
      get => this._TxtLabUnt;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtLabUnt_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtLabUnt1 = this._TxtLabUnt;
        if (txtLabUnt1 != null)
        {
          txtLabUnt1.KeyDown -= keyEventHandler;
          txtLabUnt1.Enter -= eventHandler1;
          txtLabUnt1.Leave -= eventHandler2;
        }
        this._TxtLabUnt = value;
        TextBox txtLabUnt2 = this._TxtLabUnt;
        if (txtLabUnt2 == null)
          return;
        txtLabUnt2.KeyDown += keyEventHandler;
        txtLabUnt2.Enter += eventHandler1;
        txtLabUnt2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox txtLabPlc
    {
      get => this._txtLabPlc;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.txtLabPlc_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtLabPlc1 = this._txtLabPlc;
        if (txtLabPlc1 != null)
        {
          txtLabPlc1.KeyDown -= keyEventHandler;
          txtLabPlc1.Enter -= eventHandler1;
          txtLabPlc1.Leave -= eventHandler2;
        }
        this._txtLabPlc = value;
        TextBox txtLabPlc2 = this._txtLabPlc;
        if (txtLabPlc2 == null)
          return;
        txtLabPlc2.KeyDown += keyEventHandler;
        txtLabPlc2.Enter += eventHandler1;
        txtLabPlc2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtLabNam
    {
      get => this._TxtLabNam;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtLabNam_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtLabNam1 = this._TxtLabNam;
        if (txtLabNam1 != null)
        {
          txtLabNam1.KeyDown -= keyEventHandler;
          txtLabNam1.Enter -= eventHandler1;
          txtLabNam1.Leave -= eventHandler2;
        }
        this._TxtLabNam = value;
        TextBox txtLabNam2 = this._TxtLabNam;
        if (txtLabNam2 == null)
          return;
        txtLabNam2.KeyDown += keyEventHandler;
        txtLabNam2.Enter += eventHandler1;
        txtLabNam2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtMchPos
    {
      get => this._TxtMchPos;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtMchPos_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtMchPos1 = this._TxtMchPos;
        if (txtMchPos1 != null)
        {
          txtMchPos1.KeyDown -= keyEventHandler;
          txtMchPos1.Enter -= eventHandler1;
          txtMchPos1.Leave -= eventHandler2;
        }
        this._TxtMchPos = value;
        TextBox txtMchPos2 = this._TxtMchPos;
        if (txtMchPos2 == null)
          return;
        txtMchPos2.KeyDown += keyEventHandler;
        txtMchPos2.Enter += eventHandler1;
        txtMchPos2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtTstCod
    {
      get => this._TxtTstCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtTstCod_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtTstCod1 = this._TxtTstCod;
        if (txtTstCod1 != null)
        {
          txtTstCod1.KeyDown -= keyEventHandler;
          txtTstCod1.Enter -= eventHandler1;
          txtTstCod1.Leave -= eventHandler2;
        }
        this._TxtTstCod = value;
        TextBox txtTstCod2 = this._TxtTstCod;
        if (txtTstCod2 == null)
          return;
        txtTstCod2.KeyDown += keyEventHandler;
        txtTstCod2.Enter += eventHandler1;
        txtTstCod2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtLabCod
    {
      get => this._TxtLabCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtLabCod_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtLabCod1 = this._TxtLabCod;
        if (txtLabCod1 != null)
        {
          txtLabCod1.KeyDown -= keyEventHandler;
          txtLabCod1.Enter -= eventHandler1;
          txtLabCod1.Leave -= eventHandler2;
        }
        this._TxtLabCod = value;
        TextBox txtLabCod2 = this._TxtLabCod;
        if (txtLabCod2 == null)
          return;
        txtLabCod2.KeyDown += keyEventHandler;
        txtLabCod2.Enter += eventHandler1;
        txtLabCod2.Leave += eventHandler2;
      }
    }

    internal virtual TextBox TxtMchCod
    {
      get => this._TxtMchCod;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.TxtMchCod_KeyDown);
        EventHandler eventHandler1 = new EventHandler(this.TxtMchCod_Enter);
        EventHandler eventHandler2 = new EventHandler(this.TxtMchCod_Leave);
        TextBox txtMchCod1 = this._TxtMchCod;
        if (txtMchCod1 != null)
        {
          txtMchCod1.KeyDown -= keyEventHandler;
          txtMchCod1.Enter -= eventHandler1;
          txtMchCod1.Leave -= eventHandler2;
        }
        this._TxtMchCod = value;
        TextBox txtMchCod2 = this._TxtMchCod;
        if (txtMchCod2 == null)
          return;
        txtMchCod2.KeyDown += keyEventHandler;
        txtMchCod2.Enter += eventHandler1;
        txtMchCod2.Leave += eventHandler2;
      }
    }

    private void FrmMchCodMst_Load(object sender, EventArgs e)
    {
      this.clear_txtList();
      this.BaseInitMchCodSpread();
      ClsLabMchMst clsLabMchMst = new ClsLabMchMst();
      clsLabMchMst.CboLabMch(this.CboLabMch);
      clsLabMchMst.Dispose();
      this.CboLabMch.SelectedIndex = 0;
      this.Load_MchCodData();
    }

    private void BtnSearch_Click(object sender, EventArgs e) => this.Load_MchCodData();

    private void BtnSave_Click(object sender, EventArgs e)
    {
      if (!this.InputBox_Check())
        return;
      ClsMchCodMst clsMchCodMst = new ClsMchCodMst();
      try
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) MessageBox.Show(Strings.Trim(this.TxtLabNam.Text.Trim()) + "저장하시겠습니까?", "검사장비등록", MessageBoxButtons.YesNo, MessageBoxIcon.Question), (object) MsgBoxResult.No, false))
        {
          this.TxtMchCod.Focus();
        }
        else
        {
          clsMchCodMst.Save_MchCodMst(this.MchCodInfo);
          this.Load_MchCodData();
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
      finally
      {
        clsMchCodMst.Dispose();
      }
    }

    private void BtnDel_Click(object sender, EventArgs e)
    {
      ClsMchCodMst clsMchCodMst = new ClsMchCodMst();
      try
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) MessageBox.Show(Strings.Trim(this.TxtLabNam.Text.Trim()) + "삭제하시겠습니까?", "검사매칭등록", MessageBoxButtons.YesNo, MessageBoxIcon.Question), (object) MsgBoxResult.No, false))
        {
          this.TxtMchCod.Focus();
        }
        else
        {
          clsMchCodMst.delete_MchCodMst(this.TxtMchCod.Text.Trim(), this.TxtLabCod.Text.Trim(), this.TxtLabGup.Text.Trim());
          this.Load_MchCodData();
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
      finally
      {
        clsMchCodMst.Dispose();
      }
    }

    private void Load_MchCodData()
    {
      ClsMchCodMst clsMchCodMst = new ClsMchCodMst();
      try
      {
        DataTable dataTable = new DataTable();
        DataSet dataSet1 = new DataSet();
        DataSet dataSet2 = clsMchCodMst.Load_MchCodMst(this.sCLabMch);
        DataTable table = dataSet2.Tables[0];
        clsMchCodMst.Dispose();
        this.GrdMchCod.Sheets[0].RowCount = dataSet2.Tables[0].Rows.Count;
        int num1 = checked (table.Rows.Count - 1);
        int num2 = 0;
        while (num2 <= num1)
        {
          SheetView sheet = this.GrdMchCod.Sheets[0];
          int index;
          sheet.SetValue(num2, 0, RuntimeHelpers.GetObjectValue(table.Rows[index]["MchCod"]));
          sheet.SetValue(num2, 1, (object) table.Rows[index]["MchLabCod"].ToString());
          sheet.SetValue(num2, 2, (object) table.Rows[index]["MchTstCod"].ToString());
          sheet.SetValue(num2, 3, (object) table.Rows[index]["MchLabNam"].ToString());
          sheet.SetValue(num2, 4, (object) table.Rows[index]["MchPos"].ToString());
          sheet.SetValue(num2, 5, (object) table.Rows[index]["MchLabPlc"].ToString());
          sheet.SetValue(num2, 6, (object) table.Rows[index]["MchLabUnt"].ToString());
          sheet.SetValue(num2, 7, (object) table.Rows[index]["MchLabGup"].ToString());
          sheet.SetValue(num2, 8, (object) table.Rows[index]["MchLabLow"].ToString());
          sheet.SetValue(num2, 9, (object) table.Rows[index]["MchLabHigh"].ToString());
          sheet.SetValue(num2, 10, (object) table.Rows[index]["MchLabFLow"].ToString());
          sheet.SetValue(num2, 11, (object) table.Rows[index]["MchLabFHigh"].ToString());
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
      finally
      {
        clsMchCodMst.Dispose();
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
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(this.TxtTstCod.Text), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "검사코드(장비)을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtTstCod.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.TxtLabCod.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "검사코드(OCS)를 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtLabCod.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.TxtMchPos.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "결과순서을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtMchPos.Focus();
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.TxtLabNam.Text.Trim(), "", false) == 0)
      {
        int num = (int) Interaction.MsgBox((object) "검사명칭을 입력하지 않았습니다.", MsgBoxStyle.Exclamation);
        this.TxtLabNam.Focus();
      }
      else
        flag = true;
      return flag;
    }

    public MchCodMstRec MchCodInfo
    {
      get => new MchCodMstRec(Strings.Trim(this.TxtMchCod.Text.Trim()), Strings.Trim(this.TxtTstCod.Text.Trim()), Strings.Trim(this.TxtLabCod.Text.Trim()), Strings.Trim(this.TxtMchPos.Text), Strings.Trim(this.TxtLabNam.Text), Strings.Trim(this.txtLabPlc.Text), Strings.Trim(this.TxtLabUnt.Text.Trim()), Strings.Trim(this.TxtLabGup.Text.Trim()), Strings.Trim(this.txtMchLow.Text.Trim()), Strings.Trim(this.txtMchHigh.Text.Trim()), Strings.Trim(this.txtMchFLow.Text.Trim()), Strings.Trim(this.txtMchFHigh.Text.Trim()));
      set
      {
        this.TxtMchCod.Text = value.MchCod;
        this.TxtTstCod.Text = value.TstCod;
        this.TxtLabCod.Text = value.LabCod;
        this.TxtMchPos.Text = value.MchPos;
        this.TxtLabNam.Text = value.LabNam;
        this.txtLabPlc.Text = value.LabPlc;
        this.TxtLabUnt.Text = value.LabUnt;
        this.TxtLabGup.Text = value.LabGup;
        this.txtMchLow.Text = value.MchLow;
        this.txtMchHigh.Text = value.MchHgh;
        this.txtMchFLow.Text = value.MchFLow;
        this.txtMchFHigh.Text = value.MchFHgh;
      }
    }

    public void BaseInitMchCodSpread()
    {
      StyleInfo styleInfo = new StyleInfo();
      DefaultSkins.GetAt(14).Apply(this.GrdMchCod.Sheets[0]);
      this.GrdMchCod.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.GrdMchCod.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      SheetView sheet = this.GrdMchCod.Sheets[0];
      sheet.AlternatingRows[0].BackColor = Color.White;
      sheet.ColumnCount = 12;
      sheet.OperationMode = (OperationMode) 2;
      styleInfo.Reset();
      styleInfo.Font = new Font("맑은 고딕", 12f);
      styleInfo.CellType = (ICellType) new TextCellType();
      sheet.Columns[0].Label = "장비코드";
      sheet.Columns[0].Width = 80f;
      sheet.Columns[0].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[0].AllowAutoSort = true;
      sheet.Columns[0].BackColor = Color.Linen;
      sheet.Columns[1].Label = "검사코드(OCS)";
      sheet.Columns[1].Width = 120f;
      sheet.Columns[1].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[1].AllowAutoSort = true;
      sheet.Columns[1].BackColor = Color.Linen;
      sheet.Columns[2].Label = "검사코드(장비)";
      sheet.Columns[2].Width = 120f;
      sheet.Columns[2].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[2].AllowAutoSort = true;
      sheet.Columns[2].BackColor = Color.Azure;
      sheet.Columns[3].Label = "검사명칭";
      sheet.Columns[3].Width = 150f;
      sheet.Columns[3].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[3].BackColor = Color.Azure;
      sheet.Columns[4].Label = "결과순서";
      sheet.Columns[4].Width = 80f;
      sheet.Columns[4].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[5].Label = "결과자리수";
      sheet.Columns[5].Width = 80f;
      sheet.Columns[5].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[6].Label = "결과단위";
      sheet.Columns[6].Width = 80f;
      sheet.Columns[6].HorizontalAlignment = (CellHorizontalAlignment) 1;
      sheet.Columns[7].Label = "비고";
      sheet.Columns[7].Width = 80f;
      sheet.Columns[7].HorizontalAlignment = (CellHorizontalAlignment) 2;
      sheet.Columns[8].Label = "참고치(로우)";
      sheet.Columns[8].Width = 80f;
      sheet.Columns[8].HorizontalAlignment = (CellHorizontalAlignment) 3;
      sheet.Columns[9].Label = "참고치(하이)";
      sheet.Columns[9].Width = 80f;
      sheet.Columns[9].HorizontalAlignment = (CellHorizontalAlignment) 3;
      sheet.Columns[10].Label = "참고치여(로우)";
      sheet.Columns[10].Width = 80f;
      sheet.Columns[10].HorizontalAlignment = (CellHorizontalAlignment) 3;
      sheet.Columns[11].Label = "참고치여(하이)";
      sheet.Columns[11].Width = 80f;
      sheet.Columns[11].HorizontalAlignment = (CellHorizontalAlignment) 3;
    }

    private void clear_txtList()
    {
      this.TxtMchCod.Clear();
      this.TxtTstCod.Clear();
      this.TxtLabCod.Clear();
      this.TxtMchPos.Clear();
      this.TxtLabNam.Clear();
      this.txtLabPlc.Clear();
      this.TxtLabUnt.Clear();
      this.TxtLabGup.Clear();
      this.txtMchLow.Clear();
      this.txtMchHigh.Clear();
      this.txtMchFLow.Clear();
      this.txtMchFHigh.Clear();
    }

    private void FpSpread1_CellDoubleClick(object sender, CellClickEventArgs e)
    {
      if (e.ColumnHeader)
        return;
      this.clear_txtList();
      SheetView sheet = this.GrdMchCod.Sheets[0];
      this.TxtMchCod.Text = sheet.Cells[e.Row, 0].Text.Trim();
      this.TxtLabCod.Text = sheet.Cells[e.Row, 1].Text.Trim();
      this.TxtTstCod.Text = sheet.Cells[e.Row, 2].Text.Trim();
      this.TxtLabNam.Text = sheet.Cells[e.Row, 3].Text.Trim();
      this.TxtMchPos.Text = sheet.Cells[e.Row, 4].Text.Trim();
      this.txtLabPlc.Text = sheet.Cells[e.Row, 5].Text.Trim();
      this.TxtLabUnt.Text = sheet.Cells[e.Row, 6].Text.Trim();
      this.TxtLabGup.Text = sheet.Cells[e.Row, 7].Text.Trim();
      this.txtMchLow.Text = sheet.Cells[e.Row, 8].Text.Trim();
      this.txtMchHigh.Text = sheet.Cells[e.Row, 9].Text.Trim();
      this.txtMchFLow.Text = sheet.Cells[e.Row, 10].Text.Trim();
      this.txtMchFHigh.Text = sheet.Cells[e.Row, 11].Text.Trim();
    }

    private void CboLabMch_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (this.CboLabMch.SelectedIndex == -1)
        return;
      string str = this.CboLabMch.SelectedItem.ToString();
      this.sCLabMch = str.Substring(0, str.IndexOf("_"));
      this.Load_MchCodData();
    }

    private void TxtTstCod_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtLabNam.Focus();
    }

    private void TxtLabCod_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtTstCod.Focus();
    }

    private void TxtLabNam_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtMchPos.Focus();
    }

    private void TxtMchPos_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtLabUnt.Focus();
    }

    private void TxtLabUnt_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.txtLabPlc.Focus();
    }

    private void txtLabPlc_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtLabGup.Focus();
    }

    private void TxtMchCod_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.TxtLabCod.Focus();
    }

    private void TxtMchCod_Enter(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.LightYellow
    }, (string[]) null, (Type[]) null);

    private void TxtMchCod_Leave(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.White
    }, (string[]) null, (Type[]) null);

    private void GrdMchCod_LeaveCell(object sender, LeaveCellEventArgs e) => ModFarPoint4vb.ChangeFont(this.GrdMchCod.ActiveSheet, e.Row, e.NewRow);
  }
}
