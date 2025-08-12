using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ActiveLock3_6NET;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Login : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("PasswordTextBox")]
	private TextBox _PasswordTextBox;

	[AccessedThroughProperty("OK")]
	private Button _OK;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("BtnRegister")]
	private Button _BtnRegister;

	[AccessedThroughProperty("btnGetCode")]
	private Button _btnGetCode;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("txtReqCodeGen")]
	private TextBox _txtReqCodeGen;

	[AccessedThroughProperty("txtLibKeyIn")]
	private TextBox _txtLibKeyIn;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[AccessedThroughProperty("txtRegStatus")]
	private TextBox _txtRegStatus;

	[AccessedThroughProperty("txtRegisteredLevel")]
	private Label _txtRegisteredLevel;

	private _IActiveLock ActiveLock;

	[AccessedThroughProperty("ActiveLockEventSink")]
	private ActiveLockEventNotifier _ActiveLockEventSink;

	private const string PRODUCT_NAME = "Baskara Astrology";

	private bool FunctionalitiesEnabled;

	private long timerCount;

	public string Level;

	public string strMsg;

	public string strRemainingTrialDays;

	public string strRemainingTrialRuns;

	public string strTrialLength;

	public string strUsedDays;

	public string strExpirationDate;

	public string strRegisteredUser;

	public string strRegisteredLevel;

	public string strLicenseClass;

	public string strMaxCount;

	public string strLicenseFileType;

	public string strLicenseType;

	public string strUsedLockType;

	public int remainingDays;

	public int remainingRuns;

	public int totalDays;

	public int totalRuns;

	public const string PUB_KEY = "RSA1024<RSAKeyValue><Modulus>y6nf6Ezlhc5TITzbe2JIp6t9JLKuAFh4HASWoqoKzjBts1G+p/J1zgr/Aj8RmRuip3nymxvdm++90Hp6pZ0DDpio4ptBPYNNFtUJROxxW2GuIGp7fw2tZwuiHE25N6RfwGZf34X6lJm7ZSlr0IcBbQebuX4FS1EWv7ifuFbeuH0=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private object strKeyStorePath;

	private SQLiteDataAdapter dataAdapter;

	private string[] hd_0;

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual TextBox PasswordTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = PasswordTextBox_TextChanged;
			if (_PasswordTextBox != null)
			{
				((Control)_PasswordTextBox).TextChanged -= eventHandler;
			}
			_PasswordTextBox = value;
			if (_PasswordTextBox != null)
			{
				((Control)_PasswordTextBox).TextChanged += eventHandler;
			}
		}
	}

	internal virtual Button OK
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button1_Click;
			if (_OK != null)
			{
				((Control)_OK).Click -= eventHandler;
			}
			_OK = value;
			if (_OK != null)
			{
				((Control)_OK).Click += eventHandler;
			}
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button2_Click;
			if (_btnExit != null)
			{
				((Control)_btnExit).Click -= eventHandler;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				((Control)_btnExit).Click += eventHandler;
			}
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button7_Click;
			if (_Button7 != null)
			{
				((Control)_Button7).Click -= eventHandler;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				((Control)_Button7).Click += eventHandler;
			}
		}
	}

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button6_Click;
			if (_Button6 != null)
			{
				((Control)_Button6).Click -= eventHandler;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				((Control)_Button6).Click += eventHandler;
			}
		}
	}

	internal virtual Button BtnRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button5_Click;
			if (_BtnRegister != null)
			{
				((Control)_BtnRegister).Click -= eventHandler;
			}
			_BtnRegister = value;
			if (_BtnRegister != null)
			{
				((Control)_BtnRegister).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnGetCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGetCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button4_Click;
			if (_btnGetCode != null)
			{
				((Control)_btnGetCode).Click -= eventHandler;
			}
			_btnGetCode = value;
			if (_btnGetCode != null)
			{
				((Control)_btnGetCode).Click += eventHandler;
			}
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button3_Click;
			if (_Button3 != null)
			{
				((Control)_Button3).Click -= eventHandler;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				((Control)_Button3).Click += eventHandler;
			}
		}
	}

	internal virtual TextBox txtReqCodeGen
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReqCodeGen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReqCodeGen = value;
		}
	}

	internal virtual TextBox txtLibKeyIn
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLibKeyIn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLibKeyIn = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button1_Click_1;
			if (_Button1 != null)
			{
				((Control)_Button1).Click -= eventHandler;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				((Control)_Button1).Click += eventHandler;
			}
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button8_Click;
			if (_Button8 != null)
			{
				((Control)_Button8).Click -= eventHandler;
			}
			_Button8 = value;
			if (_Button8 != null)
			{
				((Control)_Button8).Click += eventHandler;
			}
		}
	}

	internal virtual Timer Timer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Timer1_Tick;
			if (_Timer1 != null)
			{
				_Timer1.Tick -= eventHandler;
			}
			_Timer1 = value;
			if (_Timer1 != null)
			{
				_Timer1.Tick += eventHandler;
			}
		}
	}

	internal virtual TextBox txtRegStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRegStatus = value;
		}
	}

	internal virtual Label txtRegisteredLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRegisteredLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRegisteredLevel = value;
		}
	}

	private virtual ActiveLockEventNotifier ActiveLockEventSink
	{
		[DebuggerNonUserCode]
		get
		{
			return _ActiveLockEventSink;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ActiveLockEventSink = value;
		}
	}

	public Login()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		((Form)this).Load += Login_Load;
		((Form)this).FormClosed += new FormClosedEventHandler(Login_FormClosed);
		((Form)this).FormClosing += new FormClosingEventHandler(Login_FormClosing);
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		dataAdapter = new SQLiteDataAdapter();
		hd_0 = new string[21];
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			((Form)this).Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected O, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected O, but got Unknown
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_070b: Expected O, but got Unknown
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Expected O, but got Unknown
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Expected O, but got Unknown
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Expected O, but got Unknown
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Expected O, but got Unknown
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c03: Expected O, but got Unknown
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Expected O, but got Unknown
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Expected O, but got Unknown
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e40: Expected O, but got Unknown
		//IL_0ed4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Expected O, but got Unknown
		//IL_1013: Unknown result type (might be due to invalid IL or missing references)
		//IL_101d: Expected O, but got Unknown
		//IL_102f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1039: Expected O, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Login));
		TextBox1 = new TextBox();
		Label2 = new Label();
		Label3 = new Label();
		PasswordTextBox = new TextBox();
		OK = new Button();
		TabControl1 = new TabControl();
		TabPage1 = new TabPage();
		txtRegisteredLevel = new Label();
		Label13 = new Label();
		ProgressBar1 = new ProgressBar();
		PictureBox1 = new PictureBox();
		btnExit = new Button();
		TabPage2 = new TabPage();
		txtRegStatus = new TextBox();
		Button1 = new Button();
		Button7 = new Button();
		Button6 = new Button();
		BtnRegister = new Button();
		btnGetCode = new Button();
		Button3 = new Button();
		GroupBox3 = new GroupBox();
		Button8 = new Button();
		txtLibKeyIn = new TextBox();
		GroupBox2 = new GroupBox();
		txtReqCodeGen = new TextBox();
		Label4 = new Label();
		Label1 = new Label();
		GroupBox1 = new GroupBox();
		Label12 = new Label();
		Label11 = new Label();
		Label10 = new Label();
		Label9 = new Label();
		Label8 = new Label();
		Label7 = new Label();
		Label6 = new Label();
		Label5 = new Label();
		Timer1 = new Timer(components);
		((Control)TabControl1).SuspendLayout();
		((Control)TabPage1).SuspendLayout();
		((ISupportInitialize)PictureBox1).BeginInit();
		((Control)TabPage2).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox1).SuspendLayout();
		((Control)this).SuspendLayout();
		TextBox textBox = TextBox1;
		Point location = new Point(97, 159);
		((Control)textBox).Location = location;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox2 = TextBox1;
		Size size = new Size(208, 20);
		((Control)textBox2).Size = size;
		((Control)TextBox1).TabIndex = 1;
		TextBox1.Text = "Baskara";
		Label2.AutoSize = true;
		((Control)Label2).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label2;
		location = new Point(94, 139);
		((Control)label).Location = location;
		((Control)Label2).Name = "Label2";
		Label label2 = Label2;
		size = new Size(42, 17);
		((Control)label2).Size = size;
		((Control)Label2).TabIndex = 5;
		Label2.Text = "Name";
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label3 = Label3;
		location = new Point(94, 184);
		((Control)label3).Location = location;
		((Control)Label3).Name = "Label3";
		Label label4 = Label3;
		size = new Size(65, 17);
		((Control)label4).Size = size;
		((Control)Label3).TabIndex = 6;
		Label3.Text = "Password";
		TextBox passwordTextBox = PasswordTextBox;
		location = new Point(97, 204);
		((Control)passwordTextBox).Location = location;
		((Control)PasswordTextBox).Name = "PasswordTextBox";
		PasswordTextBox.PasswordChar = '*';
		TextBox passwordTextBox2 = PasswordTextBox;
		size = new Size(208, 20);
		((Control)passwordTextBox2).Size = size;
		((Control)PasswordTextBox).TabIndex = 8;
		PasswordTextBox.Text = "6149";
		((ButtonBase)OK).Image = (Image)componentResourceManager.GetObject("OK.Image");
		((ButtonBase)OK).ImageAlign = (ContentAlignment)16;
		Button oK = OK;
		location = new Point(97, 249);
		((Control)oK).Location = location;
		((Control)OK).Name = "OK";
		Button oK2 = OK;
		size = new Size(87, 27);
		((Control)oK2).Size = size;
		((Control)OK).TabIndex = 9;
		((ButtonBase)OK).Text = "Login";
		((ButtonBase)OK).UseVisualStyleBackColor = true;
		((Control)TabControl1).Controls.Add((Control)(object)TabPage1);
		((Control)TabControl1).Controls.Add((Control)(object)TabPage2);
		TabControl tabControl = TabControl1;
		location = new Point(3, 3);
		((Control)tabControl).Location = location;
		((Control)TabControl1).Name = "TabControl1";
		TabControl1.SelectedIndex = 0;
		TabControl tabControl2 = TabControl1;
		size = new Size(394, 408);
		((Control)tabControl2).Size = size;
		((Control)TabControl1).TabIndex = 10;
		TabPage1.BackColor = Color.FromArgb(255, 255, 128);
		((Control)TabPage1).Controls.Add((Control)(object)txtRegisteredLevel);
		((Control)TabPage1).Controls.Add((Control)(object)Label13);
		((Control)TabPage1).Controls.Add((Control)(object)ProgressBar1);
		((Control)TabPage1).Controls.Add((Control)(object)PictureBox1);
		((Control)TabPage1).Controls.Add((Control)(object)btnExit);
		((Control)TabPage1).Controls.Add((Control)(object)OK);
		((Control)TabPage1).Controls.Add((Control)(object)PasswordTextBox);
		((Control)TabPage1).Controls.Add((Control)(object)TextBox1);
		((Control)TabPage1).Controls.Add((Control)(object)Label3);
		((Control)TabPage1).Controls.Add((Control)(object)Label2);
		TabPage tabPage = TabPage1;
		location = new Point(4, 22);
		tabPage.Location = location;
		((Control)TabPage1).Name = "TabPage1";
		TabPage tabPage2 = TabPage1;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(3);
		((Control)tabPage2).Padding = padding;
		TabPage tabPage3 = TabPage1;
		size = new Size(386, 382);
		((Control)tabPage3).Size = size;
		TabPage1.TabIndex = 0;
		TabPage1.Text = "Login Page";
		txtRegisteredLevel.AutoSize = true;
		((Control)txtRegisteredLevel).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)txtRegisteredLevel).ForeColor = Color.Blue;
		Label obj = txtRegisteredLevel;
		location = new Point(294, 9);
		((Control)obj).Location = location;
		((Control)txtRegisteredLevel).Name = "txtRegisteredLevel";
		Label obj2 = txtRegisteredLevel;
		size = new Size(10, 13);
		((Control)obj2).Size = size;
		((Control)txtRegisteredLevel).TabIndex = 14;
		txtRegisteredLevel.Text = ".";
		Label13.AutoSize = true;
		((Control)Label13).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)Label13).ForeColor = Color.Blue;
		Label label5 = Label13;
		location = new Point(46, 305);
		((Control)label5).Location = location;
		((Control)Label13).Name = "Label13";
		Label label6 = Label13;
		size = new Size(10, 13);
		((Control)label6).Size = size;
		((Control)Label13).TabIndex = 13;
		Label13.Text = ".";
		ProgressBar progressBar = ProgressBar1;
		location = new Point(24, 344);
		((Control)progressBar).Location = location;
		((Control)ProgressBar1).Name = "ProgressBar1";
		ProgressBar progressBar2 = ProgressBar1;
		size = new Size(343, 23);
		((Control)progressBar2).Size = size;
		((Control)ProgressBar1).TabIndex = 12;
		PictureBox1.Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
		PictureBox1.InitialImage = (Image)componentResourceManager.GetObject("PictureBox1.InitialImage");
		PictureBox pictureBox = PictureBox1;
		location = new Point(152, 28);
		((Control)pictureBox).Location = location;
		((Control)PictureBox1).Name = "PictureBox1";
		PictureBox pictureBox2 = PictureBox1;
		size = new Size(100, 101);
		((Control)pictureBox2).Size = size;
		PictureBox1.TabIndex = 11;
		PictureBox1.TabStop = false;
		((ButtonBase)btnExit).Image = (Image)componentResourceManager.GetObject("btnExit.Image");
		((ButtonBase)btnExit).ImageAlign = (ContentAlignment)16;
		Button obj3 = btnExit;
		location = new Point(217, 249);
		((Control)obj3).Location = location;
		((Control)btnExit).Name = "btnExit";
		Button obj4 = btnExit;
		size = new Size(87, 27);
		((Control)obj4).Size = size;
		((Control)btnExit).TabIndex = 10;
		((ButtonBase)btnExit).Text = "Exit";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		TabPage2.BackColor = Color.FromArgb(255, 255, 128);
		((Control)TabPage2).Controls.Add((Control)(object)txtRegStatus);
		((Control)TabPage2).Controls.Add((Control)(object)Button1);
		((Control)TabPage2).Controls.Add((Control)(object)Button7);
		((Control)TabPage2).Controls.Add((Control)(object)Button6);
		((Control)TabPage2).Controls.Add((Control)(object)BtnRegister);
		((Control)TabPage2).Controls.Add((Control)(object)btnGetCode);
		((Control)TabPage2).Controls.Add((Control)(object)Button3);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox3);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox2);
		((Control)TabPage2).Controls.Add((Control)(object)Label4);
		((Control)TabPage2).Controls.Add((Control)(object)Label1);
		((Control)TabPage2).Controls.Add((Control)(object)GroupBox1);
		TabPage tabPage4 = TabPage2;
		location = new Point(4, 22);
		tabPage4.Location = location;
		((Control)TabPage2).Name = "TabPage2";
		TabPage tabPage5 = TabPage2;
		((Padding)(ref padding))._002Ector(3);
		((Control)tabPage5).Padding = padding;
		TabPage tabPage6 = TabPage2;
		size = new Size(386, 382);
		((Control)tabPage6).Size = size;
		TabPage2.TabIndex = 1;
		TabPage2.Text = "Registration";
		((TextBoxBase)txtRegStatus).BackColor = Color.FromArgb(255, 255, 128);
		((TextBoxBase)txtRegStatus).BorderStyle = (BorderStyle)0;
		TextBox obj5 = txtRegStatus;
		location = new Point(82, 353);
		((Control)obj5).Location = location;
		((Control)txtRegStatus).Name = "txtRegStatus";
		TextBox obj6 = txtRegStatus;
		size = new Size(180, 13);
		((Control)obj6).Size = size;
		((Control)txtRegStatus).TabIndex = 11;
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)2);
		((ButtonBase)Button1).Image = (Image)componentResourceManager.GetObject("Button1.Image");
		Button button = Button1;
		location = new Point(345, 231);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(22, 25);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 10;
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		Button button3 = Button7;
		location = new Point(348, 355);
		((Control)button3).Location = location;
		((Control)Button7).Name = "Button7";
		Button button4 = Button7;
		size = new Size(35, 23);
		((Control)button4).Size = size;
		((Control)Button7).TabIndex = 9;
		((ButtonBase)Button7).Text = "K&T";
		((ButtonBase)Button7).UseVisualStyleBackColor = true;
		((Control)Button7).Visible = false;
		Button button5 = Button6;
		location = new Point(307, 355);
		((Control)button5).Location = location;
		((Control)Button6).Name = "Button6";
		Button button6 = Button6;
		size = new Size(35, 23);
		((Control)button6).Size = size;
		((Control)Button6).TabIndex = 8;
		((ButtonBase)Button6).Text = "K&L";
		((ButtonBase)Button6).UseVisualStyleBackColor = true;
		((Control)Button6).Visible = false;
		((ButtonBase)BtnRegister).Image = (Image)componentResourceManager.GetObject("BtnRegister.Image");
		((ButtonBase)BtnRegister).ImageAlign = (ContentAlignment)16;
		Button btnRegister = BtnRegister;
		location = new Point(257, 322);
		((Control)btnRegister).Location = location;
		((Control)BtnRegister).Name = "BtnRegister";
		Button btnRegister2 = BtnRegister;
		size = new Size(96, 23);
		((Control)btnRegister2).Size = size;
		((Control)BtnRegister).TabIndex = 7;
		((ButtonBase)BtnRegister).Text = "&Register";
		((ButtonBase)BtnRegister).UseVisualStyleBackColor = true;
		((ButtonBase)btnGetCode).Image = (Image)componentResourceManager.GetObject("btnGetCode.Image");
		((ButtonBase)btnGetCode).ImageAlign = (ContentAlignment)16;
		Button obj7 = btnGetCode;
		location = new Point(148, 322);
		((Control)obj7).Location = location;
		((Control)btnGetCode).Name = "btnGetCode";
		Button obj8 = btnGetCode;
		size = new Size(99, 23);
		((Control)obj8).Size = size;
		((Control)btnGetCode).TabIndex = 6;
		((ButtonBase)btnGetCode).Text = "&Get Code";
		((ButtonBase)btnGetCode).UseVisualStyleBackColor = true;
		((ButtonBase)Button3).Image = (Image)componentResourceManager.GetObject("Button3.Image");
		((ButtonBase)Button3).ImageAlign = (ContentAlignment)16;
		Button button7 = Button3;
		location = new Point(38, 322);
		((Control)button7).Location = location;
		((Control)Button3).Name = "Button3";
		Button button8 = Button3;
		size = new Size(91, 23);
		((Control)button8).Size = size;
		((Control)Button3).TabIndex = 5;
		((ButtonBase)Button3).Text = "E&xit";
		((ButtonBase)Button3).UseVisualStyleBackColor = true;
		((Control)GroupBox3).Controls.Add((Control)(object)Button8);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLibKeyIn);
		GroupBox groupBox = GroupBox3;
		location = new Point(15, 270);
		((Control)groupBox).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox2 = GroupBox3;
		size = new Size(360, 45);
		((Control)groupBox2).Size = size;
		((Control)GroupBox3).TabIndex = 4;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "UnLock Code";
		((Control)Button8).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)2);
		((ButtonBase)Button8).Image = (Image)componentResourceManager.GetObject("Button8.Image");
		Button button9 = Button8;
		location = new Point(330, 14);
		((Control)button9).Location = location;
		((Control)Button8).Name = "Button8";
		Button button10 = Button8;
		size = new Size(22, 25);
		((Control)button10).Size = size;
		((Control)Button8).TabIndex = 11;
		((ButtonBase)Button8).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button8).UseVisualStyleBackColor = true;
		TextBox obj9 = txtLibKeyIn;
		location = new Point(7, 19);
		((Control)obj9).Location = location;
		((Control)txtLibKeyIn).Name = "txtLibKeyIn";
		TextBox obj10 = txtLibKeyIn;
		size = new Size(320, 20);
		((Control)obj10).Size = size;
		((Control)txtLibKeyIn).TabIndex = 1;
		((Control)GroupBox2).Controls.Add((Control)(object)txtReqCodeGen);
		GroupBox groupBox3 = GroupBox2;
		location = new Point(13, 217);
		((Control)groupBox3).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox4 = GroupBox2;
		size = new Size(360, 45);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 3;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Installation Code";
		TextBox obj11 = txtReqCodeGen;
		location = new Point(8, 18);
		((Control)obj11).Location = location;
		((Control)txtReqCodeGen).Name = "txtReqCodeGen";
		TextBox obj12 = txtReqCodeGen;
		size = new Size(320, 20);
		((Control)obj12).Size = size;
		((Control)txtReqCodeGen).TabIndex = 0;
		Label label7 = Label4;
		location = new Point(13, 164);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(360, 52);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 2;
		Label4.Text = "To Receive a Product Licence by E-mail the below Installation Code to our E-mail ID when you receive the Unlaod code , Paste it into the Unlaod field and Click the Register button below.";
		Label1.AutoSize = true;
		Label label9 = Label1;
		location = new Point(13, 14);
		((Control)label9).Location = location;
		((Control)Label1).Name = "Label1";
		Label label10 = Label1;
		size = new Size(13, 13);
		((Control)label10).Size = size;
		((Control)Label1).TabIndex = 1;
		Label1.Text = "..";
		((Control)GroupBox1).Controls.Add((Control)(object)Label12);
		((Control)GroupBox1).Controls.Add((Control)(object)Label11);
		((Control)GroupBox1).Controls.Add((Control)(object)Label10);
		((Control)GroupBox1).Controls.Add((Control)(object)Label9);
		((Control)GroupBox1).Controls.Add((Control)(object)Label8);
		((Control)GroupBox1).Controls.Add((Control)(object)Label7);
		((Control)GroupBox1).Controls.Add((Control)(object)Label6);
		((Control)GroupBox1).Controls.Add((Control)(object)Label5);
		GroupBox groupBox5 = GroupBox1;
		location = new Point(13, 64);
		((Control)groupBox5).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox6 = GroupBox1;
		size = new Size(360, 95);
		((Control)groupBox6).Size = size;
		((Control)GroupBox1).TabIndex = 0;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Software Information";
		Label12.AutoSize = true;
		Label label11 = Label12;
		location = new Point(71, 74);
		((Control)label11).Location = location;
		((Control)Label12).Name = "Label12";
		Label label12 = Label12;
		size = new Size(138, 13);
		((Control)label12).Size = size;
		((Control)Label12).TabIndex = 7;
		Label12.Text = "baskaraastrology@yahoo.in";
		Label11.AutoSize = true;
		Label label13 = Label11;
		location = new Point(69, 56);
		((Control)label13).Location = location;
		((Control)Label11).Name = "Label11";
		Label label14 = Label11;
		size = new Size(180, 13);
		((Control)label14).Size = size;
		((Control)Label11).TabIndex = 6;
		Label11.Text = "+91-9443475219 / +91-4522604810";
		Label10.AutoSize = true;
		Label label15 = Label10;
		location = new Point(69, 38);
		((Control)label15).Location = location;
		((Control)Label10).Name = "Label10";
		Label label16 = Label10;
		size = new Size(136, 13);
		((Control)label16).Size = size;
		((Control)Label10).TabIndex = 5;
		Label10.Text = "Chennai , Tamilnadu , India";
		Label9.AutoSize = true;
		Label label17 = Label9;
		location = new Point(68, 18);
		((Control)label17).Location = location;
		((Control)Label9).Name = "Label9";
		Label label18 = Label9;
		size = new Size(181, 13);
		((Control)label18).Size = size;
		((Control)Label9).TabIndex = 4;
		Label9.Text = "Baskara Astrology Research Institute";
		Label8.AutoSize = true;
		Label label19 = Label8;
		location = new Point(13, 75);
		((Control)label19).Location = location;
		((Control)Label8).Name = "Label8";
		Label label20 = Label8;
		size = new Size(32, 13);
		((Control)label20).Size = size;
		((Control)Label8).TabIndex = 3;
		Label8.Text = "Email";
		Label7.AutoSize = true;
		Label label21 = Label7;
		location = new Point(13, 56);
		((Control)label21).Location = location;
		((Control)Label7).Name = "Label7";
		Label label22 = Label7;
		size = new Size(38, 13);
		((Control)label22).Size = size;
		((Control)Label7).TabIndex = 2;
		Label7.Text = "Phone";
		Label6.AutoSize = true;
		Label label23 = Label6;
		location = new Point(12, 36);
		((Control)label23).Location = location;
		((Control)Label6).Name = "Label6";
		Label label24 = Label6;
		size = new Size(43, 13);
		((Control)label24).Size = size;
		((Control)Label6).TabIndex = 1;
		Label6.Text = "Country";
		Label5.AutoSize = true;
		Label label25 = Label5;
		location = new Point(12, 18);
		((Control)label25).Location = location;
		((Control)Label5).Name = "Label5";
		Label label26 = Label5;
		size = new Size(41, 13);
		((Control)label26).Size = size;
		((Control)Label5).TabIndex = 0;
		Label5.Text = "Name :";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.FromArgb(255, 255, 128);
		size = new Size(400, 415);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TabControl1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "Login";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskara Astrology";
		((Form)this).TransparencyKey = Color.DeepSkyBlue;
		((Control)TabControl1).ResumeLayout(false);
		((Control)TabPage1).ResumeLayout(false);
		((Control)TabPage1).PerformLayout();
		((ISupportInitialize)PictureBox1).EndInit();
		((Control)TabPage2).ResumeLayout(false);
		((Control)TabPage2).PerformLayout();
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox2).PerformLayout();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)this).ResumeLayout(false);
	}

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void Sleep(int dwMilliseconds);

	private object isvalid()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		//IL_0185: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		string text = Application.StartupPath.ToString();
		OleDbConnection val = new OleDbConnection();
		DataSet dataSet = new DataSet();
		string text2 = "SELECT * FROM `Lock`";
		checked
		{
			try
			{
				val.ConnectionString = "PROVIDER=Microsoft.Ace.OLEDB.12.0;Data Source=baskara.accdb;Jet OLEDB:database Password=baskaraastrology2018";
				val.Open();
				DataTable dataTable = new DataTable();
				OleDbDataAdapter val2 = new OleDbDataAdapter(text2, val);
				((DbDataAdapter)(object)val2).Fill(dataTable);
				val.Close();
				int num = hd_0.Count() - 1;
				int num2 = 0;
				bool flag = default(bool);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(Conversions.ToString(dataTable.Rows[0][0]), hd_0[num2], false) == 0)
					{
						flag = true;
						break;
					}
					flag = false;
					num2++;
				}
				int num5 = hd_0.Count() - 1;
				int num6 = 0;
				bool flag2 = default(bool);
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][2], (object)hd_0[num6], false))
					{
						flag2 = true;
						break;
					}
					flag2 = false;
					num6++;
				}
				if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject((object)flag, Operators.CompareObjectEqual(dataTable.Rows[0][3], (object)PasswordTextBox.Text, false)), (object)flag2)))
				{
					((Control)MyProject.Forms.FrmMain).Show();
				}
				else
				{
					Interaction.MsgBox((object)"Software Not Registered Pl Contact the Vendor ", (MsgBoxStyle)16, (object)((Form)this).AcceptButton);
				}
			}
			catch (SQLiteException val3)
			{
				ProjectData.SetProjectError((Exception)val3);
				SQLiteException val4 = val3;
				MessageBox.Show("To run this example, replace the value of the connectionString variable with a connection string that is valid for your system.");
				ProjectData.ClearProjectError();
			}
			return "";
		}
	}

	private string SystemSerialNumber()
	{
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.GetObject("WinMgmts:", (string)null));
		string text = "";
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "InstancesOf", new object[1] { "Win32_BaseBoard" }, (string[])null, (Type[])null, (bool[])null));
		foreach (object item in (IEnumerable)objectValue2)
		{
			object objectValue3 = RuntimeHelpers.GetObjectValue(item);
			text = Conversions.ToString(Operators.ConcatenateObject((object)text, Operators.ConcatenateObject((object)", ", NewLateBinding.LateGet(objectValue3, (Type)null, "SerialNumber", new object[0], (string[])null, (Type[])null, (bool[])null))));
		}
		if (text.Length > 0)
		{
			text = text.Substring(2);
		}
		return text;
	}

	private string CpuId()
	{
		string text = ".";
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.GetObject("winmgmts:{impersonationLevel=impersonate}!\\\\" + text + "\\root\\cimv2", (string)null));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "ExecQuery", new object[1] { "Select * from Win32_Processor" }, (string[])null, (Type[])null, (bool[])null));
		string text2 = "";
		foreach (object item in (IEnumerable)objectValue2)
		{
			object objectValue3 = RuntimeHelpers.GetObjectValue(item);
			text2 = Conversions.ToString(Operators.ConcatenateObject((object)(text2 + ", "), NewLateBinding.LateGet(objectValue3, (Type)null, "ProcessorId", new object[0], (string[])null, (Type[])null, (bool[])null)));
		}
		if (text2.Length > 0)
		{
			text2 = text2.Substring(2);
		}
		return text2;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(PasswordTextBox.Text, Conversions.ToString(6149), false) == 0)
		{
			FrmMain frmMain = new FrmMain();
			modGlobal.levelreg = txtRegisteredLevel.Text;
			if (((Control)MyProject.Forms.FrmMain).Visible)
			{
				Interaction.MsgBox((object)"Form Already Opened , Cannot open Multiple time", (MsgBoxStyle)16, (object)"!!! Warning");
				return;
			}
			((Control)this).Hide();
			((Control)MyProject.Forms.FrmMain).Show();
		}
		else
		{
			Interaction.MsgBox((object)"Password Not valid", (MsgBoxStyle)16, (object)null);
		}
	}

	private void frmmain_formclosed(object sender, FormClosedEventArgs e)
	{
	}

	private void Login_Load(object sender, EventArgs e)
	{
		timerCount = 5000L;
		Timer1.Interval = 1;
		Timer1.Enabled = true;
		InitializeactiveLock();
		validateLicence();
	}

	private void InitializeactiveLock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		Globals val = new Globals();
		ActiveLock = val.NewInstance();
		_IActiveLock activeLock = ActiveLock;
		activeLock.SoftwareName = "Baskara Astrology";
		activeLock.SoftwareVersion = "1.5";
		activeLock.SoftwarePassword = "cool";
		activeLock.LicenseKeyType = (ALLicenseKeyTypes)0;
		activeLock.TrialType = (ALTrialTypes)1;
		activeLock.TrialLength = 10;
		if (((int)activeLock.TrialType != 0) & (activeLock.TrialLength == 0))
		{
		}
		activeLock.TrialHideType = (ALTrialHideTypes)1;
		activeLock.TrialWarning = (ALTrialWarningTypes)1;
		activeLock.SoftwareCode = "RSA1024<RSAKeyValue><Modulus>y6nf6Ezlhc5TITzbe2JIp6t9JLKuAFh4HASWoqoKzjBts1G+p/J1zgr/Aj8RmRuip3nymxvdm++90Hp6pZ0DDpio4ptBPYNNFtUJROxxW2GuIGp7fw2tZwuiHE25N6RfwGZf34X6lJm7ZSlr0IcBbQebuX4FS1EWv7ifuFbeuH0=</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
		activeLock.LockType = (ALLockTypes)0;
		string text2 = (activeLock.AutoRegisterKeyPath = Application.StartupPath + "\\" + activeLock.SoftwareName + activeLock.SoftwareVersion + ".all");
		activeLock.AutoRegister = (ALAutoRegisterTypes)0;
		activeLock.CheckTimeServerForClockTampering = (ALTimeServerTypes)0;
		activeLock.CheckSystemFilesForClockTampering = (ALSystemFilesTypes)0;
		activeLock.LicenseFileType = (ALLicenseFileTypes)1;
		string text3 = ModMain.VerifyActiveLockNETdll();
		activeLock.KeyStoreType = (LicStoreType)1;
		strKeyStorePath = Application.StartupPath + "\\" + activeLock.SoftwareName + activeLock.SoftwareVersion + ".lic";
		activeLock.KeyStorePath = Conversions.ToString(strKeyStorePath);
		ActiveLockEventSink = activeLock.EventNotifier;
		activeLock.Init(Application.StartupPath, ref text2);
		activeLock = null;
	}

	private void validateLicence()
	{
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		int try0001_dispatch = -1;
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				checked
				{
					switch (try0001_dispatch)
					{
					default:
					{
						ProjectData.ClearProjectError();
						num2 = 2;
						string text = "";
						_IActiveLock activeLock = ActiveLock;
						ref string reference = ref strRemainingTrialDays;
						ref string reference2 = ref strRemainingTrialRuns;
						ref string reference3 = ref strTrialLength;
						ref string reference4 = ref strUsedDays;
						ref string reference5 = ref strExpirationDate;
						ref string reference6 = ref strRegisteredUser;
						ref string reference7 = ref strRegisteredLevel;
						ref string reference8 = ref strLicenseClass;
						ref string reference9 = ref strMaxCount;
						ref string reference10 = ref strLicenseFileType;
						string text2 = "";
						activeLock.Acquire(ref text, ref reference, ref reference2, ref reference3, ref reference4, ref reference5, ref reference6, ref reference7, ref reference8, ref reference9, ref reference10, ref text2);
						if (Operators.CompareString(text, "", false) != 0)
						{
							string[] array = text.Split(new char[1] { '\r' });
							((Form)this).Text = "Baskara Astrology";
							Label1.Text = array[0].Trim() + "\r\n" + array[1].Trim() + " Days";
							Label13.Text = array[0].Trim() + "\r\n" + array[1].Trim() + " Days";
							FunctionalitiesEnabled = true;
							SplashScreen1 splashScreen = new SplashScreen1();
							splashScreen.lblInfo.Text = "\r\n" + text;
							splashScreen.txtProductName.Text = ActiveLock.SoftwareName;
							splashScreen.txtProductVersion.Text = ActiveLock.SoftwareVersion;
							((Control)splashScreen).Visible = true;
							((Control)splashScreen).Refresh();
							Sleep(3000);
							((Form)splashScreen).Close();
							remainingDays = Conversions.ToInteger(strRemainingTrialDays);
							remainingRuns = Conversions.ToInteger(strRemainingTrialRuns);
							totalDays = Conversions.ToInteger(strTrialLength);
							totalRuns = Conversions.ToInteger(strTrialLength);
							if (text.Contains("Trial Period") & (totalDays != 0))
							{
								ProgressBar1.Value = (int)Math.Round(Math.Abs(1.0 - (double)remainingDays / (double)totalDays) * 100.0);
							}
							else if (text.Contains("Trial Runs") & (totalRuns != 0))
							{
								ProgressBar1.Value = (int)Math.Round(Math.Abs(1.0 - (double)remainingRuns / (double)totalRuns) * 100.0);
							}
							((Control)this).Refresh();
						}
						else
						{
							SplashScreen1 splashScreen2 = new SplashScreen1();
							splashScreen2.lblInfo.Text = "\r\n" + text + "This Product Registered";
							splashScreen2.txtProductName.Text = ActiveLock.SoftwareName;
							splashScreen2.txtProductVersion.Text = ActiveLock.SoftwareVersion;
							((Control)splashScreen2).Visible = true;
							((Control)splashScreen2).Refresh();
							Sleep(3000);
							((Form)splashScreen2).Close();
							((Form)this).Text = "Baskara Astrology(This Product Registered)";
							txtRegisteredLevel.Text = strRegisteredLevel;
							((Control)BtnRegister).Enabled = false;
							FunctionalitiesEnabled = true;
							((Control)TabPage2).Hide();
							if (ActiveLock != null)
							{
								((Control)this).Hide();
							}
							ProjectData.ClearProjectError();
							num2 = 0;
						}
						goto end_IL_0001;
					}
					case 912:
						num = -1;
						switch (num2)
						{
						case 2:
							FunctionalitiesEnabled = false;
							((Form)this).Text = "Baskara Astrology( No Trail and No Licence to Run Application)";
							Interaction.MsgBox((object)("Licence Error :" + Information.Err().Description + "To run the Application"), (MsgBoxStyle)0, (object)null);
							((Control)OK).Enabled = false;
							goto end_IL_0001;
						}
						break;
					}
				}
			}
			catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 912;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		int try0001_dispatch = -1;
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
				{
					ProjectData.ClearProjectError();
					num2 = 2;
					string text = txtLibKeyIn.Text;
					Cursor.Current = Cursors.WaitCursor;
					string text2;
					if ((Operators.CompareString(Strings.Mid(text, 5, 1), "-", false) == 0) & (Operators.CompareString(Strings.Mid(text, 10, 1), "-", false) == 0) & (Operators.CompareString(Strings.Mid(text, 15, 1), "-", false) == 0) & (Operators.CompareString(Strings.Mid(text, 20, 1), "-", false) == 0))
					{
						_IActiveLock activeLock = ActiveLock;
						text2 = "Aashikamolu";
						activeLock.Register(text, ref text2);
					}
					else
					{
						_IActiveLock activeLock2 = ActiveLock;
						text2 = "";
						activeLock2.Register(text, ref text2);
					}
					text2 = "386.457.46D.483.4F1.4FC.4E6.42B.4FC.483.4C5.4BA.160.4F1.507.441.441.457.4F1.4F1.462.507.4A4.16B";
					Interaction.MsgBox((object)ModMain.Dec(ref text2), (MsgBoxStyle)64, (object)null);
					ActiveLock = null;
					strMsg = string.Empty;
					remainingDays = 0;
					totalDays = 0;
					remainingRuns = 0;
					totalRuns = 0;
					txtReqCodeGen.Text = string.Empty;
					txtLibKeyIn.Text = string.Empty;
					Login_Load(this, new EventArgs());
					((Control)this).Visible = true;
					Cursor.Current = Cursors.Default;
					goto end_IL_0001;
				}
				case 361:
					num = -1;
					switch (num2)
					{
					case 2:
						Interaction.MsgBox((object)(Conversions.ToString(Information.Err().Number) + ": " + Information.Err().Description), (MsgBoxStyle)0, (object)null);
						goto end_IL_0001;
					}
					break;
				}
			}
			catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 361;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num2 = 2;
					txtReqCodeGen.Text = ActiveLock["Aashikamolu", (ProductLicense)null];
					ProjectData.ClearProjectError();
					num2 = 0;
					break;
				case 51:
					num = -1;
					switch (num2)
					{
					case 2:
						break;
					default:
						goto IL_0069;
					}
					break;
				}
			}
			catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 51;
				continue;
			}
			break;
			IL_0069:
			throw ProjectData.CreateProjectError(-2146828237);
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		DataObject val = new DataObject();
		val.SetData(DataFormats.Text, (object)txtReqCodeGen.Text);
		Clipboard.SetDataObject((object)val);
	}

	private void Button8_Click(object sender, EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Clipboard.GetDataObject().GetDataPresent(DataFormats.Text))
		{
			if (Operators.ConditionalCompareObjectEqual(Clipboard.GetDataObject().GetData(DataFormats.Text), (object)txtReqCodeGen.Text, false))
			{
				Interaction.MsgBox((object)"You cannot paste the Installation Code into the Liberation Key field.", (MsgBoxStyle)48, (object)null);
			}
			else
			{
				txtLibKeyIn.Text = Conversions.ToString(Clipboard.GetDataObject().GetData(DataFormats.Text));
			}
		}
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Interaction.MsgBox((object)"This feature is not intended to be sent to the end user.\r\nBecause it removes all traces of a license from a machine.\r\n\r\nThe best way to terminate a license in an end-user's machine is to\r\njust delete his LIC file and send him a new build of your app with\r\na new revision number (or upgrade in other terms).", (MsgBoxStyle)64, (object)null);
		ActiveLock.KillLicense(ActiveLock.SoftwareName + ActiveLock.SoftwareVersion, Conversions.ToString(strKeyStorePath));
		Interaction.MsgBox((object)"Your license has been killed.\r\nYou need to get a new license for this application if you want to use it.", (MsgBoxStyle)64, (object)null);
		Login_Load(this, new EventArgs());
	}

	private void Button7_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Cursor.Current = Cursors.WaitCursor;
		ActiveLock.ResetTrial();
		ActiveLock.ResetTrial();
		Cursor.Current = Cursors.Default;
		Interaction.MsgBox((object)"Free Trial has been Reset.\r\nPlease restart the application for a new Free Trial.\r\n\r\nNote: This feature is provided for the developers only to test their products;\r\nDO NOT provide this feature in your application.", (MsgBoxStyle)64, (object)null);
		txtRegStatus.Text = "Free Trial has been Reset";
	}

	private void PasswordTextBox_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(PasswordTextBox.Text, "~!@#$%", false) == 0)
		{
			((Control)Button7).Visible = true;
			((Control)Button6).Visible = true;
		}
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		int try0001_dispatch = -1;
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				checked
				{
					switch (try0001_dispatch)
					{
					default:
						ProjectData.ClearProjectError();
						num2 = 2;
						timerCount--;
						if (timerCount == 0 && ((Operators.CompareString(txtRegStatus.Text, "Registered", false) == 0) & (Operators.CompareString(strMsg, "", false) == 0)))
						{
							_IActiveLock activeLock = ActiveLock;
							ref string reference = ref strMsg;
							string text = "";
							string text2 = "";
							string text3 = "";
							string text4 = "";
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = "";
							string text10 = "";
							string text11 = "";
							activeLock.Acquire(ref reference, ref text, ref text2, ref text3, ref text4, ref text5, ref text6, ref text7, ref text8, ref text9, ref text10, ref text11);
							timerCount = 5000L;
						}
						goto end_IL_0001;
					case 249:
						num = -1;
						switch (num2)
						{
						case 2:
							Interaction.MsgBox((object)"License error. Quitting.", (MsgBoxStyle)16, (object)null);
							ProjectData.EndApp();
							goto end_IL_0001;
						}
						break;
					}
				}
			}
			catch (object obj) when (obj is Exception && num2 != 0 && num == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 249;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void Login_FormClosed(object sender, FormClosedEventArgs e)
	{
		Application.Exit();
	}

	private void Login_FormClosing(object sender, FormClosingEventArgs e)
	{
	}
}
