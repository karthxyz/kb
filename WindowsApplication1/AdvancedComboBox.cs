using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsApplication1;

internal class AdvancedComboBox : ComboBox
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	public DrawMode DrawMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			DrawMode result = default(DrawMode);
			return result;
		}
		set
		{
		}
	}

	public Color HighlightColor
	{
		get
		{
			Color result = default(Color);
			return result;
		}
		set
		{
		}
	}

	public AdvancedComboBox()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		((ComboBox)this).DrawMode = (DrawMode)1;
		HighlightColor = Color.Gray;
		((ComboBox)this).DrawItem += new DrawItemEventHandler(AdvancedComboBox_DrawItem);
	}

	private void AdvancedComboBox_DrawItem(object sender, DrawItemEventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		if (e.Index >= 0)
		{
			ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
			if ((e.State & 1) == 1)
			{
				e.Graphics.FillRectangle((Brush)new SolidBrush(HighlightColor), e.Bounds);
			}
			else
			{
				e.Graphics.FillRectangle((Brush)new SolidBrush(val.BackColor), e.Bounds);
			}
			Graphics graphics = e.Graphics;
			string? text = val.Items[e.Index].ToString();
			Font font = e.Font;
			SolidBrush val2 = new SolidBrush(val.ForeColor);
			Point point = new Point(e.Bounds.X, e.Bounds.Y);
			graphics.DrawString(text, font, (Brush)val2, (PointF)point);
			e.DrawFocusRectangle();
		}
	}
}
