using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1.BaskaraDataSetTableAdapters;

[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[DesignerCategory("code")]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
[HelpKeyword("vs.data.TableAdapter")]
[DataObject(true)]
public class LockTableAdapter : Component
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("_adapter")]
	private OleDbDataAdapter __adapter;

	private OleDbConnection _connection;

	private OleDbTransaction _transaction;

	private OleDbCommand[] _commandCollection;

	private bool _clearBeforeFill;

	private virtual OleDbDataAdapter _adapter
	{
		[DebuggerNonUserCode]
		get
		{
			return __adapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			__adapter = value;
		}
	}

	[DebuggerNonUserCode]
	protected internal OleDbDataAdapter Adapter
	{
		get
		{
			if (_adapter == null)
			{
				InitAdapter();
			}
			return _adapter;
		}
	}

	[DebuggerNonUserCode]
	internal OleDbConnection Connection
	{
		get
		{
			if (_connection == null)
			{
				InitConnection();
			}
			return _connection;
		}
		set
		{
			_connection = value;
			if (Adapter.InsertCommand != null)
			{
				Adapter.InsertCommand.Connection = value;
			}
			if (Adapter.DeleteCommand != null)
			{
				Adapter.DeleteCommand.Connection = value;
			}
			if (Adapter.UpdateCommand != null)
			{
				Adapter.UpdateCommand.Connection = value;
			}
			for (int i = 0; i < CommandCollection.Length; i = checked(i + 1))
			{
				if (CommandCollection[i] != null)
				{
					CommandCollection[i].Connection = value;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	internal OleDbTransaction Transaction
	{
		get
		{
			return _transaction;
		}
		set
		{
			_transaction = value;
			for (int i = 0; i < CommandCollection.Length; i = checked(i + 1))
			{
				CommandCollection[i].Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.DeleteCommand != null) ? true : false)
			{
				Adapter.DeleteCommand.Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.InsertCommand != null) ? true : false)
			{
				Adapter.InsertCommand.Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.UpdateCommand != null) ? true : false)
			{
				Adapter.UpdateCommand.Transaction = _transaction;
			}
		}
	}

	[DebuggerNonUserCode]
	protected OleDbCommand[] CommandCollection
	{
		get
		{
			if (_commandCollection == null)
			{
				InitCommandCollection();
			}
			return _commandCollection;
		}
	}

	[DebuggerNonUserCode]
	public bool ClearBeforeFill
	{
		get
		{
			return _clearBeforeFill;
		}
		set
		{
			_clearBeforeFill = value;
		}
	}

	[DebuggerNonUserCode]
	public LockTableAdapter()
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	private void InitAdapter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected O, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Expected O, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected O, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Expected O, but got Unknown
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected O, but got Unknown
		//IL_0563: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Expected O, but got Unknown
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Expected O, but got Unknown
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Expected O, but got Unknown
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Expected O, but got Unknown
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Expected O, but got Unknown
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Expected O, but got Unknown
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_069f: Expected O, but got Unknown
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Expected O, but got Unknown
		_adapter = new OleDbDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "Lock";
		dataTableMapping.ColumnMappings.Add("ID", "ID");
		dataTableMapping.ColumnMappings.Add("USB", "USB");
		dataTableMapping.ColumnMappings.Add("MBD", "MBD");
		dataTableMapping.ColumnMappings.Add("CPU", "CPU");
		dataTableMapping.ColumnMappings.Add("Pass", "Pass");
		((DataAdapter)(object)_adapter).TableMappings.Add(dataTableMapping);
		_adapter.DeleteCommand = new OleDbCommand();
		_adapter.DeleteCommand.Connection = Connection;
		_adapter.DeleteCommand.CommandText = "DELETE FROM `Lock` WHERE ((`ID` = ?) AND ((? = 1 AND `USB` IS NULL) OR (`USB` = ?)) AND ((? = 1 AND `MBD` IS NULL) OR (`MBD` = ?)) AND ((? = 1 AND `CPU` IS NULL) OR (`CPU` = ?)) AND ((? = 1 AND `Pass` IS NULL) OR (`Pass` = ?)))";
		_adapter.DeleteCommand.CommandType = CommandType.Text;
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("Original_ID", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "ID", DataRowVersion.Original, false, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("IsNull_USB", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Original, true, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("Original_USB", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Original, false, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("IsNull_MBD", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Original, true, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("Original_MBD", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Original, false, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("IsNull_CPU", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Original, true, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("Original_CPU", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Original, false, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("IsNull_Pass", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Original, true, (object)null));
		_adapter.DeleteCommand.Parameters.Add(new OleDbParameter("Original_Pass", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Original, false, (object)null));
		_adapter.InsertCommand = new OleDbCommand();
		_adapter.InsertCommand.Connection = Connection;
		_adapter.InsertCommand.CommandText = "INSERT INTO `Lock` (`USB`, `MBD`, `CPU`, `Pass`) VALUES (?, ?, ?, ?)";
		_adapter.InsertCommand.CommandType = CommandType.Text;
		_adapter.InsertCommand.Parameters.Add(new OleDbParameter("USB", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Current, false, (object)null));
		_adapter.InsertCommand.Parameters.Add(new OleDbParameter("MBD", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Current, false, (object)null));
		_adapter.InsertCommand.Parameters.Add(new OleDbParameter("CPU", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Current, false, (object)null));
		_adapter.InsertCommand.Parameters.Add(new OleDbParameter("Pass", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Current, false, (object)null));
		_adapter.UpdateCommand = new OleDbCommand();
		_adapter.UpdateCommand.Connection = Connection;
		_adapter.UpdateCommand.CommandText = "UPDATE `Lock` SET `USB` = ?, `MBD` = ?, `CPU` = ?, `Pass` = ? WHERE ((`ID` = ?) AND ((? = 1 AND `USB` IS NULL) OR (`USB` = ?)) AND ((? = 1 AND `MBD` IS NULL) OR (`MBD` = ?)) AND ((? = 1 AND `CPU` IS NULL) OR (`CPU` = ?)) AND ((? = 1 AND `Pass` IS NULL) OR (`Pass` = ?)))";
		_adapter.UpdateCommand.CommandType = CommandType.Text;
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("USB", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Current, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("MBD", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Current, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("CPU", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Current, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Pass", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Current, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Original_ID", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "ID", DataRowVersion.Original, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("IsNull_USB", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Original, true, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Original_USB", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "USB", DataRowVersion.Original, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("IsNull_MBD", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Original, true, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Original_MBD", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "MBD", DataRowVersion.Original, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("IsNull_CPU", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Original, true, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Original_CPU", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "CPU", DataRowVersion.Original, false, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("IsNull_Pass", (OleDbType)3, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Original, true, (object)null));
		_adapter.UpdateCommand.Parameters.Add(new OleDbParameter("Original_Pass", (OleDbType)202, 0, ParameterDirection.Input, (byte)0, (byte)0, "Pass", DataRowVersion.Original, false, (object)null));
	}

	[DebuggerNonUserCode]
	private void InitConnection()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		_connection = new OleDbConnection();
		_connection.ConnectionString = MySettings.Default.BaskaraConnectionString;
	}

	[DebuggerNonUserCode]
	private void InitCommandCollection()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		_commandCollection = (OleDbCommand[])(object)new OleDbCommand[1];
		_commandCollection[0] = new OleDbCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "SELECT ID, USB, MBD, CPU, Pass FROM Lock";
		_commandCollection[0].CommandType = CommandType.Text;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	public virtual int Fill(BaskaraDataSet.LockDataTable dataTable)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return ((DbDataAdapter)(object)Adapter).Fill((DataTable)dataTable);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[DebuggerNonUserCode]
	public virtual BaskaraDataSet.LockDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		BaskaraDataSet.LockDataTable lockDataTable = new BaskaraDataSet.LockDataTable();
		((DbDataAdapter)(object)Adapter).Fill((DataTable)lockDataTable);
		return lockDataTable;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(BaskaraDataSet.LockDataTable dataTable)
	{
		return ((DbDataAdapter)(object)Adapter).Update((DataTable)dataTable);
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(BaskaraDataSet dataSet)
	{
		return ((DbDataAdapter)(object)Adapter).Update((DataSet)dataSet, "Lock");
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Update(DataRow dataRow)
	{
		return ((DbDataAdapter)(object)Adapter).Update(new DataRow[1] { dataRow });
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Update(DataRow[] dataRows)
	{
		return ((DbDataAdapter)(object)Adapter).Update(dataRows);
	}

	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Delete, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Delete(int Original_ID, string Original_USB, string Original_MBD, string Original_CPU, string Original_Pass)
	{
		Adapter.DeleteCommand.Parameters[0].Value = Original_ID;
		if (Original_USB == null)
		{
			Adapter.DeleteCommand.Parameters[1].Value = 1;
			Adapter.DeleteCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[1].Value = 0;
			Adapter.DeleteCommand.Parameters[2].Value = Original_USB;
		}
		if (Original_MBD == null)
		{
			Adapter.DeleteCommand.Parameters[3].Value = 1;
			Adapter.DeleteCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[3].Value = 0;
			Adapter.DeleteCommand.Parameters[4].Value = Original_MBD;
		}
		if (Original_CPU == null)
		{
			Adapter.DeleteCommand.Parameters[5].Value = 1;
			Adapter.DeleteCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[5].Value = 0;
			Adapter.DeleteCommand.Parameters[6].Value = Original_CPU;
		}
		if (Original_Pass == null)
		{
			Adapter.DeleteCommand.Parameters[7].Value = 1;
			Adapter.DeleteCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.DeleteCommand.Parameters[7].Value = 0;
			Adapter.DeleteCommand.Parameters[8].Value = Original_Pass;
		}
		ConnectionState state = Adapter.DeleteCommand.Connection.State;
		if ((Adapter.DeleteCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.DeleteCommand.Connection.Open();
		}
		try
		{
			return Adapter.DeleteCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.DeleteCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Insert, true)]
	[DebuggerNonUserCode]
	public virtual int Insert(string USB, string MBD, string CPU, string Pass)
	{
		if (USB == null)
		{
			Adapter.InsertCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[0].Value = USB;
		}
		if (MBD == null)
		{
			Adapter.InsertCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[1].Value = MBD;
		}
		if (CPU == null)
		{
			Adapter.InsertCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[2].Value = CPU;
		}
		if (Pass == null)
		{
			Adapter.InsertCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.InsertCommand.Parameters[3].Value = Pass;
		}
		ConnectionState state = Adapter.InsertCommand.Connection.State;
		if ((Adapter.InsertCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.InsertCommand.Connection.Open();
		}
		try
		{
			return Adapter.InsertCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.InsertCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Update, true)]
	public virtual int Update(string USB, string MBD, string CPU, string Pass, int Original_ID, string Original_USB, string Original_MBD, string Original_CPU, string Original_Pass)
	{
		if (USB == null)
		{
			Adapter.UpdateCommand.Parameters[0].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[0].Value = USB;
		}
		if (MBD == null)
		{
			Adapter.UpdateCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[1].Value = MBD;
		}
		if (CPU == null)
		{
			Adapter.UpdateCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[2].Value = CPU;
		}
		if (Pass == null)
		{
			Adapter.UpdateCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[3].Value = Pass;
		}
		Adapter.UpdateCommand.Parameters[4].Value = Original_ID;
		if (Original_USB == null)
		{
			Adapter.UpdateCommand.Parameters[5].Value = 1;
			Adapter.UpdateCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[5].Value = 0;
			Adapter.UpdateCommand.Parameters[6].Value = Original_USB;
		}
		if (Original_MBD == null)
		{
			Adapter.UpdateCommand.Parameters[7].Value = 1;
			Adapter.UpdateCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[7].Value = 0;
			Adapter.UpdateCommand.Parameters[8].Value = Original_MBD;
		}
		if (Original_CPU == null)
		{
			Adapter.UpdateCommand.Parameters[9].Value = 1;
			Adapter.UpdateCommand.Parameters[10].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[9].Value = 0;
			Adapter.UpdateCommand.Parameters[10].Value = Original_CPU;
		}
		if (Original_Pass == null)
		{
			Adapter.UpdateCommand.Parameters[11].Value = 1;
			Adapter.UpdateCommand.Parameters[12].Value = DBNull.Value;
		}
		else
		{
			Adapter.UpdateCommand.Parameters[11].Value = 0;
			Adapter.UpdateCommand.Parameters[12].Value = Original_Pass;
		}
		ConnectionState state = Adapter.UpdateCommand.Connection.State;
		if ((Adapter.UpdateCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			Adapter.UpdateCommand.Connection.Open();
		}
		try
		{
			return Adapter.UpdateCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				Adapter.UpdateCommand.Connection.Close();
			}
		}
	}
}
