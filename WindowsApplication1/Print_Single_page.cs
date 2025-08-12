using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks;
using Microsoft.VisualBasic.PowerPacks.Printing;

namespace WindowsApplication1;

[DesignerGenerated]
public class Print_Single_page : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PrintForm1")]
	private PrintForm _PrintForm1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Sgn")]
	private DataGridViewTextBoxColumn _Sgn;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Rasi07")]
	private Label _Rasi07;

	[AccessedThroughProperty("Rasi06")]
	private Label _Rasi06;

	[AccessedThroughProperty("Rasi08")]
	private Label _Rasi08;

	[AccessedThroughProperty("Rasi09")]
	private Label _Rasi09;

	[AccessedThroughProperty("Rasi05")]
	private Label _Rasi05;

	[AccessedThroughProperty("Rasi04")]
	private Label _Rasi04;

	[AccessedThroughProperty("Rasi10")]
	private Label _Rasi10;

	[AccessedThroughProperty("Rasi11")]
	private Label _Rasi11;

	[AccessedThroughProperty("Rasi02")]
	private Label _Rasi02;

	[AccessedThroughProperty("Rasi03")]
	private Label _Rasi03;

	[AccessedThroughProperty("Rasi01")]
	private Label _Rasi01;

	[AccessedThroughProperty("Rasi12")]
	private Label _Rasi12;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("Column22")]
	private DataGridViewTextBoxColumn _Column22;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("PrintPreviewDialog1")]
	private PrintPreviewDialog _PrintPreviewDialog1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("ShapeContainer1")]
	private ShapeContainer _ShapeContainer1;

	[AccessedThroughProperty("RectangleShape1")]
	private RectangleShape _RectangleShape1;

	internal virtual PrintForm PrintForm1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintForm1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintForm1 = value;
		}
	}

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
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

	internal virtual DataGridViewTextBoxColumn Sgn
	{
		[DebuggerNonUserCode]
		get
		{
			return _Sgn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Sgn = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column9 = value;
		}
	}

	internal virtual Label Rasi07
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi07 = value;
		}
	}

	internal virtual Label Rasi06
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi06 = value;
		}
	}

	internal virtual Label Rasi08
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi08 = value;
		}
	}

	internal virtual Label Rasi09
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi09 = value;
		}
	}

	internal virtual Label Rasi05
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi05 = value;
		}
	}

	internal virtual Label Rasi04
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi04 = value;
		}
	}

	internal virtual Label Rasi10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi10 = value;
		}
	}

	internal virtual Label Rasi11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi11 = value;
		}
	}

	internal virtual Label Rasi02
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi02 = value;
		}
	}

	internal virtual Label Rasi03
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi03 = value;
		}
	}

	internal virtual Label Rasi01
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi01 = value;
		}
	}

	internal virtual Label Rasi12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Rasi12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Rasi12 = value;
		}
	}

	internal virtual DataGridView DataGridView7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column18 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn29
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn29 = value;
		}
	}

	internal virtual DataGridView DataGridView6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn25
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn25 = value;
		}
	}

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView4 = value;
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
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

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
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

	internal virtual DataGridViewTextBoxColumn Column16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column16 = value;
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

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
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

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column15 = value;
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialog1 = value;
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
			EventHandler eventHandler = Button1_Click;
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

	internal virtual ShapeContainer ShapeContainer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShapeContainer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ShapeContainer1 = value;
		}
	}

	internal virtual RectangleShape RectangleShape1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RectangleShape1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RectangleShape1 = value;
		}
	}

	[DebuggerNonUserCode]
	public Print_Single_page()
	{
		((Form)this).Load += Print_Single_page_Load;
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected O, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected O, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Expected O, but got Unknown
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected O, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected O, but got Unknown
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected O, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected O, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected O, but got Unknown
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Expected O, but got Unknown
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Expected O, but got Unknown
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Expected O, but got Unknown
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Expected O, but got Unknown
		//IL_0c15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Expected O, but got Unknown
		//IL_0cbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Expected O, but got Unknown
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6b: Expected O, but got Unknown
		//IL_0e07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e11: Expected O, but got Unknown
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Expected O, but got Unknown
		//IL_0f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Expected O, but got Unknown
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1003: Expected O, but got Unknown
		//IL_109f: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Expected O, but got Unknown
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_114c: Expected O, but got Unknown
		//IL_11e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Expected O, but got Unknown
		//IL_1288: Unknown result type (might be due to invalid IL or missing references)
		//IL_1292: Expected O, but got Unknown
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1355: Expected O, but got Unknown
		//IL_13f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1400: Expected O, but got Unknown
		//IL_14ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b8: Expected O, but got Unknown
		//IL_1670: Unknown result type (might be due to invalid IL or missing references)
		//IL_167a: Expected O, but got Unknown
		//IL_171e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1728: Expected O, but got Unknown
		//IL_17de: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e8: Expected O, but got Unknown
		//IL_19a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b3: Expected O, but got Unknown
		//IL_1a57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a61: Expected O, but got Unknown
		//IL_1b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2b: Expected O, but got Unknown
		//IL_1cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf6: Expected O, but got Unknown
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e17: Expected O, but got Unknown
		//IL_1ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ed7: Expected O, but got Unknown
		//IL_2275: Unknown result type (might be due to invalid IL or missing references)
		//IL_227f: Expected O, but got Unknown
		//IL_22fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2304: Expected O, but got Unknown
		//IL_2382: Unknown result type (might be due to invalid IL or missing references)
		//IL_238c: Expected O, but got Unknown
		//IL_240d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2417: Expected O, but got Unknown
		//IL_24a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b3: Expected O, but got Unknown
		//IL_2545: Unknown result type (might be due to invalid IL or missing references)
		//IL_254f: Expected O, but got Unknown
		//IL_25ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_25f8: Expected O, but got Unknown
		//IL_2680: Unknown result type (might be due to invalid IL or missing references)
		//IL_268a: Expected O, but got Unknown
		//IL_2715: Unknown result type (might be due to invalid IL or missing references)
		//IL_271f: Expected O, but got Unknown
		//IL_27aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b4: Expected O, but got Unknown
		//IL_283f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2849: Expected O, but got Unknown
		//IL_294a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2954: Expected O, but got Unknown
		//IL_29ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_29d8: Expected O, but got Unknown
		//IL_2a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a81: Expected O, but got Unknown
		//IL_2b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b15: Expected O, but got Unknown
		//IL_2c36: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c40: Expected O, but got Unknown
		//IL_2cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ce9: Expected O, but got Unknown
		//IL_2dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_2db6: Expected O, but got Unknown
		//IL_2f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f5d: Expected O, but got Unknown
		//IL_2fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd3: Expected O, but got Unknown
		//IL_3065: Unknown result type (might be due to invalid IL or missing references)
		//IL_306f: Expected O, but got Unknown
		//IL_310e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3118: Expected O, but got Unknown
		//IL_31a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_31ac: Expected O, but got Unknown
		//IL_3285: Unknown result type (might be due to invalid IL or missing references)
		//IL_328f: Expected O, but got Unknown
		//IL_32ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_32d8: Expected O, but got Unknown
		//IL_3409: Unknown result type (might be due to invalid IL or missing references)
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Print_Single_page));
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		DataGridViewCellStyle val7 = new DataGridViewCellStyle();
		DataGridViewCellStyle val8 = new DataGridViewCellStyle();
		DataGridViewCellStyle val9 = new DataGridViewCellStyle();
		DataGridViewCellStyle val10 = new DataGridViewCellStyle();
		DataGridViewCellStyle val11 = new DataGridViewCellStyle();
		DataGridViewCellStyle val12 = new DataGridViewCellStyle();
		DataGridViewCellStyle val13 = new DataGridViewCellStyle();
		DataGridViewCellStyle val14 = new DataGridViewCellStyle();
		DataGridViewCellStyle val15 = new DataGridViewCellStyle();
		DataGridViewCellStyle val16 = new DataGridViewCellStyle();
		DataGridViewCellStyle val17 = new DataGridViewCellStyle();
		DataGridViewCellStyle val18 = new DataGridViewCellStyle();
		DataGridViewCellStyle val19 = new DataGridViewCellStyle();
		DataGridViewCellStyle val20 = new DataGridViewCellStyle();
		DataGridViewCellStyle val21 = new DataGridViewCellStyle();
		DataGridViewCellStyle val22 = new DataGridViewCellStyle();
		DataGridViewCellStyle val23 = new DataGridViewCellStyle();
		PrintForm1 = new PrintForm(components);
		DataGridView2 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Sgn = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Rasi07 = new Label();
		Rasi06 = new Label();
		Rasi08 = new Label();
		Rasi09 = new Label();
		Rasi05 = new Label();
		Rasi04 = new Label();
		Rasi10 = new Label();
		Rasi11 = new Label();
		Rasi02 = new Label();
		Rasi03 = new Label();
		Rasi01 = new Label();
		Rasi12 = new Label();
		DataGridView7 = new DataGridView();
		Column18 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		DataGridView6 = new DataGridView();
		Column17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		DataGridView4 = new DataGridView();
		Column2 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		Column19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		Column22 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		Label5 = new Label();
		Label6 = new Label();
		Label7 = new Label();
		Label9 = new Label();
		Label10 = new Label();
		Label11 = new Label();
		Label12 = new Label();
		Label14 = new Label();
		Label15 = new Label();
		Label16 = new Label();
		Label17 = new Label();
		Label13 = new Label();
		Label3 = new Label();
		Label2 = new Label();
		Label8 = new Label();
		Label18 = new Label();
		Label1 = new Label();
		DataGridView3 = new DataGridView();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		Label19 = new Label();
		Label20 = new Label();
		Label21 = new Label();
		Label22 = new Label();
		Label23 = new Label();
		PrintPreviewDialog1 = new PrintPreviewDialog();
		Label4 = new Label();
		Button1 = new Button();
		ShapeContainer1 = new ShapeContainer();
		RectangleShape1 = new RectangleShape();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView7).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView3).BeginInit();
		((Control)this).SuspendLayout();
		PrintForm1.DocumentName = "document";
		PrintForm1.Form = (Form)(object)this;
		PrintForm1.PrintAction = (PrintAction)2;
		PrintForm1.PrinterSettings = (PrinterSettings)componentResourceManager.GetObject("PrintForm1.PrinterSettings");
		PrintForm1.PrintFileName = null;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView2.BorderStyle = (BorderStyle)2;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.ForeColor = Color.FromArgb(255, 192, 192);
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView2.ColumnHeadersDefaultCellStyle = val;
		DataGridView2.ColumnHeadersHeight = 22;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[12]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Sgn,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column9
		});
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView2;
		Point location = new Point(19, 83);
		((Control)dataGridView).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = Color.FromArgb(255, 192, 255);
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = Color.White;
		val2.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView2.RowHeadersDefaultCellStyle = val2;
		DataGridView2.RowHeadersVisible = false;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		DataGridView2.RowsDefaultCellStyle = val3;
		DataGridView2.RowTemplate.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 192);
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.ScrollBars = (ScrollBars)0;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView2;
		Size size = new Size(445, 424);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView2).TabIndex = 42;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).HeaderText = "CS";
		((DataGridViewColumn)Column1).MinimumWidth = 3;
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 30;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column3).HeaderText = "SGL";
		((DataGridViewColumn)Column3).MinimumWidth = 4;
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).Width = 34;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column5).HeaderText = "DSL";
		((DataGridViewColumn)Column5).MinimumWidth = 4;
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 34;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "BTL";
		((DataGridViewColumn)Column4).MinimumWidth = 4;
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 34;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column6).HeaderText = "ANL";
		((DataGridViewColumn)Column6).MinimumWidth = 4;
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 34;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column7).HeaderText = "Deg";
		((DataGridViewColumn)Column7).MinimumWidth = 10;
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).Width = 52;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column8).HeaderText = "Plan";
		((DataGridViewColumn)Column8).MinimumWidth = 6;
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 45;
		((DataGridViewColumn)Sgn).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Sgn).HeaderText = "H";
		((DataGridViewColumn)Sgn).Name = "Sgn";
		((DataGridViewColumn)Sgn).Width = 22;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column10).HeaderText = "SGL";
		((DataGridViewColumn)Column10).MinimumWidth = 4;
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 34;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column11).HeaderText = "STL";
		((DataGridViewColumn)Column11).MinimumWidth = 4;
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column11).Width = 34;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column12).HeaderText = "SBL";
		((DataGridViewColumn)Column12).MinimumWidth = 4;
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 34;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column9).HeaderText = "SSB";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column9).Width = 34;
		((Control)Rasi07).BackColor = Color.White;
		Rasi07.BorderStyle = (BorderStyle)1;
		((Control)Rasi07).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi = Rasi07;
		location = new Point(753, 399);
		((Control)rasi).Location = location;
		((Control)Rasi07).Name = "Rasi07";
		Label rasi2 = Rasi07;
		size = new Size(106, 105);
		((Control)rasi2).Size = size;
		((Control)Rasi07).TabIndex = 165;
		Rasi07.TextAlign = (ContentAlignment)32;
		((Control)Rasi06).BackColor = Color.White;
		Rasi06.BorderStyle = (BorderStyle)1;
		((Control)Rasi06).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi3 = Rasi06;
		location = new Point(858, 399);
		((Control)rasi3).Location = location;
		((Control)Rasi06).Name = "Rasi06";
		Label rasi4 = Rasi06;
		size = new Size(106, 105);
		((Control)rasi4).Size = size;
		((Control)Rasi06).TabIndex = 164;
		Rasi06.TextAlign = (ContentAlignment)32;
		((Control)Rasi08).BackColor = Color.White;
		Rasi08.BorderStyle = (BorderStyle)1;
		((Control)Rasi08).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi5 = Rasi08;
		location = new Point(648, 399);
		((Control)rasi5).Location = location;
		((Control)Rasi08).Name = "Rasi08";
		Label rasi6 = Rasi08;
		size = new Size(106, 105);
		((Control)rasi6).Size = size;
		((Control)Rasi08).TabIndex = 163;
		Rasi08.TextAlign = (ContentAlignment)32;
		((Control)Rasi09).BackColor = Color.White;
		Rasi09.BorderStyle = (BorderStyle)1;
		((Control)Rasi09).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi7 = Rasi09;
		location = new Point(543, 399);
		((Control)rasi7).Location = location;
		((Control)Rasi09).Name = "Rasi09";
		Label rasi8 = Rasi09;
		size = new Size(106, 105);
		((Control)rasi8).Size = size;
		((Control)Rasi09).TabIndex = 162;
		Rasi09.TextAlign = (ContentAlignment)32;
		((Control)Rasi05).BackColor = Color.White;
		Rasi05.BorderStyle = (BorderStyle)1;
		((Control)Rasi05).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi9 = Rasi05;
		location = new Point(858, 295);
		((Control)rasi9).Location = location;
		((Control)Rasi05).Name = "Rasi05";
		Label rasi10 = Rasi05;
		size = new Size(106, 105);
		((Control)rasi10).Size = size;
		((Control)Rasi05).TabIndex = 161;
		Rasi05.TextAlign = (ContentAlignment)32;
		((Control)Rasi04).BackColor = Color.White;
		Rasi04.BorderStyle = (BorderStyle)1;
		((Control)Rasi04).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi11 = Rasi04;
		location = new Point(858, 191);
		((Control)rasi11).Location = location;
		((Control)Rasi04).Name = "Rasi04";
		Label rasi12 = Rasi04;
		size = new Size(106, 105);
		((Control)rasi12).Size = size;
		((Control)Rasi04).TabIndex = 160;
		Rasi04.TextAlign = (ContentAlignment)32;
		((Control)Rasi10).BackColor = Color.White;
		Rasi10.BorderStyle = (BorderStyle)1;
		((Control)Rasi10).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi13 = Rasi10;
		location = new Point(543, 295);
		((Control)rasi13).Location = location;
		((Control)Rasi10).Name = "Rasi10";
		Label rasi14 = Rasi10;
		size = new Size(106, 105);
		((Control)rasi14).Size = size;
		((Control)Rasi10).TabIndex = 159;
		Rasi10.TextAlign = (ContentAlignment)32;
		((Control)Rasi11).BackColor = Color.White;
		Rasi11.BorderStyle = (BorderStyle)1;
		((Control)Rasi11).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi15 = Rasi11;
		location = new Point(543, 191);
		((Control)rasi15).Location = location;
		((Control)Rasi11).Name = "Rasi11";
		Label rasi16 = Rasi11;
		size = new Size(106, 105);
		((Control)rasi16).Size = size;
		((Control)Rasi11).TabIndex = 158;
		Rasi11.TextAlign = (ContentAlignment)32;
		((Control)Rasi02).BackColor = Color.White;
		Rasi02.BorderStyle = (BorderStyle)1;
		((Control)Rasi02).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi17 = Rasi02;
		location = new Point(753, 87);
		((Control)rasi17).Location = location;
		((Control)Rasi02).Name = "Rasi02";
		Label rasi18 = Rasi02;
		size = new Size(106, 105);
		((Control)rasi18).Size = size;
		((Control)Rasi02).TabIndex = 157;
		Rasi02.TextAlign = (ContentAlignment)32;
		((Control)Rasi03).BackColor = Color.White;
		Rasi03.BorderStyle = (BorderStyle)1;
		((Control)Rasi03).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi19 = Rasi03;
		location = new Point(858, 87);
		((Control)rasi19).Location = location;
		((Control)Rasi03).Name = "Rasi03";
		Label rasi20 = Rasi03;
		size = new Size(106, 105);
		((Control)rasi20).Size = size;
		((Control)Rasi03).TabIndex = 156;
		Rasi03.TextAlign = (ContentAlignment)32;
		((Control)Rasi01).BackColor = Color.White;
		Rasi01.BorderStyle = (BorderStyle)1;
		((Control)Rasi01).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi21 = Rasi01;
		location = new Point(648, 87);
		((Control)rasi21).Location = location;
		((Control)Rasi01).Name = "Rasi01";
		Label rasi22 = Rasi01;
		size = new Size(106, 105);
		((Control)rasi22).Size = size;
		((Control)Rasi01).TabIndex = 155;
		Rasi01.TextAlign = (ContentAlignment)32;
		((Control)Rasi12).BackColor = Color.White;
		Rasi12.BorderStyle = (BorderStyle)1;
		((Control)Rasi12).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi23 = Rasi12;
		location = new Point(543, 87);
		((Control)rasi23).Location = location;
		((Control)Rasi12).Name = "Rasi12";
		Label rasi24 = Rasi12;
		size = new Size(106, 105);
		((Control)rasi24).Size = size;
		((Control)Rasi12).TabIndex = 154;
		Rasi12.TextAlign = (ContentAlignment)32;
		Rasi12.UseCompatibleTextRendering = true;
		DataGridView7.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView7.BorderStyle = (BorderStyle)2;
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = SystemColors.Control;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = SystemColors.WindowText;
		val4.SelectionBackColor = SystemColors.Highlight;
		val4.SelectionForeColor = SystemColors.HighlightText;
		val4.WrapMode = (DataGridViewTriState)1;
		DataGridView7.ColumnHeadersDefaultCellStyle = val4;
		DataGridView7.ColumnHeadersHeight = 20;
		DataGridView7.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)DataGridViewTextBoxColumn29
		});
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Window;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.ControlText;
		val5.SelectionBackColor = SystemColors.Highlight;
		val5.SelectionForeColor = SystemColors.HighlightText;
		val5.WrapMode = (DataGridViewTriState)2;
		DataGridView7.DefaultCellStyle = val5;
		DataGridView7.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView7;
		location = new Point(355, 511);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView7).Name = "DataGridView7";
		val6.Alignment = (DataGridViewContentAlignment)16;
		val6.BackColor = SystemColors.Control;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.WindowText;
		val6.SelectionBackColor = SystemColors.Highlight;
		val6.SelectionForeColor = SystemColors.HighlightText;
		val6.WrapMode = (DataGridViewTriState)1;
		DataGridView7.RowHeadersDefaultCellStyle = val6;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.RowHeadersWidth = 38;
		val7.ForeColor = Color.FromArgb(0, 0, 192);
		val7.SelectionBackColor = Color.White;
		val7.SelectionForeColor = Color.Black;
		DataGridView7.RowsDefaultCellStyle = val7;
		DataGridView7.RowTemplate.Height = 16;
		DataGridView7.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView7.ScrollBars = (ScrollBars)0;
		DataGridView7.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView4 = DataGridView7;
		size = new Size(110, 175);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView7).TabIndex = 170;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column18).HeaderText = "Soo";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Name = "DataGridViewTextBoxColumn29";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Width = 21;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView6.BorderStyle = (BorderStyle)2;
		val8.Alignment = (DataGridViewContentAlignment)16;
		val8.BackColor = SystemColors.Control;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = SystemColors.WindowText;
		val8.SelectionBackColor = SystemColors.Highlight;
		val8.SelectionForeColor = SystemColors.HighlightText;
		val8.WrapMode = (DataGridViewTriState)1;
		DataGridView6.ColumnHeadersDefaultCellStyle = val8;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)DataGridViewTextBoxColumn25
		});
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Window;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.ControlText;
		val9.SelectionBackColor = SystemColors.Highlight;
		val9.SelectionForeColor = SystemColors.HighlightText;
		val9.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val9;
		DataGridView6.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView6;
		location = new Point(242, 511);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		val10.Alignment = (DataGridViewContentAlignment)16;
		val10.BackColor = SystemColors.Control;
		val10.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val10.ForeColor = SystemColors.WindowText;
		val10.SelectionBackColor = SystemColors.Highlight;
		val10.SelectionForeColor = SystemColors.HighlightText;
		val10.WrapMode = (DataGridViewTriState)1;
		DataGridView6.RowHeadersDefaultCellStyle = val10;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val11.ForeColor = Color.FromArgb(0, 0, 192);
		val11.SelectionBackColor = Color.White;
		val11.SelectionForeColor = Color.Black;
		DataGridView6.RowsDefaultCellStyle = val11;
		DataGridView6.RowTemplate.Height = 16;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)0;
		DataGridView6.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView6;
		size = new Size(110, 175);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView6).TabIndex = 169;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column17).HeaderText = "Ant";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Name = "DataGridViewTextBoxColumn25";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Width = 21;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView4.BorderStyle = (BorderStyle)2;
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Control;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.WindowText;
		val12.SelectionBackColor = SystemColors.Highlight;
		val12.SelectionForeColor = SystemColors.HighlightText;
		val12.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val12;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column16
		});
		val13.Alignment = (DataGridViewContentAlignment)16;
		val13.BackColor = SystemColors.Window;
		val13.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val13.ForeColor = SystemColors.ControlText;
		val13.SelectionBackColor = SystemColors.Highlight;
		val13.SelectionForeColor = SystemColors.HighlightText;
		val13.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val13;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView4;
		location = new Point(19, 510);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Control;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.WindowText;
		val14.SelectionBackColor = SystemColors.Highlight;
		val14.SelectionForeColor = SystemColors.HighlightText;
		val14.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val14;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val15.ForeColor = Color.FromArgb(0, 0, 192);
		val15.SelectionBackColor = Color.White;
		val15.SelectionForeColor = Color.Black;
		DataGridView4.RowsDefaultCellStyle = val15;
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)0;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView8 = DataGridView4;
		size = new Size(110, 176);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView4).TabIndex = 167;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column2).HeaderText = "Das";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 21;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column16).HeaderText = "Start Date";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)Column16).Width = 80;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.BorderStyle = (BorderStyle)2;
		val16.Alignment = (DataGridViewContentAlignment)16;
		val16.BackColor = SystemColors.Control;
		val16.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val16.ForeColor = SystemColors.WindowText;
		val16.SelectionBackColor = SystemColors.Highlight;
		val16.SelectionForeColor = SystemColors.HighlightText;
		val16.WrapMode = (DataGridViewTriState)1;
		DataGridView1.ColumnHeadersDefaultCellStyle = val16;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)Column19,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)Column20,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)Column21,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)Column22,
			(DataGridViewColumn)Column15
		});
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Window;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.ControlText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val17;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 192);
		DataGridView dataGridView9 = DataGridView1;
		location = new Point(471, 512);
		((Control)dataGridView9).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val18.Alignment = (DataGridViewContentAlignment)16;
		val18.BackColor = SystemColors.Control;
		val18.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = SystemColors.WindowText;
		val18.SelectionBackColor = SystemColors.Highlight;
		val18.SelectionForeColor = SystemColors.HighlightText;
		val18.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val18;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val19.SelectionBackColor = Color.White;
		val19.SelectionForeColor = Color.Black;
		DataGridView1.RowsDefaultCellStyle = val19;
		DataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 192);
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)0;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView10 = DataGridView1;
		size = new Size(493, 174);
		((Control)dataGridView10).Size = size;
		((Control)DataGridView1).TabIndex = 171;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "PLN";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 21;
		((DataGridViewColumn)Column19).HeaderText = "PSig";
		((DataGridViewColumn)Column19).Name = "Column19";
		((DataGridViewColumn)Column19).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 21;
		((DataGridViewColumn)Column20).HeaderText = "SLSig";
		((DataGridViewColumn)Column20).Name = "Column20";
		((DataGridViewColumn)Column20).Width = 80;
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column13).HeaderText = "Oc";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 21;
		((DataGridViewColumn)Column21).HeaderText = "SBSig";
		((DataGridViewColumn)Column21).Name = "Column21";
		((DataGridViewColumn)Column21).Width = 80;
		((DataGridViewColumn)Column14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column14).HeaderText = "Oc";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 21;
		((DataGridViewColumn)Column22).HeaderText = "SSSig";
		((DataGridViewColumn)Column22).Name = "Column22";
		((DataGridViewColumn)Column22).Width = 80;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column15).HeaderText = "Oc";
		((DataGridViewColumn)Column15).Name = "Column15";
		((DataGridViewColumn)Column15).Width = 21;
		Label5.AutoSize = true;
		((Control)Label5).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label = Label5;
		location = new Point(18, 31);
		((Control)label).Location = location;
		((Control)Label5).Name = "Label5";
		Label label2 = Label5;
		size = new Size(50, 17);
		((Control)label2).Size = size;
		((Control)Label5).TabIndex = 174;
		Label5.Text = "Date  :";
		((Control)Label6).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label3 = Label6;
		location = new Point(72, 31);
		((Control)label3).Location = location;
		((Control)Label6).Name = "Label6";
		Label label4 = Label6;
		size = new Size(200, 17);
		((Control)label4).Size = size;
		((Control)Label6).TabIndex = 175;
		Label6.Text = "Time :";
		((Control)Label7).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label5 = Label7;
		location = new Point(655, 232);
		((Control)label5).Location = location;
		((Control)Label7).Name = "Label7";
		Label label6 = Label7;
		size = new Size(197, 41);
		((Control)label6).Size = size;
		((Control)Label7).TabIndex = 176;
		Label7.TextAlign = (ContentAlignment)32;
		((Control)Label9).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label7 = Label9;
		location = new Point(657, 273);
		((Control)label7).Location = location;
		((Control)Label9).Name = "Label9";
		Label label8 = Label9;
		size = new Size(199, 28);
		((Control)label8).Size = size;
		((Control)Label9).TabIndex = 178;
		Label9.Text = "Asc:";
		Label9.TextAlign = (ContentAlignment)32;
		((Control)Label10).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label9 = Label10;
		location = new Point(657, 298);
		((Control)label9).Location = location;
		((Control)Label10).Name = "Label10";
		Label label10 = Label10;
		size = new Size(199, 28);
		((Control)label10).Size = size;
		((Control)Label10).TabIndex = 179;
		Label10.Text = "Star:";
		Label10.TextAlign = (ContentAlignment)32;
		((Control)Label11).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label11 = Label11;
		location = new Point(657, 319);
		((Control)label11).Location = location;
		((Control)Label11).Name = "Label11";
		Label label12 = Label11;
		size = new Size(199, 28);
		((Control)label12).Size = size;
		((Control)Label11).TabIndex = 180;
		Label11.Text = "Ayanamsa:";
		Label11.TextAlign = (ContentAlignment)32;
		Label12.AutoSize = true;
		((Control)Label12).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label13 = Label12;
		location = new Point(18, 50);
		((Control)label13).Location = location;
		((Control)Label12).Name = "Label12";
		Label label14 = Label12;
		size = new Size(100, 17);
		((Control)label14).Size = size;
		((Control)Label12).TabIndex = 181;
		Label12.Text = "Dasa Balance:";
		Label14.AutoSize = true;
		((Control)Label14).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label15 = Label14;
		location = new Point(527, 30);
		((Control)label15).Location = location;
		((Control)Label14).Name = "Label14";
		Label label16 = Label14;
		size = new Size(58, 17);
		((Control)label16).Size = size;
		((Control)Label14).TabIndex = 183;
		Label14.Text = "RP Asc:";
		Label15.AutoSize = true;
		((Control)Label15).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label17 = Label15;
		location = new Point(527, 50);
		((Control)label17).Location = location;
		((Control)Label15).Name = "Label15";
		Label label18 = Label15;
		size = new Size(62, 17);
		((Control)label18).Size = size;
		((Control)Label15).TabIndex = 184;
		Label15.Text = "RP Moo:";
		Label16.AutoSize = true;
		((Control)Label16).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label19 = Label16;
		location = new Point(756, 30);
		((Control)label19).Location = location;
		((Control)Label16).Name = "Label16";
		Label label20 = Label16;
		size = new Size(61, 17);
		((Control)label20).Size = size;
		((Control)Label16).TabIndex = 185;
		Label16.Text = "RP Rah:";
		Label17.AutoSize = true;
		((Control)Label17).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label21 = Label17;
		location = new Point(756, 53);
		((Control)label21).Location = location;
		((Control)Label17).Name = "Label17";
		Label label22 = Label17;
		size = new Size(56, 17);
		((Control)label22).Size = size;
		((Control)Label17).TabIndex = 186;
		Label17.Text = "RP Ket:";
		((Control)Label13).BackColor = SystemColors.ActiveBorder;
		Label13.BorderStyle = (BorderStyle)1;
		Label label23 = Label13;
		location = new Point(19, 74);
		((Control)label23).Location = location;
		((Control)Label13).Name = "Label13";
		Label label24 = Label13;
		size = new Size(945, 3);
		((Control)label24).Size = size;
		((Control)Label13).TabIndex = 188;
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Tahoma", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label25 = Label3;
		location = new Point(17, 5);
		((Control)label25).Location = location;
		((Control)Label3).Name = "Label3";
		Label label26 = Label3;
		size = new Size(67, 19);
		((Control)label26).Size = size;
		((Control)Label3).TabIndex = 190;
		Label3.Text = "Name :";
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label27 = Label2;
		location = new Point(655, 192);
		((Control)label27).Location = location;
		((Control)Label2).Name = "Label2";
		Label label28 = Label2;
		size = new Size(202, 40);
		((Control)label28).Size = size;
		((Control)Label2).TabIndex = 191;
		Label2.Text = "Date / Time :";
		Label2.TextAlign = (ContentAlignment)32;
		Label8.AutoSize = true;
		((Control)Label8).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label29 = Label8;
		location = new Point(398, 5);
		((Control)label29).Location = location;
		((Control)Label8).Name = "Label8";
		Label label30 = Label8;
		size = new Size(112, 17);
		((Control)label30).Size = size;
		((Control)Label8).TabIndex = 192;
		Label8.Text = "RP Date / Time :";
		Label18.AutoSize = true;
		((Control)Label18).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label31 = Label18;
		location = new Point(524, 5);
		((Control)label31).Location = location;
		((Control)Label18).Name = "Label18";
		Label label32 = Label18;
		size = new Size(112, 17);
		((Control)label32).Size = size;
		((Control)Label18).TabIndex = 193;
		Label18.Text = "RP Date / Time :";
		((Control)Label1).BackColor = SystemColors.ActiveBorder;
		Label1.BorderStyle = (BorderStyle)1;
		Label label33 = Label1;
		location = new Point(19, 24);
		((Control)label33).Location = location;
		((Control)Label1).Name = "Label1";
		Label label34 = Label1;
		size = new Size(945, 3);
		((Control)label34).Size = size;
		((Control)Label1).TabIndex = 194;
		DataGridView3.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView3.BorderStyle = (BorderStyle)2;
		val20.Alignment = (DataGridViewContentAlignment)16;
		val20.BackColor = SystemColors.Control;
		val20.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val20.ForeColor = SystemColors.WindowText;
		val20.SelectionBackColor = SystemColors.Highlight;
		val20.SelectionForeColor = SystemColors.HighlightText;
		val20.WrapMode = (DataGridViewTriState)1;
		DataGridView3.ColumnHeadersDefaultCellStyle = val20;
		DataGridView3.ColumnHeadersHeight = 20;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6
		});
		val21.Alignment = (DataGridViewContentAlignment)16;
		val21.BackColor = SystemColors.Window;
		val21.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val21.ForeColor = SystemColors.ControlText;
		val21.SelectionBackColor = SystemColors.Highlight;
		val21.SelectionForeColor = SystemColors.HighlightText;
		val21.WrapMode = (DataGridViewTriState)2;
		DataGridView3.DefaultCellStyle = val21;
		DataGridView3.EditMode = (DataGridViewEditMode)4;
		DataGridView3.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView11 = DataGridView3;
		location = new Point(130, 511);
		((Control)dataGridView11).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		val22.Alignment = (DataGridViewContentAlignment)16;
		val22.BackColor = SystemColors.Control;
		val22.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val22.ForeColor = SystemColors.WindowText;
		val22.SelectionBackColor = SystemColors.Highlight;
		val22.SelectionForeColor = SystemColors.HighlightText;
		val22.WrapMode = (DataGridViewTriState)1;
		DataGridView3.RowHeadersDefaultCellStyle = val22;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowHeadersWidth = 38;
		val23.ForeColor = Color.FromArgb(0, 0, 192);
		val23.SelectionBackColor = Color.White;
		val23.SelectionForeColor = Color.Black;
		DataGridView3.RowsDefaultCellStyle = val23;
		DataGridView3.RowTemplate.Height = 16;
		DataGridView3.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView3.ScrollBars = (ScrollBars)0;
		DataGridView3.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView12 = DataGridView3;
		size = new Size(110, 175);
		((Control)dataGridView12).Size = size;
		((Control)DataGridView3).TabIndex = 195;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Das";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 80;
		Label19.AutoSize = true;
		((Control)Label19).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label35 = Label19;
		location = new Point(890, 50);
		((Control)label35).Location = location;
		((Control)Label19).Name = "Label19";
		Label label36 = Label19;
		size = new Size(0, 17);
		((Control)label36).Size = size;
		((Control)Label19).TabIndex = 196;
		((Control)Label20).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label37 = Label20;
		location = new Point(657, 367);
		((Control)label37).Location = location;
		((Control)Label20).Name = "Label20";
		Label label38 = Label20;
		size = new Size(199, 28);
		((Control)label38).Size = size;
		((Control)Label20).TabIndex = 198;
		Label20.Text = "T.Zone:";
		Label20.TextAlign = (ContentAlignment)32;
		((Control)Label21).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label39 = Label21;
		location = new Point(657, 343);
		((Control)label39).Location = location;
		((Control)Label21).Name = "Label21";
		Label label40 = Label21;
		size = new Size(199, 28);
		((Control)label40).Size = size;
		((Control)Label21).TabIndex = 199;
		Label21.Text = "T.Corr:";
		Label21.TextAlign = (ContentAlignment)32;
		Label22.AutoSize = true;
		((Control)Label22).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label41 = Label22;
		location = new Point(666, 5);
		((Control)label41).Location = location;
		((Control)Label22).Name = "Label22";
		Label label42 = Label22;
		size = new Size(74, 17);
		((Control)label42).Size = size;
		((Control)Label22).TabIndex = 200;
		Label22.Text = "RP Place :";
		Label23.AutoSize = true;
		((Control)Label23).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label43 = Label23;
		location = new Point(812, 5);
		((Control)label43).Location = location;
		((Control)Label23).Name = "Label23";
		Label label44 = Label23;
		size = new Size(85, 17);
		((Control)label44).Size = size;
		((Control)Label23).TabIndex = 201;
		Label23.Text = "RP T.Zone :";
		PrintPreviewDialog printPreviewDialog = PrintPreviewDialog1;
		size = new Size(0, 0);
		printPreviewDialog.AutoScrollMargin = size;
		PrintPreviewDialog printPreviewDialog2 = PrintPreviewDialog1;
		size = new Size(0, 0);
		printPreviewDialog2.AutoScrollMinSize = size;
		PrintPreviewDialog printPreviewDialog3 = PrintPreviewDialog1;
		size = new Size(400, 300);
		((Form)printPreviewDialog3).ClientSize = size;
		PrintPreviewDialog1.Enabled = true;
		PrintPreviewDialog1.Icon = (Icon)componentResourceManager.GetObject("PrintPreviewDialog1.Icon");
		((Control)PrintPreviewDialog1).Name = "PrintPreviewDialog1";
		PrintPreviewDialog1.Visible = false;
		Label4.AutoSize = true;
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label45 = Label4;
		location = new Point(282, 31);
		((Control)label45).Location = location;
		((Control)Label4).Name = "Label4";
		Label label46 = Label4;
		size = new Size(50, 17);
		((Control)label46).Size = size;
		((Control)Label4).TabIndex = 202;
		Label4.Text = "Date  :";
		((ButtonBase)Button1).BackColor = Color.FromArgb(255, 128, 0);
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		Button button = Button1;
		location = new Point(968, -1);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(18, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 203;
		((ButtonBase)Button1).Text = "X";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		ShapeContainer shapeContainer = ShapeContainer1;
		location = new Point(0, 0);
		((Control)shapeContainer).Location = location;
		ShapeContainer shapeContainer2 = ShapeContainer1;
		Padding margin = default(Padding);
		((Padding)(ref margin))._002Ector(0);
		((Control)shapeContainer2).Margin = margin;
		((Control)ShapeContainer1).Name = "ShapeContainer1";
		ShapeContainer1.Shapes.AddRange((Shape[])(object)new Shape[1] { (Shape)RectangleShape1 });
		ShapeContainer shapeContainer3 = ShapeContainer1;
		size = new Size(986, 700);
		((Control)shapeContainer3).Size = size;
		((Control)ShapeContainer1).TabIndex = 204;
		((Control)ShapeContainer1).TabStop = false;
		((SimpleShape)RectangleShape1).BackStyle = (BackStyle)1;
		((SimpleShape)RectangleShape1).FillGradientColor = Color.DimGray;
		RectangleShape rectangleShape = RectangleShape1;
		location = new Point(1, 8);
		((SimpleShape)rectangleShape).Location = location;
		((Shape)RectangleShape1).Name = "RectangleShape1";
		RectangleShape rectangleShape2 = RectangleShape1;
		size = new Size(995, 690);
		((SimpleShape)rectangleShape2).Size = size;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).AutoScroll = true;
		((Form)this).BackColor = SystemColors.ButtonHighlight;
		size = new Size(986, 700);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label23);
		((Control)this).Controls.Add((Control)(object)Label22);
		((Control)this).Controls.Add((Control)(object)Label21);
		((Control)this).Controls.Add((Control)(object)Label20);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label19);
		((Control)this).Controls.Add((Control)(object)DataGridView3);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Label18);
		((Control)this).Controls.Add((Control)(object)Label8);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label13);
		((Control)this).Controls.Add((Control)(object)Label17);
		((Control)this).Controls.Add((Control)(object)Label16);
		((Control)this).Controls.Add((Control)(object)Label15);
		((Control)this).Controls.Add((Control)(object)Label14);
		((Control)this).Controls.Add((Control)(object)Label12);
		((Control)this).Controls.Add((Control)(object)Label11);
		((Control)this).Controls.Add((Control)(object)Label10);
		((Control)this).Controls.Add((Control)(object)Label9);
		((Control)this).Controls.Add((Control)(object)Label7);
		((Control)this).Controls.Add((Control)(object)Label6);
		((Control)this).Controls.Add((Control)(object)Label5);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)DataGridView7);
		((Control)this).Controls.Add((Control)(object)DataGridView6);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)Rasi07);
		((Control)this).Controls.Add((Control)(object)Rasi06);
		((Control)this).Controls.Add((Control)(object)Rasi08);
		((Control)this).Controls.Add((Control)(object)Rasi09);
		((Control)this).Controls.Add((Control)(object)Rasi05);
		((Control)this).Controls.Add((Control)(object)Rasi04);
		((Control)this).Controls.Add((Control)(object)Rasi10);
		((Control)this).Controls.Add((Control)(object)Rasi11);
		((Control)this).Controls.Add((Control)(object)Rasi02);
		((Control)this).Controls.Add((Control)(object)Rasi03);
		((Control)this).Controls.Add((Control)(object)Rasi01);
		((Control)this).Controls.Add((Control)(object)Rasi12);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)ShapeContainer1);
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Control)this).Name = "Print_Single_page";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Print Single Page";
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView7).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView3).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Print_Single_page_Load(object sender, EventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Control)this).Hide();
	}
}
