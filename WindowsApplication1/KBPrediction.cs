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
public class KBPrediction : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[DebuggerNonUserCode]
	public KBPrediction()
	{
		((Form)this).Load += KBPrediction_Load;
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
		((Form)this).AutoScroll = true;
		Size clientSize = new Size(1048, 845);
		((Form)this).ClientSize = clientSize;
		((Control)this).Name = "KBPrediction";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "KBPrediction";
		((Control)this).ResumeLayout(false);
	}

	private void KBPrediction_Load(object sender, EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Expected O, but got Unknown
		modGlobal.assignGlobal_SMtamil();
		KalachakraPredictation.PredictionTamil();
		FlowLayoutPanel val = new FlowLayoutPanel();
		((ScrollableControl)val).AutoScroll = true;
		Label val2 = new Label();
		val2.AutoSize = true;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(10, 5, 5, 10);
		((Control)val2).Padding = padding;
		val2.Text = "Baskara Kalachakra Prediction - Cuspal Position";
		((Control)val2).Font = new Font("Arial", 15f, (FontStyle)1);
		((Control)val).Controls.Add((Control)(object)val2);
		int num = 0;
		checked
		{
			int num2;
			int num3;
			Size maximumSize;
			do
			{
				Label val3 = new Label();
				val3.AutoSize = true;
				((Padding)(ref padding))._002Ector(5, 5, 5, 5);
				((Control)val3).Padding = padding;
				((Control)val3).Font = new Font("SM-TAMIL-17", 12f, (FontStyle)1);
				((Control)val3).ForeColor = Color.Blue;
				val3.Text = Strings.Format((object)(num + 1), "00") + "-" + ModHpFunc.hp_FormalDegSh(MyProject.Forms.FrmMain.hcus[num]) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(MyProject.Forms.FrmMain.hcus[num], isDasa: false), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(MyProject.Forms.FrmMain.hcus[num], isDasa: false), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.hcus[num], isSubSub: false)), 0.0) + "-" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.hcus[num], isSubSub: true)), 0.0);
				((Control)val).Controls.Add((Control)(object)val3);
				Label val4 = new Label();
				maximumSize = new Size(1000, 0);
				((Control)val4).MaximumSize = maximumSize;
				val4.AutoSize = true;
				((Padding)(ref padding))._002Ector(5, 5, 5, 5);
				((Control)val4).Padding = padding;
				((Control)val4).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
				val4.Text = KalachakraPredictation.Cusp12[num, 0] + "\r\n" + KalachakraPredictation.Cusp12[num, 1];
				((Control)val).Controls.Add((Control)(object)val4);
				Label val5 = new Label();
				maximumSize = new Size(1000, 0);
				((Control)val5).MaximumSize = maximumSize;
				val5.AutoSize = true;
				((Padding)(ref padding))._002Ector(5, 5, 5, 5);
				((Control)val5).Padding = padding;
				((Control)val5).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
				val5.Text = KalachakraPredictation.BhavaKaraga[ModFunc.kp_RashiInt(MyProject.Forms.FrmMain.hcus[num]), num];
				((Control)val).Controls.Add((Control)(object)val5);
				Label val6 = new Label();
				maximumSize = new Size(1000, 0);
				((Control)val6).MaximumSize = maximumSize;
				val6.AutoSize = true;
				((Padding)(ref padding))._002Ector(5, 5, 5, 5);
				((Control)val6).Padding = padding;
				((Control)val6).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
				val6.Text = KalachakraPredictation.NeerNilaNeru[KalachakraPredictation.ElementPID[ModFunc.kp_RashiInt(MyProject.Forms.FrmMain.hcus[num])], num];
				((Control)val).Controls.Add((Control)(object)val6);
				Label val7 = new Label();
				maximumSize = new Size(1000, 0);
				((Control)val7).MaximumSize = maximumSize;
				val7.AutoSize = true;
				if (num == 11)
				{
					((Padding)(ref padding))._002Ector(5, 5, 5, 20);
					((Control)val7).Padding = padding;
				}
				else
				{
					((Padding)(ref padding))._002Ector(5, 5, 5, 5);
					((Control)val7).Padding = padding;
				}
				((Control)val7).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
				val7.Text = KalachakraPredictation.SaramSthra[KalachakraPredictation.MobilityPID[ModFunc.kp_RashiInt(MyProject.Forms.FrmMain.hcus[num])], num];
				((Control)val).Controls.Add((Control)(object)val7);
				num++;
				num2 = num;
				num3 = 11;
			}
			while (num2 <= num3);
			((Control)this).Controls.Add((Control)(object)val);
			val.FlowDirection = (FlowDirection)1;
			((ScrollableControl)val).AutoScroll = true;
			((Panel)val).AutoSize = true;
			((Control)val).Dock = (DockStyle)5;
			((Panel)val).AutoSizeMode = (AutoSizeMode)0;
			maximumSize = new Size(1245, 30);
			((Control)val).Size = maximumSize;
		}
	}
}
