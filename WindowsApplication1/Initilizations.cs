using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[StandardModule]
internal sealed class Initilizations
{
	public static void SaveGlobals()
	{
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		GlobalVariables.BirthDay = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthDay.Text);
		GlobalVariables.BirthMonth = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthMonth.Text);
		GlobalVariables.BirthYear = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthYear.Text);
		GlobalVariables.BirthHour = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthHour.Text);
		GlobalVariables.BirthMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthMinute.Text);
		GlobalVariables.BirthSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthSecond.Text);
		GlobalVariables.BirthLatitudeDegee = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatDeg.Text);
		GlobalVariables.BirthLatitudeMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatMin.Text);
		GlobalVariables.BirthLatitudeSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatSec.Text);
		GlobalVariables.BirthLatitudeNorthSouth = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		GlobalVariables.BirthLongitudeDegee = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonDeg.Text);
		GlobalVariables.BirthLongitudeMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonMin.Text);
		GlobalVariables.BirthLongitudeSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonSec.Text);
		GlobalVariables.BirthLongitudeEastWest = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		GlobalVariables.BirthTzPM = MyProject.Forms.frmClientInput.TxtTzPM.Text;
		GlobalVariables.BirthTzHH = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzHH.Text);
		GlobalVariables.BirthTzMM = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzMM.Text);
		GlobalVariables.BirthTcPM = MyProject.Forms.frmClientInput.TxtTcPM.Text;
		GlobalVariables.BirthTcHH = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcHH.Text);
		GlobalVariables.BirthTcMM = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcMM.Text);
		GlobalVariables.BirthPlace = MyProject.Forms.frmClientInput.TxtBirthPlace.Text;
		GlobalVariables.RPDay = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtDayCur.Text);
		GlobalVariables.RPMonth = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtMonthCur.Text);
		GlobalVariables.RPYear = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtYearCur.Text);
		GlobalVariables.RPHour = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtHHCur.Text);
		GlobalVariables.RPMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtMMCur.Text);
		GlobalVariables.RPSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtSSCur.Text);
		GlobalVariables.RPLatitudeDegee = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatDeg.Text);
		GlobalVariables.RPLatitudeMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatMin.Text);
		GlobalVariables.RPLatitudeSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatSec.Text);
		GlobalVariables.RPLatitudeNorthSouth = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		GlobalVariables.RPLongitudeDegee = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonDeg.Text);
		GlobalVariables.RPLongitudeMinute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonMin.Text);
		GlobalVariables.RPLongitudeSecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonSec.Text);
		GlobalVariables.RPLongitudeEastWest = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		GlobalVariables.RPTzPM = MyProject.Forms.frmClientInput.TxtTzPM.Text;
		GlobalVariables.RPTzHH = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzHH.Text);
		GlobalVariables.RPTzMM = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzMM.Text);
		GlobalVariables.RPTcPM = MyProject.Forms.frmClientInput.TxtTcPM.Text;
		GlobalVariables.RPTcHH = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcHH.Text);
		GlobalVariables.RPTcMM = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcMM.Text);
		if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectGreater(Conversion.Int((object)MyProject.Forms.frmClientInput.TxtTcHH.Text), (object)0, false), Operators.CompareObjectGreater(Conversion.Int((object)MyProject.Forms.frmClientInput.TxtTcMM.Text), (object)0, false))) && Strings.InStr(GlobalVariables.BirthPlace, "India", (CompareMethod)0) != 0)
		{
			Interaction.MsgBox((object)"Pl change the Time correction value", (MsgBoxStyle)0, (object)null);
		}
	}

	public static void InitilizationTamil()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected O, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Expected O, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Expected O, but got Unknown
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Expected O, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected O, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Expected O, but got Unknown
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected O, but got Unknown
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Expected O, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af0: Expected O, but got Unknown
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b15: Expected O, but got Unknown
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected O, but got Unknown
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Expected O, but got Unknown
		//IL_0b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b84: Expected O, but got Unknown
		//IL_0b9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Expected O, but got Unknown
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Expected O, but got Unknown
		//IL_0be9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Expected O, but got Unknown
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c18: Expected O, but got Unknown
		//IL_0c33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3d: Expected O, but got Unknown
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Expected O, but got Unknown
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Expected O, but got Unknown
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Expected O, but got Unknown
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd1: Expected O, but got Unknown
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Expected O, but got Unknown
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Expected O, but got Unknown
		//IL_0d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Expected O, but got Unknown
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Expected O, but got Unknown
		//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8a: Expected O, but got Unknown
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daf: Expected O, but got Unknown
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd4: Expected O, but got Unknown
		//IL_0def: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Expected O, but got Unknown
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Expected O, but got Unknown
		//IL_0e39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e43: Expected O, but got Unknown
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Expected O, but got Unknown
		//IL_0e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Expected O, but got Unknown
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Expected O, but got Unknown
		//IL_0ecd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Expected O, but got Unknown
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Expected O, but got Unknown
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f21: Expected O, but got Unknown
		//IL_0f3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Expected O, but got Unknown
		//IL_0f61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Expected O, but got Unknown
		//IL_0f86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Expected O, but got Unknown
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Expected O, but got Unknown
		//IL_0fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fda: Expected O, but got Unknown
		//IL_0ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fff: Expected O, but got Unknown
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1024: Expected O, but got Unknown
		//IL_103f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1049: Expected O, but got Unknown
		//IL_1064: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Expected O, but got Unknown
		//IL_1089: Unknown result type (might be due to invalid IL or missing references)
		//IL_1093: Expected O, but got Unknown
		//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b8: Expected O, but got Unknown
		//IL_10d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10dd: Expected O, but got Unknown
		//IL_10f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1102: Expected O, but got Unknown
		//IL_111d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Expected O, but got Unknown
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_114c: Expected O, but got Unknown
		//IL_1167: Unknown result type (might be due to invalid IL or missing references)
		//IL_1171: Expected O, but got Unknown
		//IL_118c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1196: Expected O, but got Unknown
		//IL_11b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bb: Expected O, but got Unknown
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Expected O, but got Unknown
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1205: Expected O, but got Unknown
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_122a: Expected O, but got Unknown
		//IL_1245: Unknown result type (might be due to invalid IL or missing references)
		//IL_124f: Expected O, but got Unknown
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Expected O, but got Unknown
		//IL_128f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1299: Expected O, but got Unknown
		//IL_12b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12be: Expected O, but got Unknown
		//IL_12d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e3: Expected O, but got Unknown
		//IL_12fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1308: Expected O, but got Unknown
		//IL_1323: Unknown result type (might be due to invalid IL or missing references)
		//IL_132d: Expected O, but got Unknown
		//IL_1348: Unknown result type (might be due to invalid IL or missing references)
		//IL_1352: Expected O, but got Unknown
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1377: Expected O, but got Unknown
		//IL_1392: Unknown result type (might be due to invalid IL or missing references)
		//IL_139c: Expected O, but got Unknown
		//IL_13d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_13db: Expected O, but got Unknown
		//IL_1410: Unknown result type (might be due to invalid IL or missing references)
		//IL_141a: Expected O, but got Unknown
		//IL_144f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1459: Expected O, but got Unknown
		//IL_148e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1498: Expected O, but got Unknown
		//IL_14b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Expected O, but got Unknown
		//IL_14db: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e5: Expected O, but got Unknown
		//IL_1604: Unknown result type (might be due to invalid IL or missing references)
		//IL_160e: Expected O, but got Unknown
		//IL_17ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b5: Expected O, but got Unknown
		//IL_1865: Unknown result type (might be due to invalid IL or missing references)
		//IL_186f: Expected O, but got Unknown
		//IL_19b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_19bf: Expected O, but got Unknown
		//IL_1b6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b77: Expected O, but got Unknown
		//IL_1d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2b: Expected O, but got Unknown
		//IL_1d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da0: Expected O, but got Unknown
		//IL_1df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dfd: Expected O, but got Unknown
		//IL_1e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e5a: Expected O, but got Unknown
		//IL_1ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb7: Expected O, but got Unknown
		//IL_1f0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f18: Expected O, but got Unknown
		//IL_2040: Unknown result type (might be due to invalid IL or missing references)
		//IL_204a: Expected O, but got Unknown
		//IL_206e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2078: Expected O, but got Unknown
		//IL_2117: Unknown result type (might be due to invalid IL or missing references)
		//IL_2121: Expected O, but got Unknown
		//IL_21f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fa: Expected O, but got Unknown
		//IL_2299: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a3: Expected O, but got Unknown
		//IL_2369: Unknown result type (might be due to invalid IL or missing references)
		//IL_2373: Expected O, but got Unknown
		//IL_238e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2398: Expected O, but got Unknown
		//IL_23b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_23bd: Expected O, but got Unknown
		//IL_23dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_23e7: Expected O, but got Unknown
		//IL_243a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2444: Expected O, but got Unknown
		//IL_2553: Unknown result type (might be due to invalid IL or missing references)
		//IL_255d: Expected O, but got Unknown
		//IL_2578: Unknown result type (might be due to invalid IL or missing references)
		//IL_2582: Expected O, but got Unknown
		float font_size = MyProject.Forms.FrmMain.font_size;
		MyProject.Forms.FrmMain.RP.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size, (FontStyle)0);
		MyProject.Forms.Kalachakram.KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		MyProject.Forms.frmVedicForm.KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton1).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton2).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton3).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton4).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton5).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton6).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton7).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton8).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton9).Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size, (FontStyle)0);
		MyProject.Forms.Single_Portrait.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, 9f, (FontStyle)0);
		MyProject.Forms.FrmMain.LagnaDasaSTARS.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.LagnaDasaSTARS.ColumnHeadersDefaultCellStyle.Font = new Font(modGlobal.fontname, font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size - 1f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Dasa.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Bhuthi.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Anthra.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Soochama.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView8.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		MyProject.Forms.Chart.Rasi01.Text = "";
		MyProject.Forms.Chart.Rasi02.Text = "";
		MyProject.Forms.Chart.Rasi03.Text = "";
		MyProject.Forms.Chart.Rasi04.Text = "";
		MyProject.Forms.Chart.Rasi05.Text = "";
		MyProject.Forms.Chart.Rasi06.Text = "";
		MyProject.Forms.Chart.Rasi07.Text = "";
		MyProject.Forms.Chart.Rasi08.Text = "";
		MyProject.Forms.Chart.Rasi09.Text = "";
		MyProject.Forms.Chart.Rasi10.Text = "";
		MyProject.Forms.Chart.Rasi11.Text = "";
		MyProject.Forms.Chart.Rasi12.Text = "";
		MyProject.Forms.Chart.BAVA01.Text = "";
		MyProject.Forms.Chart.BAVA02.Text = "";
		MyProject.Forms.Chart.BAVA03.Text = "";
		MyProject.Forms.Chart.BAVA04.Text = "";
		MyProject.Forms.Chart.BAVA05.Text = "";
		MyProject.Forms.Chart.BAVA06.Text = "";
		MyProject.Forms.Chart.BAVA07.Text = "";
		MyProject.Forms.Chart.BAVA08.Text = "";
		MyProject.Forms.Chart.BAVA09.Text = "";
		MyProject.Forms.Chart.BAVA10.Text = "";
		MyProject.Forms.Chart.BAVA11.Text = "";
		MyProject.Forms.Chart.BAVA12.Text = "";
		MyProject.Forms.frmVedicForm.BAVA01.Text = "";
		MyProject.Forms.frmVedicForm.BAVA02.Text = "";
		MyProject.Forms.frmVedicForm.BAVA03.Text = "";
		MyProject.Forms.frmVedicForm.BAVA04.Text = "";
		MyProject.Forms.frmVedicForm.BAVA05.Text = "";
		MyProject.Forms.frmVedicForm.BAVA06.Text = "";
		MyProject.Forms.frmVedicForm.BAVA07.Text = "";
		MyProject.Forms.frmVedicForm.BAVA08.Text = "";
		MyProject.Forms.frmVedicForm.BAVA09.Text = "";
		MyProject.Forms.frmVedicForm.BAVA10.Text = "";
		MyProject.Forms.frmVedicForm.BAVA11.Text = "";
		MyProject.Forms.frmVedicForm.BAVA12.Text = "";
		MyProject.Forms.Chart.Nov01.Text = "";
		MyProject.Forms.Chart.Nov02.Text = "";
		MyProject.Forms.Chart.Nov03.Text = "";
		MyProject.Forms.Chart.Nov04.Text = "";
		MyProject.Forms.Chart.Nov05.Text = "";
		MyProject.Forms.Chart.Nov06.Text = "";
		MyProject.Forms.Chart.Nov07.Text = "";
		MyProject.Forms.Chart.Nov08.Text = "";
		MyProject.Forms.Chart.Nov09.Text = "";
		MyProject.Forms.Chart.Nov10.Text = "";
		MyProject.Forms.Chart.Nov11.Text = "";
		MyProject.Forms.Chart.Nav12.Text = "";
		MyProject.Forms.frmVedicForm.Nov01.Text = "";
		MyProject.Forms.frmVedicForm.Nov02.Text = "";
		MyProject.Forms.frmVedicForm.Nov03.Text = "";
		MyProject.Forms.frmVedicForm.Nov04.Text = "";
		MyProject.Forms.frmVedicForm.Nov05.Text = "";
		MyProject.Forms.frmVedicForm.Nov06.Text = "";
		MyProject.Forms.frmVedicForm.Nov07.Text = "";
		MyProject.Forms.frmVedicForm.Nov08.Text = "";
		MyProject.Forms.frmVedicForm.Nov09.Text = "";
		MyProject.Forms.frmVedicForm.Nov10.Text = "";
		MyProject.Forms.frmVedicForm.Nov11.Text = "";
		MyProject.Forms.frmVedicForm.Nav12.Text = "";
		((Control)MyProject.Forms.Chart.Rasi01).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi02).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi03).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi04).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi05).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi06).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi07).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi08).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi09).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi10).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi11).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi12).Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA01).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA02).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA03).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA04).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA05).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA06).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA07).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA08).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA09).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA10).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA11).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA12).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA01).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA02).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA03).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA04).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA05).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA06).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA07).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA08).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA09).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA10).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA11).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA12).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov01).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov02).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov03).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov04).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov05).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov06).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov07).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov08).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov09).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov10).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov11).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nav12).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov01).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov02).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov03).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov04).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov05).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov06).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov07).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov08).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov09).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov10).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov11).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nav12).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label6).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		MyProject.Forms.Chart.Label6.Text = "mk;\\k;";
		((Control)MyProject.Forms.Chart.Label2).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		MyProject.Forms.Chart.Label2.Text = "ghtk;";
		((Control)MyProject.Forms.frmVedicForm.Label6).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		MyProject.Forms.frmVedicForm.Label6.Text = "mk;\\k;";
		((Control)MyProject.Forms.frmVedicForm.Label2).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		MyProject.Forms.frmVedicForm.Label2.Text = "ghtk;";
		((Control)MyProject.Forms.Chart.Label4).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label1).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		DataGridView dataGridView = MyProject.Forms.FrmMain.DataGridView1;
		dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dataGridView.Columns[0].HeaderText = "fpuf";
		dataGridView.Columns[1].HeaderText = "Fwpfhl;b";
		dataGridView.Columns[2].HeaderText = "el;";
		dataGridView.Columns[3].HeaderText = "Fwpfhl;b";
		dataGridView.Columns[4].HeaderText = ",";
		dataGridView.Columns[5].HeaderText = "Gj;";
		dataGridView.Columns[6].HeaderText = "Fwpfhl;b";
		dataGridView.Columns[7].HeaderText = ",";
		dataGridView.Columns[8].HeaderText = "cc";
		dataGridView.Columns[9].HeaderText = "Fwpfhl;b";
		dataGridView.Columns[10].HeaderText = ",";
		dataGridView = null;
		DataGridView dataGridView2 = MyProject.Forms.FrmMain.DataGridView2;
		dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dataGridView2.Columns[0].HeaderText = "gh";
		dataGridView2.Columns[1].HeaderText = "tPL";
		dataGridView2.Columns[2].HeaderText = "jrh";
		dataGridView2.Columns[3].HeaderText = "Gj;";
		dataGridView2.Columns[4].HeaderText = "me;";
		dataGridView2.Columns[5].HeaderText = "gh";
		dataGridView2.Columns[6].HeaderText = "gh.f.tp";
		dataGridView2.Columns[7].HeaderText = "fpuf";
		dataGridView2.Columns[8].HeaderText = ",U";
		dataGridView2.Columns[9].HeaderText = "tPL";
		dataGridView2.Columns[10].HeaderText = "el;";
		dataGridView2.Columns[11].HeaderText = "cg";
		dataGridView2.Columns[12].HeaderText = "cc";
		dataGridView2.Columns[13].HeaderText = "gh";
		dataGridView2.Columns[14].HeaderText = "et";
		dataGridView2.Columns[15].HeaderText = "Mc";
		dataGridView2 = null;
		DataGridView dGV_LagnaDasa_Change = MyProject.Forms.FrmMain.DGV_LagnaDasa_Change;
		dGV_LagnaDasa_Change.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size - 1f, (FontStyle)0);
		dGV_LagnaDasa_Change.Columns[0].HeaderText = "fpuf";
		dGV_LagnaDasa_Change.Columns[1].HeaderText = "gh.f.tp";
		dGV_LagnaDasa_Change.Columns[2].HeaderText = "tPL";
		dGV_LagnaDasa_Change.Columns[3].HeaderText = "el;";
		dGV_LagnaDasa_Change.Columns[4].HeaderText = "cg";
		dGV_LagnaDasa_Change.Columns[5].HeaderText = "cc";
		dGV_LagnaDasa_Change = null;
		DataGridView dataGridView3 = MyProject.Forms.Single_Portrait.DataGridView2;
		dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9.5f, (FontStyle)0);
		dataGridView3.Columns[0].HeaderText = "gh";
		dataGridView3.Columns[1].HeaderText = "tPL";
		dataGridView3.Columns[2].HeaderText = "jrh";
		dataGridView3.Columns[3].HeaderText = "Gj;";
		dataGridView3.Columns[4].HeaderText = "me;";
		dataGridView3.Columns[5].HeaderText = "gh.f.tp";
		dataGridView3.Columns[6].HeaderText = "fpuf";
		dataGridView3.Columns[7].HeaderText = ",U";
		dataGridView3.Columns[8].HeaderText = "tPL";
		dataGridView3.Columns[9].HeaderText = "el;";
		dataGridView3.Columns[10].HeaderText = "cg";
		dataGridView3.Columns[11].HeaderText = "cc";
		dataGridView3 = null;
		DataGridView rP = MyProject.Forms.FrmMain.RP;
		rP.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		rP.Columns[0].HeaderText = "gh";
		rP.Columns[1].HeaderText = "tPL";
		rP.Columns[2].HeaderText = "jrh";
		rP.Columns[3].HeaderText = "Gj;";
		rP.Columns[4].HeaderText = "me;";
		rP.Columns[5].HeaderText = "gh";
		rP.Columns[6].HeaderText = "gh.f.tp";
		rP.Columns[7].HeaderText = "fpuf";
		rP.Columns[8].HeaderText = ",U";
		rP.Columns[9].HeaderText = "tPL";
		rP.Columns[10].HeaderText = "el;";
		rP.Columns[11].HeaderText = "cg";
		rP.Columns[12].HeaderText = "cc";
		rP.Columns[13].HeaderText = "gh";
		rP.Columns[14].HeaderText = "et";
		rP.Columns[15].HeaderText = "Mc";
		rP = null;
		DataGridView dataGridView4 = MyProject.Forms.Chart.DataGridView4;
		dataGridView4.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView4.Columns[0].HeaderText = "Gj;jp";
		dataGridView4.Columns[1].HeaderText = "M.Njjp";
		dataGridView4.Columns[2].HeaderText = "Gj;jp";
		dataGridView4.Columns[3].HeaderText = "M.Njjp";
		dataGridView4.Columns[4].HeaderText = "Gj;jp";
		dataGridView4.Columns[5].HeaderText = "M.Njjp";
		dataGridView4.Columns[6].HeaderText = "Gj;jp";
		dataGridView4.Columns[7].HeaderText = "M.Njjp";
		dataGridView4.Columns[8].HeaderText = "Gj;jp";
		dataGridView4.Columns[9].HeaderText = "M.Njjp";
		dataGridView4.Columns[10].HeaderText = "Gj;jp";
		dataGridView4.Columns[11].HeaderText = "M.Njjp";
		dataGridView4.Columns[12].HeaderText = "Gj;jp";
		dataGridView4.Columns[13].HeaderText = "M.Njjp";
		dataGridView4.Columns[14].HeaderText = "Gj;jp";
		dataGridView4.Columns[15].HeaderText = "M.Njjp";
		dataGridView4 = null;
		DataGridView dataGridView5 = MyProject.Forms.FrmMain.DataGridView3;
		dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dataGridView5.Columns[0].HeaderText = "jrh";
		dataGridView5.Columns[1].HeaderText = "Fwpfhl;b";
		dataGridView5.Columns[2].HeaderText = ",";
		dataGridView5 = null;
		DataGridView dGV_Dasa = MyProject.Forms.FrmMain.DGV_Dasa;
		dGV_Dasa.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dGV_Dasa.Columns[0].HeaderText = "jrh";
		dGV_Dasa.Columns[1].HeaderText = "M.Njjp";
		dGV_Dasa = null;
		DataGridView dGV_Bhuthi = MyProject.Forms.FrmMain.DGV_Bhuthi;
		dGV_Bhuthi.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dGV_Bhuthi.Columns[0].HeaderText = "Gj;";
		dGV_Bhuthi.Columns[1].HeaderText = "M.Njjp";
		dGV_Bhuthi = null;
		DataGridView dGV_Anthra = MyProject.Forms.FrmMain.DGV_Anthra;
		dGV_Anthra.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dGV_Anthra.Columns[0].HeaderText = "me;";
		dGV_Anthra.Columns[1].HeaderText = "M.Njjp";
		dGV_Anthra = null;
		DataGridView dGV_Soochama = MyProject.Forms.FrmMain.DGV_Soochama;
		dGV_Soochama.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dGV_Soochama.Columns[0].HeaderText = "#r;";
		dGV_Soochama.Columns[1].HeaderText = "M.Njjp";
		dGV_Soochama = null;
		DataGridView dataGridView6 = MyProject.Forms.Print_Single_page.DataGridView1;
		dataGridView6.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView6.Columns[0].HeaderText = "fpuf";
		dataGridView6.Columns[1].HeaderText = "Fwpfhl;b";
		dataGridView6.Columns[2].HeaderText = "el;";
		dataGridView6.Columns[3].HeaderText = "Fwpfhl;b";
		dataGridView6.Columns[4].HeaderText = ",";
		dataGridView6.Columns[5].HeaderText = "Gj;";
		dataGridView6.Columns[6].HeaderText = "Fwpfhl;b";
		dataGridView6.Columns[7].HeaderText = ",";
		dataGridView6.Columns[8].HeaderText = "cc";
		dataGridView6.Columns[9].HeaderText = "Fwpfhl;b";
		dataGridView6.Columns[10].HeaderText = ",";
		dataGridView6 = null;
		((Control)MyProject.Forms.Chart.Label5).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		DataGridView dataGridView7 = MyProject.Forms.Chart.DataGridView1;
		dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView7.Columns[0].HeaderText = "fpu";
		dataGridView7.Columns[1].HeaderText = "fp.,";
		dataGridView7.Columns[2].HeaderText = ",U";
		dataGridView7.Columns[3].HeaderText = "m.,";
		dataGridView7.Columns[4].HeaderText = ",U";
		dataGridView7 = null;
		DataGridView dataGridView8 = MyProject.Forms.Chart.DataGridView3;
		dataGridView8.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView8.Columns[0].HeaderText = "fpuf";
		dataGridView8.Columns[1].HeaderText = "gh.f.tp";
		dataGridView8.Columns[2].HeaderText = "el;r";
		dataGridView8.Columns[3].HeaderText = "ghj";
		dataGridView8.Columns[4].HeaderText = "e.m";
		dataGridView8.Columns[5].HeaderText = "mk;\\";
		dataGridView8.Columns[6].HeaderText = "M c";
		dataGridView8 = null;
		DataGridView dataGridView9 = MyProject.Forms.frmChartCopy.DataGridView4;
		dataGridView9.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView9.Columns[0].HeaderText = "fpu";
		dataGridView9.Columns[1].HeaderText = "fp.,";
		dataGridView9.Columns[2].HeaderText = ",U";
		dataGridView9.Columns[3].HeaderText = "m.,";
		dataGridView9.Columns[4].HeaderText = ",U";
		dataGridView9 = null;
		DataGridView dataGridView10 = MyProject.Forms.frmChartCopy.DataGridView5;
		dataGridView10.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		dataGridView10.Columns[0].HeaderText = "fpuf";
		dataGridView10.Columns[1].HeaderText = "gh.f.tp";
		dataGridView10.Columns[2].HeaderText = "el;r";
		dataGridView10.Columns[3].HeaderText = "ghj";
		dataGridView10.Columns[4].HeaderText = "e.m";
		dataGridView10.Columns[5].HeaderText = "mk;\\";
		dataGridView10.Columns[6].HeaderText = "M c";
		dataGridView10 = null;
		((Control)MyProject.Forms.Frontpage.TextBox9).Font = new Font("SM-TAMIL-17", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox8).Font = new Font("SM-TAMIL-17", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox7).Font = new Font("SM-TAMIL-17", 12f, (FontStyle)1);
		DataGridView lagnaDasaSTARS = MyProject.Forms.FrmMain.LagnaDasaSTARS;
		lagnaDasaSTARS.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		lagnaDasaSTARS.Columns[0].HeaderText = "jrh";
		lagnaDasaSTARS.Columns[1].HeaderText = "Muk;g Njjp";
		lagnaDasaSTARS = null;
		DataGridView dataGridView11 = MyProject.Forms.FrmMain.DataGridView10;
		dataGridView11.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
		dataGridView11.Columns[0].HeaderText = "#";
		dataGridView11.Columns[1].HeaderText = "jrh";
		dataGridView11.Columns[2].HeaderText = "Gj;jp";
		dataGridView11.Columns[3].HeaderText = "me;j";
		dataGridView11.Columns[4].HeaderText = "jrh Njjp";
		dataGridView11.Columns[5].HeaderText = "jrh Mukg Neuk;";
		dataGridView11.Columns[6].HeaderText = "tPL";
		dataGridView11.Columns[7].HeaderText = "el;r";
		dataGridView11.Columns[8].HeaderText = "cge";
		dataGridView11.Columns[9].HeaderText = "mm";
		dataGridView11 = null;
		((Control)MyProject.Forms.frmClientInput.TxtRPWeekday).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmClientInput.TxtWeekDay).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
	}

	public static void InitilizationEnglish()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Expected O, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Expected O, but got Unknown
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Expected O, but got Unknown
		//IL_0aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Expected O, but got Unknown
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Expected O, but got Unknown
		//IL_0af5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aff: Expected O, but got Unknown
		//IL_0b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Expected O, but got Unknown
		//IL_0b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Expected O, but got Unknown
		//IL_0b64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Expected O, but got Unknown
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b93: Expected O, but got Unknown
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Expected O, but got Unknown
		//IL_0bdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Expected O, but got Unknown
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c18: Expected O, but got Unknown
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c49: Expected O, but got Unknown
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Expected O, but got Unknown
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca9: Expected O, but got Unknown
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Expected O, but got Unknown
		//IL_0d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0b: Expected O, but got Unknown
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3c: Expected O, but got Unknown
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Expected O, but got Unknown
		//IL_0d94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9e: Expected O, but got Unknown
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcf: Expected O, but got Unknown
		//IL_0dea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Expected O, but got Unknown
		//IL_0e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e19: Expected O, but got Unknown
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Expected O, but got Unknown
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Expected O, but got Unknown
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Expected O, but got Unknown
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ead: Expected O, but got Unknown
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Expected O, but got Unknown
		//IL_0eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Expected O, but got Unknown
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Expected O, but got Unknown
		//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f41: Expected O, but got Unknown
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f66: Expected O, but got Unknown
		//IL_0f81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8b: Expected O, but got Unknown
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Expected O, but got Unknown
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Expected O, but got Unknown
		//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Expected O, but got Unknown
		//IL_1015: Unknown result type (might be due to invalid IL or missing references)
		//IL_101f: Expected O, but got Unknown
		//IL_103a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1044: Expected O, but got Unknown
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1069: Expected O, but got Unknown
		//IL_1084: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Expected O, but got Unknown
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b3: Expected O, but got Unknown
		//IL_10ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d8: Expected O, but got Unknown
		//IL_10f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fd: Expected O, but got Unknown
		//IL_1118: Unknown result type (might be due to invalid IL or missing references)
		//IL_1122: Expected O, but got Unknown
		//IL_113d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1147: Expected O, but got Unknown
		//IL_1162: Unknown result type (might be due to invalid IL or missing references)
		//IL_116c: Expected O, but got Unknown
		//IL_1187: Unknown result type (might be due to invalid IL or missing references)
		//IL_1191: Expected O, but got Unknown
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b6: Expected O, but got Unknown
		//IL_11d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11db: Expected O, but got Unknown
		//IL_11f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1200: Expected O, but got Unknown
		//IL_121b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Expected O, but got Unknown
		//IL_1240: Unknown result type (might be due to invalid IL or missing references)
		//IL_124a: Expected O, but got Unknown
		//IL_1265: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Expected O, but got Unknown
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1294: Expected O, but got Unknown
		//IL_12af: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b9: Expected O, but got Unknown
		//IL_12d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12de: Expected O, but got Unknown
		//IL_12f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1303: Expected O, but got Unknown
		//IL_131e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1328: Expected O, but got Unknown
		//IL_1343: Unknown result type (might be due to invalid IL or missing references)
		//IL_134d: Expected O, but got Unknown
		//IL_1368: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Expected O, but got Unknown
		//IL_138d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1397: Expected O, but got Unknown
		//IL_13b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bc: Expected O, but got Unknown
		//IL_13d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e1: Expected O, but got Unknown
		//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1406: Expected O, but got Unknown
		//IL_1421: Unknown result type (might be due to invalid IL or missing references)
		//IL_142b: Expected O, but got Unknown
		//IL_1446: Unknown result type (might be due to invalid IL or missing references)
		//IL_1450: Expected O, but got Unknown
		//IL_146b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1475: Expected O, but got Unknown
		//IL_1490: Unknown result type (might be due to invalid IL or missing references)
		//IL_149a: Expected O, but got Unknown
		//IL_14b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bf: Expected O, but got Unknown
		//IL_14da: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e4: Expected O, but got Unknown
		//IL_14ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1509: Expected O, but got Unknown
		//IL_1524: Unknown result type (might be due to invalid IL or missing references)
		//IL_152e: Expected O, but got Unknown
		//IL_1549: Unknown result type (might be due to invalid IL or missing references)
		//IL_1553: Expected O, but got Unknown
		//IL_156e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1578: Expected O, but got Unknown
		//IL_1593: Unknown result type (might be due to invalid IL or missing references)
		//IL_159d: Expected O, but got Unknown
		//IL_15b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Expected O, but got Unknown
		//IL_15dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e7: Expected O, but got Unknown
		//IL_1602: Unknown result type (might be due to invalid IL or missing references)
		//IL_160c: Expected O, but got Unknown
		//IL_1627: Unknown result type (might be due to invalid IL or missing references)
		//IL_1631: Expected O, but got Unknown
		//IL_164c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1656: Expected O, but got Unknown
		//IL_1671: Unknown result type (might be due to invalid IL or missing references)
		//IL_167b: Expected O, but got Unknown
		//IL_1696: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Expected O, but got Unknown
		//IL_16d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16df: Expected O, but got Unknown
		//IL_16fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1704: Expected O, but got Unknown
		//IL_1739: Unknown result type (might be due to invalid IL or missing references)
		//IL_1743: Expected O, but got Unknown
		//IL_175e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1768: Expected O, but got Unknown
		//IL_1783: Unknown result type (might be due to invalid IL or missing references)
		//IL_178d: Expected O, but got Unknown
		//IL_17b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17bb: Expected O, but got Unknown
		//IL_18e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ea: Expected O, but got Unknown
		//IL_1a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a25: Expected O, but got Unknown
		//IL_1bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd4: Expected O, but got Unknown
		//IL_1bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c02: Expected O, but got Unknown
		//IL_1cb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc3: Expected O, but got Unknown
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e17: Expected O, but got Unknown
		//IL_1f63: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6d: Expected O, but got Unknown
		//IL_211b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2125: Expected O, but got Unknown
		//IL_22d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22df: Expected O, but got Unknown
		//IL_2336: Unknown result type (might be due to invalid IL or missing references)
		//IL_2340: Expected O, but got Unknown
		//IL_2397: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a1: Expected O, but got Unknown
		//IL_23f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2402: Expected O, but got Unknown
		//IL_2459: Unknown result type (might be due to invalid IL or missing references)
		//IL_2463: Expected O, but got Unknown
		//IL_24ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c4: Expected O, but got Unknown
		//IL_251b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2525: Expected O, but got Unknown
		//IL_257c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2586: Expected O, but got Unknown
		//IL_25dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_25e7: Expected O, but got Unknown
		//IL_263e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2648: Expected O, but got Unknown
		//IL_26e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_26f1: Expected O, but got Unknown
		//IL_2787: Unknown result type (might be due to invalid IL or missing references)
		//IL_2791: Expected O, but got Unknown
		//IL_27ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b6: Expected O, but got Unknown
		float font_size = MyProject.Forms.FrmMain.font_size;
		MyProject.Forms.FrmMain.RP.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.LagnaDasaSTARS.ColumnHeadersDefaultCellStyle.Font = new Font("bookman old style", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_LagnaDasa_Change.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", font_size - 2f, (FontStyle)0);
		MyProject.Forms.Kalachakram.KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", 9f, (FontStyle)0);
		MyProject.Forms.frmVedicForm.KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", 9f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", 9f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", 9f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Frontpage.TextBox7).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox8).Font = new Font("bookman old style", 12f, (FontStyle)1);
		DataGridView lagnaDasaSTARS = MyProject.Forms.FrmMain.LagnaDasaSTARS;
		lagnaDasaSTARS.ColumnHeadersDefaultCellStyle.Font = new Font("bookman old style", 9f, (FontStyle)0);
		lagnaDasaSTARS.Columns[0].HeaderText = "Das";
		lagnaDasaSTARS.Columns[1].HeaderText = "Start Date";
		lagnaDasaSTARS = null;
		DataGridView dataGridView = MyProject.Forms.FrmMain.DataGridView10;
		dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("bookman old style", 9f, (FontStyle)0);
		dataGridView.Columns[0].HeaderText = "#";
		dataGridView.Columns[1].HeaderText = "Das";
		dataGridView.Columns[2].HeaderText = "Bhu";
		dataGridView.Columns[3].HeaderText = "And";
		dataGridView.Columns[4].HeaderText = "Dasa in Years";
		dataGridView.Columns[5].HeaderText = "Dasa in Days";
		dataGridView.Columns[6].HeaderText = "SGN";
		dataGridView.Columns[7].HeaderText = "STL";
		dataGridView.Columns[8].HeaderText = "SBL";
		dataGridView.Columns[9].HeaderText = "SSL";
		dataGridView = null;
		((Control)MyProject.Forms.Frontpage.TextBox9).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.Label5).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox6).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox3).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox4).Font = new Font("bookman old style", 12f, (FontStyle)1);
		((Control)MyProject.Forms.Frontpage.TextBox5).Font = new Font("bookman old style", 12f, (FontStyle)1);
		MyProject.Forms.Chart.Rasi01.Text = "";
		MyProject.Forms.Chart.Rasi02.Text = "";
		MyProject.Forms.Chart.Rasi03.Text = "";
		MyProject.Forms.Chart.Rasi04.Text = "";
		MyProject.Forms.Chart.Rasi05.Text = "";
		MyProject.Forms.Chart.Rasi06.Text = "";
		MyProject.Forms.Chart.Rasi07.Text = "";
		MyProject.Forms.Chart.Rasi08.Text = "";
		MyProject.Forms.Chart.Rasi09.Text = "";
		MyProject.Forms.Chart.Rasi10.Text = "";
		MyProject.Forms.Chart.Rasi11.Text = "";
		MyProject.Forms.Chart.Rasi12.Text = "";
		MyProject.Forms.Chart.BAVA01.Text = "";
		MyProject.Forms.Chart.BAVA02.Text = "";
		MyProject.Forms.Chart.BAVA03.Text = "";
		MyProject.Forms.Chart.BAVA04.Text = "";
		MyProject.Forms.Chart.BAVA05.Text = "";
		MyProject.Forms.Chart.BAVA06.Text = "";
		MyProject.Forms.Chart.BAVA07.Text = "";
		MyProject.Forms.Chart.BAVA08.Text = "";
		MyProject.Forms.Chart.BAVA09.Text = "";
		MyProject.Forms.Chart.BAVA10.Text = "";
		MyProject.Forms.Chart.BAVA11.Text = "";
		MyProject.Forms.Chart.BAVA12.Text = "";
		MyProject.Forms.Chart.Nov01.Text = "";
		MyProject.Forms.Chart.Nov02.Text = "";
		MyProject.Forms.Chart.Nov03.Text = "";
		MyProject.Forms.Chart.Nov04.Text = "";
		MyProject.Forms.Chart.Nov05.Text = "";
		MyProject.Forms.Chart.Nov06.Text = "";
		MyProject.Forms.Chart.Nov07.Text = "";
		MyProject.Forms.Chart.Nov08.Text = "";
		MyProject.Forms.Chart.Nov09.Text = "";
		MyProject.Forms.Chart.Nov10.Text = "";
		MyProject.Forms.Chart.Nov11.Text = "";
		MyProject.Forms.Chart.Nav12.Text = "";
		MyProject.Forms.frmVedicForm.BAVA01.Text = "";
		MyProject.Forms.frmVedicForm.BAVA02.Text = "";
		MyProject.Forms.frmVedicForm.BAVA03.Text = "";
		MyProject.Forms.frmVedicForm.BAVA04.Text = "";
		MyProject.Forms.frmVedicForm.BAVA05.Text = "";
		MyProject.Forms.frmVedicForm.BAVA06.Text = "";
		MyProject.Forms.frmVedicForm.BAVA07.Text = "";
		MyProject.Forms.frmVedicForm.BAVA08.Text = "";
		MyProject.Forms.frmVedicForm.BAVA09.Text = "";
		MyProject.Forms.frmVedicForm.BAVA10.Text = "";
		MyProject.Forms.frmVedicForm.BAVA11.Text = "";
		MyProject.Forms.frmVedicForm.BAVA12.Text = "";
		MyProject.Forms.frmVedicForm.Nov01.Text = "";
		MyProject.Forms.frmVedicForm.Nov02.Text = "";
		MyProject.Forms.frmVedicForm.Nov03.Text = "";
		MyProject.Forms.frmVedicForm.Nov04.Text = "";
		MyProject.Forms.frmVedicForm.Nov05.Text = "";
		MyProject.Forms.frmVedicForm.Nov06.Text = "";
		MyProject.Forms.frmVedicForm.Nov07.Text = "";
		MyProject.Forms.frmVedicForm.Nov08.Text = "";
		MyProject.Forms.frmVedicForm.Nov09.Text = "";
		MyProject.Forms.frmVedicForm.Nov10.Text = "";
		MyProject.Forms.frmVedicForm.Nov11.Text = "";
		MyProject.Forms.frmVedicForm.Nav12.Text = "";
		((Control)MyProject.Forms.frmPrintSelection.RadioButton1).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton2).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton3).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton4).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton5).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton6).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton7).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton8).Font = new Font("bookman old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmPrintSelection.RadioButton9).Font = new Font("bookman old style", 8f, (FontStyle)0);
		MyProject.Forms.Single_Portrait.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", 9.5f, (FontStyle)0);
		MyProject.Forms.FrmMain.LagnaDasaSTARS.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.Chart.DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", 8f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Dasa.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Bhuthi.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Anthra.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DGV_Soochama.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		MyProject.Forms.FrmMain.DataGridView8.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", font_size - 1f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi01).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi02).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi03).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi04).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi05).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi06).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi07).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi08).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi09).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi10).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi11).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Rasi12).Font = new Font("bookman Old style", 7f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA01).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA02).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA03).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA04).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA05).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA06).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA07).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA08).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA09).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA10).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA11).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.BAVA12).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA01).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA02).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA03).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA04).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA05).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA06).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA07).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA08).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA09).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA10).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA11).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.BAVA12).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov01).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov02).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov03).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov04).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov05).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov06).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov07).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov08).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov09).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov10).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nov11).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Nav12).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov01).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov02).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov03).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov04).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov05).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov06).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov07).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov08).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov09).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov10).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nov11).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.frmVedicForm.Nav12).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label6).Font = new Font("bookman Old style", 9f, (FontStyle)0);
		MyProject.Forms.Chart.Label6.Text = "Amsa";
		((Control)MyProject.Forms.Chart.Label5).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label2).Font = new Font("bookman Old style", 9f, (FontStyle)0);
		MyProject.Forms.Chart.Label2.Text = "Bhava";
		((Control)MyProject.Forms.Chart.Label3).Font = new Font("bookman Old style", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label4).Font = new Font("bookman Old style", 9f, (FontStyle)0);
		((Control)MyProject.Forms.Chart.Label1).Font = new Font("bookman Old style", 9f, (FontStyle)0);
		DataGridView dataGridView2 = MyProject.Forms.FrmMain.DataGridView1;
		dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", font_size - 1f, (FontStyle)0);
		dataGridView2.Columns[0].HeaderText = "PLN";
		dataGridView2.Columns[1].HeaderText = "Psign";
		dataGridView2.Columns[2].HeaderText = "STL";
		dataGridView2.Columns[3].HeaderText = "SLSign";
		dataGridView2.Columns[4].HeaderText = "Oc";
		dataGridView2.Columns[5].HeaderText = "SBL";
		dataGridView2.Columns[6].HeaderText = "SBSign";
		dataGridView2.Columns[7].HeaderText = "Oc";
		dataGridView2.Columns[8].HeaderText = "SSL";
		dataGridView2.Columns[9].HeaderText = "SSSign";
		dataGridView2.Columns[10].HeaderText = "Oc";
		dataGridView2 = null;
		DataGridView dataGridView3 = MyProject.Forms.Print_Single_page.DataGridView1;
		dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", 9f, (FontStyle)0);
		dataGridView3.Columns[0].HeaderText = "PLN";
		dataGridView3.Columns[1].HeaderText = "Psign";
		dataGridView3.Columns[2].HeaderText = "STL";
		dataGridView3.Columns[3].HeaderText = "SLSign";
		dataGridView3.Columns[4].HeaderText = "Oc";
		dataGridView3.Columns[5].HeaderText = "SBL";
		dataGridView3.Columns[6].HeaderText = "SBSign";
		dataGridView3.Columns[7].HeaderText = "Oc";
		dataGridView3.Columns[8].HeaderText = "SSL";
		dataGridView3.Columns[9].HeaderText = "SSSign";
		dataGridView3.Columns[10].HeaderText = "Oc";
		dataGridView3 = null;
		DataGridView dataGridView4 = MyProject.Forms.FrmMain.DataGridView2;
		dataGridView4.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dataGridView4.Columns[0].HeaderText = "CS";
		dataGridView4.Columns[1].HeaderText = "Sgl";
		dataGridView4.Columns[2].HeaderText = "Das";
		dataGridView4.Columns[3].HeaderText = "Bhu";
		dataGridView4.Columns[4].HeaderText = "Ant";
		dataGridView4.Columns[5].HeaderText = "(P)";
		dataGridView4.Columns[6].HeaderText = "D.M.S";
		dataGridView4.Columns[7].HeaderText = "Plan";
		dataGridView4.Columns[8].HeaderText = "Oc";
		dataGridView4.Columns[9].HeaderText = "Sgl";
		dataGridView4.Columns[10].HeaderText = "Stl";
		dataGridView4.Columns[11].HeaderText = "Sbl";
		dataGridView4.Columns[12].HeaderText = "Ssl";
		dataGridView4.Columns[13].HeaderText = "(P)";
		dataGridView4.Columns[14].HeaderText = "N.R";
		dataGridView4.Columns[15].HeaderText = "E.D";
		dataGridView4 = null;
		((Control)MyProject.Forms.Chart.Label4).Font = new Font("bookman Old style", 8f, (FontStyle)0);
		DataGridView dGV_LagnaDasa_Change = MyProject.Forms.FrmMain.DGV_LagnaDasa_Change;
		dGV_LagnaDasa_Change.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dGV_LagnaDasa_Change.Columns[0].HeaderText = "Plan";
		dGV_LagnaDasa_Change.Columns[1].HeaderText = "D.M.S";
		dGV_LagnaDasa_Change.Columns[2].HeaderText = "Sgl";
		dGV_LagnaDasa_Change.Columns[3].HeaderText = "Stl";
		dGV_LagnaDasa_Change.Columns[4].HeaderText = "Sbl";
		dGV_LagnaDasa_Change.Columns[5].HeaderText = "Ssl";
		dGV_LagnaDasa_Change = null;
		DataGridView dataGridView5 = MyProject.Forms.Single_Portrait.DataGridView2;
		dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", 8f, (FontStyle)0);
		dataGridView5.Columns[0].HeaderText = "CS";
		dataGridView5.Columns[1].HeaderText = "Sgl";
		dataGridView5.Columns[2].HeaderText = "Das";
		dataGridView5.Columns[3].HeaderText = "Bhu";
		dataGridView5.Columns[4].HeaderText = "Ant";
		dataGridView5.Columns[5].HeaderText = "D.M.S";
		dataGridView5.Columns[6].HeaderText = "Plan";
		dataGridView5.Columns[7].HeaderText = "Oc";
		dataGridView5.Columns[8].HeaderText = "Sgl";
		dataGridView5.Columns[9].HeaderText = "Stl";
		dataGridView5.Columns[10].HeaderText = "Sbl";
		dataGridView5.Columns[11].HeaderText = "Ssl";
		dataGridView5 = null;
		DataGridView dataGridView6 = MyProject.Forms.Print_Single_page.DataGridView2;
		dataGridView6.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", 8f, (FontStyle)0);
		dataGridView6.Columns[0].HeaderText = "CS";
		dataGridView6.Columns[1].HeaderText = "Sgl";
		dataGridView6.Columns[2].HeaderText = "Das";
		dataGridView6.Columns[3].HeaderText = "Bhu";
		dataGridView6.Columns[4].HeaderText = "Ant";
		dataGridView6.Columns[5].HeaderText = "D.M.S";
		dataGridView6.Columns[6].HeaderText = "Plan";
		dataGridView6.Columns[7].HeaderText = "Oc";
		dataGridView6.Columns[8].HeaderText = "Sgl";
		dataGridView6.Columns[9].HeaderText = "Stl";
		dataGridView6.Columns[10].HeaderText = "Sbl";
		dataGridView6.Columns[11].HeaderText = "Ssl";
		dataGridView6 = null;
		DataGridView rP = MyProject.Forms.FrmMain.RP;
		rP.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", font_size - 1f, (FontStyle)0);
		rP.Columns[0].HeaderText = "CS";
		rP.Columns[1].HeaderText = "Sgl";
		rP.Columns[2].HeaderText = "Das";
		rP.Columns[3].HeaderText = "Bhu";
		rP.Columns[4].HeaderText = "Ant";
		rP.Columns[5].HeaderText = "(P)";
		rP.Columns[6].HeaderText = "D.M.S";
		rP.Columns[7].HeaderText = "Plan";
		rP.Columns[8].HeaderText = "Oc";
		rP.Columns[9].HeaderText = "Sgl";
		rP.Columns[10].HeaderText = "Stl";
		rP.Columns[11].HeaderText = "Sbl";
		rP.Columns[12].HeaderText = "Ssl";
		rP.Columns[13].HeaderText = "(P)";
		rP.Columns[14].HeaderText = "N.R";
		rP.Columns[15].HeaderText = "E.D";
		rP = null;
		DataGridView dataGridView7 = MyProject.Forms.Chart.DataGridView4;
		dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dataGridView7.Columns[0].HeaderText = "Bhu";
		dataGridView7.Columns[1].HeaderText = "S.Date";
		dataGridView7.Columns[2].HeaderText = "Bhu";
		dataGridView7.Columns[3].HeaderText = "S.Date";
		dataGridView7.Columns[4].HeaderText = "Bhu";
		dataGridView7.Columns[5].HeaderText = "S.Date";
		dataGridView7.Columns[6].HeaderText = "Bhu";
		dataGridView7.Columns[7].HeaderText = "S.Date";
		dataGridView7.Columns[8].HeaderText = "Bhu";
		dataGridView7.Columns[9].HeaderText = "S.Date";
		dataGridView7.Columns[10].HeaderText = "Bhu";
		dataGridView7.Columns[11].HeaderText = "S.Date";
		dataGridView7.Columns[12].HeaderText = "Bhu";
		dataGridView7.Columns[13].HeaderText = "S.Date";
		dataGridView7.Columns[14].HeaderText = "Bhu";
		dataGridView7.Columns[15].HeaderText = "S.Date";
		dataGridView7 = null;
		DataGridView dataGridView8 = MyProject.Forms.FrmMain.DataGridView3;
		dataGridView8.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", font_size - 1f, (FontStyle)0);
		dataGridView8.Columns[0].HeaderText = "Das";
		dataGridView8.Columns[1].HeaderText = "Start Date";
		dataGridView8 = null;
		DataGridView dGV_Dasa = MyProject.Forms.FrmMain.DGV_Dasa;
		dGV_Dasa.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dGV_Dasa.Columns[0].HeaderText = "Das";
		dGV_Dasa.Columns[1].HeaderText = "Start Date";
		dGV_Dasa = null;
		DataGridView dGV_Bhuthi = MyProject.Forms.FrmMain.DGV_Bhuthi;
		dGV_Bhuthi.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dGV_Bhuthi.Columns[0].HeaderText = "Bhu";
		dGV_Bhuthi.Columns[1].HeaderText = "Start Date";
		dGV_Bhuthi = null;
		DataGridView dGV_Anthra = MyProject.Forms.FrmMain.DGV_Anthra;
		dGV_Anthra.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dGV_Anthra.Columns[0].HeaderText = "Ant";
		dGV_Anthra.Columns[1].HeaderText = "Start Date";
		dGV_Anthra = null;
		DataGridView dGV_Soochama = MyProject.Forms.FrmMain.DGV_Soochama;
		dGV_Soochama.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
		dGV_Soochama.Columns[0].HeaderText = "Soo";
		dGV_Soochama.Columns[1].HeaderText = "Start Date";
		dGV_Soochama = null;
		DataGridView dataGridView9 = MyProject.Forms.Print_Single_page.DataGridView4;
		dataGridView9.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
		dataGridView9.Columns[0].HeaderText = "Das";
		dataGridView9.Columns[1].HeaderText = "Start Date";
		dataGridView9 = null;
		DataGridView dataGridView10 = MyProject.Forms.Print_Single_page.DataGridView3;
		dataGridView10.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
		dataGridView10.Columns[0].HeaderText = "Bhu";
		dataGridView10.Columns[1].HeaderText = "Start Date";
		dataGridView10 = null;
		DataGridView dataGridView11 = MyProject.Forms.Print_Single_page.DataGridView6;
		dataGridView11.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
		dataGridView11.Columns[0].HeaderText = "Ant";
		dataGridView11.Columns[1].HeaderText = "Start Date";
		dataGridView11 = null;
		DataGridView dataGridView12 = MyProject.Forms.Print_Single_page.DataGridView7;
		dataGridView12.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
		dataGridView12.Columns[0].HeaderText = "Soo";
		dataGridView12.Columns[1].HeaderText = "Start Date";
		dataGridView12 = null;
		DataGridView dataGridView13 = MyProject.Forms.Chart.DataGridView3;
		dataGridView13.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", 9f, (FontStyle)0);
		dataGridView13.Columns[0].HeaderText = "Plan";
		dataGridView13.Columns[1].HeaderText = "DMS";
		dataGridView13.Columns[2].HeaderText = "Star";
		dataGridView13.Columns[3].HeaderText = "Pada";
		dataGridView13.Columns[4].HeaderText = "STL";
		dataGridView13 = null;
		DataGridView dataGridView14 = MyProject.Forms.Chart.DataGridView1;
		dataGridView14.ColumnHeadersDefaultCellStyle.Font = new Font("Franklin Gothic Book", 9f, (FontStyle)0);
		dataGridView14.Columns[0].HeaderText = "PLN";
		dataGridView14.Columns[1].HeaderText = "PSig";
		dataGridView14.Columns[2].HeaderText = "oc";
		dataGridView14.Columns[3].HeaderText = "SSig";
		dataGridView14.Columns[4].HeaderText = "Oc";
		dataGridView14 = null;
		((Control)MyProject.Forms.frmClientInput.TxtRPWeekday).Font = new Font("Bookman Old", 9f, (FontStyle)0);
		((Control)MyProject.Forms.frmClientInput.TxtWeekDay).Font = new Font("Bookman Old", 9f, (FontStyle)0);
	}
}
