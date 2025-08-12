using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmLogin : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("OK")]
	private Button _OK;

	[AccessedThroughProperty("PasswordTextBox")]
	private TextBox _PasswordTextBox;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblMsg")]
	private Label _lblMsg;

	[AccessedThroughProperty("lblLincenceID")]
	private Label _lblLincenceID;

	[AccessedThroughProperty("lblIndicater")]
	private Label _lblIndicater;

	[AccessedThroughProperty("TxtLicence1")]
	private TextBox _TxtLicence1;

	[AccessedThroughProperty("BtnRegister")]
	private Button _BtnRegister;

	[AccessedThroughProperty("BtnCopy")]
	private Button _BtnCopy;

	[AccessedThroughProperty("BtnPaste")]
	private Button _BtnPaste;

	[AccessedThroughProperty("PnlRegister")]
	private Panel _PnlRegister;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TxtLicence6")]
	private TextBox _TxtLicence6;

	[AccessedThroughProperty("TxtLicence5")]
	private TextBox _TxtLicence5;

	[AccessedThroughProperty("TxtLicence4")]
	private TextBox _TxtLicence4;

	[AccessedThroughProperty("TxtLicence3")]
	private TextBox _TxtLicence3;

	[AccessedThroughProperty("TxtLicence2")]
	private TextBox _TxtLicence2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	private bool isLicenceOK;

	private byte[] TheKey;

	private byte[] Vector;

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
			EventHandler eventHandler = btnExit_Click;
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
			EventHandler eventHandler = OK_Click;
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
			_PasswordTextBox = value;
		}
	}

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

	internal virtual Label lblMsg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMsg = value;
		}
	}

	internal virtual Label lblLincenceID
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLincenceID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLincenceID = value;
		}
	}

	internal virtual Label lblIndicater
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblIndicater;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblIndicater = value;
		}
	}

	internal virtual TextBox TxtLicence1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence1 = value;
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
			EventHandler eventHandler = BtnRegister_Click;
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

	internal virtual Button BtnCopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnCopy_Click;
			if (_BtnCopy != null)
			{
				((Control)_BtnCopy).Click -= eventHandler;
			}
			_BtnCopy = value;
			if (_BtnCopy != null)
			{
				((Control)_BtnCopy).Click += eventHandler;
			}
		}
	}

	internal virtual Button BtnPaste
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnPaste;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnPaste_Click;
			if (_BtnPaste != null)
			{
				((Control)_BtnPaste).Click -= eventHandler;
			}
			_BtnPaste = value;
			if (_BtnPaste != null)
			{
				((Control)_BtnPaste).Click += eventHandler;
			}
		}
	}

	internal virtual Panel PnlRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _PnlRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PnlRegister = value;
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

	internal virtual TextBox TxtLicence6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence6 = value;
		}
	}

	internal virtual TextBox TxtLicence5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence5 = value;
		}
	}

	internal virtual TextBox TxtLicence4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence4 = value;
		}
	}

	internal virtual TextBox TxtLicence3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence3 = value;
		}
	}

	internal virtual TextBox TxtLicence2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLicence2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLicence2 = value;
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

	public frmLogin()
	{
		((Form)this).Load += frmLogin_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		isLicenceOK = false;
		TheKey = new byte[8] { 31, 39, 179, 36, 80, 6, 122, 136 };
		Vector = new byte[8] { 241, 94, 51, 48, 47, 154, 153, 129 };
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected O, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected O, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected O, but got Unknown
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Expected O, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Expected O, but got Unknown
		//IL_0759: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Expected O, but got Unknown
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Expected O, but got Unknown
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_089e: Expected O, but got Unknown
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Expected O, but got Unknown
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Expected O, but got Unknown
		//IL_0bbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Expected O, but got Unknown
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c48: Expected O, but got Unknown
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc7: Expected O, but got Unknown
		//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d43: Expected O, but got Unknown
		//IL_0dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmLogin));
		PictureBox1 = new PictureBox();
		btnExit = new Button();
		OK = new Button();
		PasswordTextBox = new TextBox();
		TextBox1 = new TextBox();
		Label3 = new Label();
		Label2 = new Label();
		lblMsg = new Label();
		lblLincenceID = new Label();
		lblIndicater = new Label();
		TxtLicence1 = new TextBox();
		BtnRegister = new Button();
		BtnCopy = new Button();
		BtnPaste = new Button();
		PnlRegister = new Panel();
		Label4 = new Label();
		TxtLicence6 = new TextBox();
		TxtLicence5 = new TextBox();
		TxtLicence4 = new TextBox();
		TxtLicence3 = new TextBox();
		TxtLicence2 = new TextBox();
		Label1 = new Label();
		((ISupportInitialize)PictureBox1).BeginInit();
		((Control)PnlRegister).SuspendLayout();
		((Control)this).SuspendLayout();
		PictureBox1.Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
		PictureBox1.InitialImage = (Image)componentResourceManager.GetObject("PictureBox1.InitialImage");
		PictureBox pictureBox = PictureBox1;
		Point location = new Point(155, 35);
		((Control)pictureBox).Location = location;
		((Control)PictureBox1).Name = "PictureBox1";
		PictureBox pictureBox2 = PictureBox1;
		Size size = new Size(100, 101);
		((Control)pictureBox2).Size = size;
		PictureBox1.TabIndex = 18;
		PictureBox1.TabStop = false;
		((ButtonBase)btnExit).Image = (Image)componentResourceManager.GetObject("btnExit.Image");
		((ButtonBase)btnExit).ImageAlign = (ContentAlignment)16;
		Button obj = btnExit;
		location = new Point(219, 251);
		((Control)obj).Location = location;
		((Control)btnExit).Name = "btnExit";
		Button obj2 = btnExit;
		size = new Size(87, 27);
		((Control)obj2).Size = size;
		((Control)btnExit).TabIndex = 17;
		((ButtonBase)btnExit).Text = "Exit";
		((ButtonBase)btnExit).UseVisualStyleBackColor = true;
		((ButtonBase)OK).Image = (Image)componentResourceManager.GetObject("OK.Image");
		((ButtonBase)OK).ImageAlign = (ContentAlignment)16;
		Button oK = OK;
		location = new Point(99, 251);
		((Control)oK).Location = location;
		((Control)OK).Name = "OK";
		Button oK2 = OK;
		size = new Size(87, 27);
		((Control)oK2).Size = size;
		((Control)OK).TabIndex = 16;
		((ButtonBase)OK).Text = "Login";
		((ButtonBase)OK).UseVisualStyleBackColor = true;
		TextBox passwordTextBox = PasswordTextBox;
		location = new Point(99, 206);
		((Control)passwordTextBox).Location = location;
		((Control)PasswordTextBox).Name = "PasswordTextBox";
		PasswordTextBox.PasswordChar = '*';
		TextBox passwordTextBox2 = PasswordTextBox;
		size = new Size(208, 20);
		((Control)passwordTextBox2).Size = size;
		((Control)PasswordTextBox).TabIndex = 15;
		PasswordTextBox.Text = "6149";
		TextBox textBox = TextBox1;
		location = new Point(99, 161);
		((Control)textBox).Location = location;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox2 = TextBox1;
		size = new Size(208, 20);
		((Control)textBox2).Size = size;
		((Control)TextBox1).TabIndex = 12;
		TextBox1.Text = "Baskara";
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label3;
		location = new Point(96, 186);
		((Control)label).Location = location;
		((Control)Label3).Name = "Label3";
		Label label2 = Label3;
		size = new Size(65, 17);
		((Control)label2).Size = size;
		((Control)Label3).TabIndex = 14;
		Label3.Text = "Password";
		Label2.AutoSize = true;
		((Control)Label2).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label3 = Label2;
		location = new Point(96, 141);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(42, 17);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 13;
		Label2.Text = "Name";
		lblMsg.AutoSize = true;
		((Control)lblMsg).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)lblMsg).ForeColor = Color.Blue;
		Label obj3 = lblMsg;
		location = new Point(35, 9);
		((Control)obj3).Location = location;
		((Control)lblMsg).Name = "lblMsg";
		Label obj4 = lblMsg;
		size = new Size(71, 13);
		((Control)obj4).Size = size;
		((Control)lblMsg).TabIndex = 19;
		lblMsg.Text = "Not Licenced";
		((Control)lblLincenceID).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)lblLincenceID).ForeColor = Color.Blue;
		Label obj5 = lblLincenceID;
		location = new Point(14, 31);
		((Control)obj5).Location = location;
		((Control)lblLincenceID).Name = "lblLincenceID";
		Label obj6 = lblLincenceID;
		size = new Size(324, 45);
		((Control)obj6).Size = size;
		((Control)lblLincenceID).TabIndex = 20;
		lblLincenceID.Text = "Licence ID:";
		((Control)lblIndicater).BackColor = Color.Red;
		((Control)lblIndicater).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)lblIndicater).ForeColor = Color.Blue;
		Label obj7 = lblIndicater;
		location = new Point(16, 9);
		((Control)obj7).Location = location;
		((Control)lblIndicater).Name = "lblIndicater";
		Label obj8 = lblIndicater;
		size = new Size(13, 13);
		((Control)obj8).Size = size;
		((Control)lblIndicater).TabIndex = 21;
		((Control)TxtLicence1).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence = TxtLicence1;
		location = new Point(4, 100);
		((Control)txtLicence).Location = location;
		TxtLicence1.Multiline = true;
		((Control)TxtLicence1).Name = "TxtLicence1";
		TextBox txtLicence2 = TxtLicence1;
		size = new Size(57, 24);
		((Control)txtLicence2).Size = size;
		((Control)TxtLicence1).TabIndex = 22;
		((ButtonBase)BtnRegister).Image = (Image)componentResourceManager.GetObject("BtnRegister.Image");
		((ButtonBase)BtnRegister).ImageAlign = (ContentAlignment)16;
		Button btnRegister = BtnRegister;
		location = new Point(257, 163);
		((Control)btnRegister).Location = location;
		((Control)BtnRegister).Name = "BtnRegister";
		Button btnRegister2 = BtnRegister;
		size = new Size(87, 30);
		((Control)btnRegister2).Size = size;
		((Control)BtnRegister).TabIndex = 23;
		((ButtonBase)BtnRegister).Text = "Register";
		((ButtonBase)BtnRegister).UseVisualStyleBackColor = true;
		((ButtonBase)BtnCopy).Image = (Image)componentResourceManager.GetObject("BtnCopy.Image");
		((ButtonBase)BtnCopy).ImageAlign = (ContentAlignment)16;
		Button btnCopy = BtnCopy;
		location = new Point(15, 163);
		((Control)btnCopy).Location = location;
		((Control)BtnCopy).Name = "BtnCopy";
		Button btnCopy2 = BtnCopy;
		size = new Size(87, 30);
		((Control)btnCopy2).Size = size;
		((Control)BtnCopy).TabIndex = 24;
		((ButtonBase)BtnCopy).Text = "Copy";
		((ButtonBase)BtnCopy).UseVisualStyleBackColor = true;
		((ButtonBase)BtnPaste).Image = (Image)componentResourceManager.GetObject("BtnPaste.Image");
		((ButtonBase)BtnPaste).ImageAlign = (ContentAlignment)16;
		Button btnPaste = BtnPaste;
		location = new Point(135, 163);
		((Control)btnPaste).Location = location;
		((Control)BtnPaste).Name = "BtnPaste";
		Button btnPaste2 = BtnPaste;
		size = new Size(87, 30);
		((Control)btnPaste2).Size = size;
		((Control)BtnPaste).TabIndex = 25;
		((ButtonBase)BtnPaste).Text = "Paste";
		((ButtonBase)BtnPaste).UseVisualStyleBackColor = true;
		((Control)PnlRegister).Controls.Add((Control)(object)Label4);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence6);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence5);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence4);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence3);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence2);
		((Control)PnlRegister).Controls.Add((Control)(object)Label1);
		((Control)PnlRegister).Controls.Add((Control)(object)lblLincenceID);
		((Control)PnlRegister).Controls.Add((Control)(object)BtnRegister);
		((Control)PnlRegister).Controls.Add((Control)(object)BtnPaste);
		((Control)PnlRegister).Controls.Add((Control)(object)TxtLicence1);
		((Control)PnlRegister).Controls.Add((Control)(object)BtnCopy);
		Panel pnlRegister = PnlRegister;
		location = new Point(13, 145);
		((Control)pnlRegister).Location = location;
		((Control)PnlRegister).Name = "PnlRegister";
		Panel pnlRegister2 = PnlRegister;
		size = new Size(365, 219);
		((Control)pnlRegister2).Size = size;
		((Control)PnlRegister).TabIndex = 26;
		Label4.AutoSize = true;
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label4).ForeColor = Color.Black;
		Label label5 = Label4;
		location = new Point(5, 80);
		((Control)label5).Location = location;
		((Control)Label4).Name = "Label4";
		Label label6 = Label4;
		size = new Size(111, 13);
		((Control)label6).Size = size;
		((Control)Label4).TabIndex = 33;
		Label4.Text = "Enter Licence Key";
		((Control)TxtLicence6).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence3 = TxtLicence6;
		location = new Point(299, 100);
		((Control)txtLicence3).Location = location;
		TxtLicence6.Multiline = true;
		((Control)TxtLicence6).Name = "TxtLicence6";
		TextBox txtLicence4 = TxtLicence6;
		size = new Size(57, 24);
		((Control)txtLicence4).Size = size;
		((Control)TxtLicence6).TabIndex = 32;
		((Control)TxtLicence5).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence5 = TxtLicence5;
		location = new Point(240, 100);
		((Control)txtLicence5).Location = location;
		TxtLicence5.Multiline = true;
		((Control)TxtLicence5).Name = "TxtLicence5";
		TextBox txtLicence6 = TxtLicence5;
		size = new Size(57, 24);
		((Control)txtLicence6).Size = size;
		((Control)TxtLicence5).TabIndex = 31;
		((Control)TxtLicence4).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence7 = TxtLicence4;
		location = new Point(181, 100);
		((Control)txtLicence7).Location = location;
		TxtLicence4.Multiline = true;
		((Control)TxtLicence4).Name = "TxtLicence4";
		TextBox txtLicence8 = TxtLicence4;
		size = new Size(57, 24);
		((Control)txtLicence8).Size = size;
		((Control)TxtLicence4).TabIndex = 30;
		((Control)TxtLicence3).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence9 = TxtLicence3;
		location = new Point(122, 100);
		((Control)txtLicence9).Location = location;
		TxtLicence3.Multiline = true;
		((Control)TxtLicence3).Name = "TxtLicence3";
		TextBox txtLicence10 = TxtLicence3;
		size = new Size(57, 24);
		((Control)txtLicence10).Size = size;
		((Control)TxtLicence3).TabIndex = 29;
		((Control)TxtLicence2).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		TextBox txtLicence11 = TxtLicence2;
		location = new Point(63, 100);
		((Control)txtLicence11).Location = location;
		TxtLicence2.Multiline = true;
		((Control)TxtLicence2).Name = "TxtLicence2";
		TextBox txtLicence12 = TxtLicence2;
		size = new Size(57, 24);
		((Control)txtLicence12).Size = size;
		((Control)TxtLicence2).TabIndex = 28;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Black;
		Label label7 = Label1;
		location = new Point(5, 7);
		((Control)label7).Location = location;
		((Control)Label1).Name = "Label1";
		Label label8 = Label1;
		size = new Size(110, 13);
		((Control)label8).Size = size;
		((Control)Label1).TabIndex = 27;
		Label1.Text = "Registration Menu";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.FromArgb(224, 224, 224);
		size = new Size(390, 376);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)PnlRegister);
		((Control)this).Controls.Add((Control)(object)lblIndicater);
		((Control)this).Controls.Add((Control)(object)lblMsg);
		((Control)this).Controls.Add((Control)(object)PictureBox1);
		((Control)this).Controls.Add((Control)(object)btnExit);
		((Control)this).Controls.Add((Control)(object)OK);
		((Control)this).Controls.Add((Control)(object)PasswordTextBox);
		((Control)this).Controls.Add((Control)(object)TextBox1);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Name = "frmLogin";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskara Astrology";
		((ISupportInitialize)PictureBox1).EndInit();
		((Control)PnlRegister).ResumeLayout(false);
		((Control)PnlRegister).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void OK_Click(object sender, EventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (Operators.CompareString(PasswordTextBox.Text, Conversions.ToString(6149), false) == 0)
		{
			FrmMain frmMain = new FrmMain();
			modGlobal.levelreg = "Full Version";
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

	private void frmLogin_Load(object sender, EventArgs e)
	{
		((Control)PnlRegister).Visible = false;
		string licenceReceived = ReadFile();
		isLicenced(licenceReceived);
		lblLincenceID.Text = LicenceProcess();
	}

	private string LicenceProcess()
	{
		clsComputerInfo clsComputerInfo2 = new clsComputerInfo();
		string text = "66";
		string processorId = clsComputerInfo2.GetProcessorId();
		string volumeSerial = clsComputerInfo2.GetVolumeSerial();
		string motherBoardID = clsComputerInfo2.GetMotherBoardID();
		string text2 = Conversions.ToString(getMacAddress());
		string message = text + processorId + volumeSerial + motherBoardID + text2;
		string text3 = Encrypt(message);
		string text4 = Decrypt(text3);
		return text3;
	}

	public object getMacAddress()
	{
		return "Baskara System Cuspal Interlink Theory";
	}

	private string LicenceProcess_suffix()
	{
		clsComputerInfo clsComputerInfo2 = new clsComputerInfo();
		string text = "66";
		string text2 = "Baskara Astrology";
		string processorId = clsComputerInfo2.GetProcessorId();
		string volumeSerial = clsComputerInfo2.GetVolumeSerial();
		string motherBoardID = clsComputerInfo2.GetMotherBoardID();
		string text3 = Conversions.ToString(getMacAddress());
		string message = text + processorId + volumeSerial + motherBoardID + text3 + text2;
		string text4 = Encrypt(message);
		return Conversions.ToString(Strings.UCase(text4[25])) + Conversions.ToString(Strings.UCase(text4[10])) + Conversions.ToString(Strings.UCase(text4[20])) + Conversions.ToString(Strings.UCase(text4[30])) + "-" + Conversions.ToString(Strings.UCase(text4[15])) + Conversions.ToString(Strings.UCase(text4[20])) + Conversions.ToString(Strings.UCase(text4[10])) + Conversions.ToString(Strings.UCase(text4[20])) + "-" + Conversions.ToString(Strings.UCase(text4[2])) + Conversions.ToString(Strings.UCase(text4[6])) + Conversions.ToString(Strings.UCase(text4[10])) + Conversions.ToString(Strings.UCase(text4[8])) + "-" + Conversions.ToString(Strings.UCase(text4[52])) + Conversions.ToString(Strings.UCase(text4[66])) + Conversions.ToString(Strings.UCase(text4[33])) + Conversions.ToString(Strings.UCase(text4[28])) + "-" + Conversions.ToString(Strings.UCase(text4[44])) + Conversions.ToString(Strings.UCase(text4[67])) + Conversions.ToString(Strings.UCase(text4[55])) + Conversions.ToString(Strings.UCase(text4[18])) + "-" + Conversions.ToString(Strings.UCase(text4[25])) + Conversions.ToString(Strings.UCase(text4[33])) + Conversions.ToString(Strings.UCase(text4[66])) + Conversions.ToString(Strings.UCase(text4[28]));
	}

	private string LicenceDec(string Encrypted)
	{
		return Decrypt(Encrypted);
	}

	private void isLicenced(string LicenceReceived)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (string.IsNullOrEmpty(LicenceReceived))
		{
			LicenceReceived = "Error";
		}
		else
		{
			text = LicenceReceived;
		}
		string text2 = LicenceProcess_suffix();
		if (Operators.CompareString(text2, text, false) == 0)
		{
			isLicenceOK = true;
		}
		else
		{
			Interaction.MsgBox((object)"Licence Error!!! , Enter Correct Details", (MsgBoxStyle)0, (object)null);
			isLicenceOK = false;
		}
		EnableCOntrols();
	}

	private void BtnRegister_Click(object sender, EventArgs e)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		string text = TxtLicence1.Text + "-" + TxtLicence2.Text + "-" + TxtLicence3.Text + "-" + TxtLicence4.Text + "-" + TxtLicence5.Text + "-" + TxtLicence6.Text;
		isLicenced(text);
		if (isLicenceOK)
		{
			WriteFile(text);
			Interaction.MsgBox((object)"Licence Valid &n Saved ", (MsgBoxStyle)64, (object)"Message");
		}
		EnableCOntrols();
	}

	private void EnableCOntrols()
	{
		if (isLicenceOK)
		{
			((Control)OK).Enabled = true;
			((Control)PnlRegister).Visible = false;
			((Control)lblIndicater).BackColor = Color.Green;
			lblMsg.Text = "Licenced Product";
			((Control)lblMsg).ForeColor = Color.Blue;
		}
		else
		{
			((Control)OK).Enabled = false;
			((Control)PnlRegister).Visible = true;
			((Control)lblIndicater).BackColor = Color.Red;
			lblMsg.Text = "Licence ERROR !!!!";
			((Control)lblMsg).ForeColor = Color.Red;
		}
	}

	private string ReadFile()
	{
		return MySettingsProperty.Settings.MyLic;
	}

	public void WriteFile(string message)
	{
		MySettingsProperty.Settings.MyLic = message;
		((ApplicationSettingsBase)MySettingsProperty.Settings).Save();
	}

	private void BtnCopy_Click(object sender, EventArgs e)
	{
		Clipboard.SetText(lblLincenceID.Text);
	}

	private void BtnPaste_Click(object sender, EventArgs e)
	{
		string text = Clipboard.GetText();
		string[] array = text.Split(new char[1] { '-' });
		TxtLicence1.Text = array[0];
		TxtLicence2.Text = array[1];
		TxtLicence3.Text = array[2];
		TxtLicence4.Text = array[3];
		TxtLicence5.Text = array[4];
		TxtLicence6.Text = array[5];
	}

	public string Encrypt(string message)
	{
		DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
		MemoryStream memoryStream = new MemoryStream();
		byte[] bytes = Encoding.ASCII.GetBytes(message);
		byte[] inArray;
		string result;
		try
		{
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateEncryptor(TheKey, Vector), CryptoStreamMode.Write);
			cryptoStream.Write(bytes, 0, bytes.Length);
			cryptoStream.FlushFinalBlock();
			inArray = memoryStream.ToArray();
			memoryStream.Close();
			cryptoStream.Close();
		}
		catch (CryptographicException ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			CryptographicException ex2 = ex;
			result = "";
			ProjectData.ClearProjectError();
			goto IL_008b;
		}
		result = Convert.ToBase64String(inArray);
		goto IL_008b;
		IL_008b:
		return result;
	}

	public string Decrypt(string message)
	{
		DESCryptoServiceProvider dESCryptoServiceProvider = new DESCryptoServiceProvider();
		MemoryStream memoryStream = new MemoryStream();
		byte[] array;
		string result;
		try
		{
			array = Convert.FromBase64String(message);
		}
		catch (FormatException ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			FormatException ex2 = ex;
			result = "";
			ProjectData.ClearProjectError();
			goto IL_00ac;
		}
		byte[] bytes;
		try
		{
			CryptoStream cryptoStream = new CryptoStream(memoryStream, dESCryptoServiceProvider.CreateDecryptor(TheKey, Vector), CryptoStreamMode.Write);
			cryptoStream.Write(array, 0, array.Length);
			cryptoStream.FlushFinalBlock();
			bytes = memoryStream.ToArray();
			memoryStream.Close();
			cryptoStream.Close();
		}
		catch (CryptographicException ex3)
		{
			ProjectData.SetProjectError((Exception)ex3);
			CryptographicException ex4 = ex3;
			result = "";
			ProjectData.ClearProjectError();
			goto IL_00ac;
		}
		result = Encoding.ASCII.GetString(bytes);
		goto IL_00ac;
		IL_00ac:
		return result;
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Application.Exit();
	}
}
