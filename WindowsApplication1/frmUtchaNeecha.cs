using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmUtchaNeecha : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView13")]
	private DataGridView _DataGridView13;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn50")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn50;

	[AccessedThroughProperty("DataGridViewTextBoxColumn51")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn51;

	[AccessedThroughProperty("DataGridViewTextBoxColumn59")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn59;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn60")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn60;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	public int[] navamsa_deg;

	public string[,] AmsaArray;

	public string[,] AmsaArray_eng;

	internal virtual DataGridView DataGridView13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView13 = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn50
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn50 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn51
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn51 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn59
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn59 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn60
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn60 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column4 = value;
		}
	}

	public frmUtchaNeecha()
	{
		((Form)this).Load += frmUtchaNeecha_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		navamsa_deg = new int[109]
		{
			0, 12000, 24000, 36000, 48000, 60000, 72000, 84000, 96000, 108000,
			120000, 132000, 144000, 156000, 168000, 180000, 192000, 204000, 216000, 228000,
			240000, 252000, 264000, 276000, 288000, 300000, 312000, 324000, 336000, 348000,
			360000, 372000, 384000, 396000, 408000, 420000, 432000, 444000, 456000, 468000,
			480000, 492000, 504000, 516000, 528000, 540000, 552000, 564000, 576000, 588000,
			600000, 612000, 624000, 636000, 648000, 660000, 672000, 684000, 696000, 708000,
			720000, 732000, 744000, 756000, 768000, 780000, 792000, 804000, 816000, 828000,
			840000, 852000, 864000, 876000, 888000, 900000, 912000, 924000, 936000, 948000,
			960000, 972000, 984000, 996000, 1008000, 1020000, 1032000, 1044000, 1056000, 1068000,
			1080000, 1092000, 1104000, 1116000, 1128000, 1140000, 1152000, 1164000, 1176000, 1188000,
			1200000, 1212000, 1224000, 1236000, 1248000, 1260000, 1272000, 1284000, 1296000
		};
		AmsaArray = new string[109, 9]
		{
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G", "ePrk;", "Ml;", "cr;r", "rkk;", "el;G", "el;G" },
			{ "cr;r", "rkk;", "Ml;", "rkk;", "el;G", "rkk;", "ePrk;", "gif", "gif" },
			{ "gif", "cr;r", "rkk;", "el;G", "gif", "Ml;", "el;G", "ePrk;", "ePrk;" },
			{ "rkk;", "el;G", "gif", "Ml", "gif", "el;G", "el;G", "el;G", "el;G" },
			{ "el;G", "Ml;", "ePrk;", "gif", "cr;r", "gif", "gif", "gif", "gif" },
			{ "Ml;", "el;G", "el;G", "el;G", "el;G", "gif", "gif", "gif", "gif" },
			{ "rkk;", "el;G", "gif", "cr;r", "gif", "ePrk;", "el;G", "el;G", "el;G" },
			{ "ePrk;;", "rkk;", "rkk;", "el;G", "gif", "Ml;", "cr;r", "el;G", "el;G" },
			{ "el;G", "ePrk;", "Ml;", "rkk;", "el;G", "rkk;", "gif", "cr;r", "cr;r" },
			{ "el;G", "rkk;", "el;G", "rkk;", "Ml;", "rkk;", "rkk;", "el;G", "el;G" },
			{ "gif", "rkk;", "cr;r", "rkk;", "ePrk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "gif", "rkk;", "rkk;", "rkk;", "rkk;", "el;G", "Ml;", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G ", "ePrk;", "Ml;", "cr;r ", "rkk; ", "el;G", "el;G" },
			{ "el;G", "rkk;", "el;G ", "ePrk;", "Ml;", "cr;r ", "rkk; ", "el;G", "el;G" }
		};
		AmsaArray_eng = new string[109, 9]
		{
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rulrp", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rulrp", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rulrp", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul", "Deb", "Rul", "Exe", "Neu", "Rul", "Rul" },
			{ "Exe", "Neu", "Rulr", "rkk;", "Rul", "Neu", "Deb", "Ene", "Ene" },
			{ "Ene", "Exe", "Neu", "Rul", "Ene", "Rulr", "Rul", "Deb", "Deb" },
			{ "Neu", "Rul", "Ene", "Ml", "Ene", "Rul", "Rul", "Rul", "Rul" },
			{ "Rul", "Rulr", "Deb", "Ene", "Exe", "Ene", "Ene", "Ene", "Ene" },
			{ "Rul", "Rul", "Rul", "Rul", "Rul", "Ene", "Ene", "Ene", "Ene" },
			{ "Neu", "Rul", "Ene", "Exe", "Ene", "Deb", "Rul", "Rul", "Rul" },
			{ "Deb", "Neu", "Neu", "Rul", "Ene", "Rulr", "Exe", "Rul", "Rul" },
			{ "Rul", "Deb", "Rulr", "rkk;", "Rul", "Neu", "Ene", "Exe", "Exe" },
			{ "Rul", "Neu", "Rul", "rkk;", "Rul", "Neu", "Neu", "Rul", "Rul" },
			{ "Ene", "Neu", "Exe", "rkk;", "Deb", "Rul", "Rulr", "Rul", "Rul" },
			{ "Ene", "Neu", "Neu", "rkk;", "Neu", "Rul", "Rulr", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul ", "Deb", "Rul", "Exe ", "Neu ", "Rul", "Rul" },
			{ "Rul", "Neu", "Rul ", "Deb", "Rul", "Exe ", "Neu ", "Rul", "Rul" }
		};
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridView13 = new DataGridView();
		Label1 = new Label();
		DataGridViewTextBoxColumn50 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn51 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn59 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn60 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView13).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView13.AllowUserToAddRows = false;
		DataGridView13.AllowUserToDeleteRows = false;
		DataGridView13.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView13.AlternatingRowsDefaultCellStyle = val;
		DataGridView13.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView13.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView13.BorderStyle = (BorderStyle)0;
		DataGridView13.ColumnHeadersHeight = 20;
		DataGridView13.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView13.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[12]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn50,
			(DataGridViewColumn)DataGridViewTextBoxColumn51,
			(DataGridViewColumn)DataGridViewTextBoxColumn59,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)DataGridViewTextBoxColumn60,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column4
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.ButtonFace;
		val2.SelectionForeColor = SystemColors.Desktop;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView13.DefaultCellStyle = val2;
		DataGridView13.EditMode = (DataGridViewEditMode)4;
		DataGridView13.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView13;
		Point location = new Point(12, 69);
		((Control)dataGridView).Location = location;
		((Control)DataGridView13).Name = "DataGridView13";
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val3.ForeColor = Color.Black;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		DataGridView13.RowsDefaultCellStyle = val3;
		DataGridView13.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView13.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView13.RowTemplate.Height = 16;
		DataGridView13.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView13.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView13.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView13;
		Size size = new Size(674, 242);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView13).TabIndex = 154;
		((Control)DataGridView13).TabStop = false;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label1;
		location = new Point(12, 20);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(507, 29);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 155;
		Label1.Text = "Vedic Achi / Uchcham / Neecham / Samam";
		((DataGridViewColumn)DataGridViewTextBoxColumn50).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val4.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).DefaultCellStyle = val4;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).HeaderText = "Cusp / Planet";
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Name = "DataGridViewTextBoxColumn50";
		DataGridViewTextBoxColumn50.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).HeaderText = "D.M.S";
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Name = "DataGridViewTextBoxColumn51";
		DataGridViewTextBoxColumn51.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Width = 70;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).HeaderText = "Natchatra";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Name = "DataGridViewTextBoxColumn59";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Width = 79;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).FillWeight = 99.42197f;
		((DataGridViewColumn)Column1).HeaderText = "Pada";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 25;
		((DataGridViewColumn)Column3).HeaderText = "SGL";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Name = "DataGridViewTextBoxColumn60";
		((DataGridViewColumn)Column6).HeaderText = "SBL";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column7).HeaderText = "SSL";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column5).HeaderText = "Nav Rasi";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 65;
		((DataGridViewColumn)Column8).HeaderText = "Padam";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val5.WrapMode = (DataGridViewTriState)1;
		((DataGridViewColumn)Column2).DefaultCellStyle = val5;
		((DataGridViewColumn)Column2).HeaderText = "Achi / Uchcha / Neetcha / Samam";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 60;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "Date";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 120;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(698, 327);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)DataGridView13);
		((Control)this).Name = "frmUtchaNeecha";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "frmUtchaNeecha";
		((ISupportInitialize)DataGridView13).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void frmUtchaNeecha_Load(object sender, EventArgs e)
	{
		Run_UtchamNeecham();
	}

	public void Run_UtchamNeecham()
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		DataGridView13.Rows.Clear();
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView13.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView dataGridView = DataGridView13;
			dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView.Columns[0].HeaderText = "gh";
			dataGridView.Columns[1].HeaderText = "gh.f.tp";
			dataGridView.Columns[2].HeaderText = "el;rj;";
			dataGridView.Columns[3].HeaderText = "ghjk;";
			dataGridView.Columns[4].HeaderText = "tPL";
			dataGridView.Columns[5].HeaderText = "e.m";
			dataGridView.Columns[6].HeaderText = "c.e";
			dataGridView.Columns[7].HeaderText = "me;";
			dataGridView.Columns[8].HeaderText = "uhrp";
			dataGridView.Columns[9].HeaderText = "ghjk;";
			dataGridView.Columns[10].HeaderText = "M.c.eP.r";
			dataGridView.Columns[11].HeaderText = "Njjp";
			dataGridView = null;
		}
		else
		{
			DataGridView13.RowsDefaultCellStyle.Font = new Font("Arial", 10f, (FontStyle)0);
			modGlobal.assignGlobal();
			DataGridView dataGridView2 = DataGridView13;
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10f, (FontStyle)0);
			dataGridView2.Columns[0].HeaderText = "Cusp";
			dataGridView2.Columns[1].HeaderText = "D.M.S";
			dataGridView2.Columns[2].HeaderText = "Natchtra";
			dataGridView2.Columns[3].HeaderText = "Pada";
			dataGridView2.Columns[4].HeaderText = "SGL";
			dataGridView2.Columns[5].HeaderText = "STL";
			dataGridView2.Columns[6].HeaderText = "SBL";
			dataGridView2.Columns[7].HeaderText = "SSL";
			dataGridView2.Columns[8].HeaderText = "N.Rasi";
			dataGridView2.Columns[9].HeaderText = "PADAM";
			dataGridView2.Columns[10].HeaderText = "A/U/N/S";
			dataGridView2.Columns[11].HeaderText = "Date";
			dataGridView2 = null;
		}
		int num = 0;
		checked
		{
			int num3;
			int num4;
			do
			{
				double num2 = MyProject.Forms.FrmMain.pPos[num];
				string text = ModFunc.kp_PlanetName(num, 0.0);
				string text2 = ModHpFunc.hp_FormalDeg(num2);
				string text3 = modGlobal.starName[ModFunc.kp_StarInt(num2)];
				string text4 = Conversions.ToString(ModFunc.kp_StarPada(num2));
				string text5 = ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num2, isDasa: false), 0.0);
				string text6 = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num2, isDasa: false), 0.0);
				string text7 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num2, isSubSub: false)), 0.0);
				string text8 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num2, isSubSub: true)), 0.0);
				string text9 = Conversions.ToString(Conversion.Int(Navamsa_from_Long(num2) + 1));
				string text10 = Conversions.ToString(find_Navamsa(num2));
				string text11 = findAchiUtchamStr(num2, num);
				DataGridView13.Rows.Add(new object[11]
				{
					text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
					text11
				});
				num++;
				num3 = num;
				num4 = 8;
			}
			while (num3 <= num4);
			DasabhuthiDatePrint();
		}
	}

	public string findAchiUtchamStr(double PlantPos, int i)
	{
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			return AmsaArray[Conversions.ToInteger(find_Navamsa(PlantPos)), i];
		}
		return AmsaArray_eng[Conversions.ToInteger(find_Navamsa(PlantPos)), i];
	}

	public object find_Navamsa(double pos)
	{
		double a = pos * 3600.0;
		int num = Conversions.ToInteger(jumpSearch(navamsa_deg, checked((int)Math.Round(a))));
		return num;
	}

	public object jumpSearch(int[] array, int key)
	{
		int num = 0;
		checked
		{
			int num2 = array.Length - 1;
			int num3 = (int)Math.Round(Math.Sqrt(num2));
			if (array[num] == key)
			{
				return num;
			}
			if (array[num3] == key)
			{
				return num3;
			}
			while (unchecked(array[num3] <= key && num3 < num2))
			{
				num = num3;
				num3 = (int)Math.Round((double)num3 + Math.Sqrt(num2));
				if (num3 > num2 - 1)
				{
					num3 = num2;
				}
			}
			if (array[num] == key)
			{
				return num;
			}
			if (array[num3] == key)
			{
				return num3;
			}
			int num4 = num;
			int num5 = num3;
			int num6 = num4;
			while (true)
			{
				int num7 = num6;
				int num8 = num5;
				if (num7 > num8)
				{
					break;
				}
				if ((array[num6] <= key) & (key < array[num6 + 1]))
				{
					return num6;
				}
				num6++;
			}
			return -1;
		}
	}

	public int arrayFind(int[] theArray, double target)
	{
		int num = 0;
		int num2 = Information.UBound((Array)theArray, 1);
		checked
		{
			int num3 = default(int);
			int num4 = default(int);
			while (num <= num2)
			{
				num3 = (int)Math.Round((double)(num + num2) / 2.0);
				if (target == (double)theArray[num3])
				{
					num4 = num3;
					break;
				}
				if (target < (double)theArray[num3])
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			if (~num4 != 0)
			{
				num4 = num3;
			}
			return num4;
		}
	}

	private void DasabhuthiDatePrint()
	{
		int num = 0;
		checked
		{
			int num9;
			int num6;
			do
			{
				int num2 = 0;
				int num8;
				do
				{
					if (Operators.ConditionalCompareObjectEqual(DataGridView13.Rows[num].Cells[5].Value, (object)modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num2]], false))
					{
						int num3 = 0;
						int num7;
						do
						{
							if (Operators.ConditionalCompareObjectEqual(DataGridView13.Rows[num].Cells[6].Value, (object)modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num2, num3]], false))
							{
								int num4 = 0;
								int num5;
								do
								{
									if (Operators.ConditionalCompareObjectEqual(DataGridView13.Rows[num].Cells[7].Value, (object)modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num2, num3, num4]], false))
									{
										DataGridView13.Rows[num].Cells[11].Value = ModFunc.kp_RevJday_reverse(MyProject.Forms.FrmMain.aDas[num2, num3, num4]);
									}
									num4++;
									num5 = num4;
									num6 = 8;
								}
								while (num5 <= num6);
							}
							num3++;
							num7 = num3;
							num6 = 8;
						}
						while (num7 <= num6);
					}
					num2++;
					num8 = num2;
					num6 = 8;
				}
				while (num8 <= num6);
				num++;
				num9 = num;
				num6 = 8;
			}
			while (num9 <= num6);
		}
	}

	public int Navamsa_from_Long(double longitude)
	{
		double num = 3.3333333333333335;
		double num2 = 12.0 * num;
		double num3 = longitude / num2;
		double num4 = num3 % 1.0;
		return checked((int)Math.Round(Conversion.Int(num4 * 12.0)));
	}
}
