using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public sealed class SplashScreen1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblInfo")]
	private Label _lblInfo;

	[AccessedThroughProperty("txtProductName")]
	private Label _txtProductName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtProductVersion")]
	private Label _txtProductVersion;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual Label lblInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblInfo = value;
		}
	}

	internal virtual Label txtProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductName = value;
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

	internal virtual Label txtProductVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtProductVersion = value;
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

	[DebuggerNonUserCode]
	public SplashScreen1()
	{
		((Form)this).Load += SplashScreen1_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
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
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(SplashScreen1));
		lblInfo = new Label();
		txtProductName = new Label();
		Label3 = new Label();
		txtProductVersion = new Label();
		PictureBox1 = new PictureBox();
		Label1 = new Label();
		((ISupportInitialize)PictureBox1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)lblInfo).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)lblInfo).ForeColor = Color.Red;
		Label obj = lblInfo;
		Point location = new Point(12, 288);
		((Control)obj).Location = location;
		((Control)lblInfo).Name = "lblInfo";
		Label obj2 = lblInfo;
		Size size = new Size(203, 17);
		((Control)obj2).Size = size;
		((Control)lblInfo).TabIndex = 0;
		lblInfo.Text = "Label1";
		txtProductName.AutoSize = true;
		((Control)txtProductName).Font = new Font("Calibri", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)txtProductName).ForeColor = Color.FromArgb(255, 192, 128);
		Label obj3 = txtProductName;
		location = new Point(350, 198);
		((Control)obj3).Location = location;
		((Control)txtProductName).Name = "txtProductName";
		Label obj4 = txtProductName;
		size = new Size(45, 17);
		((Control)obj4).Size = size;
		((Control)txtProductName).TabIndex = 1;
		txtProductName.Text = "Label2";
		((Control)Label3).BackColor = Color.FromArgb(0, 0, 0, 0);
		((Control)Label3).Font = new Font("Century Gothic", 28f, (FontStyle)1, (GraphicsUnit)3, (byte)204);
		((Control)Label3).ForeColor = Color.FromArgb(0, 0, 192);
		Label label = Label3;
		location = new Point(-1, 189);
		((Control)label).Location = location;
		((Control)Label3).Name = "Label3";
		Label label2 = Label3;
		size = new Size(355, 65);
		((Control)label2).Size = size;
		((Control)Label3).TabIndex = 2;
		Label3.Text = "Baskara Astrology";
		Label3.TextAlign = (ContentAlignment)16;
		txtProductVersion.AutoSize = true;
		((Control)txtProductVersion).Font = new Font("Calibri", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)txtProductVersion).ForeColor = Color.FromArgb(255, 192, 128);
		Label obj5 = txtProductVersion;
		location = new Point(461, 198);
		((Control)obj5).Location = location;
		((Control)txtProductVersion).Name = "txtProductVersion";
		Label obj6 = txtProductVersion;
		size = new Size(21, 17);
		((Control)obj6).Size = size;
		((Control)txtProductVersion).TabIndex = 4;
		txtProductVersion.Text = "La";
		PictureBox1.Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
		PictureBox pictureBox = PictureBox1;
		location = new Point(0, -2);
		((Control)pictureBox).Location = location;
		((Control)PictureBox1).Name = "PictureBox1";
		PictureBox pictureBox2 = PictureBox1;
		size = new Size(495, 197);
		((Control)pictureBox2).Size = size;
		PictureBox1.SizeMode = (PictureBoxSizeMode)1;
		PictureBox1.TabIndex = 5;
		PictureBox1.TabStop = false;
		((Control)Label1).Font = new Font("Calibri", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Black;
		Label label3 = Label1;
		location = new Point(7, 244);
		((Control)label3).Location = location;
		((Control)Label1).Name = "Label1";
		Label label4 = Label1;
		size = new Size(475, 44);
		((Control)label4).Size = size;
		((Control)Label1).TabIndex = 6;
		Label1.Text = "Copy rights @ 2018 Baskara Astrology Reasarch Institute All right researved Baskara Astrology Research Institute";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.FromArgb(255, 255, 128);
		size = new Size(494, 310);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)PictureBox1);
		((Control)this).Controls.Add((Control)(object)txtProductVersion);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)txtProductName);
		((Control)this).Controls.Add((Control)(object)lblInfo);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "SplashScreen1";
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((ISupportInitialize)PictureBox1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void SplashScreen1_Load(object sender, EventArgs e)
	{
	}

	private void Login_formclosed(object sender, FormClosedEventArgs e)
	{
		Application.Exit();
	}
}
