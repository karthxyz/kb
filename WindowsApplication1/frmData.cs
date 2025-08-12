using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[StandardModule]
internal sealed class frmData
{
	public static int HorNumber;

	public static int txtDayCur;

	public static string Language;

	public static string Name;

	public static string ChartSelection;

	public static int ChartRotation;

	public static void AssignClientData()
	{
		HorNumber = Conversions.ToInteger(MyProject.Forms.frmClientInput.CmbHorNo.Text);
		txtDayCur = Conversions.ToInteger(MyProject.Forms.frmClientInput.txtDayCur.Text);
		Language = MyProject.Forms.frmClientInput.CmbLang.Text;
		Name = MyProject.Forms.frmClientInput.txtName.Text;
		ChartSelection = MyProject.Forms.frmClientInput.ComboBox1.Text;
		ChartRotation = Conversions.ToInteger(MyProject.Forms.frmClientInput.CmbRot.Text);
	}
}
