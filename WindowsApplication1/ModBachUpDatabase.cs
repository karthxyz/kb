using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class ModBachUpDatabase
{
	public static void BackupDataBase()
	{
		string startupPath = Application.StartupPath;
		string sourceFileName = startupPath + "filesplaces.sqlite3";
		string destFileName = startupPath + "filesplaces.bkp";
		File.Copy(sourceFileName, destFileName, overwrite: true);
	}
}
