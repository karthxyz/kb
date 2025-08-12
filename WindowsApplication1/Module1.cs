using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class Module1
{
	public static string[] ZodSigns = new string[13];

	public static object[,] AllData = new object[16, 10];

	public static string[] PlanetList = new string[10];

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_azalt@40", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_azalt(double tjd_ut, int calc_flag, ref double geopos, double atpress, double attemp, ref double xin, ref double xaz);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_azalt_rev@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_azalt_rev(double tjd_ut, int calc_flag, ref double geopos, ref double xin, ref double xout);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_calc@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_calc(double tjd, int ipl, int iFlag, ref double X, [MarshalAs(UnmanagedType.AnsiBStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_calc_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_calc_d(ref double tjd, int ipl, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_calc_ut@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_calc_ut(double tjd_ut, int ipl, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_calc_ut_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_calc_ut_d(ref double tjd_ut, int ipl, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_close@0", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_close();

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_close_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_close_d(int ivoid);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cotrans@16", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_cotrans(ref double xpo, ref double xpn, double eps);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cotrans_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_cotrans_d(ref double xpo, ref double xpn, ref double eps);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cotrans_sp@16", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_cotrans_sp(ref double xpo, ref double xpn, double eps);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cotrans_sp_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_cotrans_sp_d(ref double xpo, ref double xpn, ref double eps);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2degstr@8", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_cs2degstr(int t, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2degstr_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_cs2degstr_d(int t, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2lonlatstr@16", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_cs2lonlatstr(int t, byte pchar, byte mchar, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2lonlatstr_d@16", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_cs2lonlatstr_d(int t, ref byte pchar, ref byte mchar, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2timestr@16", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_cs2timestr(int t, int sep, int supzero, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_cs2timestr_d@16", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_cs2timestr_d(int t, int sep, int supzero, [MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_csnorm@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_csnorm(int p);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_csnorm_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_csnorm_d(int p);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_csroundsec@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_csroundsec(int p);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_csroundsec_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_csroundsec_d(int p);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_d2l@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_d2l();

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_d2l_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_d2l_d();

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_date_conversion@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_date_conversion(int iYear, int iMonth, int iDay, double utime, byte cal, ref double tjd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_date_conversion_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_date_conversion_d(int Year_Renamed, int Month_Renamed, int Day_Renamed, ref double utime, ref byte cal, ref double tjd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_day_of_week@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_day_of_week(double jd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_day_of_week_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_day_of_week_d(ref double jd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_degnorm@8", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_degnorm(double jd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_degnorm_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_degnorm_d(ref double jd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_deltat@8", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_deltat(double jd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_deltat_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_deltat_d(ref double jd, ref double deltat);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difcs2n@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difcs2n(int p1, int p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difcs2n_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difcs2n_d(int p1, int p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difcsn@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difcsn(int p1, int p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difcsn_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difcsn_d(int p1, int p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difdeg2n@16", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_difdeg2n(double p1, double p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difdeg2n_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difdeg2n_d(ref double p1, ref double p2, ref double diff);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difdegn@16", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difdegn(double p1, double p2);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_difdegn_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_difdegn_d(ref double p1, ref double p2, ref double diff);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_fixstar@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_fixstar([MarshalAs(UnmanagedType.VBByRefStr)] ref string star, double tjd, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_fixstar_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_fixstar_d([MarshalAs(UnmanagedType.VBByRefStr)] ref string star, ref double tjd, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_fixstar_ut@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_fixstar_ut([MarshalAs(UnmanagedType.VBByRefStr)] ref string star, double tjd_ut, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_fixstar_ut_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_fixstar_ut_d([MarshalAs(UnmanagedType.VBByRefStr)] ref string star, ref double tjd_ut, int iFlag, ref double X, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_ayanamsa@8", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_get_ayanamsa(double tjd_et);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_ayanamsa_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_get_ayanamsa_d(ref double tjd_et, ref double ayan);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_ayanamsa_ut@8", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_get_ayanamsa_ut(double tjd_ut);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_ayanamsa_ut_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_get_ayanamsa_ut_d(ref double tjd_ut, ref double ayan);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_planet_name@8", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_get_planet_name(int ipl, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pname);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_planet_name_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_get_planet_name_d(int ipl, [MarshalAs(UnmanagedType.VBByRefStr)] ref string pname);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_tid_acc@0", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_get_tid_acc();

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_get_tid_acc_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_get_tid_acc_d(ref double X);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses@36", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses(double tjd_ut, double geolat, double geolon, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses_d(ref double tjd_ut, ref double geolat, ref double geolon, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses_ex@40", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses_ex(double tjd_ut, int iFlag, double geolat, double geolon, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses_ex_d@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses_ex_d(ref double tjd_ut, int iFlag, ref double geolat, ref double geolon, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses_armc@36", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses_armc(double armc, double geolat, double eps, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_houses_armc_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_houses_armc_d(ref double armc, ref double geolat, ref double eps, int ihsy, ref double hcusps, ref double ascmc);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_house_pos@36", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_house_pos(double armc, double geolat, double eps, int ihsy, ref double xpin, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_house_pos_d@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_house_pos_d(ref double armc, ref double geolat, ref double eps, int ihsy, ref double xpin, ref double hpos, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_julday@24", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_julday(int iYear, int iMonth, int iDay, double ihour, int gregflg);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_julday_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_julday_d(int Year_Renamed, int Month_Renamed, int Day_Renamed, ref double hour_Renamed, int gregflg, ref double tjd);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_lun_eclipse_how@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_lun_eclipse_how(double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_lun_eclipse_how_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_lun_eclipse_how_d(ref double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_lun_eclipse_when@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_lun_eclipse_when(double tjd_start, int ifl, int ifltype, ref double tret, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_lun_eclipse_when_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_lun_eclipse_when_d(ref double tjd_start, int ifl, int ifltype, ref double tret, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_nod_aps@40", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_nod_aps(double tjd_et, int ipl, int iFlag, int method, ref double xnasc, ref double xndsc, ref double xperi, ref double xaphe, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_nod_aps_ut@40", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_nod_aps_ut(double tjd_ut, int ipl, int iFlag, int method, ref double xnasc, ref double xndsc, ref double xperi, ref double xaphe, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_pheno@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_pheno(double tjd, int ipl, int iFlag, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_pheno_ut@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_pheno_ut(double tjd, int ipl, int iFlag, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_pheno_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_pheno_d(ref double tjd, int ipl, int iFlag, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_pheno_ut_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_pheno_ut_d(ref double tjd, int ipl, int iFlag, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_refrac@28", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_refrac(double inalt, double atpress, double attemp, int calc_flag);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_revjul@28", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_revjul(double tjd, int gregflg, ref int iYear, ref int iMonth, ref int iDay, ref double ihour);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_revjul_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_revjul_d(ref double tjd, int gregflg, ref int Year_Renamed, ref int Month_Renamed, ref int Day_Renamed, ref double hour_Renamed);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_rise_trans@52", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_rise_trans(double tjd_ut, int ipl, [MarshalAs(UnmanagedType.VBByRefStr)] ref string starname, int epheflag, int rsmi, ref double geopos, double atpress, double attemp, ref double tret, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_ephe_path@4", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_set_ephe_path([MarshalAs(UnmanagedType.VBByRefStr)] ref string path);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_ephe_path_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_ephe_path_d([MarshalAs(UnmanagedType.VBByRefStr)] ref string path);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_jpl_file@4", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_set_jpl_file([MarshalAs(UnmanagedType.VBByRefStr)] ref string file);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_jpl_file_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_jpl_file_d([MarshalAs(UnmanagedType.VBByRefStr)] ref string file);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_sid_mode@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_sid_mode(int sid_mode, double t0, double ayan_t0);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sid_mode_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_sid_mode_d(int sid_mode, ref double t0, ref double ayan_t0);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_topo@24", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_set_topo(double geolon, double geolat, double altitude);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_topo_d@12", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_topo_d(ref double geolon, ref double geolat, ref double altitude);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_tid_acc@8", ExactSpelling = true, SetLastError = true)]
	public static extern void swe_set_tid_acc(double X);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_set_tid_acc_d@4", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_set_tid_acc_d(ref double X);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sidtime0@24", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_sidtime0(double tjd_ut, double ecl, double nut);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sidtime0_d@16", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sidtime0_d(ref double tjd_ut, ref double ecl, ref double nut, ref double sidt);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sidtime@8", ExactSpelling = true, SetLastError = true)]
	public static extern double swe_sidtime(double tjd_ut);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sidtime_d@8", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sidtime_d(ref double tjd_ut, ref double sidt);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_how@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_how(double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_how_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_how_d(ref double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_when_glob@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_when_glob(double tjd_start, int ifl, int ifltype, ref double tret, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_when_glob_d@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_when_glob_d(ref double tjd_start, int ifl, int ifltype, ref double tret, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_when_loc@32", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_when_loc(double tjd_start, int ifl, ref double tret, ref double attr, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_when_loc_d@28", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_when_loc_d(ref double tjd_start, int ifl, ref double tret, ref double attr, int backward, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_where@24", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_where(double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_sol_eclipse_where_d@20", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_sol_eclipse_where_d(ref double tjd_ut, int ifl, ref double geopos, ref double attr, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, EntryPoint = "_swe_time_equ@16", ExactSpelling = true, SetLastError = true)]
	public static extern int swe_time_equ(double tjd_ut, ref double e, [MarshalAs(UnmanagedType.VBByRefStr)] ref string serr);

	[DllImport("swedll32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern string swe_version([MarshalAs(UnmanagedType.VBByRefStr)] ref string sVer);
}
