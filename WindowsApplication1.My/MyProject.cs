using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

[StandardModule]
[HideModuleName]
[GeneratedCode("MyTemplate", "8.0.0.0")]
internal sealed class MyProject
{
	[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class MyForms
	{
		public _249ChartPrint m__249ChartPrint;

		public _249Hourly m__249Hourly;

		public _249HourlyPrint m__249HourlyPrint;

		public AboutBox1 m_AboutBox1;

		public Chart m_Chart;

		public Citys m_Citys;

		public Clients m_Clients;

		public dasatable m_dasatable;

		public Editor m_Editor;

		public Event_Fixing m_Event_Fixing;

		public Form2 m_Form2;

		public frm9daysTransit m_frm9daysTransit;

		public frm_Aspect_Conjuction m_frm_Aspect_Conjuction;

		public frm_conv_sign m_frm_conv_sign;

		public FrmChange9Days_Pada m_FrmChange9Days_Pada;

		public frmChartCopy m_frmChartCopy;

		public frmClientInput m_frmClientInput;

		public frmDasaLagna m_frmDasaLagna;

		public FrmDrikPanchanga m_FrmDrikPanchanga;

		public frmEphemeries_PlanetPostion m_frmEphemeries_PlanetPostion;

		public FrmFormualaSignificator m_FrmFormualaSignificator;

		public frmGati m_frmGati;

		public FrmLagna_dasa_Change m_FrmLagna_dasa_Change;

		public frmLagnaDasaDetails m_frmLagnaDasaDetails;

		public FrmLagnaDasaNew m_FrmLagnaDasaNew;

		public frmLagnaDasaNew_TransitSoochma m_frmLagnaDasaNew_TransitSoochma;

		public frmLagnadasaRP m_frmLagnadasaRP;

		public frmLagnaTransitSoochma m_frmLagnaTransitSoochma;

		public frmLocationSearchMarriageMatching m_frmLocationSearchMarriageMatching;

		public frmLogin m_frmLogin;

		public FrmMain m_FrmMain;

		public frmMarriageMatching m_frmMarriageMatching;

		public frmMarriageMatchingResult m_frmMarriageMatchingResult;

		public frmMundane m_frmMundane;

		public FrmNewCuspChart m_FrmNewCuspChart;

		public frmNumerology m_frmNumerology;

		public frmPlanetRiseSet m_frmPlanetRiseSet;

		public frmPlanetTransitcheck m_frmPlanetTransitcheck;

		public frmPrintSelection m_frmPrintSelection;

		public frmProgressionTable m_frmProgressionTable;

		public FrmRandNumber m_FrmRandNumber;

		public FrmSearchSignificator m_FrmSearchSignificator;

		public FrmThihi_Change m_FrmThihi_Change;

		public frmUtchaNeecha m_frmUtchaNeecha;

		public frmVedicForm m_frmVedicForm;

		public Frontpage m_Frontpage;

		public Hora m_Hora;

		public Kalachakram m_Kalachakram;

		public KBPrediciton_Planet m_KBPrediciton_Planet;

		public KBPrediction m_KBPrediction;

		public Lagna_Dasa m_Lagna_Dasa;

		public Login m_Login;

		public MoonTransit m_MoonTransit;

		public Place m_Place;

		public Print_Single_page m_Print_Single_page;

		public Printing_support m_Printing_support;

		public PrintPage_lagnaDasa m_PrintPage_lagnaDasa;

		public Setup_Wizard m_Setup_Wizard;

		public Single_Portrait m_Single_Portrait;

		public SplashScreen1 m_SplashScreen1;

		public Time_Zone m_Time_Zone;

		[ThreadStatic]
		private static Hashtable m_FormBeingCreated;

		public _249ChartPrint _249ChartPrint
		{
			[DebuggerNonUserCode]
			get
			{
				m__249ChartPrint = Create__Instance__(m__249ChartPrint);
				return m__249ChartPrint;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m__249ChartPrint)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m__249ChartPrint);
				}
			}
		}

		public _249Hourly _249Hourly
		{
			[DebuggerNonUserCode]
			get
			{
				m__249Hourly = Create__Instance__(m__249Hourly);
				return m__249Hourly;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m__249Hourly)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m__249Hourly);
				}
			}
		}

		public _249HourlyPrint _249HourlyPrint
		{
			[DebuggerNonUserCode]
			get
			{
				m__249HourlyPrint = Create__Instance__(m__249HourlyPrint);
				return m__249HourlyPrint;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m__249HourlyPrint)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m__249HourlyPrint);
				}
			}
		}

		public AboutBox1 AboutBox1
		{
			[DebuggerNonUserCode]
			get
			{
				m_AboutBox1 = Create__Instance__(m_AboutBox1);
				return m_AboutBox1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_AboutBox1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_AboutBox1);
				}
			}
		}

		public Chart Chart
		{
			[DebuggerNonUserCode]
			get
			{
				m_Chart = Create__Instance__(m_Chart);
				return m_Chart;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Chart)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Chart);
				}
			}
		}

		public Citys Citys
		{
			[DebuggerNonUserCode]
			get
			{
				m_Citys = Create__Instance__(m_Citys);
				return m_Citys;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Citys)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Citys);
				}
			}
		}

		public Clients Clients
		{
			[DebuggerNonUserCode]
			get
			{
				m_Clients = Create__Instance__(m_Clients);
				return m_Clients;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Clients)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Clients);
				}
			}
		}

		public dasatable dasatable
		{
			[DebuggerNonUserCode]
			get
			{
				m_dasatable = Create__Instance__(m_dasatable);
				return m_dasatable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_dasatable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_dasatable);
				}
			}
		}

		public Editor Editor
		{
			[DebuggerNonUserCode]
			get
			{
				m_Editor = Create__Instance__(m_Editor);
				return m_Editor;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Editor)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Editor);
				}
			}
		}

		public Event_Fixing Event_Fixing
		{
			[DebuggerNonUserCode]
			get
			{
				m_Event_Fixing = Create__Instance__(m_Event_Fixing);
				return m_Event_Fixing;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Event_Fixing)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Event_Fixing);
				}
			}
		}

		public Form2 Form2
		{
			[DebuggerNonUserCode]
			get
			{
				m_Form2 = Create__Instance__(m_Form2);
				return m_Form2;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Form2)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Form2);
				}
			}
		}

		public frm9daysTransit frm9daysTransit
		{
			[DebuggerNonUserCode]
			get
			{
				m_frm9daysTransit = Create__Instance__(m_frm9daysTransit);
				return m_frm9daysTransit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frm9daysTransit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frm9daysTransit);
				}
			}
		}

		public frm_Aspect_Conjuction frm_Aspect_Conjuction
		{
			[DebuggerNonUserCode]
			get
			{
				m_frm_Aspect_Conjuction = Create__Instance__(m_frm_Aspect_Conjuction);
				return m_frm_Aspect_Conjuction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frm_Aspect_Conjuction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frm_Aspect_Conjuction);
				}
			}
		}

		public frm_conv_sign frm_conv_sign
		{
			[DebuggerNonUserCode]
			get
			{
				m_frm_conv_sign = Create__Instance__(m_frm_conv_sign);
				return m_frm_conv_sign;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frm_conv_sign)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frm_conv_sign);
				}
			}
		}

		public FrmChange9Days_Pada FrmChange9Days_Pada
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmChange9Days_Pada = Create__Instance__(m_FrmChange9Days_Pada);
				return m_FrmChange9Days_Pada;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmChange9Days_Pada)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmChange9Days_Pada);
				}
			}
		}

		public frmChartCopy frmChartCopy
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmChartCopy = Create__Instance__(m_frmChartCopy);
				return m_frmChartCopy;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmChartCopy)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmChartCopy);
				}
			}
		}

		public frmClientInput frmClientInput
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmClientInput = Create__Instance__(m_frmClientInput);
				return m_frmClientInput;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmClientInput)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmClientInput);
				}
			}
		}

		public frmDasaLagna frmDasaLagna
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmDasaLagna = Create__Instance__(m_frmDasaLagna);
				return m_frmDasaLagna;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmDasaLagna)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmDasaLagna);
				}
			}
		}

		public FrmDrikPanchanga FrmDrikPanchanga
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmDrikPanchanga = Create__Instance__(m_FrmDrikPanchanga);
				return m_FrmDrikPanchanga;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmDrikPanchanga)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmDrikPanchanga);
				}
			}
		}

		public frmEphemeries_PlanetPostion frmEphemeries_PlanetPostion
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmEphemeries_PlanetPostion = Create__Instance__(m_frmEphemeries_PlanetPostion);
				return m_frmEphemeries_PlanetPostion;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmEphemeries_PlanetPostion)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmEphemeries_PlanetPostion);
				}
			}
		}

		public FrmFormualaSignificator FrmFormualaSignificator
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmFormualaSignificator = Create__Instance__(m_FrmFormualaSignificator);
				return m_FrmFormualaSignificator;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmFormualaSignificator)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmFormualaSignificator);
				}
			}
		}

		public frmGati frmGati
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmGati = Create__Instance__(m_frmGati);
				return m_frmGati;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmGati)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmGati);
				}
			}
		}

		public FrmLagna_dasa_Change FrmLagna_dasa_Change
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmLagna_dasa_Change = Create__Instance__(m_FrmLagna_dasa_Change);
				return m_FrmLagna_dasa_Change;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmLagna_dasa_Change)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmLagna_dasa_Change);
				}
			}
		}

		public frmLagnaDasaDetails frmLagnaDasaDetails
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLagnaDasaDetails = Create__Instance__(m_frmLagnaDasaDetails);
				return m_frmLagnaDasaDetails;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLagnaDasaDetails)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLagnaDasaDetails);
				}
			}
		}

		public FrmLagnaDasaNew FrmLagnaDasaNew
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmLagnaDasaNew = Create__Instance__(m_FrmLagnaDasaNew);
				return m_FrmLagnaDasaNew;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmLagnaDasaNew)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmLagnaDasaNew);
				}
			}
		}

		public frmLagnaDasaNew_TransitSoochma frmLagnaDasaNew_TransitSoochma
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLagnaDasaNew_TransitSoochma = Create__Instance__(m_frmLagnaDasaNew_TransitSoochma);
				return m_frmLagnaDasaNew_TransitSoochma;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLagnaDasaNew_TransitSoochma)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLagnaDasaNew_TransitSoochma);
				}
			}
		}

		public frmLagnadasaRP frmLagnadasaRP
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLagnadasaRP = Create__Instance__(m_frmLagnadasaRP);
				return m_frmLagnadasaRP;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLagnadasaRP)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLagnadasaRP);
				}
			}
		}

		public frmLagnaTransitSoochma frmLagnaTransitSoochma
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLagnaTransitSoochma = Create__Instance__(m_frmLagnaTransitSoochma);
				return m_frmLagnaTransitSoochma;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLagnaTransitSoochma)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLagnaTransitSoochma);
				}
			}
		}

		public frmLocationSearchMarriageMatching frmLocationSearchMarriageMatching
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLocationSearchMarriageMatching = Create__Instance__(m_frmLocationSearchMarriageMatching);
				return m_frmLocationSearchMarriageMatching;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLocationSearchMarriageMatching)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLocationSearchMarriageMatching);
				}
			}
		}

		public frmLogin frmLogin
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmLogin = Create__Instance__(m_frmLogin);
				return m_frmLogin;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmLogin)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmLogin);
				}
			}
		}

		public FrmMain FrmMain
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmMain = Create__Instance__(m_FrmMain);
				return m_FrmMain;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmMain)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmMain);
				}
			}
		}

		public frmMarriageMatching frmMarriageMatching
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMarriageMatching = Create__Instance__(m_frmMarriageMatching);
				return m_frmMarriageMatching;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMarriageMatching)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMarriageMatching);
				}
			}
		}

		public frmMarriageMatchingResult frmMarriageMatchingResult
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMarriageMatchingResult = Create__Instance__(m_frmMarriageMatchingResult);
				return m_frmMarriageMatchingResult;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMarriageMatchingResult)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMarriageMatchingResult);
				}
			}
		}

		public frmMundane frmMundane
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmMundane = Create__Instance__(m_frmMundane);
				return m_frmMundane;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmMundane)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmMundane);
				}
			}
		}

		public FrmNewCuspChart FrmNewCuspChart
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmNewCuspChart = Create__Instance__(m_FrmNewCuspChart);
				return m_FrmNewCuspChart;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmNewCuspChart)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmNewCuspChart);
				}
			}
		}

		public frmNumerology frmNumerology
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmNumerology = Create__Instance__(m_frmNumerology);
				return m_frmNumerology;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmNumerology)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmNumerology);
				}
			}
		}

		public frmPlanetRiseSet frmPlanetRiseSet
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPlanetRiseSet = Create__Instance__(m_frmPlanetRiseSet);
				return m_frmPlanetRiseSet;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPlanetRiseSet)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPlanetRiseSet);
				}
			}
		}

		public frmPlanetTransitcheck frmPlanetTransitcheck
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPlanetTransitcheck = Create__Instance__(m_frmPlanetTransitcheck);
				return m_frmPlanetTransitcheck;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPlanetTransitcheck)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPlanetTransitcheck);
				}
			}
		}

		public frmPrintSelection frmPrintSelection
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmPrintSelection = Create__Instance__(m_frmPrintSelection);
				return m_frmPrintSelection;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmPrintSelection)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmPrintSelection);
				}
			}
		}

		public frmProgressionTable frmProgressionTable
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmProgressionTable = Create__Instance__(m_frmProgressionTable);
				return m_frmProgressionTable;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmProgressionTable)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmProgressionTable);
				}
			}
		}

		public FrmRandNumber FrmRandNumber
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmRandNumber = Create__Instance__(m_FrmRandNumber);
				return m_FrmRandNumber;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmRandNumber)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmRandNumber);
				}
			}
		}

		public FrmSearchSignificator FrmSearchSignificator
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmSearchSignificator = Create__Instance__(m_FrmSearchSignificator);
				return m_FrmSearchSignificator;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmSearchSignificator)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmSearchSignificator);
				}
			}
		}

		public FrmThihi_Change FrmThihi_Change
		{
			[DebuggerNonUserCode]
			get
			{
				m_FrmThihi_Change = Create__Instance__(m_FrmThihi_Change);
				return m_FrmThihi_Change;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_FrmThihi_Change)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_FrmThihi_Change);
				}
			}
		}

		public frmUtchaNeecha frmUtchaNeecha
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmUtchaNeecha = Create__Instance__(m_frmUtchaNeecha);
				return m_frmUtchaNeecha;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmUtchaNeecha)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmUtchaNeecha);
				}
			}
		}

		public frmVedicForm frmVedicForm
		{
			[DebuggerNonUserCode]
			get
			{
				m_frmVedicForm = Create__Instance__(m_frmVedicForm);
				return m_frmVedicForm;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_frmVedicForm)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_frmVedicForm);
				}
			}
		}

		public Frontpage Frontpage
		{
			[DebuggerNonUserCode]
			get
			{
				m_Frontpage = Create__Instance__(m_Frontpage);
				return m_Frontpage;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Frontpage)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Frontpage);
				}
			}
		}

		public Hora Hora
		{
			[DebuggerNonUserCode]
			get
			{
				m_Hora = Create__Instance__(m_Hora);
				return m_Hora;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Hora)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Hora);
				}
			}
		}

		public Kalachakram Kalachakram
		{
			[DebuggerNonUserCode]
			get
			{
				m_Kalachakram = Create__Instance__(m_Kalachakram);
				return m_Kalachakram;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Kalachakram)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Kalachakram);
				}
			}
		}

		public KBPrediciton_Planet KBPrediciton_Planet
		{
			[DebuggerNonUserCode]
			get
			{
				m_KBPrediciton_Planet = Create__Instance__(m_KBPrediciton_Planet);
				return m_KBPrediciton_Planet;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_KBPrediciton_Planet)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_KBPrediciton_Planet);
				}
			}
		}

		public KBPrediction KBPrediction
		{
			[DebuggerNonUserCode]
			get
			{
				m_KBPrediction = Create__Instance__(m_KBPrediction);
				return m_KBPrediction;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_KBPrediction)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_KBPrediction);
				}
			}
		}

		public Lagna_Dasa Lagna_Dasa
		{
			[DebuggerNonUserCode]
			get
			{
				m_Lagna_Dasa = Create__Instance__(m_Lagna_Dasa);
				return m_Lagna_Dasa;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Lagna_Dasa)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Lagna_Dasa);
				}
			}
		}

		public Login Login
		{
			[DebuggerNonUserCode]
			get
			{
				m_Login = Create__Instance__(m_Login);
				return m_Login;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Login)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Login);
				}
			}
		}

		public MoonTransit MoonTransit
		{
			[DebuggerNonUserCode]
			get
			{
				m_MoonTransit = Create__Instance__(m_MoonTransit);
				return m_MoonTransit;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_MoonTransit)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_MoonTransit);
				}
			}
		}

		public Place Place
		{
			[DebuggerNonUserCode]
			get
			{
				m_Place = Create__Instance__(m_Place);
				return m_Place;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Place)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Place);
				}
			}
		}

		public Print_Single_page Print_Single_page
		{
			[DebuggerNonUserCode]
			get
			{
				m_Print_Single_page = Create__Instance__(m_Print_Single_page);
				return m_Print_Single_page;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Print_Single_page)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Print_Single_page);
				}
			}
		}

		public Printing_support Printing_support
		{
			[DebuggerNonUserCode]
			get
			{
				m_Printing_support = Create__Instance__(m_Printing_support);
				return m_Printing_support;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Printing_support)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Printing_support);
				}
			}
		}

		public PrintPage_lagnaDasa PrintPage_lagnaDasa
		{
			[DebuggerNonUserCode]
			get
			{
				m_PrintPage_lagnaDasa = Create__Instance__(m_PrintPage_lagnaDasa);
				return m_PrintPage_lagnaDasa;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_PrintPage_lagnaDasa)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_PrintPage_lagnaDasa);
				}
			}
		}

		public Setup_Wizard Setup_Wizard
		{
			[DebuggerNonUserCode]
			get
			{
				m_Setup_Wizard = Create__Instance__(m_Setup_Wizard);
				return m_Setup_Wizard;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Setup_Wizard)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Setup_Wizard);
				}
			}
		}

		public Single_Portrait Single_Portrait
		{
			[DebuggerNonUserCode]
			get
			{
				m_Single_Portrait = Create__Instance__(m_Single_Portrait);
				return m_Single_Portrait;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Single_Portrait)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Single_Portrait);
				}
			}
		}

		public SplashScreen1 SplashScreen1
		{
			[DebuggerNonUserCode]
			get
			{
				m_SplashScreen1 = Create__Instance__(m_SplashScreen1);
				return m_SplashScreen1;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_SplashScreen1)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_SplashScreen1);
				}
			}
		}

		public Time_Zone Time_Zone
		{
			[DebuggerNonUserCode]
			get
			{
				m_Time_Zone = Create__Instance__(m_Time_Zone);
				return m_Time_Zone;
			}
			[DebuggerNonUserCode]
			set
			{
				if (value != m_Time_Zone)
				{
					if (value != null)
					{
						throw new ArgumentException("Property can only be set to Nothing");
					}
					Dispose__Instance__(ref m_Time_Zone);
				}
			}
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T Instance) where T : Form, new()
		{
			if (Instance == null || (((Control)Instance).IsDisposed ? true : false))
			{
				if (m_FormBeingCreated != null)
				{
					if (m_FormBeingCreated.ContainsKey(typeof(T)))
					{
						throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
					}
				}
				else
				{
					m_FormBeingCreated = new Hashtable();
				}
				m_FormBeingCreated.Add(typeof(T), null);
				try
				{
					return new T();
				}
				catch (TargetInvocationException ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					ProjectData.SetProjectError((Exception)ex);
					return ex.InnerException != null;
				}).Invoke())
				{
					string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", new string[1] { ex.InnerException.Message });
					throw new InvalidOperationException(resourceString, ex.InnerException);
				}
				finally
				{
					m_FormBeingCreated.Remove(typeof(T));
				}
			}
			return Instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance) where T : Form
		{
			((Component)instance).Dispose();
			instance = default(T);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		public MyForms()
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal new Type GetType()
		{
			return typeof(MyForms);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}
	}

	[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class MyWebServices
	{
		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object o)
		{
			return base.Equals(RuntimeHelpers.GetObjectValue(o));
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		[DebuggerHidden]
		internal new Type GetType()
		{
			return typeof(MyWebServices);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		[DebuggerHidden]
		private static T Create__Instance__<T>(T instance) where T : new()
		{
			if (instance == null)
			{
				return new T();
			}
			return instance;
		}

		[DebuggerHidden]
		private void Dispose__Instance__<T>(ref T instance)
		{
			instance = default(T);
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public MyWebServices()
		{
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	internal sealed class ThreadSafeObjectProvider<T> where T : new()
	{
		[CompilerGenerated]
		[ThreadStatic]
		private static T m_ThreadStaticValue;

		internal T GetInstance
		{
			[DebuggerHidden]
			get
			{
				if (m_ThreadStaticValue == null)
				{
					m_ThreadStaticValue = new T();
				}
				return m_ThreadStaticValue;
			}
		}

		[DebuggerHidden]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ThreadSafeObjectProvider()
		{
		}
	}

	private static readonly ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new ThreadSafeObjectProvider<MyComputer>();

	private static readonly ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new ThreadSafeObjectProvider<MyApplication>();

	private static readonly ThreadSafeObjectProvider<User> m_UserObjectProvider = new ThreadSafeObjectProvider<User>();

	private static ThreadSafeObjectProvider<MyForms> m_MyFormsObjectProvider = new ThreadSafeObjectProvider<MyForms>();

	private static readonly ThreadSafeObjectProvider<MyWebServices> m_MyWebServicesObjectProvider = new ThreadSafeObjectProvider<MyWebServices>();

	[HelpKeyword("My.Computer")]
	internal static MyComputer Computer
	{
		[DebuggerHidden]
		get
		{
			return m_ComputerObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Application")]
	internal static MyApplication Application
	{
		[DebuggerHidden]
		get
		{
			return m_AppObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.User")]
	internal static User User
	{
		[DebuggerHidden]
		get
		{
			return m_UserObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.Forms")]
	internal static MyForms Forms
	{
		[DebuggerHidden]
		get
		{
			return m_MyFormsObjectProvider.GetInstance;
		}
	}

	[HelpKeyword("My.WebServices")]
	internal static MyWebServices WebServices
	{
		[DebuggerHidden]
		get
		{
			return m_MyWebServicesObjectProvider.GetInstance;
		}
	}
}
