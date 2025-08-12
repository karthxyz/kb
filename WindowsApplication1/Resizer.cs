#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

public class Resizer
{
	private struct ControlInfo
	{
		public string name;

		public string parentName;

		public double leftOffsetPercent;

		public double topOffsetPercent;

		public double heightPercent;

		public int originalHeight;

		public int originalWidth;

		public double widthPercent;

		public float originalFontSize;
	}

	private Dictionary<string, ControlInfo> ctrlDict;

	public Resizer()
	{
		ctrlDict = new Dictionary<string, ControlInfo>();
	}

	public void FindAllControls(Control thisCtrl)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		foreach (Control control in thisCtrl.Controls)
		{
			Control val = control;
			try
			{
				if (!Information.IsNothing((object)val.Parent))
				{
					int height = val.Parent.Height;
					int width = val.Parent.Width;
					ControlInfo value = default(ControlInfo);
					value.name = val.Name;
					value.parentName = val.Parent.Name;
					value.topOffsetPercent = Convert.ToDouble(val.Top) / Convert.ToDouble(height);
					value.leftOffsetPercent = Convert.ToDouble(val.Left) / Convert.ToDouble(width);
					value.heightPercent = Convert.ToDouble(val.Height) / Convert.ToDouble(height);
					value.widthPercent = Convert.ToDouble(val.Width) / Convert.ToDouble(width);
					value.originalFontSize = val.Font.Size;
					value.originalHeight = val.Height;
					value.originalWidth = val.Width;
					ctrlDict.Add(value.name, value);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Debug.Print(ex2.Message);
				ProjectData.ClearProjectError();
			}
			if (((ArrangedElementCollection)val.Controls).Count > 0)
			{
				FindAllControls(val);
			}
		}
	}

	public void ResizeAllControls(Control thisCtrl)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		checked
		{
			foreach (Control control in thisCtrl.Controls)
			{
				Control val = control;
				try
				{
					if (!Information.IsNothing((object)val.Parent))
					{
						int height = val.Parent.Height;
						int width = val.Parent.Width;
						ControlInfo value = default(ControlInfo);
						bool flag = false;
						try
						{
							if (ctrlDict.TryGetValue(val.Name, out value))
							{
								val.SetBounds((int)Math.Round(Conversion.Int((double)width * value.leftOffsetPercent)), (int)Math.Round(Conversion.Int((double)height * value.topOffsetPercent)), (int)Math.Round(Conversion.Int((double)width * value.widthPercent)), (int)Math.Round(Conversion.Int((double)height * value.heightPercent)));
							}
						}
						catch (Exception projectError)
						{
							ProjectData.SetProjectError(projectError);
							ProjectData.ClearProjectError();
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				if (((ArrangedElementCollection)val.Controls).Count > 0)
				{
					ResizeAllControls(val);
				}
			}
		}
	}
}
