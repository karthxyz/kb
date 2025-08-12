using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowsApplication1;

public class CustomTitleBar : MenuStrip
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private ToolStripMenuItem CloseButton;

	private ToolStripMenuItem MaximizeButton;

	private ToolStripMenuItem MinimizeButton;

	private ToolStripLabel IconLabel;

	private ToolStripLabel TextLabel;

	private const int TPM_LEFTBUTTON = 0;

	private const int TPM_RIGHTBUTTON = 2;

	private const int TPM_RETURNCMD = 256;

	private const int WM_SYSCOMMAND = 274;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HT_CAPTION = 2;

	public CustomTitleBar()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		CloseButton = new ToolStripMenuItem();
		MaximizeButton = new ToolStripMenuItem();
		MinimizeButton = new ToolStripMenuItem();
		IconLabel = new ToolStripLabel();
		TextLabel = new ToolStripLabel();
		((ToolStripItem)IconLabel).Alignment = (ToolStripItemAlignment)0;
		((ToolStripItem)IconLabel).AutoSize = false;
		((ToolStripItem)IconLabel).Name = "IconLabel";
		ToolStripLabel iconLabel = IconLabel;
		Size size = new Size(64, 64);
		((ToolStripItem)iconLabel).Size = size;
		((ToolStripItem)IconLabel).Text = "";
		((ToolStripItem)TextLabel).Alignment = (ToolStripItemAlignment)0;
		((ToolStripItem)TextLabel).AutoSize = true;
		((ToolStripItem)TextLabel).Name = "TextLabel";
		((ToolStripItem)TextLabel).Text = "";
		((ToolStripItem)CloseButton).Alignment = (ToolStripItemAlignment)1;
		((ToolStripItem)CloseButton).AutoSize = false;
		((ToolStripItem)CloseButton).Name = "CloseButton";
		ToolStripMenuItem closeButton = CloseButton;
		size = new Size(64, 64);
		((ToolStripItem)closeButton).Size = size;
		((ToolStripItem)CloseButton).Text = "✕";
		((ToolStripItem)CloseButton).Click += CloseButton_Click;
		((ToolStripItem)MaximizeButton).Alignment = (ToolStripItemAlignment)1;
		((ToolStripItem)MaximizeButton).AutoSize = false;
		((ToolStripItem)MaximizeButton).Name = "MaximizeButton";
		ToolStripMenuItem maximizeButton = MaximizeButton;
		size = new Size(64, 64);
		((ToolStripItem)maximizeButton).Size = size;
		((ToolStripItem)MaximizeButton).Text = "⬜";
		((ToolStripItem)MaximizeButton).Click += MaximizeButton_Click;
		((ToolStripItem)MinimizeButton).Alignment = (ToolStripItemAlignment)1;
		((ToolStripItem)MinimizeButton).AutoSize = false;
		((ToolStripItem)MinimizeButton).Name = "MinimizeButton";
		ToolStripMenuItem minimizeButton = MinimizeButton;
		size = new Size(64, 64);
		((ToolStripItem)minimizeButton).Size = size;
		((ToolStripItem)MinimizeButton).Text = "―";
		((ToolStripItem)MinimizeButton).Click += MinimizeButton_Click;
		((MenuStrip)this).GripStyle = (ToolStripGripStyle)0;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(1);
		((Control)this).Padding = padding;
		size = new Size(32, 32);
		((ToolStrip)this).ImageScalingSize = size;
		((ToolStrip)this).AutoSize = true;
		((ToolStrip)this).Dock = (DockStyle)1;
		((ToolStrip)this).TabStop = false;
		((ToolStrip)this).Items.Add((ToolStripItem)(object)IconLabel);
		((ToolStrip)this).Items.Add((ToolStripItem)(object)TextLabel);
		((ToolStrip)this).Items.Add((ToolStripItem)(object)CloseButton);
		((ToolStrip)this).Items.Add((ToolStripItem)(object)MaximizeButton);
		((ToolStrip)this).Items.Add((ToolStripItem)(object)MinimizeButton);
	}

	private void MinimizeButton_Click(object sender, EventArgs e)
	{
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			val.WindowState = (FormWindowState)1;
		}
	}

	private void MaximizeButton_Click(object sender, EventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			if ((int)val.WindowState == 0)
			{
				val.WindowState = (FormWindowState)2;
			}
			else if ((int)val.WindowState == 2)
			{
				val.WindowState = (FormWindowState)0;
			}
		}
	}

	private void CloseButton_Click(object sender, EventArgs e)
	{
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			val.Close();
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		((ToolStrip)this).OnMouseDown(e);
		Form val = ((Control)this).FindForm();
		if (val == null)
		{
			return;
		}
		if ((int)e.Button == 1048576)
		{
			if ((e.Clicks == 1 && e.Location.X < ((ToolStripItem)MinimizeButton).Bounds.X && e.Location.X > ((ToolStripItem)IconLabel).Bounds.Right) ? true : false)
			{
				ReleaseCapture();
				SendMessage(((Control)val).Handle, 161, 2, 0);
			}
		}
		else if ((int)e.Button == 2097152)
		{
			IntPtr systemMenu = GetSystemMenu(((Control)val).Handle, bRevert: false);
			int num = TrackPopupMenu(systemMenu, 258, Control.MousePosition.X, Control.MousePosition.Y, (int)IntPtr.Zero, ((Control)val).Handle, IntPtr.Zero);
			if (num > 0)
			{
				SendMessage(((Control)val).Handle, 274, num, (int)IntPtr.Zero);
			}
		}
	}

	protected override void OnMouseDoubleClick(MouseEventArgs e)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		((Control)this).OnMouseDoubleClick(e);
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			if (e.X < ((ToolStripItem)IconLabel).Bounds.Right)
			{
				val.Close();
			}
			else if ((int)val.WindowState == 0)
			{
				val.WindowState = (FormWindowState)2;
			}
			else if ((int)val.WindowState == 2)
			{
				val.WindowState = (FormWindowState)0;
			}
		}
	}

	protected override void OnParentChanged(EventArgs e)
	{
		((Control)this).OnParentChanged(e);
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			UpdateIcon();
			UpdateText();
			((Control)val).TextChanged += Parent_TextChanged;
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		((ToolStrip)this).OnHandleCreated(e);
		UpdateIcon();
		UpdateText();
	}

	private void Parent_TextChanged(object sender, EventArgs e)
	{
		UpdateText();
	}

	private void UpdateIcon()
	{
		Form val = ((Control)this).FindForm();
		if (val != null && val.Icon != null)
		{
			((ToolStripItem)IconLabel).Image = (Image)(object)val.Icon.ToBitmap();
		}
	}

	private void UpdateText()
	{
		Form val = ((Control)this).FindForm();
		if (val != null)
		{
			((ToolStripItem)TextLabel).Text = val.Text;
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

	[DllImport("user32.dll")]
	private static extern int TrackPopupMenu(IntPtr hMenu, int uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

	[DllImport("User32")]
	private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

	[DllImport("User32")]
	private static extern bool ReleaseCapture();
}
