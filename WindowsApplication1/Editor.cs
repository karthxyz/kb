using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;
using WindowsApplication1.My.Resources;

namespace WindowsApplication1;

[DesignerGenerated]
public class Editor : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("MenuStrip1")]
	private MenuStrip _MenuStrip1;

	[AccessedThroughProperty("SaveToolStripMenuItem")]
	private ToolStripMenuItem _SaveToolStripMenuItem;

	[AccessedThroughProperty("RefreshToolStripMenuItem")]
	private ToolStripMenuItem _RefreshToolStripMenuItem;

	[AccessedThroughProperty("RichTextBox1")]
	private RichTextBox _RichTextBox1;

	private SQLiteDataAdapter dataAdapter;

	internal virtual MenuStrip MenuStrip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MenuStrip1 = value;
		}
	}

	internal virtual ToolStripMenuItem SaveToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaveToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = SaveToolStripMenuItem_Click;
			if (_SaveToolStripMenuItem != null)
			{
				((ToolStripItem)_SaveToolStripMenuItem).Click -= eventHandler;
			}
			_SaveToolStripMenuItem = value;
			if (_SaveToolStripMenuItem != null)
			{
				((ToolStripItem)_SaveToolStripMenuItem).Click += eventHandler;
			}
		}
	}

	internal virtual ToolStripMenuItem RefreshToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _RefreshToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RefreshToolStripMenuItem_Click;
			if (_RefreshToolStripMenuItem != null)
			{
				((ToolStripItem)_RefreshToolStripMenuItem).Click -= eventHandler;
			}
			_RefreshToolStripMenuItem = value;
			if (_RefreshToolStripMenuItem != null)
			{
				((ToolStripItem)_RefreshToolStripMenuItem).Click += eventHandler;
			}
		}
	}

	internal virtual RichTextBox RichTextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RichTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RichTextBox1 = value;
		}
	}

	public Editor()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		((Form)this).Load += Editor_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		dataAdapter = new SQLiteDataAdapter();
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
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Editor));
		MenuStrip1 = new MenuStrip();
		SaveToolStripMenuItem = new ToolStripMenuItem();
		RefreshToolStripMenuItem = new ToolStripMenuItem();
		RichTextBox1 = new RichTextBox();
		((Control)MenuStrip1).SuspendLayout();
		((Control)this).SuspendLayout();
		((ToolStrip)MenuStrip1).Items.AddRange((ToolStripItem[])(object)new ToolStripItem[2]
		{
			(ToolStripItem)SaveToolStripMenuItem,
			(ToolStripItem)RefreshToolStripMenuItem
		});
		MenuStrip menuStrip = MenuStrip1;
		Point location = new Point(0, 0);
		((Control)menuStrip).Location = location;
		((Control)MenuStrip1).Name = "MenuStrip1";
		MenuStrip menuStrip2 = MenuStrip1;
		Size size = new Size(490, 24);
		((Control)menuStrip2).Size = size;
		((Control)MenuStrip1).TabIndex = 0;
		((Control)MenuStrip1).Text = "MenuStrip1";
		((ToolStripItem)SaveToolStripMenuItem).Image = (Image)componentResourceManager.GetObject("SaveToolStripMenuItem.Image");
		((ToolStripItem)SaveToolStripMenuItem).Name = "SaveToolStripMenuItem";
		ToolStripMenuItem saveToolStripMenuItem = SaveToolStripMenuItem;
		size = new Size(59, 20);
		((ToolStripItem)saveToolStripMenuItem).Size = size;
		((ToolStripItem)SaveToolStripMenuItem).Text = "Save";
		((ToolStripItem)RefreshToolStripMenuItem).Image = (Image)componentResourceManager.GetObject("RefreshToolStripMenuItem.Image");
		((ToolStripItem)RefreshToolStripMenuItem).Name = "RefreshToolStripMenuItem";
		ToolStripMenuItem refreshToolStripMenuItem = RefreshToolStripMenuItem;
		size = new Size(74, 20);
		((ToolStripItem)refreshToolStripMenuItem).Size = size;
		((ToolStripItem)RefreshToolStripMenuItem).Text = "Refresh";
		((Control)RichTextBox1).Dock = (DockStyle)5;
		RichTextBox1.Font = new Font("Courier New", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		RichTextBox richTextBox = RichTextBox1;
		location = new Point(0, 24);
		((Control)richTextBox).Location = location;
		((Control)RichTextBox1).Name = "RichTextBox1";
		RichTextBox richTextBox2 = RichTextBox1;
		size = new Size(490, 408);
		((Control)richTextBox2).Size = size;
		((Control)RichTextBox1).TabIndex = 1;
		RichTextBox1.Text = Resource_en_EN.fsize;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(490, 432);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)RichTextBox1);
		((Control)this).Controls.Add((Control)(object)MenuStrip1);
		((Form)this).MainMenuStrip = MenuStrip1;
		((Control)this).Name = "Editor";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskra Comments Editor";
		((Control)MenuStrip1).ResumeLayout(false);
		((Control)MenuStrip1).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void ItalicToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (RichTextBox1.SelectionFont.Italic)
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style & -3));
		}
		else
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style | 2));
		}
	}

	private void UnderLineToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (RichTextBox1.SelectionFont.Underline)
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style & -5));
		}
		else
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style | 4));
		}
	}

	private void BoldToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (RichTextBox1.SelectionFont.Bold)
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style & -2));
		}
		else
		{
			RichTextBox1.SelectionFont = new Font(RichTextBox1.SelectionFont, (FontStyle)(RichTextBox1.SelectionFont.Style | 1));
		}
	}

	private void ColorsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		ColorDialog val = new ColorDialog();
		val.Color = RichTextBox1.SelectionColor;
		if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
		{
			try
			{
				RichTextBox1.SelectionColor = val.Color;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void FontToolStripMenuItem_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		FontDialog val = new FontDialog();
		val.Font = RichTextBox1.SelectionFont;
		if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) == 1)
		{
			try
			{
				RichTextBox1.SelectionFont = val.Font;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Editor_Load(object sender, EventArgs e)
	{
		LoadComments();
		RichTextBox1.Text = GlobalVariables.Comments_Store;
	}

	private void NewToolStripMenuItem_Click(object sender, EventArgs e)
	{
		((TextBoxBase)RichTextBox1).Clear();
		GlobalVariables.Comments_Store = RichTextBox1.Text;
	}

	private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GlobalVariables.Comments_Store = RichTextBox1.Text;
		UpdateComments();
	}

	private void RefreshToolStripMenuItem_Click(object sender, EventArgs e)
	{
		((TextBoxBase)RichTextBox1).Clear();
		GlobalVariables.Comments_Store = RichTextBox1.Text;
	}

	private void LoadComments()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0084: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		string text = MyProject.Forms.frmClientInput.txtName.Text;
		string text2 = "SELECT * FROM `BirthChart` WHERE `Name` = '" + text + "'";
		try
		{
			string text3 = "Data Source=filesplaces.sqlite3";
			dataAdapter = new SQLiteDataAdapter(text2, text3);
			SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
			DataTable dataTable = new DataTable();
			((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
			GlobalVariables.Comments_Store = Conversions.ToString(dataTable.Rows[0][40]);
		}
		catch (SQLiteException val2)
		{
			ProjectData.SetProjectError((Exception)val2);
			SQLiteException val3 = val2;
			Interaction.MsgBox((object)"To run this example, replace the value of the connectionString variable with a connection string that is valid for your system.", (MsgBoxStyle)64, (object)"Baskara Astrology");
			ProjectData.ClearProjectError();
		}
	}

	private void UpdateComments()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		string text = MyProject.Forms.frmClientInput.txtName.Text;
		string text2 = "SELECT * FROM `BirthChart` WHERE `Name` = '" + text + "'";
		string text3 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text2, text3);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		string text4 = Conversions.ToString(dataTable.Rows[0][43]);
		if (count < 0)
		{
			Interaction.MsgBox((object)"Chart Not Saved , Pl save the chart then Edit", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return;
		}
		SQLiteConnection val2 = new SQLiteConnection();
		val2.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val2.Open();
		SQLiteCommand val3 = val2.CreateCommand();
		val3.CommandText = "UPDATE BirthChart SET Remarks = '" + GlobalVariables.Comments_Store + "'   WHERE ID = " + text4;
		val3.ExecuteNonQuery();
		Interaction.MsgBox((object)"Data Saved", (MsgBoxStyle)64, (object)"Baskara Astrology");
	}
}
