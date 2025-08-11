// Decompiled with JetBrains decompiler
// Type: CBC_BC3600_METRO_.FrmCBC_BC3600
// Assembly: CBC_BC3600(METRO), Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: E0BA6F6B-D089-4BEE-B558-A7DF2F16226F
// Assembly location: D:\DongHuIT\CBC_BC3600(METRO)\Application Files\CBC_BC3600(METRO)_1_0_0_9\CBC_BC3600(METRO).exe

using FarPoint.Excel;
using FarPoint.Win;
using FarPoint.Win.Spread;
using FarPoint.Win.Spread.CellType;
using FarPoint.Win.Spread.Model;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CBC_BC3600_METRO_
{
  [DesignerGenerated]
  public class FrmCBC_BC3600 : Form
  {
    private IContainer components;
    private FrmCBC_BC3600.AddListboxDelegate Addtext;
    private TextCellType cellText;
    private ButtonCellType btnCellInter;
    private ButtonCellType btnCellResult;
    private ButtonCellType btnCellJusu;
    private ButtonCellType btnCellStay;
    private ButtonCellType btnCellfail;
    private ButtonCellType btnCellhold;
    private ButtonCellType btnCellEnd;
    private ButtonCellType btnCellSave;
    private ButtonCellType btnCellQc;
    private string _startDate;
    private string _endDate;
    private int _cupNumber;
    private string _oldbuf;
    private int _sendcount;
    private bool loadData;
    private bool stxOK;
    private int _sendack;
    public string[] _orderList;
    private string frNum;
    private const string 오더전송중 = "SENDORDER";
    private const string 아이들상태 = "IDLESTATE";
    private const string 결과받기중 = "RESULTSTATE";
    private const string 오더정상 = "ORDEROK";
    private const string 전송완료 = "SENDOK";
    private string hostStatus;
    private string analStatus;
    private int sendCnt;
    public string[] orderList;
    private int _cnt;
    private int _sendCnt;
    private int _totCount;
    private int _nakCount;
    private int _ETBCnt;
    private int _ackCnt;
    public string _sendOrder;
    private DictionaryEntry DeTst;
    public string hostState;
    private bool bService;
    private bool IsConnected;
    private Thread ServerThread;
    private Thread ReadWorker;
    private static string output;
    private TcpListener server;
    private NetworkStream stream;
    private TcpClient tClient;
    private string trResponse;
    private byte[] bytesSent;
    private bool resultRespon;
    private Hashtable labListHashtbl;
    private Socket serverSocket;
    private TcpClient ClientSocket;
    private NetworkStream ClientStream;
    private string trMsg;
    private string _trMsg;

    public FrmCBC_BC3600()
    {
      this.Load += new EventHandler(this.FrmCBC_Medonic_Load);
      this.FormClosing += new FormClosingEventHandler(this.Frm_H7020_FormClosing);
      this.Addtext = new FrmCBC_BC3600.AddListboxDelegate(this.sIntData);
      this.cellText = new TextCellType();
      this.btnCellInter = new ButtonCellType();
      this.btnCellResult = new ButtonCellType();
      this.btnCellJusu = new ButtonCellType();
      this.btnCellStay = new ButtonCellType();
      this.btnCellfail = new ButtonCellType();
      this.btnCellhold = new ButtonCellType();
      this.btnCellEnd = new ButtonCellType();
      this.btnCellSave = new ButtonCellType();
      this.btnCellQc = new ButtonCellType();
      this.stxOK = false;
      this._sendack = 0;
      this._orderList = new string[31];
      this.frNum = "";
      this.hostStatus = "SENDOK";
      this.analStatus = "";
      this.sendCnt = 1;
      this.orderList = new string[101];
      this._cnt = 0;
      this._sendCnt = 0;
      this._totCount = 0;
      this._nakCount = 0;
      this._ETBCnt = 0;
      this._ackCnt = 0;
      this.IsConnected = false;
      this.resultRespon = false;
      this.labListHashtbl = new Hashtable();
      this._trMsg = "";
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
      this.components = (IContainer) new Container();
      EnhancedColumnHeaderRenderer columnHeaderRenderer1 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer1 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer2 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer2 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer3 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer3 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer4 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer4 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer5 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer5 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer6 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer6 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer7 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer7 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer8 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer8 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer9 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer9 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer10 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer10 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer11 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer11 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer12 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer12 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer13 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer13 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer14 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer14 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer15 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer15 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer16 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer16 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer17 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer17 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer18 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer18 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer19 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer19 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer20 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer20 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer21 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer21 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer22 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer22 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer23 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer23 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer24 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer24 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer25 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer25 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer26 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer26 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer27 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer27 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer28 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer28 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer29 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer29 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer30 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer30 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer31 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer31 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer32 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer32 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer33 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer33 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer34 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer34 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer35 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer35 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer36 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer36 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer37 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer37 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer38 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer38 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer39 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer39 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer40 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer40 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer41 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer41 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer42 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer42 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer43 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer43 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer44 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer44 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer45 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer45 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer46 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer46 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer47 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer47 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer48 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer48 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer49 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer49 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer50 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer50 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer51 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer51 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer52 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer52 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer53 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer53 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer54 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer54 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer55 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer55 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer56 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer56 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer57 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer57 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer58 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer58 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer59 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer59 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer60 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer60 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer61 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer61 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer62 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer62 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer63 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer63 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer64 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer64 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer65 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer65 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer66 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer66 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer67 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer67 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer68 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer68 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer69 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer69 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer70 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer70 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer71 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer71 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer72 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer72 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer73 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer73 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer74 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer74 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer75 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer75 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer76 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer76 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer77 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer77 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer78 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer78 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer79 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer79 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer80 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer80 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer81 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer81 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer82 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer82 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer83 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer83 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer84 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer84 = new EnhancedRowHeaderRenderer();
      EnhancedColumnHeaderRenderer columnHeaderRenderer85 = new EnhancedColumnHeaderRenderer();
      EnhancedRowHeaderRenderer rowHeaderRenderer85 = new EnhancedRowHeaderRenderer();
      ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FrmCBC_BC3600));
      EnhancedScrollBarRenderer scrollBarRenderer1 = new EnhancedScrollBarRenderer();
      NamedStyle namedStyle1 = new NamedStyle("ColumnHeaderSandstorm");
      NamedStyle namedStyle2 = new NamedStyle("RowHeaderSandstorm");
      NamedStyle namedStyle3 = new NamedStyle("CornerSandstorm");
      EnhancedCornerRenderer enhancedCornerRenderer1 = new EnhancedCornerRenderer();
      NamedStyle namedStyle4 = new NamedStyle("ColumnHeaderSeashell");
      NamedStyle namedStyle5 = new NamedStyle("RowHeaderSeashell");
      NamedStyle namedStyle6 = new NamedStyle("CornerSeashell");
      EnhancedCornerRenderer enhancedCornerRenderer2 = new EnhancedCornerRenderer();
      NamedStyle namedStyle7 = new NamedStyle("DataAreaDefault");
      GeneralCellType generalCellType1 = new GeneralCellType();
      EnhancedScrollBarRenderer scrollBarRenderer2 = new EnhancedScrollBarRenderer();
      EnhancedScrollBarRenderer scrollBarRenderer3 = new EnhancedScrollBarRenderer();
      NamedStyle namedStyle8 = new NamedStyle("ColumnHeaderSandstorm");
      NamedStyle namedStyle9 = new NamedStyle("RowHeaderSandstorm");
      NamedStyle namedStyle10 = new NamedStyle("CornerSandstorm");
      EnhancedCornerRenderer enhancedCornerRenderer3 = new EnhancedCornerRenderer();
      NamedStyle namedStyle11 = new NamedStyle("ColumnHeaderSeashell");
      NamedStyle namedStyle12 = new NamedStyle("RowHeaderSeashell");
      NamedStyle namedStyle13 = new NamedStyle("CornerSeashell");
      EnhancedCornerRenderer enhancedCornerRenderer4 = new EnhancedCornerRenderer();
      NamedStyle namedStyle14 = new NamedStyle("DataAreaDefault");
      GeneralCellType generalCellType2 = new GeneralCellType();
      EnhancedScrollBarRenderer scrollBarRenderer4 = new EnhancedScrollBarRenderer();
      CheckBoxCellType checkBoxCellType1 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType2 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType3 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType4 = new CheckBoxCellType();
      ButtonCellType buttonCellType1 = new ButtonCellType();
      EnhancedScrollBarRenderer scrollBarRenderer5 = new EnhancedScrollBarRenderer();
      NamedStyle namedStyle15 = new NamedStyle("ColumnHeaderSandstorm");
      NamedStyle namedStyle16 = new NamedStyle("RowHeaderSandstorm");
      NamedStyle namedStyle17 = new NamedStyle("CornerSandstorm");
      EnhancedCornerRenderer enhancedCornerRenderer5 = new EnhancedCornerRenderer();
      NamedStyle namedStyle18 = new NamedStyle("ColumnHeaderSeashell");
      NamedStyle namedStyle19 = new NamedStyle("RowHeaderSeashell");
      NamedStyle namedStyle20 = new NamedStyle("CornerSeashell");
      EnhancedCornerRenderer enhancedCornerRenderer6 = new EnhancedCornerRenderer();
      NamedStyle namedStyle21 = new NamedStyle("DataAreaDefault");
      GeneralCellType generalCellType3 = new GeneralCellType();
      EnhancedScrollBarRenderer scrollBarRenderer6 = new EnhancedScrollBarRenderer();
      CheckBoxCellType checkBoxCellType5 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType6 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType7 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType8 = new CheckBoxCellType();
      ButtonCellType buttonCellType2 = new ButtonCellType();
      EnhancedScrollBarRenderer scrollBarRenderer7 = new EnhancedScrollBarRenderer();
      NamedStyle namedStyle22 = new NamedStyle("ColumnHeaderSandstorm");
      NamedStyle namedStyle23 = new NamedStyle("RowHeaderSandstorm");
      NamedStyle namedStyle24 = new NamedStyle("CornerSandstorm");
      EnhancedCornerRenderer enhancedCornerRenderer7 = new EnhancedCornerRenderer();
      NamedStyle namedStyle25 = new NamedStyle("ColumnHeaderSeashell");
      NamedStyle namedStyle26 = new NamedStyle("RowHeaderSeashell");
      NamedStyle namedStyle27 = new NamedStyle("CornerSeashell");
      EnhancedCornerRenderer enhancedCornerRenderer8 = new EnhancedCornerRenderer();
      NamedStyle namedStyle28 = new NamedStyle("DataAreaDefault");
      GeneralCellType generalCellType4 = new GeneralCellType();
      EnhancedScrollBarRenderer scrollBarRenderer8 = new EnhancedScrollBarRenderer();
      CheckBoxCellType checkBoxCellType9 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType10 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType11 = new CheckBoxCellType();
      CheckBoxCellType checkBoxCellType12 = new CheckBoxCellType();
      ButtonCellType buttonCellType3 = new ButtonCellType();
      this.MenuStrip1 = new MenuStrip();
      this.메뉴ToolStripMenuItem = new ToolStripMenuItem();
      this.검사코드설정ToolStripMenuItem = new ToolStripMenuItem();
      this.장비코드설정ToolStripMenuItem = new ToolStripMenuItem();
      this.tslHospitalName = new ToolStripLabel();
      this.SplitContainer1 = new SplitContainer();
      this.SplitContainer2 = new SplitContainer();
      this.BtnPatSearch = new Button();
      this.txtPatNam = new TextBox();
      this.Label1 = new Label();
      this.Label4 = new Label();
      this.Label2 = new Label();
      this.DtmEndDate = new DateTimePicker();
      this.dtmstartDate = new DateTimePicker();
      this.optEndPat = new RadioButton();
      this.OptStdPat = new RadioButton();
      this.ToolStrip2 = new ToolStrip();
      this.ToolStripLabel1 = new ToolStripLabel();
      this.optInOut = new ComboBox();
      this.fpPatList = new FpSpread();
      this.fpPatList_Sheet1 = new SheetView();
      this.SplitContainer3 = new SplitContainer();
      this.BtnTest = new Button();
      this.BtnPrinter = new Button();
      this.ChkAuto = new CheckBox();
      this.BtnSave = new Button();
      this.BtnClear = new Button();
      this.BtnSearch = new Button();
      this.LblStdcnt = new Label();
      this.Label3 = new Label();
      this.ToolStrip1 = new ToolStrip();
      this.ToolStripLabel3 = new ToolStripLabel();
      this.ToolStripLabel6 = new ToolStripLabel();
      this.txtDelay = new ToolStripTextBox();
      this.deviceMsg = new ToolStripLabel();
      this.tsbExcel = new ToolStripButton();
      this.Lbltimer = new ToolStripLabel();
      this.txtExcel = new ToolStripTextBox();
      this.TabPatInfo = new TabControl();
      this.TabPage1 = new TabPage();
      this.FpReady = new FpSpread();
      this.FpReady_Sheet1 = new SheetView();
      this.TabPage2 = new TabPage();
      this.FpPatResult = new FpSpread();
      this.FpPatResult_Sheet1 = new SheetView();
      this.TabPage3 = new TabPage();
      this.FpDevice = new FpSpread();
      this.FpDevice_Sheet1 = new SheetView();
      this.sbpabout = new StatusBarPanel();
      this.lbluser = new StatusBarPanel();
      this.StatusBarPanel1 = new StatusBarPanel();
      this.StbConnect = new StatusBarPanel();
      this.StatusBar1 = new StatusBar();
      this.tmrPatientList = new System.Windows.Forms.Timer(this.components);
      this.MenuStrip1.SuspendLayout();
      this.SplitContainer1.BeginInit();
      this.SplitContainer1.Panel1.SuspendLayout();
      this.SplitContainer1.Panel2.SuspendLayout();
      this.SplitContainer1.SuspendLayout();
      this.SplitContainer2.BeginInit();
      this.SplitContainer2.Panel1.SuspendLayout();
      this.SplitContainer2.Panel2.SuspendLayout();
      this.SplitContainer2.SuspendLayout();
      this.ToolStrip2.SuspendLayout();
      ((ISupportInitialize) this.fpPatList).BeginInit();
      ((ISupportInitialize) this.fpPatList_Sheet1).BeginInit();
      this.SplitContainer3.BeginInit();
      this.SplitContainer3.Panel1.SuspendLayout();
      this.SplitContainer3.Panel2.SuspendLayout();
      this.SplitContainer3.SuspendLayout();
      this.ToolStrip1.SuspendLayout();
      this.TabPatInfo.SuspendLayout();
      this.TabPage1.SuspendLayout();
      ((ISupportInitialize) this.FpReady).BeginInit();
      ((ISupportInitialize) this.FpReady_Sheet1).BeginInit();
      this.TabPage2.SuspendLayout();
      ((ISupportInitialize) this.FpPatResult).BeginInit();
      ((ISupportInitialize) this.FpPatResult_Sheet1).BeginInit();
      this.TabPage3.SuspendLayout();
      ((ISupportInitialize) this.FpDevice).BeginInit();
      ((ISupportInitialize) this.FpDevice_Sheet1).BeginInit();
      this.sbpabout.BeginInit();
      this.lbluser.BeginInit();
      this.StatusBarPanel1.BeginInit();
      this.StbConnect.BeginInit();
      this.SuspendLayout();
      columnHeaderRenderer1.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer1).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer1).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer1).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer1).Name = "EnhancedColumnHeaderRenderer1";
      columnHeaderRenderer1.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer1).RightToLeft = RightToLeft.No;
      columnHeaderRenderer1.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer1.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer1.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer1).TextRotationAngle = 0.0;
      rowHeaderRenderer1.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer1).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer1).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer1).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer1).Name = "EnhancedRowHeaderRenderer1";
      rowHeaderRenderer1.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer1).RightToLeft = RightToLeft.No;
      rowHeaderRenderer1.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer1.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer1.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer1).TextRotationAngle = 0.0;
      columnHeaderRenderer2.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer2).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer2).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer2).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer2).Name = "EnhancedColumnHeaderRenderer2";
      columnHeaderRenderer2.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer2).RightToLeft = RightToLeft.No;
      columnHeaderRenderer2.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer2.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer2.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer2).TextRotationAngle = 0.0;
      rowHeaderRenderer2.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer2).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer2).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer2).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer2).Name = "EnhancedRowHeaderRenderer2";
      rowHeaderRenderer2.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer2).RightToLeft = RightToLeft.No;
      rowHeaderRenderer2.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer2.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer2.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer2).TextRotationAngle = 0.0;
      columnHeaderRenderer3.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer3).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer3).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer3).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer3).Name = "EnhancedColumnHeaderRenderer3";
      columnHeaderRenderer3.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer3).RightToLeft = RightToLeft.No;
      columnHeaderRenderer3.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer3.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer3.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer3).TextRotationAngle = 0.0;
      rowHeaderRenderer3.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer3).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer3).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer3).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer3).Name = "EnhancedRowHeaderRenderer3";
      rowHeaderRenderer3.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer3).RightToLeft = RightToLeft.No;
      rowHeaderRenderer3.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer3.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer3.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer3).TextRotationAngle = 0.0;
      columnHeaderRenderer4.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer4).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer4).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer4).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer4).Name = "EnhancedColumnHeaderRenderer4";
      columnHeaderRenderer4.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer4).RightToLeft = RightToLeft.No;
      columnHeaderRenderer4.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer4.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer4.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer4).TextRotationAngle = 0.0;
      rowHeaderRenderer4.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer4).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer4).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer4).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer4).Name = "EnhancedRowHeaderRenderer4";
      rowHeaderRenderer4.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer4).RightToLeft = RightToLeft.No;
      rowHeaderRenderer4.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer4.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer4.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer4).TextRotationAngle = 0.0;
      columnHeaderRenderer5.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer5).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer5).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer5).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer5).Name = "EnhancedColumnHeaderRenderer6";
      columnHeaderRenderer5.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer5).RightToLeft = RightToLeft.No;
      columnHeaderRenderer5.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer5.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer5.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer5).TextRotationAngle = 0.0;
      rowHeaderRenderer5.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer5).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer5).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer5).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer5).Name = "EnhancedRowHeaderRenderer6";
      rowHeaderRenderer5.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer5).RightToLeft = RightToLeft.No;
      rowHeaderRenderer5.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer5.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer5.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer5).TextRotationAngle = 0.0;
      columnHeaderRenderer6.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer6).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer6).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer6).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer6).Name = "EnhancedColumnHeaderRenderer7";
      columnHeaderRenderer6.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer6).RightToLeft = RightToLeft.No;
      columnHeaderRenderer6.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer6.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer6.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer6).TextRotationAngle = 0.0;
      rowHeaderRenderer6.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer6).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer6).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer6).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer6).Name = "EnhancedRowHeaderRenderer7";
      rowHeaderRenderer6.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer6).RightToLeft = RightToLeft.No;
      rowHeaderRenderer6.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer6.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer6.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer6).TextRotationAngle = 0.0;
      columnHeaderRenderer7.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer7).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer7).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer7).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer7).Name = "EnhancedColumnHeaderRenderer9";
      columnHeaderRenderer7.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer7).RightToLeft = RightToLeft.No;
      columnHeaderRenderer7.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer7.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer7.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer7).TextRotationAngle = 0.0;
      rowHeaderRenderer7.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer7).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer7).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer7).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer7).Name = "EnhancedRowHeaderRenderer9";
      rowHeaderRenderer7.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer7).RightToLeft = RightToLeft.No;
      rowHeaderRenderer7.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer7.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer7.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer7).TextRotationAngle = 0.0;
      columnHeaderRenderer8.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer8).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer8).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer8).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer8).Name = "EnhancedColumnHeaderRenderer10";
      columnHeaderRenderer8.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer8).RightToLeft = RightToLeft.No;
      columnHeaderRenderer8.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer8.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer8.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer8).TextRotationAngle = 0.0;
      rowHeaderRenderer8.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer8).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer8).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer8).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer8).Name = "EnhancedRowHeaderRenderer10";
      rowHeaderRenderer8.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer8).RightToLeft = RightToLeft.No;
      rowHeaderRenderer8.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer8.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer8.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer8).TextRotationAngle = 0.0;
      columnHeaderRenderer9.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer9).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer9).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer9).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer9).Name = "EnhancedColumnHeaderRenderer5";
      columnHeaderRenderer9.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer9).RightToLeft = RightToLeft.No;
      columnHeaderRenderer9.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer9.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer9.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer9).TextRotationAngle = 0.0;
      rowHeaderRenderer9.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer9).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer9).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer9).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer9).Name = "EnhancedRowHeaderRenderer5";
      rowHeaderRenderer9.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer9).RightToLeft = RightToLeft.No;
      rowHeaderRenderer9.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer9.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer9.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer9).TextRotationAngle = 0.0;
      columnHeaderRenderer10.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer10).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer10).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer10).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer10).Name = "EnhancedColumnHeaderRenderer8";
      columnHeaderRenderer10.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer10).RightToLeft = RightToLeft.No;
      columnHeaderRenderer10.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer10.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer10.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer10).TextRotationAngle = 0.0;
      rowHeaderRenderer10.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer10).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer10).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer10).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer10).Name = "EnhancedRowHeaderRenderer8";
      rowHeaderRenderer10.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer10).RightToLeft = RightToLeft.No;
      rowHeaderRenderer10.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer10.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer10.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer10).TextRotationAngle = 0.0;
      columnHeaderRenderer11.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer11).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer11).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer11).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer11).Name = "EnhancedColumnHeaderRenderer11";
      columnHeaderRenderer11.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer11).RightToLeft = RightToLeft.No;
      columnHeaderRenderer11.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer11.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer11.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer11).TextRotationAngle = 0.0;
      rowHeaderRenderer11.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer11).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer11).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer11).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer11).Name = "EnhancedRowHeaderRenderer11";
      rowHeaderRenderer11.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer11).RightToLeft = RightToLeft.No;
      rowHeaderRenderer11.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer11.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer11.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer11).TextRotationAngle = 0.0;
      columnHeaderRenderer12.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer12).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer12).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer12).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer12).Name = "EnhancedColumnHeaderRenderer12";
      columnHeaderRenderer12.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer12).RightToLeft = RightToLeft.No;
      columnHeaderRenderer12.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer12.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer12.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer12).TextRotationAngle = 0.0;
      rowHeaderRenderer12.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer12).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer12).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer12).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer12).Name = "EnhancedRowHeaderRenderer12";
      rowHeaderRenderer12.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer12).RightToLeft = RightToLeft.No;
      rowHeaderRenderer12.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer12.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer12.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer12).TextRotationAngle = 0.0;
      columnHeaderRenderer13.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer13).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer13).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer13).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer13).Name = "EnhancedColumnHeaderRenderer21";
      columnHeaderRenderer13.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer13).RightToLeft = RightToLeft.No;
      columnHeaderRenderer13.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer13.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer13.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer13).TextRotationAngle = 0.0;
      rowHeaderRenderer13.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer13).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer13).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer13).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer13).Name = "EnhancedRowHeaderRenderer21";
      rowHeaderRenderer13.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer13).RightToLeft = RightToLeft.No;
      rowHeaderRenderer13.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer13.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer13.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer13).TextRotationAngle = 0.0;
      columnHeaderRenderer14.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer14).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer14).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer14).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer14).Name = "EnhancedColumnHeaderRenderer22";
      columnHeaderRenderer14.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer14).RightToLeft = RightToLeft.No;
      columnHeaderRenderer14.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer14.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer14.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer14).TextRotationAngle = 0.0;
      rowHeaderRenderer14.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer14).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer14).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer14).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer14).Name = "EnhancedRowHeaderRenderer22";
      rowHeaderRenderer14.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer14).RightToLeft = RightToLeft.No;
      rowHeaderRenderer14.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer14.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer14.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer14).TextRotationAngle = 0.0;
      columnHeaderRenderer15.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer15).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer15).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer15).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer15).Name = "EnhancedColumnHeaderRenderer17";
      columnHeaderRenderer15.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer15).RightToLeft = RightToLeft.No;
      columnHeaderRenderer15.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer15.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer15.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer15).TextRotationAngle = 0.0;
      rowHeaderRenderer15.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer15).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer15).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer15).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer15).Name = "EnhancedRowHeaderRenderer17";
      rowHeaderRenderer15.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer15).RightToLeft = RightToLeft.No;
      rowHeaderRenderer15.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer15.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer15.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer15).TextRotationAngle = 0.0;
      columnHeaderRenderer16.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer16).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer16).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer16).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer16).Name = "EnhancedColumnHeaderRenderer18";
      columnHeaderRenderer16.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer16).RightToLeft = RightToLeft.No;
      columnHeaderRenderer16.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer16.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer16.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer16).TextRotationAngle = 0.0;
      rowHeaderRenderer16.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer16).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer16).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer16).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer16).Name = "EnhancedRowHeaderRenderer18";
      rowHeaderRenderer16.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer16).RightToLeft = RightToLeft.No;
      rowHeaderRenderer16.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer16.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer16.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer16).TextRotationAngle = 0.0;
      columnHeaderRenderer17.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer17).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer17).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer17).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer17).Name = "EnhancedColumnHeaderRenderer13";
      columnHeaderRenderer17.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer17).RightToLeft = RightToLeft.No;
      columnHeaderRenderer17.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer17.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer17.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer17).TextRotationAngle = 0.0;
      rowHeaderRenderer17.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer17).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer17).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer17).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer17).Name = "EnhancedRowHeaderRenderer13";
      rowHeaderRenderer17.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer17).RightToLeft = RightToLeft.No;
      rowHeaderRenderer17.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer17.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer17.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer17).TextRotationAngle = 0.0;
      columnHeaderRenderer18.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer18).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer18).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer18).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer18).Name = "EnhancedColumnHeaderRenderer14";
      columnHeaderRenderer18.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer18).RightToLeft = RightToLeft.No;
      columnHeaderRenderer18.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer18.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer18.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer18).TextRotationAngle = 0.0;
      rowHeaderRenderer18.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer18).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer18).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer18).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer18).Name = "EnhancedRowHeaderRenderer14";
      rowHeaderRenderer18.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer18).RightToLeft = RightToLeft.No;
      rowHeaderRenderer18.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer18.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer18.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer18).TextRotationAngle = 0.0;
      columnHeaderRenderer19.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer19).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer19).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer19).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer19).Name = "EnhancedColumnHeaderRenderer15";
      columnHeaderRenderer19.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer19).RightToLeft = RightToLeft.No;
      columnHeaderRenderer19.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer19.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer19.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer19).TextRotationAngle = 0.0;
      rowHeaderRenderer19.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer19).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer19).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer19).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer19).Name = "EnhancedRowHeaderRenderer15";
      rowHeaderRenderer19.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer19).RightToLeft = RightToLeft.No;
      rowHeaderRenderer19.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer19.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer19.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer19).TextRotationAngle = 0.0;
      columnHeaderRenderer20.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer20).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer20).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer20).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer20).Name = "EnhancedColumnHeaderRenderer16";
      columnHeaderRenderer20.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer20).RightToLeft = RightToLeft.No;
      columnHeaderRenderer20.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer20.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer20.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer20).TextRotationAngle = 0.0;
      rowHeaderRenderer20.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer20).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer20).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer20).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer20).Name = "EnhancedRowHeaderRenderer16";
      rowHeaderRenderer20.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer20).RightToLeft = RightToLeft.No;
      rowHeaderRenderer20.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer20.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer20.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer20).TextRotationAngle = 0.0;
      columnHeaderRenderer21.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer21).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer21).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer21).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer21).Name = "EnhancedColumnHeaderRenderer19";
      columnHeaderRenderer21.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer21).RightToLeft = RightToLeft.No;
      columnHeaderRenderer21.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer21.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer21.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer21).TextRotationAngle = 0.0;
      rowHeaderRenderer21.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer21).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer21).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer21).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer21).Name = "EnhancedRowHeaderRenderer19";
      rowHeaderRenderer21.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer21).RightToLeft = RightToLeft.No;
      rowHeaderRenderer21.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer21.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer21.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer21).TextRotationAngle = 0.0;
      columnHeaderRenderer22.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer22).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer22).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer22).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer22).Name = "EnhancedColumnHeaderRenderer20";
      columnHeaderRenderer22.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer22).RightToLeft = RightToLeft.No;
      columnHeaderRenderer22.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer22.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer22.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer22).TextRotationAngle = 0.0;
      rowHeaderRenderer22.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer22).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer22).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer22).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer22).Name = "EnhancedRowHeaderRenderer20";
      rowHeaderRenderer22.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer22).RightToLeft = RightToLeft.No;
      rowHeaderRenderer22.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer22.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer22.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer22).TextRotationAngle = 0.0;
      columnHeaderRenderer23.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer23).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer23).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer23).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer23).Name = "EnhancedColumnHeaderRenderer23";
      columnHeaderRenderer23.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer23).RightToLeft = RightToLeft.No;
      columnHeaderRenderer23.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer23.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer23.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer23).TextRotationAngle = 0.0;
      rowHeaderRenderer23.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer23).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer23).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer23).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer23).Name = "EnhancedRowHeaderRenderer23";
      rowHeaderRenderer23.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer23).RightToLeft = RightToLeft.No;
      rowHeaderRenderer23.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer23.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer23.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer23).TextRotationAngle = 0.0;
      columnHeaderRenderer24.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer24).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer24).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer24).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer24).Name = "EnhancedColumnHeaderRenderer24";
      columnHeaderRenderer24.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer24).RightToLeft = RightToLeft.No;
      columnHeaderRenderer24.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer24.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer24.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer24).TextRotationAngle = 0.0;
      rowHeaderRenderer24.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer24).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer24).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer24).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer24).Name = "EnhancedRowHeaderRenderer24";
      rowHeaderRenderer24.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer24).RightToLeft = RightToLeft.No;
      rowHeaderRenderer24.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer24.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer24.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer24).TextRotationAngle = 0.0;
      columnHeaderRenderer25.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer25).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer25).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer25).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer25).Name = "EnhancedColumnHeaderRenderer25";
      columnHeaderRenderer25.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer25).RightToLeft = RightToLeft.No;
      columnHeaderRenderer25.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer25.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer25.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer25).TextRotationAngle = 0.0;
      rowHeaderRenderer25.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer25).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer25).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer25).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer25).Name = "EnhancedRowHeaderRenderer25";
      rowHeaderRenderer25.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer25).RightToLeft = RightToLeft.No;
      rowHeaderRenderer25.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer25.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer25.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer25).TextRotationAngle = 0.0;
      columnHeaderRenderer26.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer26).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer26).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer26).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer26).Name = "EnhancedColumnHeaderRenderer26";
      columnHeaderRenderer26.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer26).RightToLeft = RightToLeft.No;
      columnHeaderRenderer26.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer26.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer26.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer26).TextRotationAngle = 0.0;
      rowHeaderRenderer26.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer26).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer26).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer26).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer26).Name = "EnhancedRowHeaderRenderer26";
      rowHeaderRenderer26.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer26).RightToLeft = RightToLeft.No;
      rowHeaderRenderer26.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer26.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer26.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer26).TextRotationAngle = 0.0;
      columnHeaderRenderer27.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer27).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer27).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer27).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer27).Name = "EnhancedColumnHeaderRenderer27";
      columnHeaderRenderer27.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer27).RightToLeft = RightToLeft.No;
      columnHeaderRenderer27.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer27.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer27.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer27).TextRotationAngle = 0.0;
      rowHeaderRenderer27.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer27).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer27).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer27).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer27).Name = "EnhancedRowHeaderRenderer27";
      rowHeaderRenderer27.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer27).RightToLeft = RightToLeft.No;
      rowHeaderRenderer27.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer27.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer27.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer27).TextRotationAngle = 0.0;
      columnHeaderRenderer28.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer28).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer28).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer28).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer28).Name = "EnhancedColumnHeaderRenderer28";
      columnHeaderRenderer28.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer28).RightToLeft = RightToLeft.No;
      columnHeaderRenderer28.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer28.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer28.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer28).TextRotationAngle = 0.0;
      rowHeaderRenderer28.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer28).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer28).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer28).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer28).Name = "EnhancedRowHeaderRenderer28";
      rowHeaderRenderer28.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer28).RightToLeft = RightToLeft.No;
      rowHeaderRenderer28.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer28.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer28.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer28).TextRotationAngle = 0.0;
      columnHeaderRenderer29.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer29).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer29).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer29).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer29).Name = "EnhancedColumnHeaderRenderer29";
      columnHeaderRenderer29.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer29).RightToLeft = RightToLeft.No;
      columnHeaderRenderer29.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer29.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer29.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer29).TextRotationAngle = 0.0;
      rowHeaderRenderer29.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer29).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer29).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer29).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer29).Name = "EnhancedRowHeaderRenderer29";
      rowHeaderRenderer29.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer29).RightToLeft = RightToLeft.No;
      rowHeaderRenderer29.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer29.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer29.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer29).TextRotationAngle = 0.0;
      columnHeaderRenderer30.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer30).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer30).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer30).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer30).Name = "EnhancedColumnHeaderRenderer30";
      columnHeaderRenderer30.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer30).RightToLeft = RightToLeft.No;
      columnHeaderRenderer30.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer30.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer30.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer30).TextRotationAngle = 0.0;
      rowHeaderRenderer30.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer30).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer30).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer30).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer30).Name = "EnhancedRowHeaderRenderer30";
      rowHeaderRenderer30.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer30).RightToLeft = RightToLeft.No;
      rowHeaderRenderer30.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer30.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer30.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer30).TextRotationAngle = 0.0;
      columnHeaderRenderer31.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer31).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer31).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer31).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer31).Name = "EnhancedColumnHeaderRenderer31";
      columnHeaderRenderer31.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer31).RightToLeft = RightToLeft.No;
      columnHeaderRenderer31.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer31.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer31.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer31).TextRotationAngle = 0.0;
      rowHeaderRenderer31.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer31).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer31).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer31).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer31).Name = "EnhancedRowHeaderRenderer31";
      rowHeaderRenderer31.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer31).RightToLeft = RightToLeft.No;
      rowHeaderRenderer31.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer31.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer31.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer31).TextRotationAngle = 0.0;
      columnHeaderRenderer32.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer32).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer32).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer32).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer32).Name = "EnhancedColumnHeaderRenderer32";
      columnHeaderRenderer32.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer32).RightToLeft = RightToLeft.No;
      columnHeaderRenderer32.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer32.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer32.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer32).TextRotationAngle = 0.0;
      rowHeaderRenderer32.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer32).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer32).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer32).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer32).Name = "EnhancedRowHeaderRenderer32";
      rowHeaderRenderer32.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer32).RightToLeft = RightToLeft.No;
      rowHeaderRenderer32.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer32.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer32.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer32).TextRotationAngle = 0.0;
      columnHeaderRenderer33.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer33).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer33).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer33).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer33).Name = "EnhancedColumnHeaderRenderer33";
      columnHeaderRenderer33.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer33).RightToLeft = RightToLeft.No;
      columnHeaderRenderer33.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer33.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer33.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer33).TextRotationAngle = 0.0;
      rowHeaderRenderer33.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer33).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer33).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer33).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer33).Name = "EnhancedRowHeaderRenderer33";
      rowHeaderRenderer33.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer33).RightToLeft = RightToLeft.No;
      rowHeaderRenderer33.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer33.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer33.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer33).TextRotationAngle = 0.0;
      columnHeaderRenderer34.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer34).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer34).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer34).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer34).Name = "EnhancedColumnHeaderRenderer34";
      columnHeaderRenderer34.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer34).RightToLeft = RightToLeft.No;
      columnHeaderRenderer34.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer34.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer34.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer34).TextRotationAngle = 0.0;
      rowHeaderRenderer34.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer34).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer34).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer34).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer34).Name = "EnhancedRowHeaderRenderer34";
      rowHeaderRenderer34.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer34).RightToLeft = RightToLeft.No;
      rowHeaderRenderer34.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer34.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer34.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer34).TextRotationAngle = 0.0;
      columnHeaderRenderer35.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer35).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer35).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer35).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer35).Name = "EnhancedColumnHeaderRenderer35";
      columnHeaderRenderer35.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer35).RightToLeft = RightToLeft.No;
      columnHeaderRenderer35.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer35.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer35.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer35).TextRotationAngle = 0.0;
      rowHeaderRenderer35.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer35).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer35).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer35).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer35).Name = "EnhancedRowHeaderRenderer35";
      rowHeaderRenderer35.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer35).RightToLeft = RightToLeft.No;
      rowHeaderRenderer35.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer35.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer35.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer35).TextRotationAngle = 0.0;
      columnHeaderRenderer36.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer36).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer36).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer36).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer36).Name = "EnhancedColumnHeaderRenderer36";
      columnHeaderRenderer36.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer36).RightToLeft = RightToLeft.No;
      columnHeaderRenderer36.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer36.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer36.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer36).TextRotationAngle = 0.0;
      rowHeaderRenderer36.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer36).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer36).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer36).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer36).Name = "EnhancedRowHeaderRenderer36";
      rowHeaderRenderer36.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer36).RightToLeft = RightToLeft.No;
      rowHeaderRenderer36.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer36.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer36.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer36).TextRotationAngle = 0.0;
      columnHeaderRenderer37.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer37).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer37).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer37).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer37).Name = "EnhancedColumnHeaderRenderer37";
      columnHeaderRenderer37.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer37).RightToLeft = RightToLeft.No;
      columnHeaderRenderer37.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer37.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer37.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer37).TextRotationAngle = 0.0;
      rowHeaderRenderer37.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer37).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer37).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer37).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer37).Name = "EnhancedRowHeaderRenderer37";
      rowHeaderRenderer37.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer37).RightToLeft = RightToLeft.No;
      rowHeaderRenderer37.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer37.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer37.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer37).TextRotationAngle = 0.0;
      columnHeaderRenderer38.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer38).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer38).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer38).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer38).Name = "EnhancedColumnHeaderRenderer38";
      columnHeaderRenderer38.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer38).RightToLeft = RightToLeft.No;
      columnHeaderRenderer38.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer38.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer38.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer38).TextRotationAngle = 0.0;
      rowHeaderRenderer38.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer38).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer38).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer38).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer38).Name = "EnhancedRowHeaderRenderer38";
      rowHeaderRenderer38.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer38).RightToLeft = RightToLeft.No;
      rowHeaderRenderer38.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer38.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer38.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer38).TextRotationAngle = 0.0;
      columnHeaderRenderer39.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer39).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer39).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer39).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer39).Name = "EnhancedColumnHeaderRenderer39";
      columnHeaderRenderer39.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer39).RightToLeft = RightToLeft.No;
      columnHeaderRenderer39.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer39.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer39.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer39).TextRotationAngle = 0.0;
      rowHeaderRenderer39.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer39).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer39).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer39).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer39).Name = "EnhancedRowHeaderRenderer39";
      rowHeaderRenderer39.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer39).RightToLeft = RightToLeft.No;
      rowHeaderRenderer39.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer39.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer39.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer39).TextRotationAngle = 0.0;
      columnHeaderRenderer40.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer40).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer40).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer40).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer40).Name = "EnhancedColumnHeaderRenderer40";
      columnHeaderRenderer40.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer40).RightToLeft = RightToLeft.No;
      columnHeaderRenderer40.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer40.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer40.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer40).TextRotationAngle = 0.0;
      rowHeaderRenderer40.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer40).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer40).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer40).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer40).Name = "EnhancedRowHeaderRenderer40";
      rowHeaderRenderer40.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer40).RightToLeft = RightToLeft.No;
      rowHeaderRenderer40.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer40.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer40.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer40).TextRotationAngle = 0.0;
      columnHeaderRenderer41.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer41).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer41).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer41).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer41).Name = "EnhancedColumnHeaderRenderer41";
      columnHeaderRenderer41.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer41).RightToLeft = RightToLeft.No;
      columnHeaderRenderer41.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer41.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer41.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer41).TextRotationAngle = 0.0;
      rowHeaderRenderer41.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer41).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer41).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer41).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer41).Name = "EnhancedRowHeaderRenderer41";
      rowHeaderRenderer41.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer41).RightToLeft = RightToLeft.No;
      rowHeaderRenderer41.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer41.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer41.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer41).TextRotationAngle = 0.0;
      columnHeaderRenderer42.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer42).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer42).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer42).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer42).Name = "EnhancedColumnHeaderRenderer42";
      columnHeaderRenderer42.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer42).RightToLeft = RightToLeft.No;
      columnHeaderRenderer42.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer42.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer42.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer42).TextRotationAngle = 0.0;
      rowHeaderRenderer42.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer42).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer42).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer42).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer42).Name = "EnhancedRowHeaderRenderer42";
      rowHeaderRenderer42.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer42).RightToLeft = RightToLeft.No;
      rowHeaderRenderer42.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer42.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer42.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer42).TextRotationAngle = 0.0;
      columnHeaderRenderer43.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer43).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer43).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer43).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer43).Name = "EnhancedColumnHeaderRenderer43";
      columnHeaderRenderer43.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer43).RightToLeft = RightToLeft.No;
      columnHeaderRenderer43.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer43.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer43.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer43).TextRotationAngle = 0.0;
      rowHeaderRenderer43.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer43).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer43).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer43).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer43).Name = "EnhancedRowHeaderRenderer43";
      rowHeaderRenderer43.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer43).RightToLeft = RightToLeft.No;
      rowHeaderRenderer43.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer43.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer43.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer43).TextRotationAngle = 0.0;
      columnHeaderRenderer44.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer44).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer44).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer44).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer44).Name = "EnhancedColumnHeaderRenderer44";
      columnHeaderRenderer44.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer44).RightToLeft = RightToLeft.No;
      columnHeaderRenderer44.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer44.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer44.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer44).TextRotationAngle = 0.0;
      rowHeaderRenderer44.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer44).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer44).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer44).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer44).Name = "EnhancedRowHeaderRenderer44";
      rowHeaderRenderer44.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer44).RightToLeft = RightToLeft.No;
      rowHeaderRenderer44.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer44.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer44.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer44).TextRotationAngle = 0.0;
      columnHeaderRenderer45.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer45).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer45).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer45).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer45).Name = "EnhancedColumnHeaderRenderer45";
      columnHeaderRenderer45.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer45).RightToLeft = RightToLeft.No;
      columnHeaderRenderer45.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer45.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer45.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer45).TextRotationAngle = 0.0;
      rowHeaderRenderer45.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer45).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer45).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer45).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer45).Name = "EnhancedRowHeaderRenderer45";
      rowHeaderRenderer45.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer45).RightToLeft = RightToLeft.No;
      rowHeaderRenderer45.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer45.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer45.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer45).TextRotationAngle = 0.0;
      columnHeaderRenderer46.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer46).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer46).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer46).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer46).Name = "EnhancedColumnHeaderRenderer46";
      columnHeaderRenderer46.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer46).RightToLeft = RightToLeft.No;
      columnHeaderRenderer46.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer46.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer46.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer46).TextRotationAngle = 0.0;
      rowHeaderRenderer46.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer46).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer46).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer46).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer46).Name = "EnhancedRowHeaderRenderer46";
      rowHeaderRenderer46.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer46).RightToLeft = RightToLeft.No;
      rowHeaderRenderer46.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer46.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer46.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer46).TextRotationAngle = 0.0;
      columnHeaderRenderer47.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer47).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer47).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer47).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer47).Name = "EnhancedColumnHeaderRenderer55";
      columnHeaderRenderer47.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer47).RightToLeft = RightToLeft.No;
      columnHeaderRenderer47.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer47.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer47.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer47).TextRotationAngle = 0.0;
      rowHeaderRenderer47.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer47).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer47).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer47).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer47).Name = "EnhancedRowHeaderRenderer55";
      rowHeaderRenderer47.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer47).RightToLeft = RightToLeft.No;
      rowHeaderRenderer47.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer47.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer47.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer47).TextRotationAngle = 0.0;
      columnHeaderRenderer48.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer48).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer48).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer48).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer48).Name = "EnhancedColumnHeaderRenderer56";
      columnHeaderRenderer48.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer48).RightToLeft = RightToLeft.No;
      columnHeaderRenderer48.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer48.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer48.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer48).TextRotationAngle = 0.0;
      rowHeaderRenderer48.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer48).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer48).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer48).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer48).Name = "EnhancedRowHeaderRenderer56";
      rowHeaderRenderer48.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer48).RightToLeft = RightToLeft.No;
      rowHeaderRenderer48.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer48.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer48.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer48).TextRotationAngle = 0.0;
      columnHeaderRenderer49.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer49).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer49).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer49).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer49).Name = "EnhancedColumnHeaderRenderer47";
      columnHeaderRenderer49.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer49).RightToLeft = RightToLeft.No;
      columnHeaderRenderer49.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer49.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer49.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer49).TextRotationAngle = 0.0;
      rowHeaderRenderer49.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer49).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer49).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer49).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer49).Name = "EnhancedRowHeaderRenderer47";
      rowHeaderRenderer49.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer49).RightToLeft = RightToLeft.No;
      rowHeaderRenderer49.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer49.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer49.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer49).TextRotationAngle = 0.0;
      columnHeaderRenderer50.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer50).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer50).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer50).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer50).Name = "EnhancedColumnHeaderRenderer48";
      columnHeaderRenderer50.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer50).RightToLeft = RightToLeft.No;
      columnHeaderRenderer50.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer50.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer50.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer50).TextRotationAngle = 0.0;
      rowHeaderRenderer50.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer50).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer50).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer50).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer50).Name = "EnhancedRowHeaderRenderer48";
      rowHeaderRenderer50.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer50).RightToLeft = RightToLeft.No;
      rowHeaderRenderer50.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer50.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer50.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer50).TextRotationAngle = 0.0;
      columnHeaderRenderer51.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer51).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer51).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer51).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer51).Name = "EnhancedColumnHeaderRenderer49";
      columnHeaderRenderer51.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer51).RightToLeft = RightToLeft.No;
      columnHeaderRenderer51.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer51.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer51.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer51).TextRotationAngle = 0.0;
      rowHeaderRenderer51.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer51).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer51).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer51).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer51).Name = "EnhancedRowHeaderRenderer49";
      rowHeaderRenderer51.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer51).RightToLeft = RightToLeft.No;
      rowHeaderRenderer51.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer51.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer51.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer51).TextRotationAngle = 0.0;
      columnHeaderRenderer52.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer52).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer52).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer52).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer52).Name = "EnhancedColumnHeaderRenderer50";
      columnHeaderRenderer52.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer52).RightToLeft = RightToLeft.No;
      columnHeaderRenderer52.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer52.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer52.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer52).TextRotationAngle = 0.0;
      rowHeaderRenderer52.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer52).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer52).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer52).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer52).Name = "EnhancedRowHeaderRenderer50";
      rowHeaderRenderer52.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer52).RightToLeft = RightToLeft.No;
      rowHeaderRenderer52.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer52.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer52.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer52).TextRotationAngle = 0.0;
      columnHeaderRenderer53.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer53).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer53).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer53).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer53).Name = "EnhancedColumnHeaderRenderer51";
      columnHeaderRenderer53.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer53).RightToLeft = RightToLeft.No;
      columnHeaderRenderer53.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer53.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer53.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer53).TextRotationAngle = 0.0;
      rowHeaderRenderer53.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer53).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer53).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer53).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer53).Name = "EnhancedRowHeaderRenderer51";
      rowHeaderRenderer53.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer53).RightToLeft = RightToLeft.No;
      rowHeaderRenderer53.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer53.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer53.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer53).TextRotationAngle = 0.0;
      columnHeaderRenderer54.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer54).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer54).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer54).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer54).Name = "EnhancedColumnHeaderRenderer52";
      columnHeaderRenderer54.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer54).RightToLeft = RightToLeft.No;
      columnHeaderRenderer54.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer54.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer54.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer54).TextRotationAngle = 0.0;
      rowHeaderRenderer54.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer54).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer54).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer54).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer54).Name = "EnhancedRowHeaderRenderer52";
      rowHeaderRenderer54.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer54).RightToLeft = RightToLeft.No;
      rowHeaderRenderer54.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer54.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer54.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer54).TextRotationAngle = 0.0;
      columnHeaderRenderer55.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer55).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer55).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer55).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer55).Name = "EnhancedColumnHeaderRenderer53";
      columnHeaderRenderer55.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer55).RightToLeft = RightToLeft.No;
      columnHeaderRenderer55.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer55.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer55.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer55).TextRotationAngle = 0.0;
      rowHeaderRenderer55.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer55).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer55).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer55).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer55).Name = "EnhancedRowHeaderRenderer53";
      rowHeaderRenderer55.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer55).RightToLeft = RightToLeft.No;
      rowHeaderRenderer55.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer55.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer55.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer55).TextRotationAngle = 0.0;
      columnHeaderRenderer56.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer56).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer56).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer56).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer56).Name = "EnhancedColumnHeaderRenderer54";
      columnHeaderRenderer56.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer56).RightToLeft = RightToLeft.No;
      columnHeaderRenderer56.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer56.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer56.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer56).TextRotationAngle = 0.0;
      rowHeaderRenderer56.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer56).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer56).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer56).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer56).Name = "EnhancedRowHeaderRenderer54";
      rowHeaderRenderer56.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer56).RightToLeft = RightToLeft.No;
      rowHeaderRenderer56.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer56.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer56.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer56).TextRotationAngle = 0.0;
      columnHeaderRenderer57.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer57).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer57).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer57).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer57).Name = "EnhancedColumnHeaderRenderer57";
      columnHeaderRenderer57.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer57).RightToLeft = RightToLeft.No;
      columnHeaderRenderer57.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer57.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer57.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer57).TextRotationAngle = 0.0;
      rowHeaderRenderer57.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer57).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer57).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer57).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer57).Name = "EnhancedRowHeaderRenderer57";
      rowHeaderRenderer57.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer57).RightToLeft = RightToLeft.No;
      rowHeaderRenderer57.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer57.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer57.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer57).TextRotationAngle = 0.0;
      columnHeaderRenderer58.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer58).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer58).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer58).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer58).Name = "EnhancedColumnHeaderRenderer58";
      columnHeaderRenderer58.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer58).RightToLeft = RightToLeft.No;
      columnHeaderRenderer58.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer58.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer58.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer58).TextRotationAngle = 0.0;
      rowHeaderRenderer58.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer58).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer58).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer58).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer58).Name = "EnhancedRowHeaderRenderer58";
      rowHeaderRenderer58.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer58).RightToLeft = RightToLeft.No;
      rowHeaderRenderer58.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer58.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer58.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer58).TextRotationAngle = 0.0;
      columnHeaderRenderer59.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer59).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer59).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer59).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer59).Name = "EnhancedColumnHeaderRenderer59";
      columnHeaderRenderer59.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer59).RightToLeft = RightToLeft.No;
      columnHeaderRenderer59.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer59.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer59.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer59).TextRotationAngle = 0.0;
      rowHeaderRenderer59.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer59).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer59).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer59).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer59).Name = "EnhancedRowHeaderRenderer59";
      rowHeaderRenderer59.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer59).RightToLeft = RightToLeft.No;
      rowHeaderRenderer59.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer59.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer59.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer59).TextRotationAngle = 0.0;
      columnHeaderRenderer60.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer60).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer60).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer60).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer60).Name = "EnhancedColumnHeaderRenderer60";
      columnHeaderRenderer60.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer60).RightToLeft = RightToLeft.No;
      columnHeaderRenderer60.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer60.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer60.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer60).TextRotationAngle = 0.0;
      rowHeaderRenderer60.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer60).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer60).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer60).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer60).Name = "EnhancedRowHeaderRenderer60";
      rowHeaderRenderer60.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer60).RightToLeft = RightToLeft.No;
      rowHeaderRenderer60.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer60.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer60.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer60).TextRotationAngle = 0.0;
      columnHeaderRenderer61.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer61).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer61).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer61).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer61).Name = "EnhancedColumnHeaderRenderer61";
      columnHeaderRenderer61.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer61).RightToLeft = RightToLeft.No;
      columnHeaderRenderer61.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer61.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer61.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer61).TextRotationAngle = 0.0;
      rowHeaderRenderer61.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer61).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer61).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer61).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer61).Name = "EnhancedRowHeaderRenderer61";
      rowHeaderRenderer61.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer61).RightToLeft = RightToLeft.No;
      rowHeaderRenderer61.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer61.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer61.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer61).TextRotationAngle = 0.0;
      columnHeaderRenderer62.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer62).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer62).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer62).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer62).Name = "EnhancedColumnHeaderRenderer62";
      columnHeaderRenderer62.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer62).RightToLeft = RightToLeft.No;
      columnHeaderRenderer62.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer62.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer62.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer62).TextRotationAngle = 0.0;
      rowHeaderRenderer62.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer62).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer62).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer62).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer62).Name = "EnhancedRowHeaderRenderer62";
      rowHeaderRenderer62.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer62).RightToLeft = RightToLeft.No;
      rowHeaderRenderer62.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer62.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer62.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer62).TextRotationAngle = 0.0;
      columnHeaderRenderer63.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer63).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer63).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer63).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer63).Name = "EnhancedColumnHeaderRenderer69";
      columnHeaderRenderer63.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer63).RightToLeft = RightToLeft.No;
      columnHeaderRenderer63.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer63.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer63.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer63).TextRotationAngle = 0.0;
      rowHeaderRenderer63.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer63).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer63).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer63).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer63).Name = "EnhancedRowHeaderRenderer69";
      rowHeaderRenderer63.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer63).RightToLeft = RightToLeft.No;
      rowHeaderRenderer63.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer63.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer63.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer63).TextRotationAngle = 0.0;
      columnHeaderRenderer64.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer64).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer64).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer64).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer64).Name = "EnhancedColumnHeaderRenderer70";
      columnHeaderRenderer64.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer64).RightToLeft = RightToLeft.No;
      columnHeaderRenderer64.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer64.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer64.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer64).TextRotationAngle = 0.0;
      rowHeaderRenderer64.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer64).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer64).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer64).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer64).Name = "EnhancedRowHeaderRenderer70";
      rowHeaderRenderer64.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer64).RightToLeft = RightToLeft.No;
      rowHeaderRenderer64.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer64.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer64.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer64).TextRotationAngle = 0.0;
      columnHeaderRenderer65.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer65).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer65).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer65).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer65).Name = "EnhancedColumnHeaderRenderer63";
      columnHeaderRenderer65.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer65).RightToLeft = RightToLeft.No;
      columnHeaderRenderer65.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer65.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer65.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer65).TextRotationAngle = 0.0;
      rowHeaderRenderer65.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer65).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer65).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer65).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer65).Name = "EnhancedRowHeaderRenderer63";
      rowHeaderRenderer65.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer65).RightToLeft = RightToLeft.No;
      rowHeaderRenderer65.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer65.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer65.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer65).TextRotationAngle = 0.0;
      columnHeaderRenderer66.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer66).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer66).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer66).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer66).Name = "EnhancedColumnHeaderRenderer64";
      columnHeaderRenderer66.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer66).RightToLeft = RightToLeft.No;
      columnHeaderRenderer66.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer66.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer66.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer66).TextRotationAngle = 0.0;
      rowHeaderRenderer66.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer66).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer66).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer66).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer66).Name = "EnhancedRowHeaderRenderer64";
      rowHeaderRenderer66.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer66).RightToLeft = RightToLeft.No;
      rowHeaderRenderer66.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer66.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer66.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer66).TextRotationAngle = 0.0;
      columnHeaderRenderer67.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer67).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer67).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer67).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer67).Name = "EnhancedColumnHeaderRenderer65";
      columnHeaderRenderer67.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer67).RightToLeft = RightToLeft.No;
      columnHeaderRenderer67.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer67.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer67.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer67).TextRotationAngle = 0.0;
      rowHeaderRenderer67.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer67).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer67).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer67).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer67).Name = "EnhancedRowHeaderRenderer65";
      rowHeaderRenderer67.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer67).RightToLeft = RightToLeft.No;
      rowHeaderRenderer67.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer67.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer67.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer67).TextRotationAngle = 0.0;
      columnHeaderRenderer68.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer68).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer68).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer68).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer68).Name = "EnhancedColumnHeaderRenderer66";
      columnHeaderRenderer68.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer68).RightToLeft = RightToLeft.No;
      columnHeaderRenderer68.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer68.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer68.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer68).TextRotationAngle = 0.0;
      rowHeaderRenderer68.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer68).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer68).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer68).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer68).Name = "EnhancedRowHeaderRenderer66";
      rowHeaderRenderer68.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer68).RightToLeft = RightToLeft.No;
      rowHeaderRenderer68.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer68.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer68.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer68).TextRotationAngle = 0.0;
      columnHeaderRenderer69.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer69).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer69).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer69).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer69).Name = "EnhancedColumnHeaderRenderer67";
      columnHeaderRenderer69.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer69).RightToLeft = RightToLeft.No;
      columnHeaderRenderer69.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer69.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer69.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer69).TextRotationAngle = 0.0;
      rowHeaderRenderer69.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer69).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer69).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer69).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer69).Name = "EnhancedRowHeaderRenderer67";
      rowHeaderRenderer69.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer69).RightToLeft = RightToLeft.No;
      rowHeaderRenderer69.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer69.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer69.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer69).TextRotationAngle = 0.0;
      columnHeaderRenderer70.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer70).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer70).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer70).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer70).Name = "EnhancedColumnHeaderRenderer68";
      columnHeaderRenderer70.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer70).RightToLeft = RightToLeft.No;
      columnHeaderRenderer70.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer70.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer70.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer70).TextRotationAngle = 0.0;
      rowHeaderRenderer70.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer70).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer70).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer70).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer70).Name = "EnhancedRowHeaderRenderer68";
      rowHeaderRenderer70.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer70).RightToLeft = RightToLeft.No;
      rowHeaderRenderer70.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer70.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer70.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer70).TextRotationAngle = 0.0;
      columnHeaderRenderer71.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer71).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer71).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer71).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer71).Name = "EnhancedColumnHeaderRenderer71";
      columnHeaderRenderer71.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer71).RightToLeft = RightToLeft.No;
      columnHeaderRenderer71.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer71.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer71.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer71).TextRotationAngle = 0.0;
      rowHeaderRenderer71.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer71).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer71).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer71).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer71).Name = "EnhancedRowHeaderRenderer71";
      rowHeaderRenderer71.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer71).RightToLeft = RightToLeft.No;
      rowHeaderRenderer71.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer71.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer71.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer71).TextRotationAngle = 0.0;
      columnHeaderRenderer72.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer72).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer72).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer72).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer72).Name = "EnhancedColumnHeaderRenderer72";
      columnHeaderRenderer72.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer72).RightToLeft = RightToLeft.No;
      columnHeaderRenderer72.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer72.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer72.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer72).TextRotationAngle = 0.0;
      rowHeaderRenderer72.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer72).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer72).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer72).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer72).Name = "EnhancedRowHeaderRenderer72";
      rowHeaderRenderer72.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer72).RightToLeft = RightToLeft.No;
      rowHeaderRenderer72.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer72.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer72.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer72).TextRotationAngle = 0.0;
      columnHeaderRenderer73.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer73).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer73).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer73).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer73).Name = "EnhancedColumnHeaderRenderer73";
      columnHeaderRenderer73.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer73).RightToLeft = RightToLeft.No;
      columnHeaderRenderer73.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer73.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer73.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer73).TextRotationAngle = 0.0;
      rowHeaderRenderer73.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer73).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer73).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer73).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer73).Name = "EnhancedRowHeaderRenderer73";
      rowHeaderRenderer73.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer73).RightToLeft = RightToLeft.No;
      rowHeaderRenderer73.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer73.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer73.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer73).TextRotationAngle = 0.0;
      columnHeaderRenderer74.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer74).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer74).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer74).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer74).Name = "EnhancedColumnHeaderRenderer74";
      columnHeaderRenderer74.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer74).RightToLeft = RightToLeft.No;
      columnHeaderRenderer74.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer74.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer74.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer74).TextRotationAngle = 0.0;
      rowHeaderRenderer74.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer74).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer74).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer74).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer74).Name = "EnhancedRowHeaderRenderer74";
      rowHeaderRenderer74.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer74).RightToLeft = RightToLeft.No;
      rowHeaderRenderer74.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer74.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer74.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer74).TextRotationAngle = 0.0;
      columnHeaderRenderer75.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer75).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer75).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer75).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer75).Name = "EnhancedColumnHeaderRenderer75";
      columnHeaderRenderer75.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer75).RightToLeft = RightToLeft.No;
      columnHeaderRenderer75.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer75.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer75.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer75).TextRotationAngle = 0.0;
      rowHeaderRenderer75.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer75).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer75).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer75).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer75).Name = "EnhancedRowHeaderRenderer75";
      rowHeaderRenderer75.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer75).RightToLeft = RightToLeft.No;
      rowHeaderRenderer75.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer75.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer75.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer75).TextRotationAngle = 0.0;
      columnHeaderRenderer76.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer76).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer76).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer76).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer76).Name = "EnhancedColumnHeaderRenderer76";
      columnHeaderRenderer76.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer76).RightToLeft = RightToLeft.No;
      columnHeaderRenderer76.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer76.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer76.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer76).TextRotationAngle = 0.0;
      rowHeaderRenderer76.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer76).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer76).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer76).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer76).Name = "EnhancedRowHeaderRenderer76";
      rowHeaderRenderer76.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer76).RightToLeft = RightToLeft.No;
      rowHeaderRenderer76.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer76.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer76.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer76).TextRotationAngle = 0.0;
      columnHeaderRenderer77.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer77).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer77).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer77).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer77).Name = "EnhancedColumnHeaderRenderer77";
      columnHeaderRenderer77.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer77).RightToLeft = RightToLeft.No;
      columnHeaderRenderer77.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer77.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer77.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer77).TextRotationAngle = 0.0;
      rowHeaderRenderer77.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer77).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer77).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer77).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer77).Name = "EnhancedRowHeaderRenderer77";
      rowHeaderRenderer77.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer77).RightToLeft = RightToLeft.No;
      rowHeaderRenderer77.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer77.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer77.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer77).TextRotationAngle = 0.0;
      columnHeaderRenderer78.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer78).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer78).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer78).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer78).Name = "EnhancedColumnHeaderRenderer78";
      columnHeaderRenderer78.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer78).RightToLeft = RightToLeft.No;
      columnHeaderRenderer78.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer78.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer78.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer78).TextRotationAngle = 0.0;
      rowHeaderRenderer78.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer78).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer78).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer78).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer78).Name = "EnhancedRowHeaderRenderer78";
      rowHeaderRenderer78.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer78).RightToLeft = RightToLeft.No;
      rowHeaderRenderer78.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer78.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer78.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer78).TextRotationAngle = 0.0;
      columnHeaderRenderer79.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer79).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer79).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer79).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer79).Name = "EnhancedColumnHeaderRenderer79";
      columnHeaderRenderer79.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer79).RightToLeft = RightToLeft.No;
      columnHeaderRenderer79.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer79.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer79.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer79).TextRotationAngle = 0.0;
      rowHeaderRenderer79.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer79).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer79).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer79).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer79).Name = "EnhancedRowHeaderRenderer79";
      rowHeaderRenderer79.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer79).RightToLeft = RightToLeft.No;
      rowHeaderRenderer79.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer79.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer79.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer79).TextRotationAngle = 0.0;
      columnHeaderRenderer80.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer80).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer80).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer80).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer80).Name = "EnhancedColumnHeaderRenderer80";
      columnHeaderRenderer80.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer80).RightToLeft = RightToLeft.No;
      columnHeaderRenderer80.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer80.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer80.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer80).TextRotationAngle = 0.0;
      rowHeaderRenderer80.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer80).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer80).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer80).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer80).Name = "EnhancedRowHeaderRenderer80";
      rowHeaderRenderer80.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer80).RightToLeft = RightToLeft.No;
      rowHeaderRenderer80.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer80.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer80.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer80).TextRotationAngle = 0.0;
      columnHeaderRenderer81.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer81).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer81).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer81).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer81).Name = "EnhancedColumnHeaderRenderer81";
      columnHeaderRenderer81.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer81).RightToLeft = RightToLeft.No;
      columnHeaderRenderer81.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer81.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer81.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer81).TextRotationAngle = 0.0;
      rowHeaderRenderer81.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer81).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer81).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer81).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer81).Name = "EnhancedRowHeaderRenderer81";
      rowHeaderRenderer81.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer81).RightToLeft = RightToLeft.No;
      rowHeaderRenderer81.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer81.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer81.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer81).TextRotationAngle = 0.0;
      columnHeaderRenderer82.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer82).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer82).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer82).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer82).Name = "EnhancedColumnHeaderRenderer82";
      columnHeaderRenderer82.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer82).RightToLeft = RightToLeft.No;
      columnHeaderRenderer82.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer82.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer82.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer82).TextRotationAngle = 0.0;
      rowHeaderRenderer82.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer82).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer82).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer82).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer82).Name = "EnhancedRowHeaderRenderer82";
      rowHeaderRenderer82.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer82).RightToLeft = RightToLeft.No;
      rowHeaderRenderer82.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer82.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer82.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer82).TextRotationAngle = 0.0;
      columnHeaderRenderer83.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer83).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer83).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer83).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer83).Name = "EnhancedColumnHeaderRenderer83";
      columnHeaderRenderer83.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer83).RightToLeft = RightToLeft.No;
      columnHeaderRenderer83.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer83.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer83.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer83).TextRotationAngle = 0.0;
      rowHeaderRenderer83.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer83).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer83).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer83).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer83).Name = "EnhancedRowHeaderRenderer83";
      rowHeaderRenderer83.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer83).RightToLeft = RightToLeft.No;
      rowHeaderRenderer83.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer83.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer83.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer83).TextRotationAngle = 0.0;
      columnHeaderRenderer84.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) columnHeaderRenderer84).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer84).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer84).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer84).Name = "EnhancedColumnHeaderRenderer86";
      columnHeaderRenderer84.NormalGridLineColor = Color.Tan;
      ((Control) columnHeaderRenderer84).RightToLeft = RightToLeft.No;
      columnHeaderRenderer84.SelectedActiveBackgroundColor = Color.BurlyWood;
      columnHeaderRenderer84.SelectedBackgroundColor = Color.Tan;
      columnHeaderRenderer84.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) columnHeaderRenderer84).TextRotationAngle = 0.0;
      rowHeaderRenderer84.ActiveBackgroundColor = Color.Goldenrod;
      ((Control) rowHeaderRenderer84).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer84).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer84).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer84).Name = "EnhancedRowHeaderRenderer86";
      rowHeaderRenderer84.NormalGridLineColor = Color.Tan;
      ((Control) rowHeaderRenderer84).RightToLeft = RightToLeft.No;
      rowHeaderRenderer84.SelectedActiveBackgroundColor = Color.BurlyWood;
      rowHeaderRenderer84.SelectedBackgroundColor = Color.Tan;
      rowHeaderRenderer84.SelectedGridLineColor = Color.BurlyWood;
      ((FpButton) rowHeaderRenderer84).TextRotationAngle = 0.0;
      columnHeaderRenderer85.ActiveBackgroundColor = Color.DarkGray;
      ((Control) columnHeaderRenderer85).BackColor = SystemColors.Control;
      ((Control) columnHeaderRenderer85).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) columnHeaderRenderer85).ForeColor = SystemColors.ControlText;
      ((Control) columnHeaderRenderer85).Name = "EnhancedColumnHeaderRenderer87";
      columnHeaderRenderer85.NormalGridLineColor = Color.SlateGray;
      ((Control) columnHeaderRenderer85).RightToLeft = RightToLeft.No;
      columnHeaderRenderer85.SelectedActiveBackgroundColor = Color.Gray;
      columnHeaderRenderer85.SelectedBackgroundColor = Color.LightGray;
      columnHeaderRenderer85.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) columnHeaderRenderer85).TextRotationAngle = 0.0;
      rowHeaderRenderer85.ActiveBackgroundColor = Color.DarkGray;
      ((Control) rowHeaderRenderer85).BackColor = SystemColors.Control;
      ((Control) rowHeaderRenderer85).Font = new Font("굴림", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 129);
      ((Control) rowHeaderRenderer85).ForeColor = SystemColors.ControlText;
      ((Control) rowHeaderRenderer85).Name = "EnhancedRowHeaderRenderer87";
      rowHeaderRenderer85.NormalGridLineColor = Color.SlateGray;
      ((Control) rowHeaderRenderer85).RightToLeft = RightToLeft.No;
      rowHeaderRenderer85.SelectedActiveBackgroundColor = Color.Gray;
      rowHeaderRenderer85.SelectedBackgroundColor = Color.LightGray;
      rowHeaderRenderer85.SelectedGridLineColor = Color.CadetBlue;
      ((FpButton) rowHeaderRenderer85).TextRotationAngle = 0.0;
      this.MenuStrip1.Items.AddRange(new ToolStripItem[2]
      {
        (ToolStripItem) this.메뉴ToolStripMenuItem,
        (ToolStripItem) this.tslHospitalName
      });
      this.MenuStrip1.Location = new Point(0, 0);
      this.MenuStrip1.Name = "MenuStrip1";
      this.MenuStrip1.Size = new Size(1584, 29);
      this.MenuStrip1.TabIndex = 0;
      this.MenuStrip1.Text = "MenuStrip1";
      this.메뉴ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[2]
      {
        (ToolStripItem) this.검사코드설정ToolStripMenuItem,
        (ToolStripItem) this.장비코드설정ToolStripMenuItem
      });
      this.메뉴ToolStripMenuItem.Name = "메뉴ToolStripMenuItem";
      this.메뉴ToolStripMenuItem.Size = new Size(43, 25);
      this.메뉴ToolStripMenuItem.Text = "메뉴";
      this.검사코드설정ToolStripMenuItem.Name = "검사코드설정ToolStripMenuItem";
      this.검사코드설정ToolStripMenuItem.Size = new Size(146, 22);
      this.검사코드설정ToolStripMenuItem.Text = "검사코드설정";
      this.장비코드설정ToolStripMenuItem.Name = "장비코드설정ToolStripMenuItem";
      this.장비코드설정ToolStripMenuItem.Size = new Size(146, 22);
      this.장비코드설정ToolStripMenuItem.Text = "장비코드설정";
      this.tslHospitalName.Alignment = ToolStripItemAlignment.Right;
      this.tslHospitalName.AutoSize = false;
      this.tslHospitalName.BackColor = Color.Black;
      this.tslHospitalName.Font = new Font("맑은 고딕", 9f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, (byte) 129);
      this.tslHospitalName.ForeColor = Color.DarkBlue;
      this.tslHospitalName.Name = "tslHospitalName";
      this.tslHospitalName.Size = new Size(150, 22);
      this.tslHospitalName.Text = "    |  동후IT병원 |    ";
      this.tslHospitalName.TextAlign = ContentAlignment.MiddleLeft;
      this.SplitContainer1.Dock = DockStyle.Fill;
      this.SplitContainer1.Location = new Point(0, 29);
      this.SplitContainer1.Name = "SplitContainer1";
      this.SplitContainer1.Panel1.Controls.Add((Control) this.SplitContainer2);
      this.SplitContainer1.Panel2.Controls.Add((Control) this.SplitContainer3);
      this.SplitContainer1.Size = new Size(1584, 706);
      this.SplitContainer1.SplitterDistance = 337;
      this.SplitContainer1.TabIndex = 2;
      this.SplitContainer2.Dock = DockStyle.Fill;
      this.SplitContainer2.Location = new Point(0, 0);
      this.SplitContainer2.Name = "SplitContainer2";
      this.SplitContainer2.Orientation = Orientation.Horizontal;
      this.SplitContainer2.Panel1.Controls.Add((Control) this.BtnPatSearch);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.txtPatNam);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.Label1);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.Label4);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.Label2);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.DtmEndDate);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.dtmstartDate);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.optEndPat);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.OptStdPat);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.ToolStrip2);
      this.SplitContainer2.Panel1.Controls.Add((Control) this.optInOut);
      this.SplitContainer2.Panel1MinSize = 98;
      this.SplitContainer2.Panel2.Controls.Add((Control) this.fpPatList);
      this.SplitContainer2.Size = new Size(337, 706);
      this.SplitContainer2.SplitterDistance = 98;
      this.SplitContainer2.TabIndex = 0;
      this.BtnPatSearch.Location = new Point(184, 69);
      this.BtnPatSearch.Name = "BtnPatSearch";
      this.BtnPatSearch.Size = new Size(78, 25);
      this.BtnPatSearch.TabIndex = 1046;
      this.BtnPatSearch.Text = "조  회";
      this.BtnPatSearch.UseVisualStyleBackColor = true;
      this.txtPatNam.Location = new Point(89, 71);
      this.txtPatNam.Name = "txtPatNam";
      this.txtPatNam.Size = new Size(89, 21);
      this.txtPatNam.TabIndex = 1045;
      this.Label1.AutoSize = true;
      this.Label1.Location = new Point(186, 53);
      this.Label1.Name = "Label1";
      this.Label1.Size = new Size(14, 12);
      this.Label1.TabIndex = 1044;
      this.Label1.Text = "~";
      this.Label4.Image = (Image) componentResourceManager.GetObject("Label4.Image");
      this.Label4.ImageAlign = ContentAlignment.MiddleLeft;
      this.Label4.Location = new Point(12, 49);
      this.Label4.Name = "Label4";
      this.Label4.Size = new Size(71, 18);
      this.Label4.TabIndex = 1043;
      this.Label4.Text = "조회일자";
      this.Label4.TextAlign = ContentAlignment.MiddleRight;
      this.Label2.Image = (Image) componentResourceManager.GetObject("Label2.Image");
      this.Label2.ImageAlign = ContentAlignment.MiddleLeft;
      this.Label2.Location = new Point(12, 73);
      this.Label2.Name = "Label2";
      this.Label2.Size = new Size(71, 18);
      this.Label2.TabIndex = 1042;
      this.Label2.Text = "환자검색";
      this.Label2.TextAlign = ContentAlignment.MiddleRight;
      this.DtmEndDate.Format = DateTimePickerFormat.Short;
      this.DtmEndDate.Location = new Point(205, 47);
      this.DtmEndDate.Name = "DtmEndDate";
      this.DtmEndDate.Size = new Size(95, 21);
      this.DtmEndDate.TabIndex = 5;
      this.dtmstartDate.Format = DateTimePickerFormat.Short;
      this.dtmstartDate.Location = new Point(89, 48);
      this.dtmstartDate.Name = "dtmstartDate";
      this.dtmstartDate.Size = new Size(95, 21);
      this.dtmstartDate.TabIndex = 4;
      this.optEndPat.AutoSize = true;
      this.optEndPat.Location = new Point(98, 24);
      this.optEndPat.Name = "optEndPat";
      this.optEndPat.Size = new Size(83, 16);
      this.optEndPat.TabIndex = 3;
      this.optEndPat.TabStop = true;
      this.optEndPat.Text = "인터페이스";
      this.optEndPat.UseVisualStyleBackColor = true;
      this.OptStdPat.AutoSize = true;
      this.OptStdPat.Location = new Point(33, 25);
      this.OptStdPat.Name = "OptStdPat";
      this.OptStdPat.Size = new Size(59, 16);
      this.OptStdPat.TabIndex = 2;
      this.OptStdPat.TabStop = true;
      this.OptStdPat.Text = "대기자";
      this.OptStdPat.UseVisualStyleBackColor = true;
      this.ToolStrip2.Items.AddRange(new ToolStripItem[1]
      {
        (ToolStripItem) this.ToolStripLabel1
      });
      this.ToolStrip2.Location = new Point(0, 0);
      this.ToolStrip2.Name = "ToolStrip2";
      this.ToolStrip2.Size = new Size(337, 25);
      this.ToolStrip2.TabIndex = 0;
      this.ToolStrip2.Text = "ToolStrip2";
      this.ToolStripLabel1.ForeColor = Color.FromArgb(32, 77, 137);
      this.ToolStripLabel1.Image = (Image) componentResourceManager.GetObject("ToolStripLabel1.Image");
      this.ToolStripLabel1.Name = "ToolStripLabel1";
      this.ToolStripLabel1.Size = new Size(107, 22);
      this.ToolStripLabel1.Text = "접수환자리스트";
      this.optInOut.FormattingEnabled = true;
      this.optInOut.Items.AddRange(new object[3]
      {
        (object) "전체",
        (object) "외래",
        (object) "입원"
      });
      this.optInOut.Location = new Point(232, 24);
      this.optInOut.Name = "optInOut";
      this.optInOut.Size = new Size(68, 20);
      this.optInOut.TabIndex = 1048;
      this.optInOut.Text = "전체";
      this.optInOut.Visible = false;
      ((Control) this.fpPatList).AccessibleDescription = "fpPatList, Sheet1, Row 0, Column 0, ";
      ((Control) this.fpPatList).BackColor = SystemColors.Control;
      this.fpPatList.ColumnSplitBoxPolicy = (SplitBoxPolicy) 2;
      ((Control) this.fpPatList).Dock = DockStyle.Fill;
      ((FpScrollBar) this.fpPatList.HorizontalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.fpPatList.HorizontalScrollBar).Name = "";
      scrollBarRenderer1.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer1.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer1.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer1.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer1.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer1.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer1.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer1.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer1.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer1.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer1.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.fpPatList.HorizontalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer1;
      ((Control) this.fpPatList.HorizontalScrollBar).TabIndex = 32;
      this.fpPatList.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      ((Control) this.fpPatList).Location = new Point(0, 0);
      this.fpPatList.Name = "fpPatList";
      namedStyle1.BackColor = Color.NavajoWhite;
      namedStyle1.ForeColor = SystemColors.ControlText;
      namedStyle1.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle1.Renderer = (IRenderer) columnHeaderRenderer84;
      namedStyle1.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle2.BackColor = Color.NavajoWhite;
      namedStyle2.ForeColor = SystemColors.ControlText;
      namedStyle2.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle2.Renderer = (IRenderer) rowHeaderRenderer84;
      namedStyle2.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle3.BackColor = Color.Tan;
      namedStyle3.ForeColor = SystemColors.ControlText;
      namedStyle3.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer1.ActiveBackgroundColor = Color.Goldenrod;
      enhancedCornerRenderer1.GridLineColor = Color.Empty;
      enhancedCornerRenderer1.NormalBackgroundColor = Color.BurlyWood;
      namedStyle3.Renderer = (IRenderer) enhancedCornerRenderer1;
      namedStyle3.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle4.BackColor = Color.CadetBlue;
      namedStyle4.ForeColor = SystemColors.ControlText;
      namedStyle4.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle4.Renderer = (IRenderer) columnHeaderRenderer85;
      namedStyle4.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle5.BackColor = Color.CadetBlue;
      namedStyle5.ForeColor = SystemColors.ControlText;
      namedStyle5.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle5.Renderer = (IRenderer) rowHeaderRenderer85;
      namedStyle5.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle6.BackColor = Color.DimGray;
      namedStyle6.ForeColor = SystemColors.ControlText;
      namedStyle6.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer2.ActiveBackgroundColor = Color.CadetBlue;
      enhancedCornerRenderer2.GridLineColor = Color.Empty;
      enhancedCornerRenderer2.NormalBackgroundColor = Color.SlateGray;
      namedStyle6.Renderer = (IRenderer) enhancedCornerRenderer2;
      namedStyle6.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle7.BackColor = SystemColors.Window;
      namedStyle7.CellType = (ICellType) generalCellType1;
      namedStyle7.ForeColor = SystemColors.WindowText;
      namedStyle7.Renderer = (IRenderer) generalCellType1;
      this.fpPatList.NamedStyles.AddRange(new NamedStyle[7]
      {
        namedStyle1,
        namedStyle2,
        namedStyle3,
        namedStyle4,
        namedStyle5,
        namedStyle6,
        namedStyle7
      });
      ((Control) this.fpPatList).RightToLeft = RightToLeft.No;
      this.fpPatList.RowSplitBoxPolicy = (SplitBoxPolicy) 2;
      this.fpPatList.Sheets.AddRange(new SheetView[1]
      {
        this.fpPatList_Sheet1
      });
      ((Control) this.fpPatList).Size = new Size(337, 604);
      this.fpPatList.Skin = DefaultSpreadSkins.Seashell;
      ((Control) this.fpPatList).TabIndex = 1;
      ((FpScrollBar) this.fpPatList.VerticalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.fpPatList.VerticalScrollBar).Name = "";
      scrollBarRenderer2.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer2.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer2.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer2.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer2.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer2.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer2.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer2.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer2.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer2.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer2.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.fpPatList.VerticalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer2;
      ((Control) this.fpPatList.VerticalScrollBar).TabIndex = 33;
      this.fpPatList.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.fpPatList_Sheet1.Reset();
      this.fpPatList_Sheet1.SheetName = "Sheet1";
      this.fpPatList_Sheet1.ReferenceStyle = (ReferenceStyle) 1;
      this.fpPatList_Sheet1.ColumnCount = 8;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 0).Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 0).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 0).Value = (object) "처방일";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 1).Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = (object) "차트번호";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 2).Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 2).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 2).Value = (object) "성명";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 3).Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 3).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 3).Value = (object) "성별";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 4).Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 4).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 4).Value = (object) "나이";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 5).Font = new Font("굴림", 9f, FontStyle.Bold);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 5).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 5).Value = (object) "I/O";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 6).Font = new Font("굴림", 9f, FontStyle.Bold);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 6).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 6).Value = (object) "검체번호";
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 7).Font = new Font("굴림", 9f, FontStyle.Bold);
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 7).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.ColumnHeader.Cells.Get(0, 7).Value = (object) "바코드";
      this.fpPatList_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderSeashell";
      this.fpPatList_Sheet1.Columns.Get(0).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(0).Label = "처방일";
      this.fpPatList_Sheet1.Columns.Get(0).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(0).Width = 64f;
      this.fpPatList_Sheet1.Columns.Get(1).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(1).Label = "차트번호";
      this.fpPatList_Sheet1.Columns.Get(1).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(1).Width = 75f;
      this.fpPatList_Sheet1.Columns.Get(2).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(2).BackColor = Color.AliceBlue;
      this.fpPatList_Sheet1.Columns.Get(2).Label = "성명";
      this.fpPatList_Sheet1.Columns.Get(2).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(2).Width = 73f;
      this.fpPatList_Sheet1.Columns.Get(3).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(3).Label = "성별";
      this.fpPatList_Sheet1.Columns.Get(3).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(3).Width = 45f;
      this.fpPatList_Sheet1.Columns.Get(4).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(4).Label = "나이";
      this.fpPatList_Sheet1.Columns.Get(4).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(4).Width = 46f;
      this.fpPatList_Sheet1.Columns.Get(5).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(5).Label = "I/O";
      this.fpPatList_Sheet1.Columns.Get(5).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(5).Width = 41f;
      this.fpPatList_Sheet1.Columns.Get(6).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(6).Label = "검체번호";
      this.fpPatList_Sheet1.Columns.Get(6).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(6).Width = 103f;
      this.fpPatList_Sheet1.Columns.Get(7).AllowAutoSort = true;
      this.fpPatList_Sheet1.Columns.Get(7).Label = "바코드";
      this.fpPatList_Sheet1.Columns.Get(7).VerticalAlignment = (CellVerticalAlignment) 2;
      this.fpPatList_Sheet1.Columns.Get(7).Width = 83f;
      this.fpPatList_Sheet1.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.fpPatList_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
      ((Column) this.fpPatList_Sheet1.RowHeader.Columns.Default).Resizable = false;
      this.fpPatList_Sheet1.RowHeader.Columns.Get(0).AllowAutoSort = true;
      this.fpPatList_Sheet1.RowHeader.Columns.Get(0).Width = 34f;
      this.fpPatList_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderSeashell";
      ((Row) this.fpPatList_Sheet1.Rows.Default).Height = 25f;
      this.fpPatList_Sheet1.SheetCornerStyle.Parent = "CornerSeashell";
      this.fpPatList_Sheet1.ReferenceStyle = (ReferenceStyle) 0;
      this.SplitContainer3.Dock = DockStyle.Fill;
      this.SplitContainer3.Location = new Point(0, 0);
      this.SplitContainer3.Name = "SplitContainer3";
      this.SplitContainer3.Orientation = Orientation.Horizontal;
      this.SplitContainer3.Panel1.Controls.Add((Control) this.BtnTest);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.BtnPrinter);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.ChkAuto);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.BtnSave);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.BtnClear);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.BtnSearch);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.LblStdcnt);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.Label3);
      this.SplitContainer3.Panel1.Controls.Add((Control) this.ToolStrip1);
      this.SplitContainer3.Panel1MinSize = 66;
      this.SplitContainer3.Panel2.Controls.Add((Control) this.TabPatInfo);
      this.SplitContainer3.Panel2.ForeColor = Color.White;
      this.SplitContainer3.Size = new Size(1243, 706);
      this.SplitContainer3.SplitterDistance = 69;
      this.SplitContainer3.TabIndex = 0;
      this.BtnTest.Location = new Point(920, 25);
      this.BtnTest.Name = "BtnTest";
      this.BtnTest.Size = new Size(46, 36);
      this.BtnTest.TabIndex = 1083;
      this.BtnTest.Text = "test";
      this.BtnTest.UseVisualStyleBackColor = true;
      this.BtnTest.Visible = false;
      this.BtnPrinter.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.BtnPrinter.ForeColor = Color.Maroon;
      this.BtnPrinter.Location = new Point(816, 28);
      this.BtnPrinter.Name = "BtnPrinter";
      this.BtnPrinter.Size = new Size(98, 35);
      this.BtnPrinter.TabIndex = 1082;
      this.BtnPrinter.Text = "출력(&P)";
      this.BtnPrinter.UseVisualStyleBackColor = true;
      this.ChkAuto.AutoSize = true;
      this.ChkAuto.Font = new Font("굴림", 12f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.ChkAuto.Location = new Point(1137, 34);
      this.ChkAuto.Name = "ChkAuto";
      this.ChkAuto.Size = new Size(95, 20);
      this.ChkAuto.TabIndex = 1079;
      this.ChkAuto.Text = "자동전송";
      this.ChkAuto.UseVisualStyleBackColor = true;
      this.BtnSave.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.BtnSave.ForeColor = Color.Maroon;
      this.BtnSave.Location = new Point(322, 28);
      this.BtnSave.Name = "BtnSave";
      this.BtnSave.Size = new Size(88, 35);
      this.BtnSave.TabIndex = 655;
      this.BtnSave.Text = "선택저장";
      this.BtnSave.UseVisualStyleBackColor = true;
      this.BtnClear.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.BtnClear.ForeColor = Color.Maroon;
      this.BtnClear.Location = new Point(228, 28);
      this.BtnClear.Name = "BtnClear";
      this.BtnClear.Size = new Size(88, 35);
      this.BtnClear.TabIndex = 654;
      this.BtnClear.Text = "리스트지움";
      this.BtnClear.UseVisualStyleBackColor = true;
      this.BtnSearch.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.BtnSearch.ForeColor = Color.Maroon;
      this.BtnSearch.Location = new Point(134, 28);
      this.BtnSearch.Name = "BtnSearch";
      this.BtnSearch.Size = new Size(88, 35);
      this.BtnSearch.TabIndex = 653;
      this.BtnSearch.Text = "조 회";
      this.BtnSearch.UseVisualStyleBackColor = true;
      this.LblStdcnt.BackColor = Color.DarkSlateGray;
      this.LblStdcnt.Font = new Font("Verdana", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.LblStdcnt.ForeColor = Color.White;
      this.LblStdcnt.Location = new Point(71, 37);
      this.LblStdcnt.Name = "LblStdcnt";
      this.LblStdcnt.Size = new Size(45, 15);
      this.LblStdcnt.TabIndex = 652;
      this.LblStdcnt.Text = "0 명";
      this.LblStdcnt.TextAlign = ContentAlignment.MiddleRight;
      this.Label3.BackColor = Color.DarkSlateGray;
      this.Label3.ForeColor = Color.White;
      this.Label3.Location = new Point(8, 35);
      this.Label3.Name = "Label3";
      this.Label3.Size = new Size(108, 20);
      this.Label3.TabIndex = 2;
      this.Label3.Text = "조회인원 : ";
      this.Label3.TextAlign = ContentAlignment.MiddleLeft;
      this.ToolStrip1.Items.AddRange(new ToolStripItem[7]
      {
        (ToolStripItem) this.ToolStripLabel3,
        (ToolStripItem) this.ToolStripLabel6,
        (ToolStripItem) this.txtDelay,
        (ToolStripItem) this.deviceMsg,
        (ToolStripItem) this.tsbExcel,
        (ToolStripItem) this.Lbltimer,
        (ToolStripItem) this.txtExcel
      });
      this.ToolStrip1.Location = new Point(0, 0);
      this.ToolStrip1.Name = "ToolStrip1";
      this.ToolStrip1.Size = new Size(1243, 25);
      this.ToolStrip1.TabIndex = 0;
      this.ToolStrip1.Text = "ToolStrip1";
      this.ToolStripLabel3.ForeColor = Color.FromArgb(32, 77, 137);
      this.ToolStripLabel3.Image = (Image) componentResourceManager.GetObject("ToolStripLabel3.Image");
      this.ToolStripLabel3.Name = "ToolStripLabel3";
      this.ToolStripLabel3.Size = new Size(107, 22);
      this.ToolStripLabel3.Text = "검사결과리스트";
      this.ToolStripLabel6.Name = "ToolStripLabel6";
      this.ToolStripLabel6.Size = new Size(58, 22);
      this.ToolStripLabel6.Text = "대기시간:";
      this.txtDelay.Name = "txtDelay";
      this.txtDelay.Size = new Size(100, 25);
      this.txtDelay.Text = "200";
      this.deviceMsg.Name = "deviceMsg";
      this.deviceMsg.Size = new Size(129, 22);
      this.deviceMsg.Text = "||전송상태                 ";
      this.tsbExcel.Image = (Image) componentResourceManager.GetObject("tsbExcel.Image");
      this.tsbExcel.ImageTransparentColor = Color.Magenta;
      this.tsbExcel.Name = "tsbExcel";
      this.tsbExcel.Size = new Size(99, 22);
      this.tsbExcel.Text = "엑셀파일변환";
      this.Lbltimer.Name = "Lbltimer";
      this.Lbltimer.Size = new Size(51, 22);
      this.Lbltimer.Text = "Lbltimer";
      this.txtExcel.Name = "txtExcel";
      this.txtExcel.Size = new Size(300, 25);
      this.TabPatInfo.Controls.Add((Control) this.TabPage1);
      this.TabPatInfo.Controls.Add((Control) this.TabPage2);
      this.TabPatInfo.Controls.Add((Control) this.TabPage3);
      this.TabPatInfo.Dock = DockStyle.Fill;
      this.TabPatInfo.Location = new Point(0, 0);
      this.TabPatInfo.Name = "TabPatInfo";
      this.TabPatInfo.SelectedIndex = 0;
      this.TabPatInfo.Size = new Size(1243, 633);
      this.TabPatInfo.TabIndex = 1;
      this.TabPage1.Controls.Add((Control) this.FpReady);
      this.TabPage1.Location = new Point(4, 22);
      this.TabPage1.Name = "TabPage1";
      this.TabPage1.Padding = new Padding(3);
      this.TabPage1.Size = new Size(1235, 607);
      this.TabPage1.TabIndex = 0;
      this.TabPage1.Text = "대 기 자";
      this.TabPage1.UseVisualStyleBackColor = true;
      ((Control) this.FpReady).AccessibleDescription = "FpReady, Sheet1, Row 0, Column 0, ";
      ((Control) this.FpReady).BackColor = SystemColors.Control;
      ((Control) this.FpReady).Dock = DockStyle.Fill;
      this.FpReady.EditModeReplace = true;
      ((FpScrollBar) this.FpReady.HorizontalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpReady.HorizontalScrollBar).Name = "";
      scrollBarRenderer3.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer3.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer3.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer3.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer3.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer3.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer3.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer3.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer3.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer3.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer3.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpReady.HorizontalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer3;
      ((Control) this.FpReady.HorizontalScrollBar).TabIndex = 44;
      this.FpReady.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      ((Control) this.FpReady).Location = new Point(3, 3);
      this.FpReady.Name = "FpReady";
      namedStyle8.BackColor = Color.NavajoWhite;
      namedStyle8.ForeColor = SystemColors.ControlText;
      namedStyle8.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle8.Renderer = (IRenderer) columnHeaderRenderer78;
      namedStyle8.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle9.BackColor = Color.NavajoWhite;
      namedStyle9.ForeColor = SystemColors.ControlText;
      namedStyle9.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle9.Renderer = (IRenderer) rowHeaderRenderer78;
      namedStyle9.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle10.BackColor = Color.Tan;
      namedStyle10.ForeColor = SystemColors.ControlText;
      namedStyle10.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer3.ActiveBackgroundColor = Color.Goldenrod;
      enhancedCornerRenderer3.GridLineColor = Color.Empty;
      enhancedCornerRenderer3.NormalBackgroundColor = Color.BurlyWood;
      namedStyle10.Renderer = (IRenderer) enhancedCornerRenderer3;
      namedStyle10.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle11.BackColor = Color.CadetBlue;
      namedStyle11.ForeColor = SystemColors.ControlText;
      namedStyle11.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle11.Renderer = (IRenderer) columnHeaderRenderer79;
      namedStyle11.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle12.BackColor = Color.CadetBlue;
      namedStyle12.ForeColor = SystemColors.ControlText;
      namedStyle12.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle12.Renderer = (IRenderer) rowHeaderRenderer79;
      namedStyle12.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle13.BackColor = Color.DimGray;
      namedStyle13.ForeColor = SystemColors.ControlText;
      namedStyle13.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer4.ActiveBackgroundColor = Color.CadetBlue;
      enhancedCornerRenderer4.GridLineColor = Color.Empty;
      enhancedCornerRenderer4.NormalBackgroundColor = Color.SlateGray;
      namedStyle13.Renderer = (IRenderer) enhancedCornerRenderer4;
      namedStyle13.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle14.BackColor = SystemColors.Window;
      namedStyle14.CellType = (ICellType) generalCellType2;
      namedStyle14.ForeColor = SystemColors.WindowText;
      namedStyle14.Renderer = (IRenderer) generalCellType2;
      this.FpReady.NamedStyles.AddRange(new NamedStyle[7]
      {
        namedStyle8,
        namedStyle9,
        namedStyle10,
        namedStyle11,
        namedStyle12,
        namedStyle13,
        namedStyle14
      });
      ((Control) this.FpReady).RightToLeft = RightToLeft.No;
      this.FpReady.RowSplitBoxPolicy = (SplitBoxPolicy) 2;
      this.FpReady.Sheets.AddRange(new SheetView[1]
      {
        this.FpReady_Sheet1
      });
      ((Control) this.FpReady).Size = new Size(1229, 601);
      this.FpReady.Skin = DefaultSpreadSkins.Seashell;
      ((Control) this.FpReady).TabIndex = 0;
      ((FpScrollBar) this.FpReady.VerticalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpReady.VerticalScrollBar).Name = "";
      scrollBarRenderer4.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer4.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer4.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer4.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer4.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer4.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer4.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer4.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer4.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer4.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer4.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpReady.VerticalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer4;
      ((Control) this.FpReady.VerticalScrollBar).TabIndex = 45;
      this.FpReady.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpReady_Sheet1.Reset();
      this.FpReady_Sheet1.SheetName = "Sheet1";
      this.FpReady_Sheet1.ReferenceStyle = (ReferenceStyle) 1;
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 0).CellType = (ICellType) checkBoxCellType1;
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = (object) "ID";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 2).Value = (object) "S";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 3).Value = (object) "검체번호";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 4).Value = (object) "처방일자";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 5).Value = (object) "차트번호";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 6).Value = (object) "성    명";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 7).Value = (object) "S/A";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 8).Value = (object) "생일";
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 9).CellType = (ICellType) checkBoxCellType2;
      this.FpReady_Sheet1.ColumnHeader.Cells.Get(0, 10).Value = (object) "상태";
      this.FpReady_Sheet1.ColumnHeader.DefaultStyle.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.FpReady_Sheet1.ColumnHeader.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpReady_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderSeashell";
      this.FpReady_Sheet1.Columns.Get(0).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(0).CellType = (ICellType) checkBoxCellType3;
      this.FpReady_Sheet1.Columns.Get(0).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(0).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(0).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(1).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(1).Label = "ID";
      this.FpReady_Sheet1.Columns.Get(1).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(1).Width = 25f;
      this.FpReady_Sheet1.Columns.Get(2).AllowAutoSort = true;
      this.FpReady_Sheet1.Columns.Get(2).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(2).Label = "S";
      this.FpReady_Sheet1.Columns.Get(2).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(2).Width = 25f;
      this.FpReady_Sheet1.Columns.Get(3).AllowAutoSort = true;
      this.FpReady_Sheet1.Columns.Get(3).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(3).Label = "검체번호";
      this.FpReady_Sheet1.Columns.Get(3).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(3).Width = 80f;
      this.FpReady_Sheet1.Columns.Get(4).AllowAutoSort = true;
      this.FpReady_Sheet1.Columns.Get(4).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(4).Label = "처방일자";
      this.FpReady_Sheet1.Columns.Get(4).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(4).Width = 73f;
      this.FpReady_Sheet1.Columns.Get(5).AllowAutoSort = true;
      this.FpReady_Sheet1.Columns.Get(5).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(5).Label = "차트번호";
      this.FpReady_Sheet1.Columns.Get(5).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(5).Width = 73f;
      this.FpReady_Sheet1.Columns.Get(6).AllowAutoSort = true;
      this.FpReady_Sheet1.Columns.Get(6).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(6).Label = "성    명";
      this.FpReady_Sheet1.Columns.Get(6).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(6).Width = 70f;
      this.FpReady_Sheet1.Columns.Get(7).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(7).Label = "S/A";
      this.FpReady_Sheet1.Columns.Get(7).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(7).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(8).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(8).Label = "생일";
      this.FpReady_Sheet1.Columns.Get(8).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(8).Width = 67f;
      this.FpReady_Sheet1.Columns.Get(9).BackColor = Color.AliceBlue;
      this.FpReady_Sheet1.Columns.Get(9).CellType = (ICellType) checkBoxCellType4;
      this.FpReady_Sheet1.Columns.Get(9).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(9).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(9).Width = 26f;
      buttonCellType1.ButtonColor2 = SystemColors.ButtonFace;
      this.FpReady_Sheet1.Columns.Get(10).CellType = (ICellType) buttonCellType1;
      this.FpReady_Sheet1.Columns.Get(10).Label = "상태";
      this.FpReady_Sheet1.Columns.Get(10).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(10).Width = 39f;
      this.FpReady_Sheet1.Columns.Get(11).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(11).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(12).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(12).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(13).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(13).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(14).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(14).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(15).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(15).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(16).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(16).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(17).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(17).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(18).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(18).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(19).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(19).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(20).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(20).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(21).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(21).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(22).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(22).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(23).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(23).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(24).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(24).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(25).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(25).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(26).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(26).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(27).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(27).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(28).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(28).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(29).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(29).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(30).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(30).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(31).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(31).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(32).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(32).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(33).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(33).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(34).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(34).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(35).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(35).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(36).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(36).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(37).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(37).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(38).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(38).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(39).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(39).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(40).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(40).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(41).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(41).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(42).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(42).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(43).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(43).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(44).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(44).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(45).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(45).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(46).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(46).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(47).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(47).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(48).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(48).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(49).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(49).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(50).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(50).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(51).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(51).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(52).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(52).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(53).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(53).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(54).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(54).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(55).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(55).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(56).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(56).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(57).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(57).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(58).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(58).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(59).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(59).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(60).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(60).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(61).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(61).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(62).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(62).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(63).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(63).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(64).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(64).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(65).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(65).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(66).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(66).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(67).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(67).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(68).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(68).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(69).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(69).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(70).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(70).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(71).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(71).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(72).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(72).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(73).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(73).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(74).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(74).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(75).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(75).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(76).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(76).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(77).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(77).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(78).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(78).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(79).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(79).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(80).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(80).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(81).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(81).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(82).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(82).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(83).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(83).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(84).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(84).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(85).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(85).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(86).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(86).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(87).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(87).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(88).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(88).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(89).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(89).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(90).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(90).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(91).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(91).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(92).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(92).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(93).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(93).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(94).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(94).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(95).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(95).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(96).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(96).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(97).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(97).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(98).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(98).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(99).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(99).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(100).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(100).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(101).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(101).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(102).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(102).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(103).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(103).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(104).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(104).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(105).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(105).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(106).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(106).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(107).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(107).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(108).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(108).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(109).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(109).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(110).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(110).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(111).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(111).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(112).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(112).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(113).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(113).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(114).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(114).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(115).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(115).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(116).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(116).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(117).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(117).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(118).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(118).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(119).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(119).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(120).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(120).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(121).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(121).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(122).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(122).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(123).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(123).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(124).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(124).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(125).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(125).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(126).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(126).Width = 29f;
      this.FpReady_Sheet1.Columns.Get((int) sbyte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get((int) sbyte.MaxValue).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(128).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(128).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(129).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(129).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(130).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(130).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(131).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(131).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(132).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(132).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(133).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(133).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(134).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(134).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(135).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(135).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(136).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(136).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(137).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(137).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(138).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(138).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(139).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(139).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(140).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(140).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(141).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(141).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(142).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(142).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(143).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(143).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(144).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(144).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(145).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(145).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(146).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(146).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(147).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(147).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(148).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(148).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(149).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(149).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(150).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(150).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(151).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(151).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(152).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(152).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(153).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(153).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(154).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(154).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(155).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(155).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(156).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(156).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(157).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(157).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(158).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(158).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(159).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(159).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(160).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(160).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(161).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(161).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(162).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(162).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(163).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(163).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(164).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(164).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(165).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(165).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(166).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(166).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(167).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(167).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(168).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(168).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(169).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(169).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(170).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(170).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(171).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(171).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(172).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(172).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(173).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(173).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(174).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(174).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(175).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(175).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(176).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(176).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(177).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(177).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(178).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(178).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(179).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(179).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(180).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(180).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(181).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(181).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(182).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(182).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(183).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(183).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(184).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(184).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(185).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(185).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(186).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(186).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(187).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(187).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(188).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(188).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(189).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(189).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(190).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(190).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(191).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(191).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(192).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(192).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(193).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(193).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(194).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(194).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(195).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(195).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(196).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(196).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(197).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(197).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(198).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(198).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(199).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(199).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(200).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(200).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(201).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(201).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(202).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(202).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(203).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(203).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(204).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(204).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(205).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(205).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(206).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(206).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(207).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(207).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(208).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(208).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(209).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(209).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(210).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(210).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(211).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(211).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(212).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(212).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(213).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(213).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(214).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(214).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(215).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(215).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(216).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(216).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(217).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(217).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(218).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(218).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(219).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(219).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(220).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(220).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(221).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(221).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(222).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(222).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(223).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(223).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(224).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(224).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(225).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(225).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(226).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(226).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(227).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(227).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(228).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(228).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(229).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(229).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(230).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(230).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(231).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(231).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(232).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(232).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(233).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(233).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(234).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(234).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(235).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(235).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(236).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(236).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(237).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(237).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(238).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(238).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(239).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(239).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(240).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(240).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(241).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(241).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(242).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(242).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(243).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(243).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(244).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(244).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(245).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(245).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(246).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(246).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(247).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(247).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(248).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(248).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(249).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(249).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(250).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(250).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(251).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(251).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(252).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(252).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(253).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(253).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(254).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(254).Width = 29f;
      this.FpReady_Sheet1.Columns.Get((int) byte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get((int) byte.MaxValue).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(256).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(256).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(257).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(257).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(258).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(258).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(259).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(259).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(260).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(260).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(261).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(261).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(262).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(262).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(263).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(263).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(264).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(264).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(265).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(265).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(266).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(266).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(267).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(267).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(268).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(268).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(269).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(269).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(270).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(270).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(271).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(271).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(272).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(272).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(273).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(273).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(274).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(274).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(275).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(275).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(276).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(276).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(277).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(277).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(278).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(278).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(279).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(279).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(280).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(280).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(281).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(281).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(282).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(282).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(283).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(283).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(284).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(284).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(285).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(285).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(286).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(286).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(287).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(287).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(288).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(288).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(289).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(289).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(290).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(290).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(291).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(291).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(292).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(292).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(293).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(293).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(294).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(294).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(295).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(295).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(296).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(296).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(297).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(297).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(298).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(298).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(299).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(299).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(300).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(300).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(301).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(301).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(302).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(302).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(303).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(303).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(304).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(304).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(305).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(305).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(306).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(306).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(307).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(307).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(308).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(308).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(309).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(309).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(310).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(310).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(311).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(311).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(312).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(312).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(313).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(313).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(314).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(314).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(315).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(315).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(316).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(316).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(317).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(317).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(318).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(318).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(319).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(319).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(320).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(320).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(321).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(321).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(322).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(322).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(323).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(323).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(324).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(324).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(325).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(325).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(326).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(326).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(327).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(327).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(328).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(328).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(329).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(329).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(330).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(330).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(331).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(331).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(332).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(332).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(333).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(333).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(334).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(334).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(335).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(335).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(336).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(336).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(337).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(337).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(338).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(338).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(339).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(339).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(340).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(340).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(341).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(341).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(342).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(342).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(343).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(343).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(344).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(344).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(345).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(345).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(346).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(346).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(347).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(347).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(348).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(348).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(349).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(349).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(350).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(350).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(351).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(351).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(352).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(352).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(353).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(353).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(354).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(354).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(355).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(355).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(356).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(356).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(357).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(357).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(358).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(358).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(359).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(359).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(360).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(360).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(361).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(361).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(362).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(362).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(363).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(363).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(364).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(364).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(365).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(365).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(366).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(366).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(367).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(367).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(368).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(368).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(369).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(369).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(370).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(370).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(371).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(371).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(372).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(372).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(373).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(373).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(374).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(374).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(375).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(375).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(376).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(376).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(377).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(377).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(378).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(378).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(379).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(379).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(380).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(380).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(381).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(381).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(382).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(382).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(383).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(383).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(384).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(384).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(385).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(385).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(386).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(386).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(387).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(387).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(388).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(388).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(389).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(389).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(390).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(390).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(391).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(391).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(392).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(392).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(393).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(393).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(394).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(394).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(395).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(395).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(396).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(396).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(397).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(397).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(398).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(398).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(399).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(399).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(400).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(400).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(401).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(401).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(402).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(402).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(403).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(403).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(404).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(404).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(405).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(405).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(406).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(406).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(407).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(407).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(408).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(408).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(409).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(409).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(410).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(410).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(411).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(411).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(412).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(412).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(413).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(413).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(414).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(414).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(415).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(415).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(416).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(416).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(417).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(417).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(418).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(418).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(419).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(419).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(420).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(420).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(421).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(421).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(422).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(422).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(423).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(423).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(424).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(424).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(425).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(425).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(426).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(426).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(427).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(427).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(428).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(428).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(429).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(429).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(430).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(430).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(431).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(431).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(432).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(432).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(433).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(433).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(434).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(434).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(435).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(435).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(436).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(436).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(437).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(437).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(438).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(438).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(439).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(439).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(440).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(440).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(441).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(441).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(442).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(442).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(443).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(443).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(444).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(444).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(445).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(445).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(446).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(446).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(447).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(447).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(448).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(448).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(449).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(449).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(450).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(450).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(451).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(451).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(452).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(452).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(453).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(453).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(454).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(454).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(455).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(455).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(456).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(456).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(457).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(457).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(458).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(458).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(459).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(459).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(460).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(460).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(461).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(461).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(462).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(462).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(463).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(463).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(464).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(464).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(465).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(465).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(466).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(466).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(467).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(467).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(468).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(468).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(469).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(469).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(470).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(470).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(471).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(471).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(472).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(472).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(473).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(473).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(474).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(474).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(475).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(475).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(476).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(476).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(477).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(477).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(478).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(478).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(479).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(479).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(480).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(480).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(481).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(481).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(482).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(482).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(483).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(483).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(484).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(484).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(485).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(485).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(486).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(486).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(487).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(487).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(488).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(488).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(489).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(489).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(490).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(490).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(491).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(491).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(492).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(492).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(493).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(493).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(494).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(494).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(495).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(495).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(496).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(496).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(497).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(497).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(498).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(498).Width = 29f;
      this.FpReady_Sheet1.Columns.Get(499).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpReady_Sheet1.Columns.Get(499).Width = 29f;
      this.FpReady_Sheet1.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpReady_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
      this.FpReady_Sheet1.DefaultStyle.VerticalAlignment = (CellVerticalAlignment) 2;
      ((Column) this.FpReady_Sheet1.RowHeader.Columns.Default).Resizable = false;
      this.FpReady_Sheet1.RowHeader.Columns.Get(0).Width = 31f;
      this.FpReady_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderSeashell";
      ((Row) this.FpReady_Sheet1.Rows.Default).Height = 25f;
      this.FpReady_Sheet1.SheetCornerStyle.Parent = "CornerSeashell";
      this.FpReady_Sheet1.ReferenceStyle = (ReferenceStyle) 0;
      this.TabPage2.Controls.Add((Control) this.FpPatResult);
      this.TabPage2.Location = new Point(4, 22);
      this.TabPage2.Name = "TabPage2";
      this.TabPage2.Padding = new Padding(3);
      this.TabPage2.Size = new Size(1235, 607);
      this.TabPage2.TabIndex = 1;
      this.TabPage2.Text = "인터페이스";
      this.TabPage2.UseVisualStyleBackColor = true;
      ((Control) this.FpPatResult).AccessibleDescription = "FpPatResult, Sheet1, Row 0, Column 0, ";
      ((Control) this.FpPatResult).BackColor = SystemColors.Control;
      ((Control) this.FpPatResult).Dock = DockStyle.Fill;
      this.FpPatResult.EditModeReplace = true;
      ((FpScrollBar) this.FpPatResult.HorizontalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpPatResult.HorizontalScrollBar).Name = "";
      scrollBarRenderer5.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer5.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer5.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer5.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer5.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer5.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer5.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer5.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer5.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer5.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer5.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpPatResult.HorizontalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer5;
      ((Control) this.FpPatResult.HorizontalScrollBar).TabIndex = 38;
      this.FpPatResult.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      ((Control) this.FpPatResult).Location = new Point(3, 3);
      this.FpPatResult.Name = "FpPatResult";
      namedStyle15.BackColor = Color.NavajoWhite;
      namedStyle15.ForeColor = SystemColors.ControlText;
      namedStyle15.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle15.Renderer = (IRenderer) columnHeaderRenderer80;
      namedStyle15.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle16.BackColor = Color.NavajoWhite;
      namedStyle16.ForeColor = SystemColors.ControlText;
      namedStyle16.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle16.Renderer = (IRenderer) rowHeaderRenderer80;
      namedStyle16.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle17.BackColor = Color.Tan;
      namedStyle17.ForeColor = SystemColors.ControlText;
      namedStyle17.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer5.ActiveBackgroundColor = Color.Goldenrod;
      enhancedCornerRenderer5.GridLineColor = Color.Empty;
      enhancedCornerRenderer5.NormalBackgroundColor = Color.BurlyWood;
      namedStyle17.Renderer = (IRenderer) enhancedCornerRenderer5;
      namedStyle17.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle18.BackColor = Color.CadetBlue;
      namedStyle18.ForeColor = SystemColors.ControlText;
      namedStyle18.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle18.Renderer = (IRenderer) columnHeaderRenderer81;
      namedStyle18.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle19.BackColor = Color.CadetBlue;
      namedStyle19.ForeColor = SystemColors.ControlText;
      namedStyle19.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle19.Renderer = (IRenderer) rowHeaderRenderer81;
      namedStyle19.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle20.BackColor = Color.DimGray;
      namedStyle20.ForeColor = SystemColors.ControlText;
      namedStyle20.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer6.ActiveBackgroundColor = Color.CadetBlue;
      enhancedCornerRenderer6.GridLineColor = Color.Empty;
      enhancedCornerRenderer6.NormalBackgroundColor = Color.SlateGray;
      namedStyle20.Renderer = (IRenderer) enhancedCornerRenderer6;
      namedStyle20.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle21.BackColor = SystemColors.Window;
      namedStyle21.CellType = (ICellType) generalCellType3;
      namedStyle21.ForeColor = SystemColors.WindowText;
      namedStyle21.Renderer = (IRenderer) generalCellType3;
      this.FpPatResult.NamedStyles.AddRange(new NamedStyle[7]
      {
        namedStyle15,
        namedStyle16,
        namedStyle17,
        namedStyle18,
        namedStyle19,
        namedStyle20,
        namedStyle21
      });
      ((Control) this.FpPatResult).RightToLeft = RightToLeft.No;
      this.FpPatResult.RowSplitBoxPolicy = (SplitBoxPolicy) 2;
      this.FpPatResult.Sheets.AddRange(new SheetView[1]
      {
        this.FpPatResult_Sheet1
      });
      ((Control) this.FpPatResult).Size = new Size(1229, 601);
      this.FpPatResult.Skin = DefaultSpreadSkins.Seashell;
      ((Control) this.FpPatResult).TabIndex = 1;
      ((FpScrollBar) this.FpPatResult.VerticalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpPatResult.VerticalScrollBar).Name = "";
      scrollBarRenderer6.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer6.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer6.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer6.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer6.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer6.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer6.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer6.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer6.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer6.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer6.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpPatResult.VerticalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer6;
      ((Control) this.FpPatResult.VerticalScrollBar).TabIndex = 39;
      this.FpPatResult.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpPatResult_Sheet1.Reset();
      this.FpPatResult_Sheet1.SheetName = "Sheet1";
      this.FpPatResult_Sheet1.ReferenceStyle = (ReferenceStyle) 1;
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 0).CellType = (ICellType) checkBoxCellType5;
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = (object) "ID";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 2).Value = (object) "S";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 3).Value = (object) "검체번호";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 4).Value = (object) "처방일자";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 5).Value = (object) "차트번호";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 6).Value = (object) "성    명";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 7).Value = (object) "S/A";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 8).Value = (object) "생일";
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 9).CellType = (ICellType) checkBoxCellType6;
      this.FpPatResult_Sheet1.ColumnHeader.Cells.Get(0, 10).Value = (object) "상태";
      this.FpPatResult_Sheet1.ColumnHeader.DefaultStyle.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.FpPatResult_Sheet1.ColumnHeader.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpPatResult_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderSeashell";
      this.FpPatResult_Sheet1.Columns.Get(0).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(0).CellType = (ICellType) checkBoxCellType7;
      this.FpPatResult_Sheet1.Columns.Get(0).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(0).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(0).Width = 26f;
      this.FpPatResult_Sheet1.Columns.Get(1).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(1).Label = "ID";
      this.FpPatResult_Sheet1.Columns.Get(1).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(1).Width = 25f;
      this.FpPatResult_Sheet1.Columns.Get(2).AllowAutoSort = true;
      this.FpPatResult_Sheet1.Columns.Get(2).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(2).Label = "S";
      this.FpPatResult_Sheet1.Columns.Get(2).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(2).Width = 25f;
      this.FpPatResult_Sheet1.Columns.Get(3).AllowAutoSort = true;
      this.FpPatResult_Sheet1.Columns.Get(3).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(3).Label = "검체번호";
      this.FpPatResult_Sheet1.Columns.Get(3).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(3).Width = 80f;
      this.FpPatResult_Sheet1.Columns.Get(4).AllowAutoSort = true;
      this.FpPatResult_Sheet1.Columns.Get(4).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(4).Label = "처방일자";
      this.FpPatResult_Sheet1.Columns.Get(4).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(4).Width = 73f;
      this.FpPatResult_Sheet1.Columns.Get(5).AllowAutoSort = true;
      this.FpPatResult_Sheet1.Columns.Get(5).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(5).Label = "차트번호";
      this.FpPatResult_Sheet1.Columns.Get(5).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(5).Width = 73f;
      this.FpPatResult_Sheet1.Columns.Get(6).AllowAutoSort = true;
      this.FpPatResult_Sheet1.Columns.Get(6).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(6).Label = "성    명";
      this.FpPatResult_Sheet1.Columns.Get(6).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(6).Width = 70f;
      this.FpPatResult_Sheet1.Columns.Get(7).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(7).Label = "S/A";
      this.FpPatResult_Sheet1.Columns.Get(7).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(7).Width = 31f;
      this.FpPatResult_Sheet1.Columns.Get(8).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(8).Label = "생일";
      this.FpPatResult_Sheet1.Columns.Get(8).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(8).Width = 70f;
      this.FpPatResult_Sheet1.Columns.Get(9).BackColor = Color.AliceBlue;
      this.FpPatResult_Sheet1.Columns.Get(9).CellType = (ICellType) checkBoxCellType8;
      this.FpPatResult_Sheet1.Columns.Get(9).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(9).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(9).Width = 26f;
      buttonCellType2.ButtonColor2 = SystemColors.ButtonFace;
      this.FpPatResult_Sheet1.Columns.Get(10).CellType = (ICellType) buttonCellType2;
      this.FpPatResult_Sheet1.Columns.Get(10).Label = "상태";
      this.FpPatResult_Sheet1.Columns.Get(10).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(10).Width = 39f;
      this.FpPatResult_Sheet1.Columns.Get(11).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(11).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(12).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(12).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(13).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(13).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(14).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(14).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(15).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(15).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(16).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(16).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(17).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(17).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(18).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(18).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(19).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(19).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(20).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(20).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(21).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(21).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(22).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(22).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(23).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(23).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(24).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(24).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(25).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(25).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(26).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(26).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(27).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(27).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(28).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(28).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(29).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(29).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(30).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(30).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(31).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(31).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(32).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(32).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(33).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(33).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(34).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(34).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(35).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(35).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(36).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(36).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(37).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(37).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(38).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(38).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(39).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(39).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(40).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(40).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(41).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(41).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(42).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(42).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(43).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(43).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(44).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(44).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(45).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(45).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(46).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(46).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(47).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(47).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(48).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(48).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(49).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(49).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(50).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(50).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(51).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(51).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(52).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(52).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(53).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(53).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(54).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(54).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(55).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(55).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(56).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(56).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(57).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(57).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(58).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(58).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(59).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(59).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(60).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(60).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(61).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(61).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(62).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(62).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(63).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(63).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(64).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(64).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(65).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(65).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(66).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(66).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(67).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(67).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(68).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(68).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(69).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(69).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(70).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(70).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(71).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(71).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(72).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(72).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(73).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(73).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(74).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(74).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(75).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(75).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(76).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(76).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(77).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(77).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(78).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(78).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(79).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(79).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(80).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(80).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(81).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(81).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(82).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(82).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(83).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(83).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(84).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(84).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(85).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(85).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(86).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(86).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(87).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(87).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(88).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(88).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(89).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(89).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(90).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(90).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(91).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(91).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(92).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(92).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(93).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(93).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(94).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(94).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(95).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(95).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(96).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(96).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(97).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(97).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(98).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(98).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(99).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(99).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(100).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(100).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(101).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(101).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(102).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(102).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(103).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(103).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(104).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(104).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(105).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(105).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(106).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(106).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(107).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(107).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(108).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(108).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(109).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(109).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(110).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(110).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(111).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(111).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(112).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(112).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(113).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(113).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(114).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(114).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(115).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(115).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(116).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(116).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(117).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(117).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(118).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(118).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(119).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(119).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(120).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(120).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(121).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(121).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(122).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(122).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(123).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(123).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(124).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(124).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(125).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(125).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(126).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(126).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get((int) sbyte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get((int) sbyte.MaxValue).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(128).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(128).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(129).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(129).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(130).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(130).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(131).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(131).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(132).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(132).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(133).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(133).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(134).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(134).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(135).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(135).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(136).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(136).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(137).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(137).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(138).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(138).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(139).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(139).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(140).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(140).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(141).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(141).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(142).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(142).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(143).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(143).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(144).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(144).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(145).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(145).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(146).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(146).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(147).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(147).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(148).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(148).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(149).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(149).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(150).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(150).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(151).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(151).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(152).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(152).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(153).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(153).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(154).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(154).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(155).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(155).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(156).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(156).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(157).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(157).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(158).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(158).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(159).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(159).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(160).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(160).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(161).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(161).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(162).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(162).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(163).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(163).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(164).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(164).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(165).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(165).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(166).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(166).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(167).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(167).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(168).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(168).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(169).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(169).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(170).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(170).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(171).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(171).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(172).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(172).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(173).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(173).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(174).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(174).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(175).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(175).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(176).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(176).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(177).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(177).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(178).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(178).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(179).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(179).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(180).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(180).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(181).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(181).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(182).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(182).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(183).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(183).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(184).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(184).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(185).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(185).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(186).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(186).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(187).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(187).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(188).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(188).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(189).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(189).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(190).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(190).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(191).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(191).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(192).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(192).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(193).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(193).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(194).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(194).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(195).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(195).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(196).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(196).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(197).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(197).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(198).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(198).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(199).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(199).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(200).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(200).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(201).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(201).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(202).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(202).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(203).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(203).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(204).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(204).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(205).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(205).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(206).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(206).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(207).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(207).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(208).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(208).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(209).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(209).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(210).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(210).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(211).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(211).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(212).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(212).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(213).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(213).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(214).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(214).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(215).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(215).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(216).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(216).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(217).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(217).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(218).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(218).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(219).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(219).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(220).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(220).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(221).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(221).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(222).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(222).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(223).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(223).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(224).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(224).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(225).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(225).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(226).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(226).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(227).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(227).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(228).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(228).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(229).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(229).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(230).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(230).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(231).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(231).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(232).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(232).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(233).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(233).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(234).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(234).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(235).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(235).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(236).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(236).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(237).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(237).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(238).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(238).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(239).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(239).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(240).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(240).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(241).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(241).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(242).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(242).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(243).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(243).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(244).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(244).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(245).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(245).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(246).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(246).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(247).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(247).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(248).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(248).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(249).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(249).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(250).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(250).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(251).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(251).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(252).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(252).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(253).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(253).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(254).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(254).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get((int) byte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get((int) byte.MaxValue).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(256).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(256).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(257).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(257).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(258).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(258).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(259).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(259).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(260).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(260).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(261).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(261).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(262).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(262).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(263).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(263).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(264).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(264).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(265).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(265).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(266).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(266).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(267).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(267).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(268).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(268).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(269).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(269).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(270).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(270).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(271).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(271).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(272).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(272).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(273).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(273).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(274).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(274).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(275).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(275).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(276).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(276).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(277).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(277).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(278).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(278).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(279).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(279).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(280).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(280).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(281).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(281).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(282).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(282).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(283).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(283).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(284).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(284).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(285).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(285).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(286).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(286).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(287).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(287).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(288).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(288).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(289).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(289).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(290).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(290).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(291).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(291).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(292).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(292).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(293).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(293).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(294).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(294).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(295).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(295).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(296).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(296).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(297).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(297).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(298).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(298).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(299).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(299).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(300).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(300).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(301).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(301).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(302).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(302).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(303).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(303).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(304).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(304).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(305).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(305).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(306).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(306).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(307).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(307).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(308).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(308).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(309).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(309).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(310).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(310).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(311).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(311).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(312).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(312).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(313).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(313).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(314).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(314).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(315).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(315).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(316).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(316).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(317).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(317).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(318).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(318).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(319).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(319).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(320).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(320).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(321).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(321).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(322).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(322).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(323).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(323).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(324).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(324).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(325).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(325).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(326).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(326).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(327).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(327).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(328).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(328).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(329).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(329).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(330).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(330).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(331).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(331).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(332).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(332).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(333).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(333).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(334).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(334).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(335).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(335).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(336).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(336).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(337).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(337).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(338).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(338).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(339).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(339).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(340).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(340).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(341).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(341).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(342).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(342).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(343).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(343).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(344).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(344).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(345).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(345).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(346).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(346).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(347).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(347).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(348).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(348).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(349).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(349).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(350).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(350).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(351).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(351).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(352).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(352).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(353).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(353).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(354).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(354).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(355).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(355).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(356).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(356).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(357).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(357).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(358).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(358).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(359).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(359).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(360).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(360).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(361).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(361).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(362).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(362).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(363).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(363).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(364).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(364).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(365).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(365).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(366).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(366).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(367).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(367).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(368).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(368).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(369).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(369).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(370).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(370).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(371).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(371).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(372).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(372).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(373).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(373).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(374).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(374).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(375).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(375).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(376).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(376).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(377).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(377).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(378).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(378).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(379).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(379).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(380).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(380).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(381).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(381).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(382).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(382).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(383).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(383).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(384).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(384).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(385).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(385).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(386).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(386).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(387).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(387).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(388).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(388).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(389).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(389).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(390).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(390).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(391).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(391).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(392).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(392).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(393).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(393).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(394).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(394).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(395).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(395).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(396).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(396).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(397).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(397).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(398).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(398).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(399).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(399).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(400).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(400).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(401).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(401).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(402).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(402).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(403).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(403).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(404).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(404).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(405).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(405).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(406).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(406).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(407).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(407).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(408).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(408).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(409).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(409).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(410).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(410).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(411).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(411).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(412).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(412).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(413).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(413).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(414).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(414).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(415).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(415).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(416).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(416).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(417).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(417).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(418).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(418).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(419).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(419).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(420).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(420).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(421).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(421).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(422).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(422).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(423).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(423).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(424).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(424).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(425).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(425).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(426).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(426).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(427).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(427).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(428).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(428).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(429).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(429).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(430).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(430).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(431).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(431).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(432).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(432).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(433).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(433).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(434).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(434).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(435).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(435).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(436).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(436).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(437).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(437).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(438).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(438).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(439).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(439).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(440).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(440).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(441).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(441).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(442).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(442).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(443).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(443).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(444).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(444).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(445).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(445).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(446).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(446).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(447).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(447).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(448).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(448).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(449).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(449).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(450).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(450).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(451).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(451).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(452).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(452).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(453).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(453).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(454).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(454).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(455).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(455).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(456).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(456).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(457).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(457).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(458).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(458).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(459).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(459).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(460).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(460).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(461).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(461).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(462).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(462).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(463).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(463).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(464).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(464).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(465).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(465).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(466).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(466).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(467).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(467).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(468).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(468).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(469).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(469).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(470).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(470).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(471).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(471).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(472).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(472).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(473).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(473).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(474).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(474).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(475).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(475).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(476).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(476).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(477).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(477).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(478).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(478).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(479).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(479).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(480).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(480).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(481).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(481).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(482).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(482).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(483).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(483).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(484).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(484).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(485).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(485).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(486).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(486).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(487).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(487).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(488).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(488).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(489).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(489).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(490).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(490).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(491).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(491).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(492).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(492).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(493).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(493).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(494).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(494).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(495).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(495).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(496).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(496).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(497).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(497).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(498).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(498).Width = 29f;
      this.FpPatResult_Sheet1.Columns.Get(499).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpPatResult_Sheet1.Columns.Get(499).Width = 29f;
      this.FpPatResult_Sheet1.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpPatResult_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
      this.FpPatResult_Sheet1.DefaultStyle.VerticalAlignment = (CellVerticalAlignment) 2;
      ((Column) this.FpPatResult_Sheet1.RowHeader.Columns.Default).Resizable = false;
      this.FpPatResult_Sheet1.RowHeader.Columns.Get(0).Width = 22f;
      this.FpPatResult_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderSeashell";
      ((Row) this.FpPatResult_Sheet1.Rows.Default).Height = 25f;
      this.FpPatResult_Sheet1.SheetCornerStyle.Parent = "CornerSeashell";
      this.FpPatResult_Sheet1.ReferenceStyle = (ReferenceStyle) 0;
      this.TabPage3.Controls.Add((Control) this.FpDevice);
      this.TabPage3.Location = new Point(4, 22);
      this.TabPage3.Name = "TabPage3";
      this.TabPage3.Size = new Size(1235, 607);
      this.TabPage3.TabIndex = 2;
      this.TabPage3.Text = "완료자";
      this.TabPage3.UseVisualStyleBackColor = true;
      ((Control) this.FpDevice).AccessibleDescription = "FpDevice, Sheet1, Row 0, Column 0, ";
      ((Control) this.FpDevice).BackColor = SystemColors.Control;
      ((Control) this.FpDevice).Dock = DockStyle.Fill;
      this.FpDevice.EditModeReplace = true;
      ((FpScrollBar) this.FpDevice.HorizontalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpDevice.HorizontalScrollBar).Name = "";
      scrollBarRenderer7.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer7.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer7.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer7.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer7.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer7.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer7.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer7.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer7.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer7.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer7.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpDevice.HorizontalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer7;
      ((Control) this.FpDevice.HorizontalScrollBar).TabIndex = 40;
      this.FpDevice.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      ((Control) this.FpDevice).Location = new Point(0, 0);
      this.FpDevice.Name = "FpDevice";
      namedStyle22.BackColor = Color.NavajoWhite;
      namedStyle22.ForeColor = SystemColors.ControlText;
      namedStyle22.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle22.Renderer = (IRenderer) columnHeaderRenderer82;
      namedStyle22.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle23.BackColor = Color.NavajoWhite;
      namedStyle23.ForeColor = SystemColors.ControlText;
      namedStyle23.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle23.Renderer = (IRenderer) rowHeaderRenderer82;
      namedStyle23.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle24.BackColor = Color.Tan;
      namedStyle24.ForeColor = SystemColors.ControlText;
      namedStyle24.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer7.ActiveBackgroundColor = Color.Goldenrod;
      enhancedCornerRenderer7.GridLineColor = Color.Empty;
      enhancedCornerRenderer7.NormalBackgroundColor = Color.BurlyWood;
      namedStyle24.Renderer = (IRenderer) enhancedCornerRenderer7;
      namedStyle24.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle25.BackColor = Color.CadetBlue;
      namedStyle25.ForeColor = SystemColors.ControlText;
      namedStyle25.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle25.Renderer = (IRenderer) columnHeaderRenderer83;
      namedStyle25.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle26.BackColor = Color.CadetBlue;
      namedStyle26.ForeColor = SystemColors.ControlText;
      namedStyle26.HorizontalAlignment = (CellHorizontalAlignment) 2;
      namedStyle26.Renderer = (IRenderer) rowHeaderRenderer83;
      namedStyle26.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle27.BackColor = Color.DimGray;
      namedStyle27.ForeColor = SystemColors.ControlText;
      namedStyle27.HorizontalAlignment = (CellHorizontalAlignment) 2;
      enhancedCornerRenderer8.ActiveBackgroundColor = Color.CadetBlue;
      enhancedCornerRenderer8.GridLineColor = Color.Empty;
      enhancedCornerRenderer8.NormalBackgroundColor = Color.SlateGray;
      namedStyle27.Renderer = (IRenderer) enhancedCornerRenderer8;
      namedStyle27.VerticalAlignment = (CellVerticalAlignment) 2;
      namedStyle28.BackColor = SystemColors.Window;
      namedStyle28.CellType = (ICellType) generalCellType4;
      namedStyle28.ForeColor = SystemColors.WindowText;
      namedStyle28.Renderer = (IRenderer) generalCellType4;
      this.FpDevice.NamedStyles.AddRange(new NamedStyle[7]
      {
        namedStyle22,
        namedStyle23,
        namedStyle24,
        namedStyle25,
        namedStyle26,
        namedStyle27,
        namedStyle28
      });
      ((Control) this.FpDevice).RightToLeft = RightToLeft.No;
      this.FpDevice.RowSplitBoxPolicy = (SplitBoxPolicy) 2;
      this.FpDevice.Sheets.AddRange(new SheetView[1]
      {
        this.FpDevice_Sheet1
      });
      ((Control) this.FpDevice).Size = new Size(1235, 607);
      this.FpDevice.Skin = DefaultSpreadSkins.Seashell;
      ((Control) this.FpDevice).TabIndex = 1;
      ((FpScrollBar) this.FpDevice.VerticalScrollBar).Buttons = new FpScrollBarButtonCollection("BackwardLineButton,ThumbTrack,ForwardLineButton");
      ((Control) this.FpDevice.VerticalScrollBar).Name = "";
      scrollBarRenderer8.ArrowColor = Color.DarkSlateGray;
      scrollBarRenderer8.ArrowHoveredColor = Color.DarkSlateGray;
      scrollBarRenderer8.ArrowSelectedColor = Color.DarkSlateGray;
      scrollBarRenderer8.ButtonBackgroundColor = Color.CadetBlue;
      scrollBarRenderer8.ButtonBorderColor = Color.SlateGray;
      scrollBarRenderer8.ButtonHoveredBackgroundColor = Color.SlateGray;
      scrollBarRenderer8.ButtonHoveredBorderColor = Color.DarkGray;
      scrollBarRenderer8.ButtonSelectedBackgroundColor = Color.DarkGray;
      scrollBarRenderer8.ButtonSelectedBorderColor = Color.CadetBlue;
      scrollBarRenderer8.TrackBarBackgroundColor = Color.CadetBlue;
      scrollBarRenderer8.TrackBarSelectedBackgroundColor = Color.SlateGray;
      ((FpScrollBar) this.FpDevice.VerticalScrollBar).Renderer = (IScrollBarRenderer) scrollBarRenderer8;
      ((Control) this.FpDevice.VerticalScrollBar).TabIndex = 41;
      this.FpDevice.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpDevice_Sheet1.Reset();
      this.FpDevice_Sheet1.SheetName = "Sheet1";
      this.FpDevice_Sheet1.ReferenceStyle = (ReferenceStyle) 1;
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 0).CellType = (ICellType) checkBoxCellType9;
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 1).Value = (object) "ID";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 2).Value = (object) "S";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 3).Value = (object) "검체번호";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 4).Value = (object) "처방일자";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 5).Value = (object) "차트번호";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 6).Value = (object) "성    명";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 7).Value = (object) "S/A";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 8).Value = (object) "생일";
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 9).CellType = (ICellType) checkBoxCellType10;
      this.FpDevice_Sheet1.ColumnHeader.Cells.Get(0, 10).Value = (object) "상태";
      this.FpDevice_Sheet1.ColumnHeader.DefaultStyle.Font = new Font("굴림", 9f, FontStyle.Bold, GraphicsUnit.Point, (byte) 129);
      this.FpDevice_Sheet1.ColumnHeader.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpDevice_Sheet1.ColumnHeader.DefaultStyle.Parent = "ColumnHeaderSeashell";
      this.FpDevice_Sheet1.Columns.Get(0).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(0).CellType = (ICellType) checkBoxCellType11;
      this.FpDevice_Sheet1.Columns.Get(0).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(0).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(0).Width = 26f;
      this.FpDevice_Sheet1.Columns.Get(1).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(1).Label = "ID";
      this.FpDevice_Sheet1.Columns.Get(1).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(1).Width = 25f;
      this.FpDevice_Sheet1.Columns.Get(2).AllowAutoSort = true;
      this.FpDevice_Sheet1.Columns.Get(2).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(2).Label = "S";
      this.FpDevice_Sheet1.Columns.Get(2).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(2).Width = 25f;
      this.FpDevice_Sheet1.Columns.Get(3).AllowAutoSort = true;
      this.FpDevice_Sheet1.Columns.Get(3).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(3).Label = "검체번호";
      this.FpDevice_Sheet1.Columns.Get(3).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(3).Width = 80f;
      this.FpDevice_Sheet1.Columns.Get(4).AllowAutoSort = true;
      this.FpDevice_Sheet1.Columns.Get(4).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(4).Label = "처방일자";
      this.FpDevice_Sheet1.Columns.Get(4).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(4).Width = 73f;
      this.FpDevice_Sheet1.Columns.Get(5).AllowAutoSort = true;
      this.FpDevice_Sheet1.Columns.Get(5).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(5).Label = "차트번호";
      this.FpDevice_Sheet1.Columns.Get(5).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(5).Width = 73f;
      this.FpDevice_Sheet1.Columns.Get(6).AllowAutoSort = true;
      this.FpDevice_Sheet1.Columns.Get(6).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(6).Label = "성    명";
      this.FpDevice_Sheet1.Columns.Get(6).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(6).Width = 70f;
      this.FpDevice_Sheet1.Columns.Get(7).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(7).Label = "S/A";
      this.FpDevice_Sheet1.Columns.Get(7).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(7).Width = 46f;
      this.FpDevice_Sheet1.Columns.Get(8).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(8).Label = "생일";
      this.FpDevice_Sheet1.Columns.Get(8).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(8).Width = 70f;
      this.FpDevice_Sheet1.Columns.Get(9).BackColor = Color.AliceBlue;
      this.FpDevice_Sheet1.Columns.Get(9).CellType = (ICellType) checkBoxCellType12;
      this.FpDevice_Sheet1.Columns.Get(9).HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(9).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(9).Width = 26f;
      buttonCellType3.ButtonColor2 = SystemColors.ButtonFace;
      this.FpDevice_Sheet1.Columns.Get(10).CellType = (ICellType) buttonCellType3;
      this.FpDevice_Sheet1.Columns.Get(10).Label = "상태";
      this.FpDevice_Sheet1.Columns.Get(10).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(10).Width = 39f;
      this.FpDevice_Sheet1.Columns.Get(11).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(11).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(12).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(12).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(13).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(13).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(14).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(14).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(15).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(15).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(16).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(16).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(17).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(17).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(18).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(18).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(19).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(19).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(20).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(20).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(21).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(21).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(22).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(22).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(23).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(23).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(24).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(24).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(25).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(25).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(26).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(26).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(27).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(27).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(28).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(28).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(29).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(29).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(30).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(30).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(31).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(31).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(32).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(32).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(33).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(33).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(34).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(34).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(35).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(35).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(36).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(36).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(37).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(37).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(38).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(38).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(39).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(39).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(40).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(40).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(41).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(41).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(42).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(42).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(43).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(43).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(44).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(44).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(45).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(45).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(46).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(46).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(47).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(47).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(48).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(48).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(49).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(49).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(50).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(50).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(51).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(51).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(52).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(52).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(53).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(53).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(54).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(54).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(55).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(55).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(56).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(56).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(57).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(57).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(58).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(58).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(59).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(59).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(60).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(60).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(61).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(61).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(62).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(62).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(63).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(63).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(64).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(64).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(65).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(65).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(66).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(66).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(67).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(67).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(68).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(68).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(69).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(69).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(70).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(70).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(71).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(71).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(72).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(72).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(73).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(73).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(74).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(74).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(75).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(75).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(76).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(76).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(77).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(77).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(78).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(78).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(79).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(79).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(80).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(80).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(81).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(81).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(82).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(82).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(83).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(83).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(84).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(84).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(85).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(85).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(86).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(86).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(87).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(87).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(88).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(88).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(89).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(89).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(90).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(90).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(91).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(91).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(92).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(92).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(93).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(93).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(94).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(94).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(95).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(95).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(96).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(96).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(97).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(97).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(98).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(98).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(99).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(99).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(100).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(100).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(101).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(101).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(102).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(102).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(103).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(103).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(104).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(104).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(105).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(105).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(106).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(106).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(107).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(107).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(108).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(108).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(109).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(109).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(110).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(110).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(111).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(111).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(112).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(112).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(113).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(113).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(114).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(114).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(115).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(115).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(116).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(116).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(117).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(117).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(118).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(118).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(119).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(119).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(120).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(120).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(121).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(121).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(122).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(122).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(123).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(123).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(124).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(124).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(125).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(125).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(126).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(126).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get((int) sbyte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get((int) sbyte.MaxValue).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(128).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(128).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(129).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(129).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(130).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(130).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(131).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(131).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(132).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(132).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(133).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(133).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(134).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(134).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(135).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(135).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(136).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(136).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(137).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(137).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(138).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(138).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(139).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(139).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(140).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(140).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(141).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(141).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(142).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(142).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(143).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(143).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(144).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(144).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(145).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(145).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(146).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(146).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(147).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(147).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(148).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(148).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(149).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(149).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(150).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(150).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(151).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(151).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(152).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(152).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(153).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(153).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(154).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(154).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(155).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(155).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(156).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(156).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(157).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(157).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(158).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(158).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(159).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(159).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(160).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(160).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(161).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(161).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(162).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(162).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(163).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(163).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(164).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(164).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(165).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(165).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(166).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(166).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(167).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(167).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(168).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(168).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(169).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(169).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(170).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(170).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(171).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(171).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(172).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(172).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(173).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(173).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(174).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(174).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(175).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(175).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(176).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(176).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(177).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(177).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(178).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(178).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(179).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(179).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(180).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(180).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(181).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(181).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(182).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(182).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(183).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(183).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(184).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(184).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(185).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(185).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(186).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(186).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(187).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(187).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(188).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(188).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(189).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(189).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(190).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(190).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(191).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(191).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(192).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(192).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(193).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(193).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(194).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(194).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(195).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(195).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(196).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(196).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(197).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(197).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(198).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(198).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(199).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(199).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(200).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(200).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(201).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(201).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(202).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(202).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(203).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(203).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(204).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(204).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(205).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(205).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(206).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(206).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(207).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(207).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(208).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(208).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(209).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(209).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(210).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(210).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(211).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(211).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(212).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(212).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(213).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(213).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(214).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(214).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(215).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(215).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(216).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(216).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(217).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(217).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(218).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(218).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(219).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(219).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(220).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(220).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(221).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(221).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(222).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(222).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(223).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(223).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(224).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(224).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(225).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(225).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(226).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(226).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(227).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(227).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(228).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(228).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(229).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(229).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(230).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(230).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(231).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(231).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(232).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(232).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(233).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(233).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(234).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(234).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(235).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(235).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(236).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(236).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(237).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(237).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(238).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(238).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(239).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(239).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(240).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(240).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(241).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(241).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(242).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(242).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(243).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(243).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(244).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(244).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(245).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(245).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(246).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(246).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(247).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(247).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(248).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(248).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(249).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(249).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(250).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(250).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(251).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(251).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(252).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(252).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(253).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(253).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(254).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(254).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get((int) byte.MaxValue).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get((int) byte.MaxValue).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(256).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(256).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(257).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(257).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(258).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(258).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(259).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(259).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(260).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(260).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(261).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(261).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(262).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(262).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(263).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(263).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(264).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(264).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(265).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(265).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(266).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(266).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(267).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(267).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(268).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(268).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(269).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(269).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(270).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(270).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(271).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(271).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(272).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(272).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(273).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(273).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(274).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(274).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(275).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(275).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(276).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(276).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(277).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(277).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(278).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(278).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(279).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(279).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(280).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(280).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(281).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(281).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(282).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(282).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(283).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(283).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(284).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(284).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(285).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(285).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(286).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(286).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(287).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(287).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(288).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(288).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(289).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(289).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(290).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(290).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(291).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(291).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(292).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(292).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(293).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(293).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(294).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(294).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(295).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(295).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(296).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(296).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(297).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(297).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(298).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(298).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(299).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(299).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(300).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(300).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(301).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(301).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(302).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(302).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(303).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(303).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(304).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(304).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(305).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(305).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(306).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(306).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(307).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(307).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(308).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(308).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(309).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(309).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(310).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(310).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(311).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(311).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(312).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(312).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(313).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(313).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(314).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(314).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(315).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(315).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(316).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(316).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(317).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(317).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(318).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(318).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(319).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(319).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(320).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(320).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(321).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(321).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(322).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(322).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(323).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(323).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(324).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(324).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(325).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(325).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(326).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(326).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(327).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(327).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(328).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(328).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(329).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(329).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(330).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(330).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(331).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(331).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(332).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(332).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(333).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(333).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(334).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(334).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(335).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(335).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(336).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(336).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(337).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(337).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(338).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(338).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(339).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(339).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(340).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(340).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(341).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(341).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(342).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(342).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(343).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(343).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(344).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(344).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(345).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(345).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(346).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(346).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(347).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(347).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(348).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(348).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(349).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(349).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(350).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(350).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(351).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(351).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(352).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(352).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(353).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(353).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(354).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(354).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(355).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(355).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(356).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(356).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(357).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(357).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(358).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(358).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(359).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(359).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(360).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(360).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(361).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(361).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(362).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(362).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(363).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(363).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(364).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(364).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(365).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(365).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(366).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(366).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(367).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(367).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(368).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(368).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(369).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(369).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(370).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(370).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(371).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(371).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(372).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(372).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(373).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(373).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(374).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(374).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(375).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(375).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(376).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(376).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(377).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(377).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(378).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(378).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(379).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(379).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(380).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(380).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(381).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(381).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(382).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(382).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(383).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(383).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(384).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(384).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(385).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(385).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(386).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(386).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(387).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(387).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(388).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(388).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(389).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(389).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(390).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(390).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(391).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(391).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(392).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(392).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(393).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(393).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(394).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(394).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(395).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(395).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(396).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(396).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(397).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(397).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(398).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(398).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(399).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(399).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(400).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(400).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(401).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(401).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(402).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(402).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(403).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(403).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(404).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(404).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(405).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(405).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(406).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(406).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(407).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(407).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(408).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(408).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(409).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(409).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(410).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(410).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(411).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(411).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(412).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(412).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(413).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(413).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(414).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(414).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(415).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(415).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(416).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(416).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(417).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(417).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(418).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(418).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(419).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(419).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(420).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(420).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(421).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(421).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(422).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(422).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(423).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(423).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(424).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(424).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(425).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(425).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(426).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(426).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(427).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(427).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(428).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(428).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(429).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(429).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(430).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(430).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(431).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(431).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(432).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(432).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(433).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(433).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(434).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(434).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(435).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(435).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(436).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(436).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(437).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(437).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(438).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(438).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(439).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(439).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(440).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(440).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(441).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(441).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(442).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(442).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(443).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(443).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(444).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(444).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(445).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(445).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(446).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(446).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(447).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(447).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(448).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(448).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(449).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(449).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(450).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(450).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(451).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(451).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(452).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(452).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(453).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(453).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(454).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(454).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(455).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(455).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(456).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(456).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(457).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(457).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(458).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(458).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(459).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(459).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(460).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(460).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(461).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(461).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(462).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(462).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(463).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(463).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(464).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(464).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(465).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(465).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(466).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(466).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(467).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(467).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(468).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(468).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(469).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(469).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(470).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(470).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(471).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(471).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(472).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(472).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(473).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(473).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(474).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(474).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(475).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(475).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(476).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(476).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(477).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(477).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(478).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(478).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(479).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(479).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(480).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(480).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(481).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(481).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(482).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(482).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(483).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(483).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(484).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(484).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(485).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(485).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(486).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(486).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(487).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(487).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(488).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(488).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(489).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(489).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(490).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(490).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(491).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(491).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(492).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(492).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(493).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(493).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(494).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(494).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(495).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(495).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(496).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(496).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(497).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(497).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(498).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(498).Width = 29f;
      this.FpDevice_Sheet1.Columns.Get(499).VerticalAlignment = (CellVerticalAlignment) 2;
      this.FpDevice_Sheet1.Columns.Get(499).Width = 29f;
      this.FpDevice_Sheet1.DefaultStyle.HorizontalAlignment = (CellHorizontalAlignment) 2;
      this.FpDevice_Sheet1.DefaultStyle.Parent = "DataAreaDefault";
      this.FpDevice_Sheet1.DefaultStyle.VerticalAlignment = (CellVerticalAlignment) 2;
      ((Column) this.FpDevice_Sheet1.RowHeader.Columns.Default).Resizable = false;
      this.FpDevice_Sheet1.RowHeader.Columns.Get(0).Width = 22f;
      this.FpDevice_Sheet1.RowHeader.DefaultStyle.Parent = "RowHeaderSeashell";
      ((Row) this.FpDevice_Sheet1.Rows.Default).Height = 25f;
      this.FpDevice_Sheet1.SheetCornerStyle.Parent = "CornerSeashell";
      this.FpDevice_Sheet1.ReferenceStyle = (ReferenceStyle) 0;
      this.sbpabout.Alignment = HorizontalAlignment.Right;
      this.sbpabout.Name = "sbpabout";
      this.sbpabout.Text = "동후IT  :  ☎ 010-2285-0708     ";
      this.sbpabout.Width = 683;
      this.lbluser.Name = "lbluser";
      this.StatusBarPanel1.Name = "StatusBarPanel1";
      this.StatusBarPanel1.Text = "담당자명 :";
      this.StbConnect.AutoSize = StatusBarPanelAutoSize.Spring;
      this.StbConnect.Name = "StbConnect";
      this.StbConnect.Text = "Ready";
      this.StbConnect.Width = 684;
      this.StatusBar1.Location = new Point(0, 735);
      this.StatusBar1.Name = "StatusBar1";
      this.StatusBar1.Panels.AddRange(new StatusBarPanel[4]
      {
        this.StbConnect,
        this.StatusBarPanel1,
        this.lbluser,
        this.sbpabout
      });
      this.StatusBar1.ShowPanels = true;
      this.StatusBar1.Size = new Size(1584, 27);
      this.StatusBar1.TabIndex = 1;
      this.tmrPatientList.Interval = 60000;
      this.AutoScaleDimensions = new SizeF(7f, 12f);
      this.AutoScaleMode = AutoScaleMode.Font;
      this.ClientSize = new Size(1584, 762);
      this.Controls.Add((Control) this.SplitContainer1);
      this.Controls.Add((Control) this.StatusBar1);
      this.Controls.Add((Control) this.MenuStrip1);
      this.MainMenuStrip = this.MenuStrip1;
      this.Name = nameof (FrmCBC_BC3600);
      this.Text = "CBC(BC3600)";
      this.MenuStrip1.ResumeLayout(false);
      this.MenuStrip1.PerformLayout();
      this.SplitContainer1.Panel1.ResumeLayout(false);
      this.SplitContainer1.Panel2.ResumeLayout(false);
      this.SplitContainer1.EndInit();
      this.SplitContainer1.ResumeLayout(false);
      this.SplitContainer2.Panel1.ResumeLayout(false);
      this.SplitContainer2.Panel1.PerformLayout();
      this.SplitContainer2.Panel2.ResumeLayout(false);
      this.SplitContainer2.EndInit();
      this.SplitContainer2.ResumeLayout(false);
      this.ToolStrip2.ResumeLayout(false);
      this.ToolStrip2.PerformLayout();
      ((ISupportInitialize) this.fpPatList).EndInit();
      ((ISupportInitialize) this.fpPatList_Sheet1).EndInit();
      this.SplitContainer3.Panel1.ResumeLayout(false);
      this.SplitContainer3.Panel1.PerformLayout();
      this.SplitContainer3.Panel2.ResumeLayout(false);
      this.SplitContainer3.EndInit();
      this.SplitContainer3.ResumeLayout(false);
      this.ToolStrip1.ResumeLayout(false);
      this.ToolStrip1.PerformLayout();
      this.TabPatInfo.ResumeLayout(false);
      this.TabPage1.ResumeLayout(false);
      ((ISupportInitialize) this.FpReady).EndInit();
      ((ISupportInitialize) this.FpReady_Sheet1).EndInit();
      this.TabPage2.ResumeLayout(false);
      ((ISupportInitialize) this.FpPatResult).EndInit();
      ((ISupportInitialize) this.FpPatResult_Sheet1).EndInit();
      this.TabPage3.ResumeLayout(false);
      ((ISupportInitialize) this.FpDevice).EndInit();
      ((ISupportInitialize) this.FpDevice_Sheet1).EndInit();
      this.sbpabout.EndInit();
      this.lbluser.EndInit();
      this.StatusBarPanel1.EndInit();
      this.StbConnect.EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    [field: AccessedThroughProperty("MenuStrip1")]
    internal virtual MenuStrip MenuStrip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("메뉴ToolStripMenuItem")]
    internal virtual ToolStripMenuItem 메뉴ToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual ToolStripMenuItem 검사코드설정ToolStripMenuItem
    {
      get => this._검사코드설정ToolStripMenuItem;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.검사코드설정ToolStripMenuItem_Click);
        ToolStripMenuItem toolStripMenuItem1 = this._검사코드설정ToolStripMenuItem;
        if (toolStripMenuItem1 != null)
          toolStripMenuItem1.Click -= eventHandler;
        this._검사코드설정ToolStripMenuItem = value;
        ToolStripMenuItem toolStripMenuItem2 = this._검사코드설정ToolStripMenuItem;
        if (toolStripMenuItem2 == null)
          return;
        toolStripMenuItem2.Click += eventHandler;
      }
    }

    internal virtual ToolStripMenuItem 장비코드설정ToolStripMenuItem
    {
      get => this._장비코드설정ToolStripMenuItem;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.장비코드설정ToolStripMenuItem_Click);
        ToolStripMenuItem toolStripMenuItem1 = this._장비코드설정ToolStripMenuItem;
        if (toolStripMenuItem1 != null)
          toolStripMenuItem1.Click -= eventHandler;
        this._장비코드설정ToolStripMenuItem = value;
        ToolStripMenuItem toolStripMenuItem2 = this._장비코드설정ToolStripMenuItem;
        if (toolStripMenuItem2 == null)
          return;
        toolStripMenuItem2.Click += eventHandler;
      }
    }

    [field: AccessedThroughProperty("SplitContainer1")]
    internal virtual SplitContainer SplitContainer1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("SplitContainer2")]
    internal virtual SplitContainer SplitContainer2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("ToolStrip2")]
    internal virtual ToolStrip ToolStrip2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("SplitContainer3")]
    internal virtual SplitContainer SplitContainer3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("ToolStrip1")]
    internal virtual ToolStrip ToolStrip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual FpSpread FpReady
    {
      get => this._FpReady;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler1 = new CellClickEventHandler((object) this, __methodptr(FpReady_CellClick));
        CellClickEventHandler clickEventHandler2 = new CellClickEventHandler((object) this, __methodptr(FpReady_CellDoubleClick));
        LeaveCellEventHandler cellEventHandler = new LeaveCellEventHandler((object) this, __methodptr(FpReady_LeaveCell));
        FpSpread fpReady1 = this._FpReady;
        if (fpReady1 != null)
        {
          fpReady1.CellClick -= clickEventHandler1;
          fpReady1.CellDoubleClick -= clickEventHandler2;
          fpReady1.LeaveCell -= cellEventHandler;
        }
        this._FpReady = value;
        FpSpread fpReady2 = this._FpReady;
        if (fpReady2 == null)
          return;
        fpReady2.CellClick += clickEventHandler1;
        fpReady2.CellDoubleClick += clickEventHandler2;
        fpReady2.LeaveCell += cellEventHandler;
      }
    }

    internal virtual SheetView FpReady_Sheet1
    {
      get => this._FpReady_Sheet1;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        SheetViewEventHandler viewEventHandler = new SheetViewEventHandler((object) this, __methodptr(FpReady_Sheet1_CellChanged));
        SheetView fpReadySheet1_1 = this._FpReady_Sheet1;
        if (fpReadySheet1_1 != null)
          fpReadySheet1_1.CellChanged -= viewEventHandler;
        this._FpReady_Sheet1 = value;
        SheetView fpReadySheet1_2 = this._FpReady_Sheet1;
        if (fpReadySheet1_2 == null)
          return;
        fpReadySheet1_2.CellChanged += viewEventHandler;
      }
    }

    [field: AccessedThroughProperty("Label4")]
    private virtual Label Label4 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label2")]
    private virtual Label Label2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual DateTimePicker DtmEndDate
    {
      get => this._DtmEndDate;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.DtmEndDate_ValueChanged);
        DateTimePicker dtmEndDate1 = this._DtmEndDate;
        if (dtmEndDate1 != null)
          dtmEndDate1.ValueChanged -= eventHandler;
        this._DtmEndDate = value;
        DateTimePicker dtmEndDate2 = this._DtmEndDate;
        if (dtmEndDate2 == null)
          return;
        dtmEndDate2.ValueChanged += eventHandler;
      }
    }

    internal virtual DateTimePicker dtmstartDate
    {
      get => this._dtmstartDate;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.dtmstartDate_ValueChanged);
        DateTimePicker dtmstartDate1 = this._dtmstartDate;
        if (dtmstartDate1 != null)
          dtmstartDate1.ValueChanged -= eventHandler;
        this._dtmstartDate = value;
        DateTimePicker dtmstartDate2 = this._dtmstartDate;
        if (dtmstartDate2 == null)
          return;
        dtmstartDate2.ValueChanged += eventHandler;
      }
    }

    internal virtual RadioButton optEndPat
    {
      get => this._optEndPat;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.optEndPat_CheckedChanged);
        RadioButton optEndPat1 = this._optEndPat;
        if (optEndPat1 != null)
          optEndPat1.CheckedChanged -= eventHandler;
        this._optEndPat = value;
        RadioButton optEndPat2 = this._optEndPat;
        if (optEndPat2 == null)
          return;
        optEndPat2.CheckedChanged += eventHandler;
      }
    }

    internal virtual RadioButton OptStdPat
    {
      get => this._OptStdPat;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.OptStdPat_CheckedChanged);
        RadioButton optStdPat1 = this._OptStdPat;
        if (optStdPat1 != null)
          optStdPat1.CheckedChanged -= eventHandler;
        this._OptStdPat = value;
        RadioButton optStdPat2 = this._OptStdPat;
        if (optStdPat2 == null)
          return;
        optStdPat2.CheckedChanged += eventHandler;
      }
    }

    [field: AccessedThroughProperty("ToolStripLabel1")]
    internal virtual ToolStripLabel ToolStripLabel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("ToolStripLabel3")]
    internal virtual ToolStripLabel ToolStripLabel3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual Button BtnPatSearch
    {
      get => this._BtnPatSearch;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnPatSearch_Click);
        Button btnPatSearch1 = this._BtnPatSearch;
        if (btnPatSearch1 != null)
          btnPatSearch1.Click -= eventHandler;
        this._BtnPatSearch = value;
        Button btnPatSearch2 = this._BtnPatSearch;
        if (btnPatSearch2 == null)
          return;
        btnPatSearch2.Click += eventHandler;
      }
    }

    internal virtual TextBox txtPatNam
    {
      get => this._txtPatNam;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler1 = new EventHandler(this.txtPatNam_Enter);
        KeyEventHandler keyEventHandler = new KeyEventHandler(this.txtPatNam_KeyDown);
        EventHandler eventHandler2 = new EventHandler(this.txtPatNam_Leave);
        TextBox txtPatNam1 = this._txtPatNam;
        if (txtPatNam1 != null)
        {
          txtPatNam1.Enter -= eventHandler1;
          txtPatNam1.KeyDown -= keyEventHandler;
          txtPatNam1.Leave -= eventHandler2;
        }
        this._txtPatNam = value;
        TextBox txtPatNam2 = this._txtPatNam;
        if (txtPatNam2 == null)
          return;
        txtPatNam2.Enter += eventHandler1;
        txtPatNam2.KeyDown += keyEventHandler;
        txtPatNam2.Leave += eventHandler2;
      }
    }

    [field: AccessedThroughProperty("Label1")]
    internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("LblStdcnt")]
    internal virtual Label LblStdcnt { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("Label3")]
    internal virtual Label Label3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual Button BtnPrinter
    {
      get => this._BtnPrinter;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnPrinter_Click);
        Button btnPrinter1 = this._BtnPrinter;
        if (btnPrinter1 != null)
          btnPrinter1.Click -= eventHandler;
        this._BtnPrinter = value;
        Button btnPrinter2 = this._BtnPrinter;
        if (btnPrinter2 == null)
          return;
        btnPrinter2.Click += eventHandler;
      }
    }

    internal virtual CheckBox ChkAuto
    {
      get => this._ChkAuto;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.ChkAuto_CheckedChanged);
        CheckBox chkAuto1 = this._ChkAuto;
        if (chkAuto1 != null)
          chkAuto1.CheckedChanged -= eventHandler;
        this._ChkAuto = value;
        CheckBox chkAuto2 = this._ChkAuto;
        if (chkAuto2 == null)
          return;
        chkAuto2.CheckedChanged += eventHandler;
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

    internal virtual Button BtnClear
    {
      get => this._BtnClear;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnClear_Click);
        Button btnClear1 = this._BtnClear;
        if (btnClear1 != null)
          btnClear1.Click -= eventHandler;
        this._BtnClear = value;
        Button btnClear2 = this._BtnClear;
        if (btnClear2 == null)
          return;
        btnClear2.Click += eventHandler;
      }
    }

    internal virtual Button BtnSearch
    {
      get => this._BtnSearch;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.Button1_Click);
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

    [field: AccessedThroughProperty("ToolStripLabel6")]
    internal virtual ToolStripLabel ToolStripLabel6 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("txtDelay")]
    internal virtual ToolStripTextBox txtDelay { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("deviceMsg")]
    internal virtual ToolStripLabel deviceMsg { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    public virtual ToolStripButton tsbExcel
    {
      get => this._tsbExcel;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.tsbExcel_Click);
        ToolStripButton tsbExcel1 = this._tsbExcel;
        if (tsbExcel1 != null)
          tsbExcel1.Click -= eventHandler;
        this._tsbExcel = value;
        ToolStripButton tsbExcel2 = this._tsbExcel;
        if (tsbExcel2 == null)
          return;
        tsbExcel2.Click += eventHandler;
      }
    }

    [field: AccessedThroughProperty("txtExcel")]
    internal virtual ToolStripTextBox txtExcel { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual TabControl TabPatInfo
    {
      get => this._TabPatInfo;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.TabPatInfo_SelectedIndexChanged);
        TabControl tabPatInfo1 = this._TabPatInfo;
        if (tabPatInfo1 != null)
          tabPatInfo1.SelectedIndexChanged -= eventHandler;
        this._TabPatInfo = value;
        TabControl tabPatInfo2 = this._TabPatInfo;
        if (tabPatInfo2 == null)
          return;
        tabPatInfo2.SelectedIndexChanged += eventHandler;
      }
    }

    [field: AccessedThroughProperty("TabPage1")]
    internal virtual TabPage TabPage1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("TabPage2")]
    internal virtual TabPage TabPage2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("tslHospitalName")]
    internal virtual ToolStripLabel tslHospitalName { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("sbpabout")]
    internal virtual StatusBarPanel sbpabout { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("lbluser")]
    internal virtual StatusBarPanel lbluser { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("StatusBarPanel1")]
    internal virtual StatusBarPanel StatusBarPanel1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("StbConnect")]
    internal virtual StatusBarPanel StbConnect { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("StatusBar1")]
    internal virtual StatusBar StatusBar1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual Button BtnTest
    {
      get => this._BtnTest;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.BtnTest_Click);
        Button btnTest1 = this._BtnTest;
        if (btnTest1 != null)
          btnTest1.Click -= eventHandler;
        this._BtnTest = value;
        Button btnTest2 = this._BtnTest;
        if (btnTest2 == null)
          return;
        btnTest2.Click += eventHandler;
      }
    }

    internal virtual FpSpread FpPatResult
    {
      get => this._FpPatResult;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler = new CellClickEventHandler((object) this, __methodptr(FpReady_CellClick));
        FpSpread fpPatResult1 = this._FpPatResult;
        if (fpPatResult1 != null)
          fpPatResult1.CellClick -= clickEventHandler;
        this._FpPatResult = value;
        FpSpread fpPatResult2 = this._FpPatResult;
        if (fpPatResult2 == null)
          return;
        fpPatResult2.CellClick += clickEventHandler;
      }
    }

    [field: AccessedThroughProperty("FpPatResult_Sheet1")]
    internal virtual SheetView FpPatResult_Sheet1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("TabPage3")]
    internal virtual TabPage TabPage3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual FpSpread FpDevice
    {
      get => this._FpDevice;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler = new CellClickEventHandler((object) this, __methodptr(FpReady_CellClick));
        FpSpread fpDevice1 = this._FpDevice;
        if (fpDevice1 != null)
          fpDevice1.CellClick -= clickEventHandler;
        this._FpDevice = value;
        FpSpread fpDevice2 = this._FpDevice;
        if (fpDevice2 == null)
          return;
        fpDevice2.CellClick += clickEventHandler;
      }
    }

    [field: AccessedThroughProperty("FpDevice_Sheet1")]
    internal virtual SheetView FpDevice_Sheet1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual System.Windows.Forms.Timer tmrPatientList
    {
      get => this._tmrPatientList;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        EventHandler eventHandler = new EventHandler(this.tmrPatientList_Tick);
        System.Windows.Forms.Timer tmrPatientList1 = this._tmrPatientList;
        if (tmrPatientList1 != null)
          tmrPatientList1.Tick -= eventHandler;
        this._tmrPatientList = value;
        System.Windows.Forms.Timer tmrPatientList2 = this._tmrPatientList;
        if (tmrPatientList2 == null)
          return;
        tmrPatientList2.Tick += eventHandler;
      }
    }

    [field: AccessedThroughProperty("Lbltimer")]
    internal virtual ToolStripLabel Lbltimer { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    [field: AccessedThroughProperty("optInOut")]
    internal virtual ComboBox optInOut { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    internal virtual FpSpread fpPatList
    {
      get => this._fpPatList;
      [MethodImpl(MethodImplOptions.Synchronized)] set
      {
        CellClickEventHandler clickEventHandler1 = new CellClickEventHandler((object) this, __methodptr(fpPatList_CellDoubleClick_1));
        CellClickEventHandler clickEventHandler2 = new CellClickEventHandler((object) this, __methodptr(fpPatList_CellClick_1));
        FpSpread fpPatList1 = this._fpPatList;
        if (fpPatList1 != null)
        {
          fpPatList1.CellDoubleClick -= clickEventHandler1;
          fpPatList1.CellClick -= clickEventHandler2;
        }
        this._fpPatList = value;
        FpSpread fpPatList2 = this._fpPatList;
        if (fpPatList2 == null)
          return;
        fpPatList2.CellDoubleClick += clickEventHandler1;
        fpPatList2.CellClick += clickEventHandler2;
      }
    }

    [field: AccessedThroughProperty("fpPatList_Sheet1")]
    internal virtual SheetView fpPatList_Sheet1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

    private void sIntData(string Buf)
    {
      Mod통신공통.RecordRec Bs220ResultData = new Mod통신공통.RecordRec();
      ModBC3600.Bc3600(Buf, ref Bs220ResultData);
      string headPro = Bs220ResultData.Header.HeadPro;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(headPro, "QRY^Q02", false) == 0)
        return;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(headPro, "ORU^R01", false) != 0)
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(headPro, "ACK^Q03", false) != 0)
          return;
        Mod통신공통.Writelog("BC3600", "ACK^Q03 :" + Buf);
      }
      else
        this.ORUR01SendLisResult(Bs220ResultData);
    }

    private void ORUR01SendLisResult(Mod통신공통.RecordRec BcData)
    {
      if (Strings.InStr(BcData.Obr.ObrBarCod, "Background") != 0)
        return;
      bool findFlag = false;
      int positionFromEquipCup = checked ((int) this.getFindPositionFromEquipCup(BcData.Obr.ObrBarCod, ref findFlag));
      DateTime now = DateTime.Now;
      string str1 = now.ToString("yyyy/MM/dd HH:mm:ss");
      this.FpReady.ActiveSheet.Cells[positionFromEquipCup, checked (this.FpReady.ActiveSheet.ColumnCount - 1)].Text = Strings.Format((object) Conversions.ToDate(str1), "yy/MM/dd tt HH:mm:ss").Replace("-", "/");
      this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 5].Text.Trim();
      this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 3].Text = BcData.Obr.ObrBarCod;
      if (findFlag)
      {
        try
        {
          this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 0].Value = (object) false;
          int num1 = checked (BcData.Obx.ObxSamID.Length - 1);
          int index = 0;
          while (index <= num1)
          {
            this.WriteDetailEquipResult(BcData.Obr.ObrBarCod, str1, BcData.Obx.ObxSamID[index], BcData.Obx.ObxSamRlt[index], BcData.Obx.ObxRltFlg[index], positionFromEquipCup);
            checked { ++index; }
          }
          int num2 = 0;
          do
          {
            this.FpReady.ActiveSheet.Cells[positionFromEquipCup, num2].ForeColor = Color.Black;
            checked { ++num2; }
          }
          while (num2 <= 8);
          if (this.ChkAuto.Checked)
            return;
          this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 9].Value = (object) true;
          this.FpReady.ActiveSheet.Cells.Get(positionFromEquipCup, 10).CellType = (ICellType) this.btnCellInter;
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          int num = (int) Interaction.MsgBox((object) ex.ToString());
          ProjectData.ClearProjectError();
        }
      }
      else
      {
        ClsMetro clsMetro = new ClsMetro();
        PatLabCodRec patData = new PatLabCodRec();
        try
        {
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(BcData.Obr.ObrBarCod, "", false) != 0 && clsMetro.ReadPatient(BcData.Obr.ObrBarCod, ref patData))
          {
            this.WritePatInfo(this.FpReady.ActiveSheet, BcData.Obr.ObrBarCod, "", "", patData.TstDte, "", patData.Patcht, patData.PatNam, patData.PAtSex, Modcommon.AgeBirth(patData.PAtAge), patData.PAtAge, patData.PatSccd, patData.PatTrans, positionFromEquipCup);
            int num3 = checked (BcData.Obx.ObxSamID.Length - 1);
            int index = 0;
            while (index <= num3)
            {
              this.WriteDetailEquipResult(BcData.Obr.ObrBarCod, str1, BcData.Obx.ObxSamID[index], BcData.Obx.ObxSamRlt[index], BcData.Obx.ObxRltFlg[index], positionFromEquipCup);
              checked { ++index; }
            }
            if (!this.ChkAuto.Checked)
            {
              this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 9].Value = (object) true;
              this.FpReady.ActiveSheet.Cells.Get(positionFromEquipCup, 10).CellType = (ICellType) this.btnCellInter;
            }
            int num4 = 0;
            do
            {
              this.FpReady.ActiveSheet.Cells[positionFromEquipCup, num4].ForeColor = Color.Black;
              checked { ++num4; }
            }
            while (num4 <= 8);
          }
          else
          {
            Cell cell = this.FpReady.ActiveSheet.Cells[positionFromEquipCup, 4];
            now = DateTime.Now;
            string str2 = now.ToString("yy/MM/dd").Replace("-", "/");
            cell.Text = str2;
            int num5 = checked (BcData.Obx.ObxSamID.Length - 1);
            int index = 1;
            while (index <= num5)
            {
              if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(BcData.Obx.ObxSamID[index], "", false) != 0)
                this.WriteDetailEquipTempResult(str1, BcData.Obr.ObrBarCod, BcData.Obx.ObxSamID[index], BcData.Obx.ObxSamRlt[index], BcData.Obx.ObxRltFlg[index], "", positionFromEquipCup);
              checked { ++index; }
            }
            int num6 = 0;
            do
            {
              this.FpReady.ActiveSheet.Cells[positionFromEquipCup, num6].ForeColor = Color.Black;
              checked { ++num6; }
            }
            while (num6 <= 8);
            this.FpReady.ActiveSheet.Cells.Get(positionFromEquipCup, 2).BackColor = Color.Red;
            this.FpReady.ActiveSheet.Cells.Get(positionFromEquipCup, 10).CellType = (ICellType) this.btnCellfail;
          }
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          int num = (int) Interaction.MsgBox((object) ex.ToString());
          ProjectData.ClearProjectError();
        }
        finally
        {
          clsMetro.Dispose();
        }
      }
    }

    private long getFindPositionFromSeqNumber(string BarNum, string IdNumber)
    {
      string str = "";
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long positionFromSeqNumber;
      while (num3 <= num2)
      {
        str = Strings.Trim(activeSheet.Cells.Get(num3, 1).Text);
        string text = activeSheet.Cells.Get(num3, 3).Text;
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), "", false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(BarNum), Strings.Trim(text), false) == 0)
        {
          positionFromSeqNumber = (long) num3;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        checked { ++activeSheet.RowCount; }
        positionFromSeqNumber = (long) checked (activeSheet.RowCount - 1);
      }
label_8:
      return positionFromSeqNumber;
    }

    private long getFindPositionFromBarCod(object BarCod)
    {
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long positionFromBarCod;
      while (num3 <= num2)
      {
        string Left = Strings.Trim(activeSheet.Cells[num3, 3].Text);
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "", false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) Left, BarCod, false))
        {
          positionFromBarCod = (long) num3;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        checked { activeSheet.RowCount++; }
        positionFromBarCod = (long) checked (activeSheet.RowCount - 1);
      }
label_8:
      return positionFromBarCod;
    }

    public void WriteSpmInfo(
      string sDate,
      string equipCupNum,
      string equipSeqNum,
      string BarNumber,
      string chartnum,
      string patientName,
      string SEX,
      string AGE,
      string inOutType,
      int row)
    {
      SheetView activeSheet = this.FpReady.ActiveSheet;
      activeSheet.Cells[row, 4].Text = Modcommon.GetDteyyMMdd(sDate.Replace("-", ""), "/");
      activeSheet.Cells[row, 5].Text = chartnum;
      activeSheet.Cells[row, 6].Text = patientName;
      activeSheet.Cells[row, 7].Text = SEX + "/" + AGE;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activeSheet.Cells[row, 1].Text.ToUpper().Trim(), "", false) != 0)
      {
        activeSheet.Rows[row].ForeColor = Color.Black;
        activeSheet.Cells[row, 0].Value = (object) false;
      }
      else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activeSheet.Cells[row, 1].Text.ToUpper().Trim(), "", false) == 0)
      {
        activeSheet.Rows[row].ForeColor = Color.Green;
        activeSheet.Cells[row, 0].Value = (object) true;
      }
    }

    private long getFindPositionFromEquip()
    {
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long positionFromEquip;
      while (num3 <= num2)
      {
        if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(activeSheet.Cells[num3, 0].Value, (object) true, false), (object) (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activeSheet.Cells[num3, 5].Text, "", false) != 0))))
        {
          positionFromEquip = (long) num3;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        checked { ++activeSheet.RowCount; }
        positionFromEquip = (long) checked (activeSheet.RowCount - 1);
      }
label_8:
      return positionFromEquip;
    }

    private long getFindPositionFromchtNumber(string chtnumber, ref bool findFlag)
    {
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      int num4;
      long positionFromchtNumber;
      while (num3 <= num2)
      {
        string str = Strings.Trim(activeSheet.Cells.Get(num3, 5).Text);
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "", false) != 0 & Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(chtnumber), Strings.Trim(str), false) == 0)
        {
          num4 = num3;
          positionFromchtNumber = (long) num3;
          findFlag = true;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        num4 = num3;
        checked { ++activeSheet.RowCount; }
        positionFromchtNumber = (long) checked (activeSheet.RowCount - 1);
        findFlag = false;
      }
      else
        positionFromchtNumber = 0L;
label_8:
      return positionFromchtNumber;
    }

    private void FrmCBC_Medonic_Load(object sender, EventArgs e)
    {
      this.tmrPatientList.Stop();
      Mod통신공통.getEquipInfo();
      ClsMchCodMst clsMchCodMst = new ClsMchCodMst();
      try
      {
        Mod통신공통.SampleList = clsMchCodMst.RoadLabCodeList();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.ToString());
        ProjectData.ClearProjectError();
      }
      finally
      {
        clsMchCodMst.Dispose();
      }
      this.InitSpread();
      this.GrdLabRltHeader();
      this.dtmstartDate.Value = DateTime.Now;
      this.DtmEndDate.Value = DateTime.Now;
      this._startDate = Strings.Format((object) this.dtmstartDate.Value, "yyyyMMdd");
      this._endDate = Strings.Format((object) this.DtmEndDate.Value, "yyyyMMdd");
      this.OptStdPat.Checked = true;
      this.ChkAuto.Checked = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.AutoSave, "Y", false) == 0;
      this.FpReady.ActiveSheet.RowCount = 0;
      this.tslHospitalName.Text = Mod통신공통.hospitalName.ToString().Replace(" ", "");
      this.lbluser.Text = Mod통신공통.userName.ToString().Replace(" ", "");
      this.txtDelay.Text = Mod통신공통.Delaytime.ToString().Replace(" ", "");
      this.txtExcel.Text = Mod통신공통.excelpath.ToString().Replace(" ", "");
      this.dtmstartDate.Focus();
      this.StartTcpClient();
      this.StbConnect.Text = "BC3600|IP :" + Mod통신공통.DeviceIP + " PORT :" + Mod통신공통.DevicePort + "connected ";
    }

    public void WriteDetailEquipResult(
      string seqnumber,
      string DeviceResultDate,
      string DeviceLabCode,
      string DeviceLabResult,
      string DeviceOpinion,
      int row)
    {
      this.loadData = true;
      try
      {
        SheetView activeSheet = this.FpReady.ActiveSheet;
        string text1 = activeSheet.Cells[row, 2].Text;
        string text2 = activeSheet.Cells[row, 3].Text;
        string YMD = DateAndTime.Now.Year.ToString().Substring(0, 2) + activeSheet.Cells[row, 4].Text.Replace("/", "");
        string text3 = activeSheet.Cells[row, 5].Text;
        string text4 = activeSheet.Cells[row, 6].Text;
        string sex = Modcommon.SplitGetString(activeSheet.Cells[row, 7].Text, "/", 1);
        Modcommon.SplitGetString(activeSheet.Cells[row, 7].Text, "/", 2);
        int num1 = checked (activeSheet.ColumnCount - 2);
        int num2 = 11;
        while (num2 <= num1)
        {
          string str = Conversions.ToString(activeSheet.ColumnHeader.Cells[0, num2].Tag);
          string text5 = activeSheet.ColumnHeader.Cells[0, num2].Text;
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(DeviceLabCode), Strings.Trim(str), false) == 0)
          {
            DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MCHTSTCOD = '" + DeviceLabCode + "'", "MCHPOS ASC");
            if (dataRowArray.Length == 0)
              return;
            int num3 = checked (dataRowArray.Length - 1);
            int index = 0;
            while (index <= num3)
            {
              ClsMetro clsMetro = new ClsMetro();
              try
              {
                if (clsMetro.IsValidCode(text2, dataRowArray[index]["MchLabCod"].ToString()))
                {
                  string LabResult = Mod통신공통.ChgRlt(dataRowArray[index]["MchLabPlc"].ToString(), DeviceLabResult);
                  string Left = Modcommon.examLowHigh(sex, dataRowArray[index]["MchLabCod"].ToString(), LabResult);
                  if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "L", false) == 0)
                  {
                    activeSheet.Cells[row, num2].Text = LabResult.Replace(",", "");
                    activeSheet.Cells[row, num2].ForeColor = Color.Blue;
                  }
                  else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "H", false) == 0)
                  {
                    activeSheet.Cells[row, num2].Text = LabResult.Replace(",", "");
                    activeSheet.Cells[row, num2].ForeColor = Color.Red;
                  }
                  else
                  {
                    activeSheet.Cells[row, num2].Text = LabResult.Replace(",", "");
                    activeSheet.Cells[row, num2].ForeColor = Color.Black;
                  }
                  if (this.ChkAuto.Checked)
                    clsMetro.SaveResult(YMD, text2, dataRowArray[index]["MchLabCod"].ToString(), LabResult);
                }
              }
              catch (Exception ex)
              {
                ProjectData.SetProjectError(ex);
                int num4 = (int) Interaction.MsgBox((object) ex.ToString());
                ProjectData.ClearProjectError();
              }
              finally
              {
                clsMetro.Dispose();
              }
              checked { ++index; }
            }
            return;
          }
          checked { ++num2; }
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Exception exception = ex;
        Mod통신공통.Writelog("BC3600", exception.ToString());
        int num = (int) Interaction.MsgBox((object) exception.ToString());
        ProjectData.ClearProjectError();
      }
      this.loadData = false;
    }

    public void WriteDetailEquipTempResult(
      string nowDate,
      string aSeqNumber,
      string aEquipLabCode,
      string aEquipLabResult,
      string EquipOpinion,
      string dataType,
      int row)
    {
      this.loadData = true;
      try
      {
        SheetView activeSheet = this.FpReady.ActiveSheet;
        int num1 = checked (activeSheet.ColumnCount - 2);
        int num2 = 11;
        while (num2 <= num1)
        {
          string str1 = Conversions.ToString(activeSheet.ColumnHeader.Cells[0, num2].Tag);
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(aEquipLabCode), Strings.Trim(str1), false) == 0)
          {
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(aEquipLabResult, "", false) == 0)
            {
              activeSheet.Cells[row, num2].Text = "*";
              activeSheet.Cells[row, num2].HorizontalAlignment = (CellHorizontalAlignment) 2;
              activeSheet.Cells[row, num2].ForeColor = Color.Black;
              return;
            }
            DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MCHTSTCOD = '" + aEquipLabCode + "'", "MCHPOS ASC");
            if (dataRowArray.Length == 0)
              return;
            string str2 = Mod통신공통.ChgRlt(dataRowArray[0]["MchLabPlc"].ToString(), aEquipLabResult);
            activeSheet.Cells[row, num2].Text = Strings.Trim(str2);
            activeSheet.Cells[row, num2].HorizontalAlignment = (CellHorizontalAlignment) 3;
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(EquipOpinion), "H", false) == 0)
              activeSheet.Cells[row, num2].ForeColor = Color.Red;
            else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(EquipOpinion), "L", false) == 0)
              activeSheet.Cells[row, num2].ForeColor = Color.Blue;
            else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(EquipOpinion), "V", false) == 0)
              activeSheet.Cells[row, num2].BackColor = Color.Red;
            else
              activeSheet.Cells[row, num2].ForeColor = Color.Black;
            ClsLabPatMst clsLabPatMst = new ClsLabPatMst();
            MediRec Labdata = new MediRec();
            try
            {
              Labdata.GUBUN = "C";
              Labdata.CHAMID = aSeqNumber;
              Labdata.OdrDat = DateTime.Now.ToString("yyyyMMdd").Replace("-", "");
              Labdata.INDATE = nowDate;
              Labdata.LabNam = activeSheet.ColumnHeader.Cells[0, num2].Text;
              Labdata.LabCod = dataRowArray[0]["MchLabCod"].ToString();
              Labdata.LabRLt = str2.Trim();
              if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataType, "LJ QCR", false) == 0)
              {
                Labdata.PatNam = "QC DATA";
                Labdata.STATE = "QC";
              }
              else
              {
                Labdata.PatNam = "";
                Labdata.STATE = "E";
              }
              Labdata.BIGO1 = str2.Trim();
              clsLabPatMst.Save_LabPatMst(Labdata);
            }
            catch (Exception ex)
            {
              ProjectData.SetProjectError(ex);
              int num3 = (int) Interaction.MsgBox((object) ex.ToString());
              ProjectData.ClearProjectError();
            }
            finally
            {
              clsLabPatMst.Dispose();
            }
            return;
          }
          checked { ++num2; }
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
        ProjectData.ClearProjectError();
      }
      this.loadData = false;
    }

    private long getFindPositionFromEquipCup(string chtNumber, ref bool findFlag)
    {
      this.loadData = true;
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long positionFromEquipCup;
      while (num3 <= num2)
      {
        string text1 = activeSheet.Cells.Get(num3, 1).Text;
        string text2 = activeSheet.Cells.Get(num3, 3).Text;
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", false) != 0 & Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, chtNumber, false) == 0)
        {
          positionFromEquipCup = (long) num3;
          findFlag = true;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        checked { ++activeSheet.RowCount; }
        long num4 = (long) checked (activeSheet.RowCount - 1);
        findFlag = false;
        positionFromEquipCup = (long) checked (activeSheet.RowCount - 1);
      }
      else
        this.loadData = false;
label_8:
      return positionFromEquipCup;
    }

    private void Load_PatientList()
    {
      ClsMetro clsMetro = new ClsMetro();
      string patResultFlg = !this.OptStdPat.Checked ? "Y" : "N";
      try
      {
        DataSet dataSet = new DataSet();
        DataTable dataTable = new DataTable();
        this.fpPatList.ActiveSheet.RowCount = 0;
        DataTable table = clsMetro.Load_Lab_List(this._startDate, this._endDate, patResultFlg, this.txtPatNam.Text.Trim(), "S").Tables[0];
        if (table.Rows.Count == 0)
        {
          this.Cursor = Cursors.Default;
          this.fpPatList.ActiveSheet.RowCount = 0;
        }
        else
        {
          this.fpPatList.ActiveSheet.RowCount = table.Rows.Count;
          int num1 = checked (table.Rows.Count - 1);
          int num2 = 0;
          while (num2 <= num1)
          {
            SheetView activeSheet = this.fpPatList.ActiveSheet;
            int index;
            activeSheet.SetValue(num2, 0, (object) Modcommon.GetDteyyMMdd(table.Rows[index]["RCVDT"].ToString().Replace("-", ""), "/"));
            activeSheet.SetValue(num2, 1, RuntimeHelpers.GetObjectValue(table.Rows[index]["PTID"]));
            activeSheet.SetValue(num2, 2, RuntimeHelpers.GetObjectValue(table.Rows[index]["PTNM"]));
            activeSheet.SetValue(num2, 3, RuntimeHelpers.GetObjectValue(table.Rows[index]["SEX"]));
            activeSheet.SetValue(num2, 4, (object) Modcommon.AgeBirth(Conversions.ToString(table.Rows[index]["BTHDT"])));
            activeSheet.SetValue(num2, 5, RuntimeHelpers.GetObjectValue(table.Rows[index]["ROOM"]));
            activeSheet.SetValue(num2, 6, RuntimeHelpers.GetObjectValue(table.Rows[index]["SPCNO"]));
            activeSheet.Rows[num2].ForeColor = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activeSheet.Cells[num2, 5].Text, "", false) == 0 ? (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(table.Rows[index]["DEPTCD"], (object) "ER", false) ? Color.Black : Color.Red) : Color.Blue;
            checked { ++index; }
            checked { ++num2; }
          }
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
        clsMetro.Dispose();
      }
    }

    private void Load_PatientList2()
    {
    }

    private bool getFindPatient(string BarNumber)
    {
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num1 = checked (activeSheet.Rows.Count - 1);
      int num2 = 0;
      bool findPatient;
      while (num2 <= num1)
      {
        string text = activeSheet.Cells.Get(num2, 3).Text;
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", false) != 0 & Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, BarNumber, false) == 0)
        {
          findPatient = true;
          goto label_6;
        }
        else
          checked { ++num2; }
      }
label_6:
      return findPatient;
    }

    private void Load_ResultKomainData(string resultFlag)
    {
      SheetView sheetView = new SheetView();
      this.loadData = true;
      SheetView sv = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(resultFlag, "N", false) != 0 ? this.FpPatResult.ActiveSheet : this.FpReady.ActiveSheet;
      sv.RowCount = 0;
      ClsMetro clsMetro = new ClsMetro();
      DataSet dataSet = new DataSet();
      DataTable dataTable = new DataTable();
      try
      {
        DataTable table = clsMetro.labResultInter(this._startDate, this._endDate, "S", resultFlag).Tables[0];
        if (table.Rows.Count == 0)
        {
          int num = (int) Interaction.MsgBox((object) "조건에일치하는조회값이없습니다.", Title: ((object) "Not Found"));
          this.Cursor = Cursors.Default;
          return;
        }
        sv.RowCount = 1;
        DataRow row1 = table.Rows[0];
        string Right = row1["SPCNO"].ToString();
        int row2 = 0;
        this.WritePatInfo(sv, row1["SPCNO"].ToString(), "", "", row1["RCVDT"].ToString(), row1["TRANSDT"].ToString() + row1["TRANSTM"].ToString(), row1["PTID"].ToString(), row1["PTNM"].ToString(), row1["SEX"].ToString(), Modcommon.AgeBirth(row1["BTHDT"].ToString()), row1["BTHDT"].ToString(), "", row1["STSCD"].ToString(), row2);
        this.WriteDetailedLab(sv, row1["RCVDT"].ToString(), row1["TESTCD"].ToString(), row1["RSTVAL"].ToString(), "", "", row2);
        int num1 = checked (table.Rows.Count - 1);
        int index = 1;
        while (index <= num1)
        {
          DataRow row3 = table.Rows[index];
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SPCNO"].ToString(), Right, false) == 0)
          {
            this.WriteDetailedLab(sv, row3["RCVDT"].ToString(), row3["TESTCD"].ToString(), row3["RSTVAL"].ToString(), "", "", row2);
          }
          else
          {
            checked { ++sv.RowCount; }
            checked { ++row2; }
            this.WritePatInfo(sv, row3["SPCNO"].ToString(), "", "", row3["RCVDT"].ToString(), row3["TRANSDT"].ToString() + row3["TRANSTM"].ToString(), row3["PTID"].ToString(), row3["PTNM"].ToString(), row3["SEX"].ToString(), Modcommon.AgeBirth(row3["BTHDT"].ToString()), row3["BTHDT"].ToString(), "", row3["STSCD"].ToString(), row2);
            this.WriteDetailedLab(sv, row3["RCVDT"].ToString(), row3["TESTCD"].ToString(), row3["RSTVAL"].ToString(), "", "", row2);
            Right = row3["SPCNO"].ToString();
          }
          checked { ++index; }
        }
        this.LblStdcnt.Text = Conversions.ToString(sv.RowCount) + "명";
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
      finally
      {
        clsMetro.Dispose();
      }
      this.loadData = false;
    }

    private void Load_ResultDeviceData()
    {
      SheetView sheetView = new SheetView();
      this.loadData = true;
      SheetView activeSheet = this.FpDevice.ActiveSheet;
      activeSheet.RowCount = 0;
      ClsMetro clsMetro = new ClsMetro();
      DataSet dataSet = new DataSet();
      DataTable dataTable = new DataTable();
      try
      {
        DataTable table = clsMetro.labResultList(this._startDate, this._endDate, "S").Tables[0];
        if (table.Rows.Count == 0)
        {
          int num = (int) Interaction.MsgBox((object) "조건에일치하는조회값이없습니다.", Title: ((object) "Not Found"));
          this.Cursor = Cursors.Default;
          return;
        }
        activeSheet.RowCount = 1;
        DataRow row1 = table.Rows[0];
        string Right = row1["SPCNO"].ToString();
        int row2 = 0;
        this.WritePatInfo(activeSheet, row1["SPCNO"].ToString(), "", "", row1["RCVDT"].ToString(), row1["VFYDT"].ToString() + row1["VFYTM"].ToString(), row1["PTID"].ToString(), row1["PTNM"].ToString(), row1["SEX"].ToString(), Modcommon.AgeBirth(row1["BTHDT"].ToString()), row1["BTHDT"].ToString(), "", row1["STSCD"].ToString(), row2);
        this.WriteDetailedLab(activeSheet, row1["RCVDT"].ToString(), row1["TESTCD"].ToString(), row1["RSTVAL"].ToString(), "", row1["REFERCHK"].ToString(), row2);
        int num1 = checked (table.Rows.Count - 1);
        int index = 1;
        while (index <= num1)
        {
          DataRow row3 = table.Rows[index];
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["SPCNO"].ToString(), Right, false) == 0)
          {
            this.WriteDetailedLab(activeSheet, row3["RCVDT"].ToString(), row3["TESTCD"].ToString(), row3["RSTVAL"].ToString(), "", row3["REFERCHK"].ToString(), row2);
          }
          else
          {
            checked { ++activeSheet.RowCount; }
            checked { ++row2; }
            this.WritePatInfo(activeSheet, row3["SPCNO"].ToString(), "", "", row3["RCVDT"].ToString(), row3["VFYDT"].ToString() + row3["VFYTM"].ToString(), row3["PTID"].ToString(), row3["PTNM"].ToString(), row3["SEX"].ToString(), Modcommon.AgeBirth(row3["BTHDT"].ToString()), row3["BTHDT"].ToString(), "", row3["STSCD"].ToString(), row2);
            this.WriteDetailedLab(activeSheet, row3["RCVDT"].ToString(), row3["TESTCD"].ToString(), row3["RSTVAL"].ToString(), "", row3["REFERCHK"].ToString(), row2);
            Right = row3["SPCNO"].ToString();
          }
          checked { ++index; }
        }
        this.LblStdcnt.Text = Conversions.ToString(activeSheet.RowCount) + "명";
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.Message);
        ProjectData.ClearProjectError();
      }
      finally
      {
        clsMetro.Dispose();
      }
      this.loadData = false;
    }

    public void WritePatInfo(
      SheetView sv,
      string BarCode,
      string interNo,
      string snumber,
      string orderDate,
      string ResultDate,
      string ChartNumber,
      string PatientName,
      string sex,
      string age,
      string birthday,
      string sccd,
      string stateType,
      int row)
    {
      this.loadData = true;
      try
      {
        SheetView sheetView = sv;
        if (this.TabPatInfo.SelectedIndex == 2 && ResultDate.Length > 11)
          sheetView.Cells[row, checked (sheetView.ColumnCount - 1)].Text = Modcommon.GetDateyyyyMMddhhmm(ResultDate, "/");
        if (this.TabPatInfo.SelectedIndex == 1 && ResultDate.Length > 13)
          sheetView.Cells[row, checked (sheetView.ColumnCount - 1)].Text = Modcommon.GetDateyyyyMMddhhmmss(ResultDate, "/");
        sheetView.Cells[row, 2].Text = sccd;
        sheetView.Cells[row, 3].Text = Strings.Trim(BarCode);
        sheetView.Cells[row, 4].Text = Modcommon.GetDteyyMMdd(orderDate.Replace("-", ""), "/");
        sheetView.Cells[row, 5].Text = ChartNumber;
        sheetView.Cells[row, 6].Text = PatientName;
        sheetView.Cells[row, 7].Text = sex + "/" + age;
        sheetView.Cells[row, 8].Text = birthday;
        string str = stateType.Trim();
        // ISSUE: reference to a compiler-generated method
        switch (\u003CPrivateImplementationDetails\u003E.ComputeStringHash(str))
        {
          case 806133968:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "5", false) == 0)
              goto label_20;
            else
              goto default;
          case 822911587:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "4", false) == 0)
              goto label_20;
            else
              goto default;
          case 839689206:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "7", false) == 0)
              goto label_22;
            else
              goto default;
          case 856466825:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "6", false) == 0)
              goto label_20;
            else
              goto default;
          case 906799682:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "3", false) == 0)
              break;
            goto default;
          case 923577301:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "2", false) == 0)
              break;
            goto default;
          case 1007465396:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "9", false) == 0)
              goto label_22;
            else
              goto default;
          case 1024243015:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "8", false) == 0)
              goto label_22;
            else
              goto default;
          case 3222007936:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "E", false) == 0)
            {
              sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellfail;
              goto label_26;
            }
            else
              goto default;
          case 3423339364:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "I", false) == 0)
            {
              sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellInter;
              goto label_26;
            }
            else
              goto default;
          case 3557560316:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "Q", false) == 0)
            {
              sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellQc;
              goto label_26;
            }
            else
              goto default;
          case 3607893173:
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "R", false) == 0)
            {
              sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellResult;
              goto label_26;
            }
            else
              goto default;
          default:
            Mod통신공통.Writelog("BC3600", "E" + stateType.Trim());
            goto label_26;
        }
        sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellJusu;
        goto label_26;
label_20:
        sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellhold;
        goto label_26;
label_22:
        sheetView.Cells.Get(row, 10).CellType = (ICellType) this.btnCellEnd;
label_26:;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) ex.ToString());
        ProjectData.ClearProjectError();
      }
    }

    public void WriteDetailedLab(
      SheetView sv,
      string orderDate,
      string orderLabCode,
      string orderResult,
      string orderModifyFlag,
      string orderOpinion,
      int row)
    {
      this.loadData = true;
      try
      {
        SheetView sheetView = sv;
        int num1 = checked (sheetView.ColumnCount - 2);
        int num2 = 11;
        while (num2 <= num1)
        {
          string sex = Modcommon.SplitGetString(sheetView.Cells[row, 7].Text, "/", 1);
          string text = sheetView.ColumnHeader.Cells.Get(0, num2).Text;
          DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MchLabCod = '" + orderLabCode.Trim() + "'");
          if (dataRowArray.Length == 0)
            return;
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text), Strings.Trim(dataRowArray[0]["MchLabNam"].ToString()), false) == 0)
          {
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(orderResult, "", false) == 0)
            {
              sheetView.Cells[row, num2].Tag = (object) orderLabCode.Trim();
              sheetView.Cells[row, num2].BackColor = Color.White;
              sheetView.Cells[row, num2].HorizontalAlignment = (CellHorizontalAlignment) 2;
              sheetView.Cells[row, num2].Text = "*";
              sheetView.Cells[row, 0].Value = (object) true;
              sheetView.Rows[row].ForeColor = Color.Green;
            }
            else
            {
              sheetView.Cells[row, num2].Text = orderResult;
              if (this.TabPatInfo.SelectedIndex != 2)
                orderOpinion = Modcommon.examLowHigh(sex, orderLabCode.ToString(), orderResult);
              sheetView.Cells[row, num2].BackColor = Color.White;
              sheetView.Cells[row, num2].ForeColor = !(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(orderOpinion), "H", false) == 0 | Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(orderOpinion), "h", false) == 0) ? (!(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(orderOpinion), "L", false) == 0 | Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(orderOpinion), "l", false) == 0) ? Color.Black : Color.Blue) : Color.Red;
              sheetView.Cells[row, num2].HorizontalAlignment = (CellHorizontalAlignment) 3;
            }
          }
          checked { ++num2; }
        }
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
        ProjectData.ClearProjectError();
      }
      this.loadData = false;
    }

    private void InitSpread()
    {
      SheetView activeSheet1 = this.fpPatList.ActiveSheet;
      activeSheet1.Columns[5].Visible = false;
      activeSheet1.Columns[7].Visible = false;
      SheetView activeSheet2 = this.FpReady.ActiveSheet;
      activeSheet2.ColumnCount = 11;
      activeSheet2.RowCount = 0;
      activeSheet2.Columns[2].Visible = false;
      activeSheet2.Columns[8].Visible = false;
      activeSheet2.OperationMode = (OperationMode) 0;
      this.FpReady.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpReady.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      InputMap inputMap1 = this.FpReady.GetRootWorkbook().GetInputMap((InputMapMode) 1, (OperationMode) 0);
      inputMap1.Parent.Remove(new Keystroke(Keys.Return, Keys.None));
      inputMap1.Put(new Keystroke(Keys.Return, Keys.None), RuntimeHelpers.GetObjectValue(SpreadActions.MoveToNextRowWrap));
      SheetView activeSheet3 = this.FpPatResult.ActiveSheet;
      activeSheet3.ColumnCount = 11;
      activeSheet3.RowCount = 0;
      activeSheet3.Columns[2].Visible = false;
      activeSheet3.Columns[8].Visible = false;
      activeSheet3.OperationMode = (OperationMode) 0;
      this.FpPatResult.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpPatResult.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      InputMap inputMap2 = this.FpPatResult.GetRootWorkbook().GetInputMap((InputMapMode) 1, (OperationMode) 0);
      inputMap2.Parent.Remove(new Keystroke(Keys.Return, Keys.None));
      inputMap2.Put(new Keystroke(Keys.Return, Keys.None), RuntimeHelpers.GetObjectValue(SpreadActions.MoveToNextRowWrap));
      SheetView activeSheet4 = this.FpDevice.ActiveSheet;
      activeSheet4.ColumnCount = 11;
      activeSheet4.RowCount = 0;
      activeSheet4.Columns[2].Visible = false;
      activeSheet4.Columns[8].Visible = false;
      activeSheet4.OperationMode = (OperationMode) 0;
      this.FpDevice.HorizontalScrollBarPolicy = (ScrollBarPolicy) 0;
      this.FpDevice.VerticalScrollBarPolicy = (ScrollBarPolicy) 0;
      InputMap inputMap3 = this.FpDevice.GetRootWorkbook().GetInputMap((InputMapMode) 1, (OperationMode) 0);
      inputMap3.Parent.Remove(new Keystroke(Keys.Return, Keys.None));
      inputMap3.Put(new Keystroke(Keys.Return, Keys.None), RuntimeHelpers.GetObjectValue(SpreadActions.MoveToNextRowWrap));
      this.btnCellStay.UseVisualStyleBackColor = false;
      this.btnCellStay.ButtonColor = Color.Ivory;
      this.btnCellStay.TextColor = Color.Black;
      this.btnCellStay.Text = "대기";
      this.btnCellJusu.UseVisualStyleBackColor = false;
      this.btnCellJusu.ButtonColor = Color.Yellow;
      this.btnCellJusu.TextColor = Color.Black;
      this.btnCellJusu.Text = "입전";
      this.btnCellResult.UseVisualStyleBackColor = false;
      this.btnCellResult.ButtonColor = Color.PaleGreen;
      this.btnCellResult.TextColor = Color.Black;
      this.btnCellResult.Text = "결과";
      this.btnCellfail.UseVisualStyleBackColor = false;
      this.btnCellfail.ButtonColor = Color.DarkGray;
      this.btnCellfail.TextColor = Color.Red;
      this.btnCellfail.Text = "실패";
      this.btnCellEnd.UseVisualStyleBackColor = false;
      this.btnCellEnd.ButtonColor = Color.DarkGray;
      this.btnCellEnd.TextColor = Color.Black;
      this.btnCellEnd.Text = "완료";
      this.btnCellhold.UseVisualStyleBackColor = false;
      this.btnCellhold.ButtonColor = Color.Orange;
      this.btnCellhold.TextColor = Color.Black;
      this.btnCellhold.Text = " 입중";
      this.btnCellInter.UseVisualStyleBackColor = false;
      this.btnCellInter.ButtonColor = Color.Pink;
      this.btnCellInter.TextColor = Color.Black;
      this.btnCellInter.Text = "인터";
      this.btnCellSave.UseVisualStyleBackColor = false;
      this.btnCellSave.ButtonColor = Color.LimeGreen;
      this.btnCellSave.TextColor = Color.Black;
      this.btnCellSave.Text = "처치";
      this.btnCellQc.UseVisualStyleBackColor = false;
      this.btnCellQc.ButtonColor = Color.Lavender;
      this.btnCellQc.TextColor = Color.Black;
      this.btnCellQc.Text = "QC";
    }

    public void GrdLabRltHeader()
    {
      ClsMchCodMst clsMchCodMst = new ClsMchCodMst();
      DataSet dataSet = new DataSet();
      DataTable dataTable = new DataTable();
      try
      {
        Mod통신공통.LabMstdt = clsMchCodMst.roadLabMst("C").Tables[0];
        DataView dataView = new DataView(Mod통신공통.LabMstdt);
        DataTable table = dataView.ToTable(true, "MchLabNam", "MchTstCod");
        dataView.Sort = "MchPos, MchTstCod ASC";
        int index1 = -1;
        int count = table.Rows.Count;
        int num1 = checked (count - 1);
        int num2 = 0;
        while (num2 <= num1)
        {
          checked { ++this.FpReady.ActiveSheet.ColumnCount; }
          checked { ++num2; }
        }
        SheetView activeSheet1 = this.FpReady.ActiveSheet;
        activeSheet1.Columns[2].CellType = (ICellType) this.cellText;
        activeSheet1.Columns[3].CellType = (ICellType) this.cellText;
        int num3 = checked (activeSheet1.ColumnCount - 1);
        int num4 = 11;
        while (num4 <= num3)
        {
          checked { ++index1; }
          activeSheet1.ColumnHeader.Cells[0, num4].Text = table.Rows[index1]["MchLabNam"].ToString();
          activeSheet1.ColumnHeader.Cells[0, num4].Tag = (object) table.Rows[index1]["MchTstCod"].ToString();
          activeSheet1.Columns[num4].CellType = (ICellType) this.cellText;
          activeSheet1.Columns[num4].HorizontalAlignment = (CellHorizontalAlignment) 3;
          activeSheet1.Columns[num4].Width = Conversions.ToSingle(Mod통신공통.gridwidth);
          checked { ++num4; }
        }
        checked { ++activeSheet1.ColumnCount; }
        activeSheet1.Columns[checked (activeSheet1.ColumnCount - 1)].Width = 170f;
        activeSheet1.ColumnHeader.Cells[0, checked (activeSheet1.ColumnCount - 1)].Text = "결과시간";
        activeSheet1.Columns[checked (activeSheet1.ColumnCount - 1)].AllowAutoSort = true;
        int num5 = checked (count - 1);
        int num6 = 0;
        while (num6 <= num5)
        {
          checked { ++this.FpPatResult.ActiveSheet.ColumnCount; }
          checked { ++num6; }
        }
        int index2 = -1;
        SheetView activeSheet2 = this.FpPatResult.ActiveSheet;
        activeSheet2.Columns[2].CellType = (ICellType) this.cellText;
        activeSheet2.Columns[3].CellType = (ICellType) this.cellText;
        int num7 = checked (activeSheet2.ColumnCount - 1);
        int num8 = 11;
        while (num8 <= num7)
        {
          checked { ++index2; }
          activeSheet2.ColumnHeader.Cells[0, num8].Text = table.Rows[index2]["MchLabNam"].ToString();
          activeSheet2.ColumnHeader.Cells[0, num8].Tag = (object) table.Rows[index2]["MchTstCod"].ToString();
          activeSheet2.Columns[num8].CellType = (ICellType) this.cellText;
          activeSheet2.Columns[num8].HorizontalAlignment = (CellHorizontalAlignment) 3;
          activeSheet2.Columns[num8].Width = Conversions.ToSingle(Mod통신공통.gridwidth);
          checked { ++num8; }
        }
        checked { ++activeSheet2.ColumnCount; }
        activeSheet2.Columns[checked (activeSheet2.ColumnCount - 1)].Width = 170f;
        activeSheet2.ColumnHeader.Cells[0, checked (activeSheet2.ColumnCount - 1)].Text = "결과시간";
        activeSheet2.Columns[checked (activeSheet2.ColumnCount - 1)].AllowAutoSort = true;
        int num9 = checked (count - 1);
        int num10 = 0;
        while (num10 <= num9)
        {
          checked { ++this.FpDevice.ActiveSheet.ColumnCount; }
          checked { ++num10; }
        }
        int index3 = -1;
        SheetView activeSheet3 = this.FpDevice.ActiveSheet;
        activeSheet3.Columns[2].CellType = (ICellType) this.cellText;
        activeSheet3.Columns[3].CellType = (ICellType) this.cellText;
        int num11 = checked (activeSheet3.ColumnCount - 1);
        int num12 = 11;
        while (num12 <= num11)
        {
          checked { ++index3; }
          activeSheet3.ColumnHeader.Cells[0, num12].Text = table.Rows[index3]["MchLabNam"].ToString();
          activeSheet3.ColumnHeader.Cells[0, num12].Tag = (object) table.Rows[index3]["MchTstCod"].ToString();
          activeSheet3.Columns[num12].CellType = (ICellType) this.cellText;
          activeSheet3.Columns[num12].HorizontalAlignment = (CellHorizontalAlignment) 3;
          activeSheet3.Columns[num12].Width = Conversions.ToSingle(Mod통신공통.gridwidth);
          checked { ++num12; }
        }
        checked { ++activeSheet3.ColumnCount; }
        activeSheet3.Columns[checked (activeSheet3.ColumnCount - 1)].Width = 170f;
        activeSheet3.ColumnHeader.Cells[0, checked (activeSheet3.ColumnCount - 1)].Text = "결과시간";
        activeSheet3.Columns[checked (activeSheet3.ColumnCount - 1)].AllowAutoSort = true;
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

    private void Delay(int ms)
    {
      int tickCount = Environment.TickCount;
      while (checked (Environment.TickCount - tickCount) < ms)
        ;
    }

    private long getFindSeqNumber(string deviceSamNumber, ref bool findflag)
    {
      this.loadData = true;
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long findSeqNumber;
      while (num3 <= num2)
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(activeSheet.Cells.Get(num3, 1).Text, deviceSamNumber, false) == 0)
        {
          findSeqNumber = (long) num3;
          findflag = true;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        findflag = false;
        long num4;
        findSeqNumber = num4;
      }
      else
      {
        this.loadData = false;
        findSeqNumber = 0L;
      }
label_8:
      return findSeqNumber;
    }

    private long getSelectPositionFromPatient(SheetView sv, ref bool findflag)
    {
      this.loadData = true;
      int num1 = 0;
      SheetView sheetView = sv;
      int num2 = checked (sheetView.Rows.Count - 1);
      int num3 = 0;
      long positionFromPatient;
      while (num3 <= num2)
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sheetView.Cells[num3, 0].Value, (object) true, false))
        {
          positionFromPatient = (long) num3;
          Mod통신공통.Writelog("BC3600", "위치:" + Conversions.ToString(num3));
          findflag = true;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        findflag = false;
        long num4;
        positionFromPatient = num4;
      }
      else
      {
        this.loadData = false;
        positionFromPatient = 0L;
      }
label_8:
      return positionFromPatient;
    }

    private long getFindPositionFromPatient(string barNum, ref bool findflag)
    {
      this.loadData = true;
      int num1 = 0;
      SheetView activeSheet = this.FpReady.ActiveSheet;
      int num2 = checked (activeSheet.Rows.Count - 1);
      int num3 = 0;
      long positionFromPatient;
      while (num3 <= num2)
      {
        string Left = Strings.Trim(activeSheet.Cells.Get(num3, 3).Text);
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(activeSheet.Cells[num3, 0].Value, (object) true, false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, barNum, false) == 0)
        {
          positionFromPatient = (long) num3;
          findflag = true;
          goto label_8;
        }
        else
          checked { ++num3; }
      }
      if (num1 == 0)
      {
        checked { ++activeSheet.RowCount; }
        long num4 = (long) checked (activeSheet.RowCount - 1);
        findflag = false;
        positionFromPatient = num4;
      }
      else
      {
        this.loadData = false;
        positionFromPatient = 0L;
      }
label_8:
      return positionFromPatient;
    }

    private void FpReady_CellClick(object sender, CellClickEventArgs e)
    {
      this.loadData = true;
      SheetView sheetView1 = new SheetView();
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          sheetView1 = this.FpReady.ActiveSheet;
          break;
        case 1:
          sheetView1 = this.FpPatResult.ActiveSheet;
          break;
        case 2:
          sheetView1 = this.FpDevice.ActiveSheet;
          break;
      }
      if (this.TabPatInfo.SelectedIndex == 2 & e.Button == MouseButtons.Right & e.Column < 10 & e.Column > -1)
      {
        string indate = Strings.Format((object) Conversions.ToDate(this.FpDevice.ActiveSheet.Cells[e.Row, checked (this.FpDevice.ActiveSheet.ColumnCount - 1)].Text), "yyyy-MM-dd HH:mm:ss");
        string text1 = this.FpDevice.ActiveSheet.Cells[e.Row, 1].Text;
        string text2 = this.FpDevice.ActiveSheet.Cells[e.Row, 5].Text;
        string text3 = this.FpDevice.ActiveSheet.Cells[e.Row, 6].Text;
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual((object) MessageBox.Show("챠트번호: " + text2 + " " + text3 + "님을 삭제하시겠습니까?", "BC3600", MessageBoxButtons.YesNo, MessageBoxIcon.Question), (object) MsgBoxResult.No, false))
          return;
        try
        {
          SheetView sheetView2 = this.FpDevice.ActiveSheet;
          ClsLabPatMst clsLabPatMst = new ClsLabPatMst();
          try
          {
            clsLabPatMst.delete_PatMst(text1, text2, indate);
            this.FpDevice.ActiveSheet.Rows.Remove(e.Row, 1);
          }
          catch (Exception ex)
          {
            ProjectData.SetProjectError(ex);
            int num = (int) Interaction.MsgBox((object) ex.ToString());
            ProjectData.ClearProjectError();
          }
          finally
          {
            clsLabPatMst.Dispose();
          }
          sheetView2 = (SheetView) null;
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
          ProjectData.ClearProjectError();
        }
      }
      if (e.ColumnHeader & e.Column == 0)
      {
        object Left = sheetView1.ColumnHeader.Cells[0, 0].Value;
        bool flag;
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Left, (object) 0, false))
        {
          flag = true;
          sheetView1.ColumnHeader.Cells[0, 0].Value = (object) 1;
        }
        else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Left, (object) 1, false))
        {
          flag = false;
          sheetView1.ColumnHeader.Cells[0, 0].Value = (object) 0;
        }
        sheetView1.GetLastNonEmptyRow((NonEmptyItemFlag) 1);
        SheetView sheetView3 = sheetView1;
        int num1 = checked (sheetView3.RowCount - 1);
        int num2 = 0;
        while (num2 <= num1)
        {
          sheetView3.Cells[num2, 0].Value = !flag ? (object) false : (object) true;
          checked { ++num2; }
        }
      }
      else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject((object) (e.Column == 0), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(sheetView1.ColumnHeader.Cells[0, 0].Value, (object) 1, false))))
        sheetView1.ColumnHeader.Cells[0, 0].Value = (object) 0;
      if (e.ColumnHeader & e.Column == 9)
      {
        object Left = sheetView1.ColumnHeader.Cells[0, 9].Value;
        bool flag;
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Left, (object) 0, false))
        {
          flag = true;
          sheetView1.ColumnHeader.Cells[0, 9].Value = (object) 1;
        }
        else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Left, (object) 1, false))
        {
          flag = false;
          sheetView1.ColumnHeader.Cells[0, 9].Value = (object) 0;
        }
        sheetView1.GetLastNonEmptyRow((NonEmptyItemFlag) 1);
        SheetView sheetView4 = sheetView1;
        int num3 = checked (sheetView4.RowCount - 1);
        int num4 = 0;
        while (num4 <= num3)
        {
          sheetView4.Cells[num4, 9].Value = !flag ? (object) false : (object) true;
          checked { ++num4; }
        }
      }
      else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject((object) (e.Column == 9), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(sheetView1.ColumnHeader.Cells[0, 9].Value, (object) 1, false))))
        sheetView1.ColumnHeader.Cells[0, 9].Value = (object) 0;
      this.loadData = false;
    }

    private void FpReady_CellDoubleClick(object sender, CellClickEventArgs e)
    {
      if (e.ColumnHeader)
        return;
      if (e.Button == MouseButtons.Left & e.RowHeader)
      {
        switch (this.TabPatInfo.SelectedIndex)
        {
          case 0:
            this.FpReady.ActiveSheet.Rows.Remove(e.Row, 1);
            this.LblStdcnt.Text = Conversions.ToString(this.FpReady.ActiveSheet.RowCount) + "명";
            break;
          case 1:
            this.FpPatResult.ActiveSheet.Rows.Remove(e.Row, 1);
            this.LblStdcnt.Text = Conversions.ToString(this.FpPatResult.ActiveSheet.RowCount) + "명";
            break;
          default:
            this.FpDevice.ActiveSheet.Rows.Remove(e.Row, 1);
            this.LblStdcnt.Text = Conversions.ToString(this.FpDevice.ActiveSheet.RowCount) + "명";
            break;
        }
      }
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "N", false) == 0)
        this.Load_PatientList();
      else
        this.Load_PatientList2();
    }

    private void FpReady_LeaveCell(object sender, LeaveCellEventArgs e)
    {
      this.loadData = true;
      ModFarPoint4vb.ChangeFont(this.FpReady.ActiveSheet, e.Row, e.NewRow);
      this.loadData = false;
    }

    private void Button1_Click(object sender, EventArgs e)
    {
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          this.Load_ResultKomainData("N");
          break;
        case 1:
          this.Load_ResultKomainData("Y");
          break;
        default:
          this.Load_ResultDeviceData();
          break;
      }
    }

    private void fpPatList_LeaveCell(object sender, LeaveCellEventArgs e)
    {
      this.loadData = true;
      ModFarPoint4vb.ChangeFont(this.fpPatList.ActiveSheet, e.Row, e.NewRow);
      this.loadData = false;
    }

    private void BtnPatSearch_Click(object sender, EventArgs e)
    {
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "N", false) == 0)
        this.Load_PatientList();
      else
        this.Load_PatientList2();
    }

    private void OptStdPat_CheckedChanged(object sender, EventArgs e)
    {
      if (!this.OptStdPat.Checked)
        return;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "N", false) == 0)
        this.Load_PatientList();
      else
        this.Load_PatientList2();
    }

    private void optEndPat_CheckedChanged(object sender, EventArgs e)
    {
      if (!this.optEndPat.Checked)
        return;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "N", false) == 0)
        this.Load_PatientList();
      else
        this.Load_PatientList2();
    }

    private void BtnClear_Click(object sender, EventArgs e)
    {
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          this.FpReady.ActiveSheet.RowCount = 0;
          this.LblStdcnt.Text = Conversions.ToString(this.FpReady.ActiveSheet.Rows.Count) + "명";
          break;
        case 1:
          this.FpPatResult.ActiveSheet.RowCount = 0;
          this.LblStdcnt.Text = Conversions.ToString(this.FpReady.ActiveSheet.Rows.Count) + "명";
          break;
        default:
          this.FpDevice.ActiveSheet.RowCount = 0;
          this.LblStdcnt.Text = Conversions.ToString(this.FpReady.ActiveSheet.Rows.Count) + "명";
          break;
      }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
      SheetView sheetView1 = new SheetView();
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          sheetView1 = this.FpReady.ActiveSheet;
          break;
        case 1:
          sheetView1 = this.FpPatResult.ActiveSheet;
          break;
        case 2:
          sheetView1 = this.FpDevice.ActiveSheet;
          break;
      }
      this.loadData = true;
      int num1 = 0;
      SheetView sheetView2 = sheetView1;
      int num2 = checked (sheetView2.Rows.Count - 1);
      int row = 0;
      while (row <= num2)
      {
        if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sheetView2.Cells[row, 9].Value, (object) true, false))
        {
          this.saveOrder(row);
          sheetView2.Cells.Get(row, 10).CellType = (ICellType) this.btnCellResult;
          sheetView2.Cells[row, 9].Value = (object) false;
          checked { ++num1; }
        }
        checked { ++row; }
      }
      this.loadData = false;
    }

    private void saveOrder(int row)
    {
      this.loadData = true;
      SheetView sheetView1 = new SheetView();
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          sheetView1 = this.FpReady.ActiveSheet;
          break;
        case 1:
          sheetView1 = this.FpPatResult.ActiveSheet;
          break;
        case 2:
          sheetView1 = this.FpDevice.ActiveSheet;
          break;
      }
      try
      {
        SheetView sheetView2 = sheetView1;
        string text1 = sheetView2.Cells[row, 1].Text;
        string text2 = sheetView2.Cells[row, 3].Text;
        DateTime now = DateAndTime.Now;
        string YMD = now.Year.ToString().Substring(0, 2) + sheetView2.Cells[row, 4].Text.Replace("/", "");
        string text3 = sheetView2.Cells[row, 5].Text;
        string text4 = sheetView2.Cells[row, 6].Text;
        string sex = Modcommon.SplitGetString(sheetView2.Cells[row, 7].Text, "/", 1);
        Modcommon.SplitGetString(sheetView2.Cells[row, 7].Text, "/", 2);
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text.Trim(), "", false) != 0)
        {
          Strings.Format((object) Conversions.ToDate(sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text), "yyyy-MM-dd HH:mm:ss");
        }
        else
        {
          now = DateTime.Now;
          string str = now.ToString("yyyy/MM/dd HH:mm:ss");
          sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text = Strings.Format((object) Conversions.ToDate(str), "yy/MM/dd tt hh:mm:ss").Replace("-", "/");
        }
        int num1 = checked (sheetView2.ColumnCount - 2);
        int num2 = 11;
        while (num2 <= num1)
        {
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView2.Cells[row, num2].Text.Trim(), "", false) != 0 & Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView2.Cells[row, num2].Text, "*", false) != 0)
          {
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text3), "", false) == 0)
            {
              int num3 = (int) Interaction.MsgBox((object) "차트번호가 없습니다. 확인후  사용하세요");
              return;
            }
            string str = Conversions.ToString(sheetView2.ColumnHeader.Cells[0, num2].Tag);
            string text5 = sheetView2.Cells[row, num2].Text;
            DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MCHTSTCOD = '" + str + "'", "MCHPOS ASC");
            if (dataRowArray.Length == 0)
              return;
            int num4 = checked (dataRowArray.Length - 1);
            int index = 0;
            while (index <= num4)
            {
              ClsMetro clsMetro = new ClsMetro();
              try
              {
                if (clsMetro.IsValidCode(text3, dataRowArray[index]["MchLabCod"].ToString()))
                {
                  string Left = Modcommon.examLowHigh(sex, dataRowArray[index]["MchLabCod"].ToString(), text5);
                  sheetView2.Cells[row, num2].ForeColor = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "L", false) != 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "H", false) != 0 ? Color.Black : Color.Red) : Color.Blue;
                  sheetView2.Cells[row, num2].BackColor = Color.Orange;
                  sheetView2.Cells[row, num2].HorizontalAlignment = (CellHorizontalAlignment) 3;
                  clsMetro.SaveResult(YMD, text2, dataRowArray[index]["MchLabCod"].ToString(), text5);
                }
              }
              catch (Exception ex)
              {
                ProjectData.SetProjectError(ex);
                int num5 = (int) Interaction.MsgBox((object) ex.ToString());
                ProjectData.ClearProjectError();
              }
              finally
              {
                clsMetro.Dispose();
              }
              checked { ++index; }
            }
          }
          checked { ++num2; }
        }
        sheetView2.Cells.Get(row, 10).CellType = (ICellType) this.btnCellResult;
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
        ProjectData.ClearProjectError();
      }
      this.loadData = false;
    }

    private void FpReady_Sheet1_CellChanged(object sender, SheetViewEventArgs e)
    {
      SheetView sheetView1 = new SheetView();
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          sheetView1 = this.FpReady.ActiveSheet;
          break;
        case 1:
          sheetView1 = this.FpPatResult.ActiveSheet;
          break;
        case 2:
          sheetView1 = this.FpDevice.ActiveSheet;
          break;
      }
      if (!this.loadData)
      {
        if (e.Column > 10 & e.Column > -1)
        {
          try
          {
            SheetView sheetView2 = sheetView1;
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView2.Cells[e.Row, e.Column].Text, "*", false) != 0)
            {
              string str1 = Conversions.ToString(sheetView2.ColumnHeader.Cells[0, e.Column].Tag);
              int column = e.Column;
              int row = e.Row;
              DateTime now;
              if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text.Trim(), "", false) != 0)
              {
                Strings.Format((object) Conversions.ToDate(sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text), "yyyy-MM-dd HH:mm:ss");
              }
              else
              {
                now = DateTime.Now;
                string str2 = now.ToString("yyyy/MM/dd HH:mm:ss");
                sheetView2.Cells[row, checked (sheetView2.ColumnCount - 1)].Text = Strings.Format((object) Conversions.ToDate(str2), "yy/MM/dd tt hh:mm:ss").Replace("-", "/");
              }
              string text1 = sheetView2.Cells[row, 1].Text;
              string text2 = sheetView2.Cells[row, 3].Text;
              now = DateAndTime.Now;
              string YMD = now.Year.ToString().Substring(0, 2) + sheetView2.Cells[row, 4].Text.Replace("/", "");
              string text3 = sheetView2.Cells[row, 5].Text;
              string text4 = sheetView2.Cells[row, 6].Text;
              string sex = Modcommon.SplitGetString(sheetView2.Cells[row, 7].Text, "/", 1);
              Modcommon.SplitGetString(sheetView2.Cells[row, 7].Text, "/", 2);
              string text5 = sheetView2.Cells[row, column].Text;
              if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text3), "", false) == 0)
                return;
              Conversions.ToString(sheetView2.ColumnHeader.Cells[0, column].Tag);
              DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MCHTSTCOD = '" + str1 + "'", "MCHPOS ASC");
              if (dataRowArray.Length == 0 || dataRowArray.Length == 0)
                return;
              int num1 = checked (dataRowArray.Length - 1);
              int index = 0;
              while (index <= num1)
              {
                ClsMetro clsMetro = new ClsMetro();
                try
                {
                  if (clsMetro.IsValidCode(text2, dataRowArray[index]["MchLabCod"].ToString()))
                  {
                    string Left = Modcommon.examLowHigh(sex, dataRowArray[index]["MchLabCod"].ToString(), text5);
                    sheetView2.Cells[row, column].ForeColor = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "L", false) != 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "H", false) != 0 ? Color.Black : Color.Red) : Color.Blue;
                    sheetView2.Cells[row, column].BackColor = Color.Orange;
                    sheetView2.Cells[row, column].HorizontalAlignment = (CellHorizontalAlignment) 3;
                    clsMetro.SaveResult(YMD, text2, dataRowArray[index]["MchLabCod"].ToString(), text5);
                    sheetView2.Cells[row, 0].Text = Conversions.ToString(false);
                  }
                }
                catch (Exception ex)
                {
                  ProjectData.SetProjectError(ex);
                  int num2 = (int) Interaction.MsgBox((object) ex.ToString());
                  ProjectData.ClearProjectError();
                }
                finally
                {
                  clsMetro.Dispose();
                }
                checked { ++index; }
              }
              sheetView2.Cells.Get(row, 10).CellType = (ICellType) this.btnCellResult;
            }
          }
          catch (Exception ex)
          {
            ProjectData.SetProjectError(ex);
            int num = (int) Interaction.MsgBox((object) Information.Err().Description, MsgBoxStyle.Critical);
            ProjectData.ClearProjectError();
          }
        }
      }
    }

    private void dtmstartDate_ValueChanged(object sender, EventArgs e) => this._startDate = Strings.Format((object) this.dtmstartDate.Value, "yyyyMMdd");

    private void DtmEndDate_ValueChanged(object sender, EventArgs e) => this._endDate = Strings.Format((object) this.DtmEndDate.Value, "yyyyMMdd");

    private void ChkAuto_CheckedChanged(object sender, EventArgs e)
    {
      ClsWin32API clsWin32Api = new ClsWin32API();
      clsWin32Api.AppName = "METRO";
      clsWin32Api.FileName = "D:\\DONGHUIT\\OCS.INI";
      if (this.ChkAuto.Checked)
        clsWin32Api.SetProfileString("autosaveBC3600", "Y");
      else
        clsWin32Api.SetProfileString("autosaveBC3600", "N");
    }

    private void tsbExcel_Click(object sender, EventArgs e)
    {
      string str = this.txtExcel.Text;
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(str, "", false) == 0)
        str = "temp";
      this.SaveExcelFile(str);
    }

    public void SaveExcelFile(string filename)
    {
      this.deviceMsg.Text = "Excel File 저장호출";
      string str = filename + "[BC3600]" + DateTime.Now.ToString("yyMMdd_hhmmss") + ".xls";
      try
      {
        bool flag;
        switch (this.TabPatInfo.SelectedIndex)
        {
          case 0:
            flag = this.FpReady.SaveExcel(str, (ExcelSaveFlags) 6);
            break;
          case 1:
            flag = this.FpPatResult.SaveExcel(str, (ExcelSaveFlags) 6);
            break;
        }
        this.deviceMsg.ForeColor = Color.Black;
        if (flag)
          return;
        this.deviceMsg.ForeColor = Color.Red;
        this.deviceMsg.Text = str + ":저장경로가 존재하는지 확인요망";
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Exception exception = ex;
        this.deviceMsg.ForeColor = Color.Red;
        this.deviceMsg.Text = exception.Message.ToString();
        ProjectData.ClearProjectError();
      }
    }

    private void TabPatInfo_SelectedIndexChanged(object sender, EventArgs e)
    {
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 1:
          this.BtnSearch.Visible = true;
          this.Load_ResultKomainData("Y");
          break;
        case 2:
          this.BtnSearch.Visible = true;
          this.Load_ResultDeviceData();
          break;
      }
    }

    private void txtPatNam_Enter(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.Yellow
    }, (string[]) null, (Type[]) null);

    private void txtPatNam_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode != Keys.Return)
        return;
      this.BtnPatSearch.PerformClick();
      this.BtnPatSearch.Focus();
    }

    private void txtPatNam_Leave(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.White
    }, (string[]) null, (Type[]) null);

    private void txtpatname_Enter(object sender, EventArgs e) => NewLateBinding.LateSet(sender, (Type) null, "backcolor", new object[1]
    {
      (object) Color.Yellow
    }, (string[]) null, (Type[]) null);

    private void BtnPrinter_Click(object sender, EventArgs e)
    {
      PrintInfo printInfo = new PrintInfo();
      PrintMargin printMargin = new PrintMargin();
      printInfo.Header = "/c/fz\"16\"검사LIST(BC3600) /r/n/c/fz";
      printInfo.Footer = "/fn\"굴림체\"/fz\"10\"/n/l출력일자 : " + Strings.Format((object) DateTime.Now, "yyyy년 MM월 dd일  hh시 mm분") + "/c Page : /p/r" + Mod통신공통.hospitalName;
      printInfo.ShowColumnHeader = (PrintHeader) 1;
      printInfo.ShowRowHeader = (PrintHeader) 1;
      printMargin.Right = 5;
      printMargin.Top = 10;
      printMargin.Bottom = 0;
      printMargin.Left = 5;
      printInfo.Margin = printMargin;
      printInfo.Orientation = (PrintOrientation) 2;
      printInfo.ColStart = 0;
      printInfo.RowStart = 0;
      switch (this.TabPatInfo.SelectedIndex)
      {
        case 0:
          printInfo.ColEnd = checked (this.FpReady.Sheets[0].ColumnCount - 1);
          printInfo.RowEnd = checked (this.FpReady.Sheets[0].RowCount - 1);
          printInfo.PrintType = (PrintType) 1;
          printInfo.ShowPrintDialog = false;
          this.FpReady.Sheets[0].PrintInfo = printInfo;
          this.FpReady.PrintSheet(0);
          break;
        case 1:
          printInfo.ColEnd = checked (this.FpPatResult.Sheets[0].ColumnCount - 1);
          printInfo.RowEnd = checked (this.FpPatResult.Sheets[0].RowCount - 1);
          printInfo.PrintType = (PrintType) 1;
          printInfo.ShowPrintDialog = false;
          this.FpPatResult.Sheets[0].PrintInfo = printInfo;
          this.FpPatResult.PrintSheet(0);
          break;
        default:
          printInfo.ColEnd = checked (this.FpDevice.Sheets[0].ColumnCount - 1);
          printInfo.RowEnd = checked (this.FpDevice.Sheets[0].RowCount - 1);
          printInfo.PrintType = (PrintType) 1;
          printInfo.ShowPrintDialog = false;
          this.FpDevice.Sheets[0].PrintInfo = printInfo;
          this.FpDevice.PrintSheet(0);
          break;
      }
    }

    private void BtnTest_Click(object sender, EventArgs e) => this.sIntData(":n1    10  11                 00521211515       12  1    22   2    12   5      V  7   7.1   8   2.3   9      V 13  28.2  14  0.70  15  0.16  20  4.67  93     0  95     5 111111                                                                                                                        ");

    private void Frm_H7020_FormClosing(object sender, FormClosingEventArgs e)
    {
      if (MessageBox.Show("BC3600폼을 종료하시겠습니까?", "BC3600", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
      {
        e.Cancel = true;
      }
      else
      {
        this.ClientSocket.Close();
        this.tmrPatientList.Stop();
        this.tmrPatientList.Dispose();
      }
    }

    private void 검사코드설정ToolStripMenuItem_Click(object sender, EventArgs e) => new FrmMchCodMst().Show();

    private void 장비코드설정ToolStripMenuItem_Click(object sender, EventArgs e) => new FrmLabMchMst().Show();

    private void tmrPatientList_Tick(object sender, EventArgs e)
    {
      if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "N", false) == 0)
        this.Load_PatientList();
      else
        this.Load_PatientList2();
    }

    public void StartTcpClient()
    {
      try
      {
        this.ClientSocket = new TcpClient();
        this.ClientSocket.Connect(Mod통신공통.DeviceIP, Conversions.ToInteger(Mod통신공통.DevicePort));
        this.IsConnected = true;
        this.ClientStream = this.ClientSocket.GetStream();
        this.ReadWorker = new Thread(new ThreadStart(this.Receive));
        this.ReadWorker.Start();
        this.deviceMsg.Text = "BC3600연결에 성공하였습니다.";
        Mod통신공통.Writelog("BC3600", "BC3600연결에 성공하였습니다.");
      }
      catch (SocketException ex)
      {
        ProjectData.SetProjectError((Exception) ex);
        FrmCBC_BC3600.output = "Error: " + ex.ToString();
        int num = (int) MessageBox.Show("BC3600연결 실패");
        Mod통신공통.Writelog("BC3600", "BC3600연결에 실패 :사유" + FrmCBC_BC3600.output);
        ProjectData.ClearProjectError();
      }
      finally
      {
      }
    }

    private void ServerStop()
    {
      if (!this.bService)
        return;
      this.ServerThread.Abort();
      this.server.Stop();
      this.bService = false;
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    public void Receive()
    {
      byte[] numArray = new byte[30001];
      try
      {
        while (this.IsConnected)
        {
          this.Delay(Conversions.ToInteger(this.txtDelay.Text));
          this.ClientStream.Read(numArray, 0, numArray.Length);
          string str = Encoding.UTF8.GetString(numArray);
          string Left = str.Substring(0, 1);
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "\u0002", false) != 0)
          {
            if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "\u001C", false) != 0)
            {
              if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "\u0006", false) != 0)
              {
                if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "\v", false) == 0)
                {
                  Mod통신공통.Writelog("BC3600", "[SB]수신:" + str);
                  this.Invoke((Delegate) this.Addtext, (object) str);
                }
              }
              else
              {
                Mod통신공통.Writelog("BC3600", "[ack]수신:" + str);
                this.SendMsg("\u0006");
              }
            }
            else
              Mod통신공통.Writelog("BC3600", "[EB]수신:" + str);
          }
          else
            this.deviceMsg.Text = "STX수신:" + DateTime.Now.ToString("hh:mm:ss");
        }
        Array.Clear((Array) numArray, 0, numArray.Length);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Exception exception = ex;
        if (exception.InnerException is SocketException innerException && innerException.SocketErrorCode == SocketError.Interrupted)
        {
          Mod통신공통.Writelog("BC3600", "[데이터 수신 도중 에러발생 !!!] :" + exception.ToString());
          FileSystem.Print(Conversions.ToInteger("Socket read interrupted; expected on Server shutdown"));
        }
        else
          Mod통신공통.Writelog("BC3600", "[데이터 수신eeeeee 도중 에러발생 !!!] :" + exception.ToString());
        ProjectData.ClearProjectError();
      }
    }

    private void Disconnect()
    {
      if (!this.IsConnected)
        return;
      this.IsConnected = false;
      this.ClientStream.Close();
      this.ClientSocket.Close();
      this.ReadWorker.Abort();
    }

    public void SendMsg(string msg)
    {
      try
      {
        byte[] numArray = new byte[1001];
        byte[] bytes = Encoding.Unicode.GetBytes(msg);
        this.stream.Write(bytes, 0, bytes.Length);
        Mod통신공통.Writelog("BC3600", "[장비로보내기] :" + msg);
        this.stream.Flush();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Mod통신공통.Writelog("BC3600", "[데이타주고받기에러] :" + ex.ToString());
        ProjectData.ClearProjectError();
      }
    }

    private void fpPatList_CellDoubleClick_1(object sender, CellClickEventArgs e)
    {
      if (this.TabPatInfo.SelectedIndex != 0)
        return;
      this.loadData = true;
      if (e.ColumnHeader)
        return;
      string str1 = "";
      Cells cells = this.fpPatList.ActiveSheet.Cells;
      string YMD = DateAndTime.Now.Year.ToString().Substring(0, 2) + cells.Get(e.Row, 0).Text.Replace("/", "");
      string text1 = cells.Get(e.Row, 1).Text;
      string text2 = cells.Get(e.Row, 2).Text;
      str1 = cells.Get(e.Row, 3).Text;
      string text3 = cells.Get(e.Row, 4).Text;
      string text4 = cells.Get(e.Row, 5).Text;
      string str2 = Strings.Trim(cells.Get(e.Row, 6).Text);
      bool findflag;
      int positionFromPatient = checked ((int) this.getFindPositionFromPatient(str2, ref findflag));
      if (findflag)
      {
        int num1 = (int) Interaction.MsgBox((object) (text2 + "님은" + Conversions.ToString(positionFromPatient) + "열에 이미 추가 되었습니다. 그것을 이용하십시요"));
      }
      else
      {
        ClsMetro clsMetro = new ClsMetro();
        try
        {
          DataSet dataSet = clsMetro.QuryPatList(str2, YMD, "S");
          DataTable dataTable = new DataTable();
          DataTable table = dataSet.Tables[0];
          if (table.Rows.Count == 0)
          {
            int num2 = (int) Interaction.MsgBox((object) (text2 + "님의 처방이 없습니다."), Title: ((object) "처방확인요망"));
            this.Cursor = Cursors.Default;
            return;
          }
          DataRow row1 = table.Rows[0];
          this.WritePatInfo(this.FpReady.ActiveSheet, row1["SPCNO"].ToString(), "", "", row1["RCVDT"].ToString(), row1["TRANSDT"].ToString() + row1["TRANSTM"].ToString(), row1["PTID"].ToString(), row1["PTNM"].ToString(), row1["SEX"].ToString(), Modcommon.AgeBirth(row1["BTHDT"].ToString()), row1["BTHDT"].ToString(), "", row1["STSCD"].ToString(), positionFromPatient);
          int num3 = checked (table.Rows.Count - 1);
          int index = 0;
          while (index <= num3)
          {
            DataRow row2 = table.Rows[index];
            this.WriteDetailedLab(this.FpReady.ActiveSheet, row2["RCVDT"].ToString(), row2["TESTCD"].ToString(), row2["RSTVAL"].ToString(), "", "", positionFromPatient);
            checked { ++index; }
          }
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          int num4 = (int) Interaction.MsgBox((object) ex.Message);
          ProjectData.ClearProjectError();
        }
        finally
        {
          clsMetro.Dispose();
        }
        if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mod통신공통.대기자옵션, "Y", false) == 0)
          this.fpPatList.ActiveSheet.Rows.Remove(e.Row, 1);
        this.LblStdcnt.Text = Conversions.ToString(this.FpReady.ActiveSheet.RowCount) + "명";
        this.loadData = false;
      }
    }

    private void fpPatList_CellClick_1(object sender, CellClickEventArgs e)
    {
      this.loadData = true;
      if (e.Button == MouseButtons.Right & e.Column > -1)
      {
        Cells cells = this.fpPatList.ActiveSheet.Cells;
        string YMD = DateAndTime.Now.Year.ToString().Substring(0, 2) + cells.Get(e.Row, 0).Text.Replace("/", "");
        string text1 = cells.Get(e.Row, 1).Text;
        string text2 = cells.Get(e.Row, 2).Text;
        string text3 = cells.Get(e.Row, 3).Text;
        string text4 = cells.Get(e.Row, 4).Text;
        string text5 = cells.Get(e.Row, 5).Text;
        string str1 = Strings.Trim(cells.Get(e.Row, 6).Text);
        SheetView sv = new SheetView();
        switch (this.TabPatInfo.SelectedIndex)
        {
          case 0:
            sv = this.FpReady.ActiveSheet;
            break;
          case 1:
            sv = this.FpPatResult.ActiveSheet;
            break;
          case 2:
            sv = this.FpDevice.ActiveSheet;
            break;
        }
        bool findflag;
        int positionFromPatient = checked ((int) this.getSelectPositionFromPatient(sv, ref findflag));
        if (!findflag)
        {
          int num = (int) Interaction.MsgBox((object) "결과레코드 선택후  이용하십시요");
          return;
        }
        SheetView sheetView = sv;
        string text6 = sheetView.Cells[positionFromPatient, 1].Text;
        string text7 = sheetView.Cells[positionFromPatient, 2].Text;
        string text8 = sheetView.Cells[positionFromPatient, 5].Text;
        string text9 = sheetView.Cells[positionFromPatient, 6].Text;
        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        if (MessageBox.Show("SEQ:" + text6 + "챠트번호: " + text8 + "성명 :" + text9 + "님을 \r\n챠트번호: " + text1 + "성명 :" + text2 + " 님으로 저장하시겠습니까?", "BC3600", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
          return;
        int num1 = checked (sheetView.ColumnCount - 2);
        int num2 = 11;
        while (num2 <= num1)
        {
          if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView.Cells[positionFromPatient, num2].Text.Trim(), "", false) != 0 & Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sheetView.Cells[positionFromPatient, num2].Text, "*", false) != 0)
          {
            string str2 = Conversions.ToString(sheetView.ColumnHeader.Cells[0, num2].Tag);
            string text10 = sheetView.Cells[positionFromPatient, num2].Text;
            DataRow[] dataRowArray = Mod통신공통.LabMstdt.Select("MCHTSTCOD = '" + str2 + "'", "MCHPOS ASC");
            if (dataRowArray.Length == 0)
              return;
            int num3 = checked (dataRowArray.Length - 1);
            int index = 0;
            while (index <= num3)
            {
              ClsMetro clsMetro = new ClsMetro();
              try
              {
                if (clsMetro.IsValidCode(str1, dataRowArray[index]["MchLabCod"].ToString()))
                {
                  string Left = Modcommon.examLowHigh(text3, dataRowArray[index]["MchLabCod"].ToString(), text10);
                  sheetView.Cells[positionFromPatient, num2].ForeColor = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "L", false) != 0 ? (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Left, "H", false) != 0 ? Color.Black : Color.Red) : Color.Blue;
                  sheetView.Cells[positionFromPatient, num2].BackColor = Color.Orange;
                  clsMetro.SaveResult(YMD, str1, dataRowArray[index]["MchLabCod"].ToString(), text10);
                }
              }
              catch (Exception ex)
              {
                ProjectData.SetProjectError(ex);
                int num4 = (int) Interaction.MsgBox((object) ex.ToString());
                ProjectData.ClearProjectError();
              }
              finally
              {
                clsMetro.Dispose();
              }
              checked { ++index; }
            }
          }
          checked { ++num2; }
        }
        sheetView.Cells[positionFromPatient, 0].Value = (object) false;
        sheetView.Cells[positionFromPatient, 4].Text = Modcommon.GetDteyyMMdd(YMD.Replace("-", ""), "/");
        sheetView.Cells[positionFromPatient, 5].Text = text1;
        sheetView.Cells[positionFromPatient, 6].Text = text2;
        sheetView.Cells[positionFromPatient, 7].Text = text3 + "/" + text4;
        sheetView.Cells.Get(positionFromPatient, 10).CellType = (ICellType) this.btnCellResult;
      }
      this.loadData = false;
    }

    private delegate void AddListboxDelegate(string strText);
  }
}
