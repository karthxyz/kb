using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class KBPrediciton_Planet : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[DebuggerNonUserCode]
	public KBPrediciton_Planet()
	{
		((Form)this).Load += KBPrediciton_Planet_Load;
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
		((Control)this).SuspendLayout();
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		Size clientSize = new Size(1048, 845);
		((Form)this).ClientSize = clientSize;
		((Control)this).Name = "KBPrediciton_Planet";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "KBPrediciton_Planet";
		((Control)this).ResumeLayout(false);
	}

	private void KBPrediciton_Planet_Load(object sender, EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected O, but got Unknown
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		modGlobal.assignGlobal_SMtamil();
		KalachakraPredictation.PredictionTamil();
		FlowLayoutPanel val = new FlowLayoutPanel();
		((ScrollableControl)val).AutoScroll = true;
		Label val2 = new Label();
		val2.AutoSize = true;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(10, 5, 5, 10);
		((Control)val2).Padding = padding;
		val2.Text = "Baskara Kalachakra Prediction - Planets";
		((Control)val2).Font = new Font("Arial", 15f, (FontStyle)1);
		((Control)val).Controls.Add((Control)(object)val2);
		int num = 1;
		checked
		{
			int num6;
			int num5;
			Size maximumSize;
			do
			{
				int num2 = 0;
				int num4;
				do
				{
					int num3 = MyProject.Forms.FrmMain.incHouse[num2];
					if (num3 == num)
					{
						Label val3 = new Label();
						maximumSize = new Size(1000, 0);
						((Control)val3).MaximumSize = maximumSize;
						val3.AutoSize = true;
						((Padding)(ref padding))._002Ector(5, 5, 5, 5);
						((Control)val3).Padding = padding;
						((Control)val3).Font = new Font("SM-TAMIL-17", 12f, (FontStyle)1);
						((Control)val3).ForeColor = Color.Brown;
						Label val4 = val3;
						val4.Text = val4.Text + ModFunc.kp_PlanetName(num2, 0.0) + "-" + ModHpFunc.hp_FormalDegSh(MyProject.Forms.FrmMain.pPos[num2]) + "-" + Strings.Format((object)MyProject.Forms.FrmMain.incHouse[num2], "") + "-" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(MyProject.Forms.FrmMain.pPos[num2], isDasa: false), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(MyProject.Forms.FrmMain.pPos[num2], isDasa: false), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.pPos[num2], isSubSub: false)), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.pPos[num2], isSubSub: true)), 0.0) + "\r\n\r\n";
						((Control)val).Controls.Add((Control)(object)val3);
						Label val5 = new Label();
						maximumSize = new Size(1000, 0);
						((Control)val5).MaximumSize = maximumSize;
						val5.AutoSize = true;
						((Padding)(ref padding))._002Ector(5, 5, 5, 5);
						((Control)val5).Padding = padding;
						((Control)val5).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
						val4 = val5;
						val4.Text += KalachakraPredictation.PlanetKaraga[num2, MyProject.Forms.FrmMain.incHouse[num2] - 1];
						((Control)val).Controls.Add((Control)(object)val5);
						Label val6 = new Label();
						maximumSize = new Size(1000, 0);
						((Control)val6).MaximumSize = maximumSize;
						val6.AutoSize = true;
						((Padding)(ref padding))._002Ector(5, 5, 5, 5);
						((Control)val6).Padding = padding;
						((Control)val6).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
						val6.Text = KalachakraPredictation.NeerNilaNeru[KalachakraPredictation.ElementPID[ModFunc.kp_RashiInt(MyProject.Forms.FrmMain.pPos[num2])], num - 1];
						((Control)val).Controls.Add((Control)(object)val6);
						Label val7 = new Label();
						maximumSize = new Size(1000, 0);
						((Control)val7).MaximumSize = maximumSize;
						val7.AutoSize = true;
						((Padding)(ref padding))._002Ector(5, 5, 5, 5);
						((Control)val7).Padding = padding;
						((Control)val7).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
						val7.Text = KalachakraPredictation.SaramSthra[KalachakraPredictation.MobilityPID[ModFunc.kp_RashiInt(MyProject.Forms.FrmMain.pPos[num2])], num - 1];
						((Control)val).Controls.Add((Control)(object)val7);
					}
					num2++;
					num4 = num2;
					num5 = 8;
				}
				while (num4 <= num5);
				num++;
				num6 = num;
				num5 = 12;
			}
			while (num6 <= num5);
			((Control)this).Controls.Add((Control)(object)val);
			val.FlowDirection = (FlowDirection)1;
			((ScrollableControl)val).AutoScroll = true;
			((Panel)val).AutoSize = true;
			val.WrapContents = false;
			((Control)val).Dock = (DockStyle)5;
			((Panel)val).AutoSizeMode = (AutoSizeMode)0;
			maximumSize = new Size(1245, 30);
			((Control)val).Size = maximumSize;
		}
	}
}
