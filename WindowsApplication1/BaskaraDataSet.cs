using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[Serializable]
[HelpKeyword("vs.data.DataSet")]
[ToolboxItem(true)]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("BaskaraDataSet")]
[DesignerCategory("code")]
public class BaskaraDataSet : DataSet
{
	public delegate void LockRowChangeEventHandler(object sender, LockRowChangeEvent e);

	[Serializable]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class LockDataTable : TypedTableBase<LockRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnID;

		private DataColumn columnUSB;

		private DataColumn columnMBD;

		private DataColumn columnCPU;

		private DataColumn columnPass;

		[DebuggerNonUserCode]
		public DataColumn IDColumn => columnID;

		[DebuggerNonUserCode]
		public DataColumn USBColumn => columnUSB;

		[DebuggerNonUserCode]
		public DataColumn MBDColumn => columnMBD;

		[DebuggerNonUserCode]
		public DataColumn CPUColumn => columnCPU;

		[DebuggerNonUserCode]
		public DataColumn PassColumn => columnPass;

		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		public LockRow this[int index] => (LockRow)Rows[index];

		[method: DebuggerNonUserCode]
		public event LockRowChangeEventHandler LockRowChanging;

		[method: DebuggerNonUserCode]
		public event LockRowChangeEventHandler LockRowChanged;

		[method: DebuggerNonUserCode]
		public event LockRowChangeEventHandler LockRowDeleting;

		[method: DebuggerNonUserCode]
		public event LockRowChangeEventHandler LockRowDeleted;

		[DebuggerNonUserCode]
		public LockDataTable()
		{
			lock (__ENCList)
			{
				__ENCList.Add(new WeakReference(this));
			}
			TableName = "Lock";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		internal LockDataTable(DataTable table)
		{
			lock (__ENCList)
			{
				__ENCList.Add(new WeakReference(this));
			}
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		protected LockDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			lock (__ENCList)
			{
				__ENCList.Add(new WeakReference(this));
			}
			InitVars();
		}

		[DebuggerNonUserCode]
		public void AddLockRow(LockRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		public LockRow AddLockRow(string USB, string MBD, string CPU, string Pass)
		{
			LockRow lockRow = (LockRow)NewRow();
			object[] itemArray = new object[5] { null, USB, MBD, CPU, Pass };
			lockRow.ItemArray = itemArray;
			Rows.Add(lockRow);
			return lockRow;
		}

		[DebuggerNonUserCode]
		public LockRow FindByID(int ID)
		{
			return (LockRow)Rows.Find(new object[1] { ID });
		}

		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			LockDataTable lockDataTable = (LockDataTable)base.Clone();
			lockDataTable.InitVars();
			return lockDataTable;
		}

		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new LockDataTable();
		}

		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnID = base.Columns["ID"];
			columnUSB = base.Columns["USB"];
			columnMBD = base.Columns["MBD"];
			columnCPU = base.Columns["CPU"];
			columnPass = base.Columns["Pass"];
		}

		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnID = new DataColumn("ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnID);
			columnUSB = new DataColumn("USB", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUSB);
			columnMBD = new DataColumn("MBD", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMBD);
			columnCPU = new DataColumn("CPU", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCPU);
			columnPass = new DataColumn("Pass", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPass);
			Constraints.Add(new UniqueConstraint("Constraint1", new DataColumn[1] { columnID }, isPrimaryKey: true));
			columnID.AutoIncrement = true;
			columnID.AutoIncrementSeed = -1L;
			columnID.AutoIncrementStep = -1L;
			columnID.AllowDBNull = false;
			columnID.Unique = true;
			columnUSB.MaxLength = 255;
			columnMBD.MaxLength = 255;
			columnCPU.MaxLength = 255;
			columnPass.MaxLength = 255;
		}

		[DebuggerNonUserCode]
		public LockRow NewLockRow()
		{
			return (LockRow)NewRow();
		}

		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new LockRow(builder);
		}

		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(LockRow);
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (LockRowChanged != null)
			{
				LockRowChanged?.Invoke(this, new LockRowChangeEvent((LockRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (LockRowChanging != null)
			{
				LockRowChanging?.Invoke(this, new LockRowChangeEvent((LockRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (LockRowDeleted != null)
			{
				LockRowDeleted?.Invoke(this, new LockRowChangeEvent((LockRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (LockRowDeleting != null)
			{
				LockRowDeleting?.Invoke(this, new LockRowChangeEvent((LockRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		public void RemoveLockRow(LockRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			BaskaraDataSet baskaraDataSet = new BaskaraDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal minOccurs = 0m;
			xmlSchemaAny.MinOccurs = minOccurs;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			minOccurs = 1m;
			xmlSchemaAny2.MinOccurs = minOccurs;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = baskaraDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "LockDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = baskaraDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class LockRow : DataRow
	{
		private LockDataTable tableLock;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return Conversions.ToInteger(this[tableLock.IDColumn]);
			}
			set
			{
				this[tableLock.IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string USB
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableLock.USBColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'USB' in table 'Lock' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableLock.USBColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string MBD
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableLock.MBDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MBD' in table 'Lock' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableLock.MBDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string CPU
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableLock.CPUColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CPU' in table 'Lock' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableLock.CPUColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		public string Pass
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableLock.PassColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Pass' in table 'Lock' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableLock.PassColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		internal LockRow(DataRowBuilder rb)
			: base(rb)
		{
			tableLock = (LockDataTable)Table;
		}

		[DebuggerNonUserCode]
		public bool IsUSBNull()
		{
			return IsNull(tableLock.USBColumn);
		}

		[DebuggerNonUserCode]
		public void SetUSBNull()
		{
			this[tableLock.USBColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		public bool IsMBDNull()
		{
			return IsNull(tableLock.MBDColumn);
		}

		[DebuggerNonUserCode]
		public void SetMBDNull()
		{
			this[tableLock.MBDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		public bool IsCPUNull()
		{
			return IsNull(tableLock.CPUColumn);
		}

		[DebuggerNonUserCode]
		public void SetCPUNull()
		{
			this[tableLock.CPUColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		public bool IsPassNull()
		{
			return IsNull(tableLock.PassColumn);
		}

		[DebuggerNonUserCode]
		public void SetPassNull()
		{
			this[tableLock.PassColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public class LockRowChangeEvent : EventArgs
	{
		private LockRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		public LockRow Row => eventRow;

		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		public LockRowChangeEvent(LockRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private LockDataTable tableLock;

	private SchemaSerializationMode _schemaSerializationMode;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public LockDataTable Lock => tableLock;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[DebuggerNonUserCode]
	[Browsable(true)]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataRelationCollection Relations => base.Relations;

	[DebuggerNonUserCode]
	public BaskaraDataSet()
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	protected BaskaraDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = Conversions.ToString(info.GetValue("XmlSchema", typeof(string)));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["Lock"] != null)
			{
				base.Tables.Add(new LockDataTable(dataSet.Tables["Lock"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		BaskaraDataSet baskaraDataSet = (BaskaraDataSet)base.Clone();
		baskaraDataSet.InitVars();
		baskaraDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return baskaraDataSet;
	}

	[DebuggerNonUserCode]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["Lock"] != null)
			{
				base.Tables.Add(new LockDataTable(dataSet.Tables["Lock"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tableLock = (LockDataTable)base.Tables["Lock"];
		if (initTable && tableLock != null)
		{
			tableLock.InitVars();
		}
	}

	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "BaskaraDataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/BaskaraDataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableLock = new LockDataTable();
		base.Tables.Add(tableLock);
	}

	[DebuggerNonUserCode]
	private bool ShouldSerializeLock()
	{
		return false;
	}

	[DebuggerNonUserCode]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		BaskaraDataSet baskaraDataSet = new BaskaraDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = baskaraDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = baskaraDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
