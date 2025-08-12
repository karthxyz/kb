using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public sealed class AboutBox1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("TableLayoutPanel")]
	private TableLayoutPanel _TableLayoutPanel;

	[AccessedThroughProperty("LogoPictureBox")]
	private PictureBox _LogoPictureBox;

	[AccessedThroughProperty("LabelProductName")]
	private Label _LabelProductName;

	[AccessedThroughProperty("LabelVersion")]
	private Label _LabelVersion;

	[AccessedThroughProperty("LabelCompanyName")]
	private Label _LabelCompanyName;

	[AccessedThroughProperty("TextBoxDescription")]
	private TextBox _TextBoxDescription;

	[AccessedThroughProperty("OKButton")]
	private Button _OKButton;

	[AccessedThroughProperty("LabelCopyright")]
	private Label _LabelCopyright;

	private IContainer components;

	internal virtual TableLayoutPanel TableLayoutPanel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PaintEventHandler val = new PaintEventHandler(TableLayoutPanel_Paint);
			if (_TableLayoutPanel != null)
			{
				((Control)_TableLayoutPanel).Paint -= val;
			}
			_TableLayoutPanel = value;
			if (_TableLayoutPanel != null)
			{
				((Control)_TableLayoutPanel).Paint += val;
			}
		}
	}

	internal virtual PictureBox LogoPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LogoPictureBox = value;
		}
	}

	internal virtual Label LabelProductName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelProductName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelProductName = value;
		}
	}

	internal virtual Label LabelVersion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelVersion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelVersion = value;
		}
	}

	internal virtual Label LabelCompanyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelCompanyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelCompanyName = value;
		}
	}

	internal virtual TextBox TextBoxDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBoxDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = TextBoxDescription_TextChanged;
			if (_TextBoxDescription != null)
			{
				((Control)_TextBoxDescription).TextChanged -= eventHandler;
			}
			_TextBoxDescription = value;
			if (_TextBoxDescription != null)
			{
				((Control)_TextBoxDescription).TextChanged += eventHandler;
			}
		}
	}

	internal virtual Button OKButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _OKButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = OKButton_Click;
			if (_OKButton != null)
			{
				((Control)_OKButton).Click -= eventHandler;
			}
			_OKButton = value;
			if (_OKButton != null)
			{
				((Control)_OKButton).Click += eventHandler;
			}
		}
	}

	internal virtual Label LabelCopyright
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelCopyright;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelCopyright = value;
		}
	}

	[DebuggerNonUserCode]
	public AboutBox1()
	{
		((Form)this).Load += AboutBox1_Load;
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected O, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(AboutBox1));
		TableLayoutPanel = new TableLayoutPanel();
		LogoPictureBox = new PictureBox();
		LabelProductName = new Label();
		LabelVersion = new Label();
		LabelCopyright = new Label();
		LabelCompanyName = new Label();
		TextBoxDescription = new TextBox();
		OKButton = new Button();
		((Control)TableLayoutPanel).SuspendLayout();
		((ISupportInitialize)LogoPictureBox).BeginInit();
		((Control)this).SuspendLayout();
		TableLayoutPanel.ColumnCount = 2;
		TableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 33f));
		TableLayoutPanel.ColumnStyles.Add(new ColumnStyle((SizeType)2, 67f));
		TableLayoutPanel.Controls.Add((Control)(object)LogoPictureBox, 0, 0);
		TableLayoutPanel.Controls.Add((Control)(object)LabelProductName, 1, 0);
		TableLayoutPanel.Controls.Add((Control)(object)LabelVersion, 1, 1);
		TableLayoutPanel.Controls.Add((Control)(object)LabelCopyright, 1, 2);
		TableLayoutPanel.Controls.Add((Control)(object)LabelCompanyName, 1, 3);
		TableLayoutPanel.Controls.Add((Control)(object)TextBoxDescription, 1, 4);
		TableLayoutPanel.Controls.Add((Control)(object)OKButton, 1, 5);
		((Control)TableLayoutPanel).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel = TableLayoutPanel;
		Point location = new Point(9, 9);
		((Control)tableLayoutPanel).Location = location;
		((Control)TableLayoutPanel).Name = "TableLayoutPanel";
		TableLayoutPanel.RowCount = 6;
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10f));
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10f));
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10f));
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10f));
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel.RowStyles.Add(new RowStyle((SizeType)2, 10f));
		TableLayoutPanel tableLayoutPanel2 = TableLayoutPanel;
		Size size = new Size(595, 323);
		((Control)tableLayoutPanel2).Size = size;
		((Control)TableLayoutPanel).TabIndex = 0;
		((Control)LogoPictureBox).Dock = (DockStyle)5;
		LogoPictureBox.Image = (Image)componentResourceManager.GetObject("LogoPictureBox.Image");
		PictureBox logoPictureBox = LogoPictureBox;
		location = new Point(3, 3);
		((Control)logoPictureBox).Location = location;
		((Control)LogoPictureBox).Name = "LogoPictureBox";
		TableLayoutPanel.SetRowSpan((Control)(object)LogoPictureBox, 6);
		PictureBox logoPictureBox2 = LogoPictureBox;
		size = new Size(190, 317);
		((Control)logoPictureBox2).Size = size;
		LogoPictureBox.SizeMode = (PictureBoxSizeMode)1;
		LogoPictureBox.TabIndex = 0;
		LogoPictureBox.TabStop = false;
		((Control)LabelProductName).Dock = (DockStyle)5;
		Label labelProductName = LabelProductName;
		location = new Point(202, 0);
		((Control)labelProductName).Location = location;
		Label labelProductName2 = LabelProductName;
		Padding val = default(Padding);
		((Padding)(ref val))._002Ector(6, 0, 3, 0);
		((Control)labelProductName2).Margin = val;
		Label labelProductName3 = LabelProductName;
		size = new Size(0, 17);
		((Control)labelProductName3).MaximumSize = size;
		((Control)LabelProductName).Name = "LabelProductName";
		Label labelProductName4 = LabelProductName;
		size = new Size(390, 17);
		((Control)labelProductName4).Size = size;
		((Control)LabelProductName).TabIndex = 0;
		LabelProductName.Text = "Baskara Astrology Software";
		LabelProductName.TextAlign = (ContentAlignment)16;
		((Control)LabelVersion).Dock = (DockStyle)5;
		Label labelVersion = LabelVersion;
		location = new Point(202, 32);
		((Control)labelVersion).Location = location;
		Label labelVersion2 = LabelVersion;
		((Padding)(ref val))._002Ector(6, 0, 3, 0);
		((Control)labelVersion2).Margin = val;
		Label labelVersion3 = LabelVersion;
		size = new Size(0, 17);
		((Control)labelVersion3).MaximumSize = size;
		((Control)LabelVersion).Name = "LabelVersion";
		Label labelVersion4 = LabelVersion;
		size = new Size(390, 17);
		((Control)labelVersion4).Size = size;
		((Control)LabelVersion).TabIndex = 0;
		LabelVersion.Text = "Version 1.5";
		LabelVersion.TextAlign = (ContentAlignment)16;
		((Control)LabelCopyright).Dock = (DockStyle)5;
		Label labelCopyright = LabelCopyright;
		location = new Point(202, 64);
		((Control)labelCopyright).Location = location;
		Label labelCopyright2 = LabelCopyright;
		((Padding)(ref val))._002Ector(6, 0, 3, 0);
		((Control)labelCopyright2).Margin = val;
		Label labelCopyright3 = LabelCopyright;
		size = new Size(0, 17);
		((Control)labelCopyright3).MaximumSize = size;
		((Control)LabelCopyright).Name = "LabelCopyright";
		Label labelCopyright4 = LabelCopyright;
		size = new Size(390, 17);
		((Control)labelCopyright4).Size = size;
		((Control)LabelCopyright).TabIndex = 0;
		LabelCopyright.Text = "© 2018 Baskara Astrology Research Institute , Chennai ";
		LabelCopyright.TextAlign = (ContentAlignment)16;
		((Control)LabelCompanyName).Dock = (DockStyle)5;
		Label labelCompanyName = LabelCompanyName;
		location = new Point(202, 96);
		((Control)labelCompanyName).Location = location;
		Label labelCompanyName2 = LabelCompanyName;
		((Padding)(ref val))._002Ector(6, 0, 3, 0);
		((Control)labelCompanyName2).Margin = val;
		Label labelCompanyName3 = LabelCompanyName;
		size = new Size(0, 17);
		((Control)labelCompanyName3).MaximumSize = size;
		((Control)LabelCompanyName).Name = "LabelCompanyName";
		Label labelCompanyName4 = LabelCompanyName;
		size = new Size(390, 17);
		((Control)labelCompanyName4).Size = size;
		((Control)LabelCompanyName).TabIndex = 0;
		LabelCompanyName.Text = "All Right Reserved";
		LabelCompanyName.TextAlign = (ContentAlignment)16;
		((Control)TextBoxDescription).Dock = (DockStyle)5;
		TextBox textBoxDescription = TextBoxDescription;
		location = new Point(202, 131);
		((Control)textBoxDescription).Location = location;
		TextBox textBoxDescription2 = TextBoxDescription;
		((Padding)(ref val))._002Ector(6, 3, 3, 3);
		((Control)textBoxDescription2).Margin = val;
		TextBoxDescription.Multiline = true;
		((Control)TextBoxDescription).Name = "TextBoxDescription";
		((TextBoxBase)TextBoxDescription).ReadOnly = true;
		TextBoxDescription.ScrollBars = (ScrollBars)3;
		TextBox textBoxDescription3 = TextBoxDescription;
		size = new Size(390, 155);
		((Control)textBoxDescription3).Size = size;
		((Control)TextBoxDescription).TabIndex = 0;
		((Control)TextBoxDescription).TabStop = false;
		TextBoxDescription.Text = componentResourceManager.GetString("TextBoxDescription.Text");
		((Control)OKButton).Anchor = (AnchorStyles)10;
		OKButton.DialogResult = (DialogResult)2;
		Button oKButton = OKButton;
		location = new Point(517, 297);
		((Control)oKButton).Location = location;
		((Control)OKButton).Name = "OKButton";
		Button oKButton2 = OKButton;
		size = new Size(75, 23);
		((Control)oKButton2).Size = size;
		((Control)OKButton).TabIndex = 0;
		((ButtonBase)OKButton).Text = "&OK";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).CancelButton = (IButtonControl)(object)OKButton;
		size = new Size(613, 341);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TableLayoutPanel);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "AboutBox1";
		((Padding)(ref val))._002Ector(9);
		((Control)this).Padding = val;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "About";
		((Control)TableLayoutPanel).ResumeLayout(false);
		((Control)TableLayoutPanel).PerformLayout();
		((ISupportInitialize)LogoPictureBox).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void AboutBox1_Load(object sender, EventArgs e)
	{
		string arg = ((Operators.CompareString(((ApplicationBase)MyProject.Application).Info.Title, "", false) == 0) ? Path.GetFileNameWithoutExtension(((ApplicationBase)MyProject.Application).Info.AssemblyName) : "");
		((Form)this).Text = $"About {arg}";
		LabelProductName.Text = "Baskara Astrology Software";
		LabelVersion.Text = "Version 1.5";
		LabelCopyright.Text = "© 2018 Baskara Astrology Research Institute , Chennai ";
		LabelCompanyName.Text = "All Right Reserved";
		TextBoxDescription.Text = "Warning : \r\nThis computer program is protected by copyright law and international treaties.\r\nUnauthorized reproduction or distribution of this program, or any portion of it,\r\nmay result inseverecivil and criminal penalties, and will be prosecuted to the\r\nmaximum extent possible under the law";
	}

	private void OKButton_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void TextBoxDescription_TextChanged(object sender, EventArgs e)
	{
	}

	private void TableLayoutPanel_Paint(object sender, PaintEventArgs e)
	{
	}
}
