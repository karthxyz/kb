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
public class Chart : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BAVA07")]
	private Label _BAVA07;

	[AccessedThroughProperty("BAVA06")]
	private Label _BAVA06;

	[AccessedThroughProperty("BAVA08")]
	private Label _BAVA08;

	[AccessedThroughProperty("BAVA09")]
	private Label _BAVA09;

	[AccessedThroughProperty("BAVA05")]
	private Label _BAVA05;

	[AccessedThroughProperty("BAVA04")]
	private Label _BAVA04;

	[AccessedThroughProperty("BAVA10")]
	private Label _BAVA10;

	[AccessedThroughProperty("BAVA11")]
	private Label _BAVA11;

	[AccessedThroughProperty("BAVA02")]
	private Label _BAVA02;

	[AccessedThroughProperty("BAVA03")]
	private Label _BAVA03;

	[AccessedThroughProperty("BAVA01")]
	private Label _BAVA01;

	[AccessedThroughProperty("BAVA12")]
	private Label _BAVA12;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Nov07")]
	private Label _Nov07;

	[AccessedThroughProperty("Nov06")]
	private Label _Nov06;

	[AccessedThroughProperty("Nov08")]
	private Label _Nov08;

	[AccessedThroughProperty("Nov09")]
	private Label _Nov09;

	[AccessedThroughProperty("Nov05")]
	private Label _Nov05;

	[AccessedThroughProperty("Nov04")]
	private Label _Nov04;

	[AccessedThroughProperty("Nov10")]
	private Label _Nov10;

	[AccessedThroughProperty("Nov11")]
	private Label _Nov11;

	[AccessedThroughProperty("Nov02")]
	private Label _Nov02;

	[AccessedThroughProperty("Nov03")]
	private Label _Nov03;

	[AccessedThroughProperty("Nov01")]
	private Label _Nov01;

	[AccessedThroughProperty("Nav12")]
	private Label _Nav12;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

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

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("PrintForm1")]
	private PrintForm _PrintForm1;

	[AccessedThroughProperty("ShapeContainer1")]
	private ShapeContainer _ShapeContainer1;

	[AccessedThroughProperty("LineShape1")]
	private LineShape _LineShape1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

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

	internal virtual Label BAVA07
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA07 = value;
		}
	}

	internal virtual Label BAVA06
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA06 = value;
		}
	}

	internal virtual Label BAVA08
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA08 = value;
		}
	}

	internal virtual Label BAVA09
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA09 = value;
		}
	}

	internal virtual Label BAVA05
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA05 = value;
		}
	}

	internal virtual Label BAVA04
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA04 = value;
		}
	}

	internal virtual Label BAVA10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA10 = value;
		}
	}

	internal virtual Label BAVA11
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA11 = value;
		}
	}

	internal virtual Label BAVA02
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA02 = value;
		}
	}

	internal virtual Label BAVA03
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA03 = value;
		}
	}

	internal virtual Label BAVA01
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA01 = value;
		}
	}

	internal virtual Label BAVA12
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA12 = value;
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
			_Button1 = value;
		}
	}

	internal virtual Label Nov07
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov07 = value;
		}
	}

	internal virtual Label Nov06
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov06 = value;
		}
	}

	internal virtual Label Nov08
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov08 = value;
		}
	}

	internal virtual Label Nov09
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov09 = value;
		}
	}

	internal virtual Label Nov05
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov05 = value;
		}
	}

	internal virtual Label Nov04
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov04 = value;
		}
	}

	internal virtual Label Nov10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov10 = value;
		}
	}

	internal virtual Label Nov11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov11 = value;
		}
	}

	internal virtual Label Nov02
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov02 = value;
		}
	}

	internal virtual Label Nov03
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov03 = value;
		}
	}

	internal virtual Label Nov01
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov01 = value;
		}
	}

	internal virtual Label Nav12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nav12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nav12 = value;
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

	internal virtual LineShape LineShape1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LineShape1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LineShape1 = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button2_Click_1;
			if (_Button2 != null)
			{
				((Control)_Button2).Click -= eventHandler;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				((Control)_Button2).Click += eventHandler;
			}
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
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

	[DebuggerNonUserCode]
	public Chart()
	{
		((Form)this).Load += Chart_Load;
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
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
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected O, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected O, but got Unknown
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected O, but got Unknown
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected O, but got Unknown
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Expected O, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected O, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Expected O, but got Unknown
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected O, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Expected O, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected O, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Expected O, but got Unknown
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected O, but got Unknown
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Expected O, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected O, but got Unknown
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Expected O, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected O, but got Unknown
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected O, but got Unknown
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Expected O, but got Unknown
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected O, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected O, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected O, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Expected O, but got Unknown
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Expected O, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected O, but got Unknown
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected O, but got Unknown
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Expected O, but got Unknown
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Expected O, but got Unknown
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Expected O, but got Unknown
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected O, but got Unknown
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Expected O, but got Unknown
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Expected O, but got Unknown
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Expected O, but got Unknown
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a91: Expected O, but got Unknown
		//IL_0b26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Expected O, but got Unknown
		//IL_0bc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcf: Expected O, but got Unknown
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Expected O, but got Unknown
		//IL_0d70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Expected O, but got Unknown
		//IL_0e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Expected O, but got Unknown
		//IL_0ed6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee0: Expected O, but got Unknown
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Expected O, but got Unknown
		//IL_1035: Unknown result type (might be due to invalid IL or missing references)
		//IL_103f: Expected O, but got Unknown
		//IL_10e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ef: Expected O, but got Unknown
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_119f: Expected O, but got Unknown
		//IL_1241: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Expected O, but got Unknown
		//IL_12ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f7: Expected O, but got Unknown
		//IL_138f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1399: Expected O, but got Unknown
		//IL_143e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1448: Expected O, but got Unknown
		//IL_14e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f1: Expected O, but got Unknown
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1599: Expected O, but got Unknown
		//IL_164f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1659: Expected O, but got Unknown
		//IL_172e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1738: Expected O, but got Unknown
		//IL_17ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f8: Expected O, but got Unknown
		//IL_18c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d0: Expected O, but got Unknown
		//IL_1969: Unknown result type (might be due to invalid IL or missing references)
		//IL_1973: Expected O, but got Unknown
		//IL_1a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a19: Expected O, but got Unknown
		//IL_1ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abf: Expected O, but got Unknown
		//IL_1b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b62: Expected O, but got Unknown
		//IL_1bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c04: Expected O, but got Unknown
		//IL_1ca0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1caa: Expected O, but got Unknown
		//IL_1d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4d: Expected O, but got Unknown
		//IL_1de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1def: Expected O, but got Unknown
		//IL_1e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8e: Expected O, but got Unknown
		//IL_1f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f30: Expected O, but got Unknown
		//IL_1fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd2: Expected O, but got Unknown
		//IL_2067: Unknown result type (might be due to invalid IL or missing references)
		//IL_2071: Expected O, but got Unknown
		//IL_2118: Unknown result type (might be due to invalid IL or missing references)
		//IL_2122: Expected O, but got Unknown
		//IL_21ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2209: Expected O, but got Unknown
		//IL_22bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c6: Expected O, but got Unknown
		//IL_25c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_25d0: Expected O, but got Unknown
		//IL_265c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2666: Expected O, but got Unknown
		//IL_2702: Unknown result type (might be due to invalid IL or missing references)
		//IL_270c: Expected O, but got Unknown
		//IL_27a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b0: Expected O, but got Unknown
		//IL_28ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f8: Expected O, but got Unknown
		//IL_29af: Unknown result type (might be due to invalid IL or missing references)
		//IL_29b9: Expected O, but got Unknown
		//IL_2e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e0a: Expected O, but got Unknown
		//IL_2e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_2faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fb9: Expected O, but got Unknown
		//IL_321a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3224: Expected O, but got Unknown
		components = new Container();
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Chart));
		DataGridViewCellStyle val13 = new DataGridViewCellStyle();
		Label2 = new Label();
		BAVA07 = new Label();
		BAVA06 = new Label();
		BAVA08 = new Label();
		BAVA09 = new Label();
		BAVA05 = new Label();
		BAVA04 = new Label();
		BAVA10 = new Label();
		BAVA11 = new Label();
		BAVA02 = new Label();
		BAVA03 = new Label();
		BAVA01 = new Label();
		BAVA12 = new Label();
		Button1 = new Button();
		Nov07 = new Label();
		Nov06 = new Label();
		Nov08 = new Label();
		Nov09 = new Label();
		Nov05 = new Label();
		Nov04 = new Label();
		Nov10 = new Label();
		Nov11 = new Label();
		Nov02 = new Label();
		Nov03 = new Label();
		Nov01 = new Label();
		Nav12 = new Label();
		Label6 = new Label();
		DataGridView3 = new DataGridView();
		Label4 = new Label();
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
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		Column19 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		Label5 = new Label();
		Label8 = new Label();
		Label9 = new Label();
		DataGridView4 = new DataGridView();
		Column2 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		PrintForm1 = new PrintForm(components);
		LineShape1 = new LineShape();
		ShapeContainer1 = new ShapeContainer();
		Button2 = new Button();
		Label1 = new Label();
		GroupBox1 = new GroupBox();
		Label3 = new Label();
		GroupBox2 = new GroupBox();
		GroupBox3 = new GroupBox();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView3).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)Label2).BackColor = Color.White;
		Label2.BorderStyle = (BorderStyle)1;
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label = Label2;
		Point location = new Point(87, 53);
		((Control)label).Location = location;
		((Control)Label2).Name = "Label2";
		Label label2 = Label2;
		Size size = new Size(170, 104);
		((Control)label2).Size = size;
		((Control)Label2).TabIndex = 123;
		Label2.TextAlign = (ContentAlignment)32;
		((Control)BAVA07).BackColor = Color.White;
		BAVA07.BorderStyle = (BorderStyle)1;
		((Control)BAVA07).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA = BAVA07;
		location = new Point(172, 157);
		((Control)bAVA).Location = location;
		((Control)BAVA07).Name = "BAVA07";
		Label bAVA2 = BAVA07;
		size = new Size(85, 52);
		((Control)bAVA2).Size = size;
		((Control)BAVA07).TabIndex = 122;
		BAVA07.TextAlign = (ContentAlignment)32;
		((Control)BAVA06).BackColor = Color.White;
		BAVA06.BorderStyle = (BorderStyle)1;
		((Control)BAVA06).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA3 = BAVA06;
		location = new Point(257, 157);
		((Control)bAVA3).Location = location;
		((Control)BAVA06).Name = "BAVA06";
		Label bAVA4 = BAVA06;
		size = new Size(85, 52);
		((Control)bAVA4).Size = size;
		((Control)BAVA06).TabIndex = 121;
		BAVA06.TextAlign = (ContentAlignment)32;
		((Control)BAVA08).BackColor = Color.White;
		BAVA08.BorderStyle = (BorderStyle)1;
		((Control)BAVA08).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA5 = BAVA08;
		location = new Point(87, 157);
		((Control)bAVA5).Location = location;
		((Control)BAVA08).Name = "BAVA08";
		Label bAVA6 = BAVA08;
		size = new Size(85, 52);
		((Control)bAVA6).Size = size;
		((Control)BAVA08).TabIndex = 120;
		BAVA08.TextAlign = (ContentAlignment)32;
		((Control)BAVA09).BackColor = Color.White;
		BAVA09.BorderStyle = (BorderStyle)1;
		((Control)BAVA09).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA7 = BAVA09;
		location = new Point(2, 157);
		((Control)bAVA7).Location = location;
		((Control)BAVA09).Name = "BAVA09";
		Label bAVA8 = BAVA09;
		size = new Size(85, 52);
		((Control)bAVA8).Size = size;
		((Control)BAVA09).TabIndex = 119;
		BAVA09.TextAlign = (ContentAlignment)32;
		((Control)BAVA05).BackColor = Color.White;
		BAVA05.BorderStyle = (BorderStyle)1;
		((Control)BAVA05).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA9 = BAVA05;
		location = new Point(257, 105);
		((Control)bAVA9).Location = location;
		((Control)BAVA05).Name = "BAVA05";
		Label bAVA10 = BAVA05;
		size = new Size(85, 52);
		((Control)bAVA10).Size = size;
		((Control)BAVA05).TabIndex = 118;
		BAVA05.TextAlign = (ContentAlignment)32;
		((Control)BAVA04).BackColor = Color.White;
		BAVA04.BorderStyle = (BorderStyle)1;
		((Control)BAVA04).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA11 = BAVA04;
		location = new Point(257, 53);
		((Control)bAVA11).Location = location;
		((Control)BAVA04).Name = "BAVA04";
		Label bAVA12 = BAVA04;
		size = new Size(85, 52);
		((Control)bAVA12).Size = size;
		((Control)BAVA04).TabIndex = 117;
		BAVA04.TextAlign = (ContentAlignment)32;
		((Control)BAVA10).BackColor = Color.White;
		BAVA10.BorderStyle = (BorderStyle)1;
		((Control)BAVA10).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA13 = BAVA10;
		location = new Point(2, 105);
		((Control)bAVA13).Location = location;
		((Control)BAVA10).Name = "BAVA10";
		Label bAVA14 = BAVA10;
		size = new Size(85, 52);
		((Control)bAVA14).Size = size;
		((Control)BAVA10).TabIndex = 116;
		BAVA10.TextAlign = (ContentAlignment)32;
		((Control)BAVA11).BackColor = Color.White;
		BAVA11.BorderStyle = (BorderStyle)1;
		((Control)BAVA11).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA15 = BAVA11;
		location = new Point(2, 53);
		((Control)bAVA15).Location = location;
		((Control)BAVA11).Name = "BAVA11";
		Label bAVA16 = BAVA11;
		size = new Size(85, 52);
		((Control)bAVA16).Size = size;
		((Control)BAVA11).TabIndex = 115;
		BAVA11.TextAlign = (ContentAlignment)32;
		((Control)BAVA02).BackColor = Color.White;
		BAVA02.BorderStyle = (BorderStyle)1;
		((Control)BAVA02).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA17 = BAVA02;
		location = new Point(172, 1);
		((Control)bAVA17).Location = location;
		((Control)BAVA02).Name = "BAVA02";
		Label bAVA18 = BAVA02;
		size = new Size(85, 52);
		((Control)bAVA18).Size = size;
		((Control)BAVA02).TabIndex = 114;
		BAVA02.TextAlign = (ContentAlignment)32;
		((Control)BAVA03).BackColor = Color.White;
		BAVA03.BorderStyle = (BorderStyle)1;
		((Control)BAVA03).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA19 = BAVA03;
		location = new Point(257, 1);
		((Control)bAVA19).Location = location;
		((Control)BAVA03).Name = "BAVA03";
		Label bAVA20 = BAVA03;
		size = new Size(85, 52);
		((Control)bAVA20).Size = size;
		((Control)BAVA03).TabIndex = 113;
		BAVA03.TextAlign = (ContentAlignment)32;
		((Control)BAVA01).BackColor = Color.White;
		BAVA01.BorderStyle = (BorderStyle)1;
		((Control)BAVA01).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA21 = BAVA01;
		location = new Point(87, 1);
		((Control)bAVA21).Location = location;
		((Control)BAVA01).Name = "BAVA01";
		Label bAVA22 = BAVA01;
		size = new Size(85, 52);
		((Control)bAVA22).Size = size;
		((Control)BAVA01).TabIndex = 112;
		BAVA01.TextAlign = (ContentAlignment)32;
		((Control)BAVA12).BackColor = Color.White;
		BAVA12.BorderStyle = (BorderStyle)1;
		((Control)BAVA12).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA23 = BAVA12;
		location = new Point(2, 1);
		((Control)bAVA23).Location = location;
		((Control)BAVA12).Name = "BAVA12";
		Label bAVA24 = BAVA12;
		size = new Size(85, 52);
		((Control)bAVA24).Size = size;
		((Control)BAVA12).TabIndex = 111;
		BAVA12.TextAlign = (ContentAlignment)32;
		Button button = Button1;
		location = new Point(1050, 42);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 125;
		((ButtonBase)Button1).Text = "Close";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)Nov07).BackColor = Color.White;
		Nov07.BorderStyle = (BorderStyle)1;
		((Control)Nov07).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov07.ImageAlign = (ContentAlignment)1;
		Label nov = Nov07;
		location = new Point(172, 157);
		((Control)nov).Location = location;
		((Control)Nov07).Name = "Nov07";
		Label nov2 = Nov07;
		size = new Size(85, 52);
		((Control)nov2).Size = size;
		((Control)Nov07).TabIndex = 137;
		Nov07.TextAlign = (ContentAlignment)32;
		((Control)Nov06).BackColor = Color.White;
		Nov06.BorderStyle = (BorderStyle)1;
		((Control)Nov06).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov06.ImageAlign = (ContentAlignment)1;
		Label nov3 = Nov06;
		location = new Point(257, 157);
		((Control)nov3).Location = location;
		((Control)Nov06).Name = "Nov06";
		Label nov4 = Nov06;
		size = new Size(85, 52);
		((Control)nov4).Size = size;
		((Control)Nov06).TabIndex = 136;
		Nov06.TextAlign = (ContentAlignment)32;
		((Control)Nov08).BackColor = Color.White;
		Nov08.BorderStyle = (BorderStyle)1;
		((Control)Nov08).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov08.ImageAlign = (ContentAlignment)1;
		Label nov5 = Nov08;
		location = new Point(87, 157);
		((Control)nov5).Location = location;
		((Control)Nov08).Name = "Nov08";
		Label nov6 = Nov08;
		size = new Size(85, 52);
		((Control)nov6).Size = size;
		((Control)Nov08).TabIndex = 135;
		Nov08.TextAlign = (ContentAlignment)32;
		((Control)Nov09).BackColor = Color.White;
		Nov09.BorderStyle = (BorderStyle)1;
		((Control)Nov09).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov09.ImageAlign = (ContentAlignment)1;
		Label nov7 = Nov09;
		location = new Point(2, 157);
		((Control)nov7).Location = location;
		((Control)Nov09).Name = "Nov09";
		Label nov8 = Nov09;
		size = new Size(85, 52);
		((Control)nov8).Size = size;
		((Control)Nov09).TabIndex = 134;
		Nov09.TextAlign = (ContentAlignment)32;
		((Control)Nov05).BackColor = Color.White;
		Nov05.BorderStyle = (BorderStyle)1;
		((Control)Nov05).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov05.ImageAlign = (ContentAlignment)1;
		Label nov9 = Nov05;
		location = new Point(257, 105);
		((Control)nov9).Location = location;
		((Control)Nov05).Name = "Nov05";
		Label nov10 = Nov05;
		size = new Size(85, 52);
		((Control)nov10).Size = size;
		((Control)Nov05).TabIndex = 133;
		Nov05.TextAlign = (ContentAlignment)32;
		((Control)Nov04).BackColor = Color.White;
		Nov04.BorderStyle = (BorderStyle)1;
		((Control)Nov04).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov04.ImageAlign = (ContentAlignment)1;
		Label nov11 = Nov04;
		location = new Point(257, 53);
		((Control)nov11).Location = location;
		((Control)Nov04).Name = "Nov04";
		Label nov12 = Nov04;
		size = new Size(85, 52);
		((Control)nov12).Size = size;
		((Control)Nov04).TabIndex = 132;
		Nov04.TextAlign = (ContentAlignment)32;
		((Control)Nov10).BackColor = Color.White;
		Nov10.BorderStyle = (BorderStyle)1;
		((Control)Nov10).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov10.ImageAlign = (ContentAlignment)1;
		Label nov13 = Nov10;
		location = new Point(2, 105);
		((Control)nov13).Location = location;
		((Control)Nov10).Name = "Nov10";
		Label nov14 = Nov10;
		size = new Size(85, 52);
		((Control)nov14).Size = size;
		((Control)Nov10).TabIndex = 131;
		Nov10.TextAlign = (ContentAlignment)32;
		((Control)Nov11).BackColor = Color.White;
		Nov11.BorderStyle = (BorderStyle)1;
		((Control)Nov11).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov11.ImageAlign = (ContentAlignment)1;
		Label nov15 = Nov11;
		location = new Point(2, 53);
		((Control)nov15).Location = location;
		((Control)Nov11).Name = "Nov11";
		Label nov16 = Nov11;
		size = new Size(85, 52);
		((Control)nov16).Size = size;
		((Control)Nov11).TabIndex = 130;
		Nov11.TextAlign = (ContentAlignment)32;
		((Control)Nov02).BackColor = Color.White;
		Nov02.BorderStyle = (BorderStyle)1;
		((Control)Nov02).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label nov17 = Nov02;
		location = new Point(172, 1);
		((Control)nov17).Location = location;
		((Control)Nov02).Name = "Nov02";
		Label nov18 = Nov02;
		size = new Size(85, 52);
		((Control)nov18).Size = size;
		((Control)Nov02).TabIndex = 129;
		Nov02.TextAlign = (ContentAlignment)32;
		((Control)Nov03).BackColor = Color.White;
		Nov03.BorderStyle = (BorderStyle)1;
		((Control)Nov03).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov03.ImageAlign = (ContentAlignment)1;
		Label nov19 = Nov03;
		location = new Point(257, 1);
		((Control)nov19).Location = location;
		((Control)Nov03).Name = "Nov03";
		Label nov20 = Nov03;
		size = new Size(85, 52);
		((Control)nov20).Size = size;
		((Control)Nov03).TabIndex = 128;
		Nov03.TextAlign = (ContentAlignment)32;
		((Control)Nov01).BackColor = Color.White;
		Nov01.BorderStyle = (BorderStyle)1;
		((Control)Nov01).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov01.ImageAlign = (ContentAlignment)1;
		Label nov21 = Nov01;
		location = new Point(87, 1);
		((Control)nov21).Location = location;
		((Control)Nov01).Name = "Nov01";
		Label nov22 = Nov01;
		size = new Size(85, 52);
		((Control)nov22).Size = size;
		((Control)Nov01).TabIndex = 127;
		Nov01.TextAlign = (ContentAlignment)32;
		((Control)Nav12).BackColor = Color.White;
		Nav12.BorderStyle = (BorderStyle)1;
		((Control)Nav12).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nav12.ImageAlign = (ContentAlignment)1;
		Label nav = Nav12;
		location = new Point(2, 1);
		((Control)nav).Location = location;
		((Control)Nav12).Name = "Nav12";
		Label nav2 = Nav12;
		size = new Size(85, 52);
		((Control)nav2).Size = size;
		((Control)Nav12).TabIndex = 126;
		Nav12.TextAlign = (ContentAlignment)32;
		((Control)Label6).BackColor = Color.White;
		Label6.BorderStyle = (BorderStyle)1;
		((Control)Label6).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label6.ImageAlign = (ContentAlignment)1;
		Label label3 = Label6;
		location = new Point(87, 53);
		((Control)label3).Location = location;
		((Control)Label6).Name = "Label6";
		Label label4 = Label6;
		size = new Size(170, 104);
		((Control)label4).Size = size;
		((Control)Label6).TabIndex = 138;
		Label6.TextAlign = (ContentAlignment)32;
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.BackgroundColor = SystemColors.ButtonHighlight;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = Color.Black;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView3.ColumnHeadersDefaultCellStyle = val;
		DataGridView3.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)Column21,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)Column18
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = Color.Black;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView3.DefaultCellStyle = val2;
		DataGridView3.GridColor = Color.FromArgb(255, 224, 192);
		DataGridView dataGridView = DataGridView3;
		location = new Point(712, 278);
		((Control)dataGridView).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Control;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.WindowText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = Color.White;
		val3.WrapMode = (DataGridViewTriState)1;
		DataGridView3.RowHeadersDefaultCellStyle = val3;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowTemplate.Height = 16;
		DataGridView3.ScrollBars = (ScrollBars)0;
		DataGridView3.SelectionMode = (DataGridViewSelectionMode)0;
		DataGridView dataGridView2 = DataGridView3;
		size = new Size(315, 205);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView3).TabIndex = 140;
		((Control)Label4).BackColor = Color.White;
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label5 = Label4;
		location = new Point(90, 107);
		((Control)label5).Location = location;
		((Control)Label4).Name = "Label4";
		Label label6 = Label4;
		size = new Size(172, 25);
		((Control)label6).Size = size;
		((Control)Label4).TabIndex = 153;
		Label4.TextAlign = (ContentAlignment)32;
		((Control)Rasi07).BackColor = Color.White;
		Rasi07.BorderStyle = (BorderStyle)1;
		((Control)Rasi07).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi = Rasi07;
		location = new Point(176, 316);
		((Control)rasi).Location = location;
		((Control)Rasi07).Name = "Rasi07";
		Label rasi2 = Rasi07;
		size = new Size(87, 105);
		((Control)rasi2).Size = size;
		((Control)Rasi07).TabIndex = 152;
		Rasi07.TextAlign = (ContentAlignment)32;
		((Control)Rasi06).BackColor = Color.White;
		Rasi06.BorderStyle = (BorderStyle)1;
		((Control)Rasi06).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi3 = Rasi06;
		location = new Point(263, 316);
		((Control)rasi3).Location = location;
		((Control)Rasi06).Name = "Rasi06";
		Label rasi4 = Rasi06;
		size = new Size(87, 105);
		((Control)rasi4).Size = size;
		((Control)Rasi06).TabIndex = 151;
		Rasi06.TextAlign = (ContentAlignment)32;
		((Control)Rasi08).BackColor = Color.White;
		Rasi08.BorderStyle = (BorderStyle)1;
		((Control)Rasi08).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi5 = Rasi08;
		location = new Point(89, 316);
		((Control)rasi5).Location = location;
		((Control)Rasi08).Name = "Rasi08";
		Label rasi6 = Rasi08;
		size = new Size(87, 105);
		((Control)rasi6).Size = size;
		((Control)Rasi08).TabIndex = 150;
		Rasi08.TextAlign = (ContentAlignment)32;
		((Control)Rasi09).BackColor = Color.White;
		Rasi09.BorderStyle = (BorderStyle)1;
		((Control)Rasi09).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi7 = Rasi09;
		location = new Point(2, 316);
		((Control)rasi7).Location = location;
		((Control)Rasi09).Name = "Rasi09";
		Label rasi8 = Rasi09;
		size = new Size(87, 105);
		((Control)rasi8).Size = size;
		((Control)Rasi09).TabIndex = 149;
		Rasi09.TextAlign = (ContentAlignment)32;
		((Control)Rasi05).BackColor = Color.White;
		Rasi05.BorderStyle = (BorderStyle)1;
		((Control)Rasi05).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi9 = Rasi05;
		location = new Point(263, 211);
		((Control)rasi9).Location = location;
		((Control)Rasi05).Name = "Rasi05";
		Label rasi10 = Rasi05;
		size = new Size(87, 105);
		((Control)rasi10).Size = size;
		((Control)Rasi05).TabIndex = 148;
		Rasi05.TextAlign = (ContentAlignment)32;
		((Control)Rasi04).BackColor = Color.White;
		Rasi04.BorderStyle = (BorderStyle)1;
		((Control)Rasi04).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi11 = Rasi04;
		location = new Point(263, 106);
		((Control)rasi11).Location = location;
		((Control)Rasi04).Name = "Rasi04";
		Label rasi12 = Rasi04;
		size = new Size(87, 105);
		((Control)rasi12).Size = size;
		((Control)Rasi04).TabIndex = 147;
		Rasi04.TextAlign = (ContentAlignment)32;
		((Control)Rasi10).BackColor = Color.White;
		Rasi10.BorderStyle = (BorderStyle)1;
		((Control)Rasi10).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi13 = Rasi10;
		location = new Point(2, 211);
		((Control)rasi13).Location = location;
		((Control)Rasi10).Name = "Rasi10";
		Label rasi14 = Rasi10;
		size = new Size(87, 105);
		((Control)rasi14).Size = size;
		((Control)Rasi10).TabIndex = 146;
		Rasi10.TextAlign = (ContentAlignment)32;
		((Control)Rasi11).BackColor = Color.White;
		Rasi11.BorderStyle = (BorderStyle)1;
		((Control)Rasi11).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi15 = Rasi11;
		location = new Point(2, 106);
		((Control)rasi15).Location = location;
		((Control)Rasi11).Name = "Rasi11";
		Label rasi16 = Rasi11;
		size = new Size(87, 105);
		((Control)rasi16).Size = size;
		((Control)Rasi11).TabIndex = 145;
		Rasi11.TextAlign = (ContentAlignment)32;
		((Control)Rasi02).BackColor = Color.White;
		Rasi02.BorderStyle = (BorderStyle)1;
		((Control)Rasi02).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi17 = Rasi02;
		location = new Point(176, 1);
		((Control)rasi17).Location = location;
		((Control)Rasi02).Name = "Rasi02";
		Label rasi18 = Rasi02;
		size = new Size(87, 105);
		((Control)rasi18).Size = size;
		((Control)Rasi02).TabIndex = 144;
		Rasi02.TextAlign = (ContentAlignment)32;
		((Control)Rasi03).BackColor = Color.White;
		Rasi03.BorderStyle = (BorderStyle)1;
		((Control)Rasi03).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi19 = Rasi03;
		location = new Point(263, 1);
		((Control)rasi19).Location = location;
		((Control)Rasi03).Name = "Rasi03";
		Label rasi20 = Rasi03;
		size = new Size(87, 105);
		((Control)rasi20).Size = size;
		((Control)Rasi03).TabIndex = 143;
		Rasi03.TextAlign = (ContentAlignment)32;
		((Control)Rasi01).BackColor = Color.White;
		Rasi01.BorderStyle = (BorderStyle)1;
		((Control)Rasi01).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi21 = Rasi01;
		location = new Point(89, 1);
		((Control)rasi21).Location = location;
		((Control)Rasi01).Name = "Rasi01";
		Label rasi22 = Rasi01;
		size = new Size(87, 105);
		((Control)rasi22).Size = size;
		((Control)Rasi01).TabIndex = 142;
		Rasi01.TextAlign = (ContentAlignment)32;
		((Control)Rasi12).BackColor = Color.White;
		Rasi12.BorderStyle = (BorderStyle)1;
		((Control)Rasi12).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label rasi23 = Rasi12;
		location = new Point(2, 1);
		((Control)rasi23).Location = location;
		((Control)Rasi12).Name = "Rasi12";
		Label rasi24 = Rasi12;
		size = new Size(87, 105);
		((Control)rasi24).Size = size;
		((Control)Rasi12).TabIndex = 141;
		Rasi12.TextAlign = (ContentAlignment)32;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = SystemColors.ButtonHighlight;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = SystemColors.WindowText;
		val4.SelectionBackColor = SystemColors.ControlLightLight;
		val4.SelectionForeColor = SystemColors.HighlightText;
		val4.WrapMode = (DataGridViewTriState)1;
		DataGridView1.ColumnHeadersDefaultCellStyle = val4;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)Column19,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)Column20,
			(DataGridViewColumn)Column13
		});
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Window;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.ControlText;
		val5.SelectionBackColor = SystemColors.ControlLightLight;
		val5.SelectionForeColor = SystemColors.HighlightText;
		val5.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val5;
		DataGridView1.GridColor = Color.FromArgb(255, 255, 192);
		DataGridView dataGridView3 = DataGridView1;
		location = new Point(712, 62);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val6.Alignment = (DataGridViewContentAlignment)16;
		val6.BackColor = SystemColors.Control;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.WindowText;
		val6.SelectionBackColor = SystemColors.ControlLightLight;
		val6.SelectionForeColor = SystemColors.ControlLightLight;
		val6.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val6;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val7.SelectionBackColor = Color.White;
		val7.SelectionForeColor = Color.Black;
		DataGridView1.RowsDefaultCellStyle = val7;
		DataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 192);
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)0;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)0;
		DataGridView dataGridView4 = DataGridView1;
		size = new Size(315, 177);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView1).TabIndex = 154;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val8.SelectionBackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).DefaultCellStyle = val8;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 34;
		((DataGridViewColumn)Column19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column19).FillWeight = 145.2702f;
		((DataGridViewColumn)Column19).HeaderText = "PSig";
		((DataGridViewColumn)Column19).Name = "Column19";
		((DataGridViewColumn)Column19).Width = 50;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).FillWeight = 67.56757f;
		((DataGridViewColumn)Column1).HeaderText = "Oc";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 25;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 34;
		((DataGridViewColumn)Column20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column20).FillWeight = 87.16216f;
		((DataGridViewColumn)Column20).HeaderText = "SLSig";
		((DataGridViewColumn)Column20).Name = "Column20";
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column13).HeaderText = "Oc";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).Width = 24;
		((Control)Label5).BackColor = Color.White;
		Label5.FlatStyle = (FlatStyle)0;
		((Control)Label5).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label7 = Label5;
		location = new Point(44, 37);
		((Control)label7).Location = location;
		((Control)Label5).Name = "Label5";
		Label label8 = Label5;
		size = new Size(862, 19);
		((Control)label8).Size = size;
		((Control)Label5).TabIndex = 159;
		Label5.TextAlign = (ContentAlignment)32;
		((Control)Label8).BackColor = Color.White;
		((Control)Label8).Font = new Font("Microsoft Sans Serif", 8f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label9 = Label8;
		location = new Point(9, 641);
		((Control)label9).Location = location;
		((Control)Label8).Name = "Label8";
		Label label10 = Label8;
		size = new Size(941, 31);
		((Control)label10).Size = size;
		((Control)Label8).TabIndex = 157;
		Label8.TextAlign = (ContentAlignment)32;
		((Control)Label9).BackColor = Color.White;
		Label9.FlatStyle = (FlatStyle)0;
		((Control)Label9).Font = new Font("Microsoft Sans Serif", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label11 = Label9;
		location = new Point(6, 2);
		((Control)label11).Location = location;
		((Control)Label9).Name = "Label9";
		Label label12 = Label9;
		size = new Size(981, 27);
		((Control)label12).Size = size;
		((Control)Label9).TabIndex = 156;
		Label9.TextAlign = (ContentAlignment)32;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Control;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.WindowText;
		val9.SelectionBackColor = SystemColors.Highlight;
		val9.SelectionForeColor = SystemColors.HighlightText;
		val9.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val9;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[16]
		{
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column16,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)Column15
		});
		val10.Alignment = (DataGridViewContentAlignment)16;
		val10.BackColor = SystemColors.Window;
		val10.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val10.ForeColor = SystemColors.ControlText;
		val10.SelectionBackColor = SystemColors.Highlight;
		val10.SelectionForeColor = SystemColors.HighlightText;
		val10.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val10;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 255, 192);
		DataGridView dataGridView5 = DataGridView4;
		location = new Point(6, 494);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val11.Alignment = (DataGridViewContentAlignment)16;
		val11.BackColor = SystemColors.Control;
		val11.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val11.ForeColor = SystemColors.WindowText;
		val11.SelectionBackColor = SystemColors.Highlight;
		val11.SelectionForeColor = SystemColors.HighlightText;
		val11.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val11;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val12.ForeColor = Color.FromArgb(0, 0, 192);
		val12.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val12.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView4.RowsDefaultCellStyle = val12;
		DataGridView4.RowTemplate.Height = 13;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)0;
		DataGridView dataGridView6 = DataGridView4;
		size = new Size(1021, 140);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView4).TabIndex = 166;
		((DataGridViewColumn)Column2).HeaderText = "Bhu";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 32;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column16).HeaderText = "S.Date";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 32;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column3).HeaderText = "S.Date";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column4).HeaderText = "Bhu";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 32;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column5).HeaderText = "S.Date";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column6).HeaderText = "Bhu";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 32;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column7).HeaderText = "S.Date";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column8).HeaderText = "Bhu";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 32;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column9).HeaderText = "S.Date";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column10).HeaderText = "Bhu";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 32;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column11).HeaderText = "S.Date";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column12).HeaderText = "Bhu";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 32;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "S.Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)Column14).HeaderText = "Bhu";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).Width = 32;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column15).HeaderText = "S.Date";
		((DataGridViewColumn)Column15).Name = "Column15";
		PrintForm1.DocumentName = "document";
		PrintForm1.Form = (Form)(object)this;
		PrintForm1.PrintAction = (PrintAction)2;
		PrintForm1.PrinterSettings = (PrinterSettings)componentResourceManager.GetObject("PrintForm1.PrinterSettings");
		PrintForm1.PrintFileName = null;
		((Shape)LineShape1).BorderWidth = 3;
		((Shape)LineShape1).Name = "LineShape1";
		LineShape1.X1 = 12;
		LineShape1.X2 = 949;
		LineShape1.Y1 = 33;
		LineShape1.Y2 = 33;
		ShapeContainer shapeContainer = ShapeContainer1;
		location = new Point(0, 0);
		((Control)shapeContainer).Location = location;
		ShapeContainer shapeContainer2 = ShapeContainer1;
		Padding margin = default(Padding);
		((Padding)(ref margin))._002Ector(0);
		((Control)shapeContainer2).Margin = margin;
		((Control)ShapeContainer1).Name = "ShapeContainer1";
		ShapeContainer1.Shapes.AddRange((Shape[])(object)new Shape[1] { (Shape)LineShape1 });
		ShapeContainer shapeContainer3 = ShapeContainer1;
		size = new Size(1039, 678);
		((Control)shapeContainer3).Size = size;
		((Control)ShapeContainer1).TabIndex = 167;
		((Control)ShapeContainer1).TabStop = false;
		Button button3 = Button2;
		location = new Point(993, 2);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(22, 23);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 168;
		((ButtonBase)Button2).Text = "X";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		((Control)Label1).BackColor = Color.White;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label13 = Label1;
		location = new Point(90, 131);
		((Control)label13).Location = location;
		((Control)Label1).Name = "Label1";
		Label label14 = Label1;
		size = new Size(172, 53);
		((Control)label14).Size = size;
		((Control)Label1).TabIndex = 169;
		Label1.TextAlign = (ContentAlignment)32;
		((Control)GroupBox1).BackColor = Color.Black;
		((Control)GroupBox1).Controls.Add((Control)(object)Label3);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi05);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi07);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi04);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi06);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi08);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi10);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi09);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi11);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi02);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi03);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi01);
		((Control)GroupBox1).Controls.Add((Control)(object)Rasi12);
		((Control)GroupBox1).Controls.Add((Control)(object)Label1);
		((Control)GroupBox1).Controls.Add((Control)(object)Label4);
		GroupBox groupBox = GroupBox1;
		location = new Point(7, 61);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(352, 422);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 170;
		GroupBox1.TabStop = false;
		((Control)Label3).BackColor = Color.White;
		((Control)Label3).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label15 = Label3;
		location = new Point(90, 183);
		((Control)label15).Location = location;
		((Control)Label3).Name = "Label3";
		Label label16 = Label3;
		size = new Size(172, 132);
		((Control)label16).Size = size;
		((Control)Label3).TabIndex = 170;
		Label3.TextAlign = (ContentAlignment)32;
		((Control)GroupBox2).BackColor = Color.Black;
		((Control)GroupBox2).Controls.Add((Control)(object)Label6);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov07);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov06);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov08);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov09);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov05);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov04);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov10);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov11);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov02);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov03);
		((Control)GroupBox2).Controls.Add((Control)(object)Nov01);
		((Control)GroupBox2).Controls.Add((Control)(object)Nav12);
		GroupBox groupBox3 = GroupBox2;
		location = new Point(363, 274);
		((Control)groupBox3).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox4 = GroupBox2;
		size = new Size(344, 210);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 171;
		GroupBox2.TabStop = false;
		((Control)GroupBox3).BackColor = Color.Black;
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA09);
		((Control)GroupBox3).Controls.Add((Control)(object)Label2);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA07);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA06);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA08);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA05);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA04);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA10);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA11);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA02);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA03);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA01);
		((Control)GroupBox3).Controls.Add((Control)(object)BAVA12);
		GroupBox groupBox5 = GroupBox3;
		location = new Point(363, 61);
		((Control)groupBox5).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox6 = GroupBox3;
		size = new Size(344, 210);
		((Control)groupBox6).Size = size;
		((Control)GroupBox3).TabIndex = 172;
		GroupBox3.TabStop = false;
		val13.SelectionBackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).DefaultCellStyle = val13;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 35;
		((DataGridViewColumn)Column21).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column21).HeaderText = "DMS";
		((DataGridViewColumn)Column21).Name = "Column21";
		((DataGridViewColumn)Column21).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Star";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 51;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Stl";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 30;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column17).HeaderText = "amsam";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 40;
		((DataGridViewColumn)Column18).HeaderText = "A/U/N/S";
		((DataGridViewColumn)Column18).Name = "Column18";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.White;
		size = new Size(1039, 678);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)GroupBox3);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)Label5);
		((Control)this).Controls.Add((Control)(object)Label8);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)DataGridView3);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)Label9);
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)ShapeContainer1);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "Chart";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Chart www.baskaraastrology.co.in";
		((ISupportInitialize)DataGridView3).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox3).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}

	private void Button2_Click_1(object sender, EventArgs e)
	{
		((Control)this).Hide();
	}

	private void Chart_Load(object sender, EventArgs e)
	{
	}
}
