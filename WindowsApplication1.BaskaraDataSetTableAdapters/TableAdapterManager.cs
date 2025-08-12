#define DEBUG
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.BaskaraDataSetTableAdapters;

[DesignerCategory("code")]
[ToolboxItem(true)]
[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
[HelpKeyword("vs.data.TableAdapterManager")]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerDesigner, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
public class TableAdapterManager : Component
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	public enum UpdateOrderOption
	{
		InsertUpdateDelete,
		UpdateInsertDelete
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "2.0.0.0")]
	private class SelfReferenceComparer : IComparer<DataRow>
	{
		private DataRelation _relation;

		private int _childFirst;

		[DebuggerNonUserCode]
		internal SelfReferenceComparer(DataRelation relation, bool childFirst)
		{
			_relation = relation;
			if (childFirst)
			{
				_childFirst = -1;
			}
			else
			{
				_childFirst = 1;
			}
		}

		[DebuggerNonUserCode]
		private bool IsChildAndParent(DataRow child, DataRow parent)
		{
			Debug.Assert(child != null);
			Debug.Assert(parent != null);
			DataRow parentRow = child.GetParentRow(_relation, DataRowVersion.Default);
			while ((parentRow != null && !object.ReferenceEquals(parentRow, child) && !object.ReferenceEquals(parentRow, parent)) ? true : false)
			{
				parentRow = parentRow.GetParentRow(_relation, DataRowVersion.Default);
			}
			if (parentRow == null)
			{
				parentRow = child.GetParentRow(_relation, DataRowVersion.Original);
				while ((parentRow != null && !object.ReferenceEquals(parentRow, child) && !object.ReferenceEquals(parentRow, parent)) ? true : false)
				{
					parentRow = parentRow.GetParentRow(_relation, DataRowVersion.Original);
				}
			}
			if (object.ReferenceEquals(parentRow, parent))
			{
				return true;
			}
			return false;
		}

		[DebuggerNonUserCode]
		public int Compare(DataRow row1, DataRow row2)
		{
			if (object.ReferenceEquals(row1, row2))
			{
				return 0;
			}
			if (row1 == null)
			{
				return -1;
			}
			if (row2 == null)
			{
				return 1;
			}
			if (IsChildAndParent(row1, row2))
			{
				return _childFirst;
			}
			if (IsChildAndParent(row2, row1))
			{
				return checked(-1 * _childFirst);
			}
			return 0;
		}

		int IComparer<DataRow>.Compare(DataRow row1, DataRow row2)
		{
			//ILSpy generated this explicit interface implementation from .override directive in Compare
			return this.Compare(row1, row2);
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private UpdateOrderOption _updateOrder;

	private LockTableAdapter _lockTableAdapter;

	private bool _backupDataSetBeforeUpdate;

	private IDbConnection _connection;

	[DebuggerNonUserCode]
	public UpdateOrderOption UpdateOrder
	{
		get
		{
			return _updateOrder;
		}
		set
		{
			_updateOrder = value;
		}
	}

	[Editor("Microsoft.VSDesigner.DataSource.Design.TableAdapterManagerPropertyEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor")]
	[DebuggerNonUserCode]
	public LockTableAdapter LockTableAdapter
	{
		get
		{
			return _lockTableAdapter;
		}
		set
		{
			_lockTableAdapter = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BackupDataSetBeforeUpdate
	{
		get
		{
			return _backupDataSetBeforeUpdate;
		}
		set
		{
			_backupDataSetBeforeUpdate = value;
		}
	}

	[Browsable(false)]
	[DebuggerNonUserCode]
	public IDbConnection Connection
	{
		get
		{
			if (_connection != null)
			{
				return _connection;
			}
			if ((_lockTableAdapter != null && _lockTableAdapter.Connection != null) ? true : false)
			{
				return (IDbConnection)_lockTableAdapter.Connection;
			}
			return null;
		}
		set
		{
			_connection = value;
		}
	}

	[Browsable(false)]
	[DebuggerNonUserCode]
	public int TableAdapterInstanceCount
	{
		get
		{
			int num = 0;
			if (_lockTableAdapter != null)
			{
				num = checked(num + 1);
			}
			return num;
		}
	}

	[DebuggerNonUserCode]
	public TableAdapterManager()
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
	}

	[DebuggerNonUserCode]
	private int UpdateUpdatedRows(BaskaraDataSet dataSet, List<DataRow> allChangedRows, List<DataRow> allAddedRows)
	{
		int num = 0;
		if (_lockTableAdapter != null)
		{
			DataRow[] updatedRows = dataSet.Lock.Select(null, null, DataViewRowState.ModifiedCurrent);
			updatedRows = GetRealUpdatedRows(updatedRows, allAddedRows);
			if ((updatedRows != null && 0 < updatedRows.Length) ? true : false)
			{
				num = checked(num + _lockTableAdapter.Update(updatedRows));
				allChangedRows.AddRange(updatedRows);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private int UpdateInsertedRows(BaskaraDataSet dataSet, List<DataRow> allAddedRows)
	{
		int num = 0;
		if (_lockTableAdapter != null)
		{
			DataRow[] array = dataSet.Lock.Select(null, null, DataViewRowState.Added);
			if ((array != null && 0 < array.Length) ? true : false)
			{
				num = checked(num + _lockTableAdapter.Update(array));
				allAddedRows.AddRange(array);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private int UpdateDeletedRows(BaskaraDataSet dataSet, List<DataRow> allChangedRows)
	{
		int num = 0;
		if (_lockTableAdapter != null)
		{
			DataRow[] array = dataSet.Lock.Select(null, null, DataViewRowState.Deleted);
			if ((array != null && 0 < array.Length) ? true : false)
			{
				num = checked(num + _lockTableAdapter.Update(array));
				allChangedRows.AddRange(array);
			}
		}
		return num;
	}

	[DebuggerNonUserCode]
	private DataRow[] GetRealUpdatedRows(DataRow[] updatedRows, List<DataRow> allAddedRows)
	{
		if (updatedRows == null || updatedRows.Length < 1)
		{
			return updatedRows;
		}
		if (allAddedRows == null || allAddedRows.Count < 1)
		{
			return updatedRows;
		}
		List<DataRow> list = new List<DataRow>();
		foreach (DataRow item in updatedRows)
		{
			if (!allAddedRows.Contains(item))
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	[DebuggerNonUserCode]
	public virtual int UpdateAll(BaskaraDataSet dataSet)
	{
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		if (!dataSet.HasChanges())
		{
			return 0;
		}
		if ((_lockTableAdapter != null && !MatchTableAdapterConnection((IDbConnection)_lockTableAdapter.Connection)) ? true : false)
		{
			throw new ArgumentException("All TableAdapters managed by a TableAdapterManager must use the same connection string.");
		}
		IDbConnection connection = Connection;
		if (connection == null)
		{
			throw new ApplicationException("TableAdapterManager contains no connection information. Set each TableAdapterManager TableAdapter property to a valid TableAdapter instance.");
		}
		bool flag = false;
		if ((connection.State & ConnectionState.Broken) == ConnectionState.Broken)
		{
			connection.Close();
		}
		if (connection.State == ConnectionState.Closed)
		{
			connection.Open();
			flag = true;
		}
		IDbTransaction dbTransaction = connection.BeginTransaction();
		if (dbTransaction == null)
		{
			throw new ApplicationException("The transaction cannot begin. The current data connection does not support transactions or the current state is not allowing the transaction to begin.");
		}
		List<DataRow> list = new List<DataRow>();
		List<DataRow> list2 = new List<DataRow>();
		List<DataAdapter> list3 = new List<DataAdapter>();
		Dictionary<object, IDbConnection> dictionary = new Dictionary<object, IDbConnection>();
		int num = 0;
		DataSet dataSet2 = null;
		if (BackupDataSetBeforeUpdate)
		{
			dataSet2 = new DataSet();
			dataSet2.Merge(dataSet);
		}
		checked
		{
			try
			{
				if (_lockTableAdapter != null)
				{
					dictionary.Add(_lockTableAdapter, (IDbConnection)_lockTableAdapter.Connection);
					_lockTableAdapter.Connection = (OleDbConnection)connection;
					_lockTableAdapter.Transaction = (OleDbTransaction)dbTransaction;
					if (((DataAdapter)(object)_lockTableAdapter.Adapter).AcceptChangesDuringUpdate)
					{
						((DataAdapter)(object)_lockTableAdapter.Adapter).AcceptChangesDuringUpdate = false;
						list3.Add((DataAdapter)(object)_lockTableAdapter.Adapter);
					}
				}
				if (UpdateOrder == UpdateOrderOption.UpdateInsertDelete)
				{
					num += UpdateUpdatedRows(dataSet, list, list2);
					num += UpdateInsertedRows(dataSet, list2);
				}
				else
				{
					num += UpdateInsertedRows(dataSet, list2);
					num += UpdateUpdatedRows(dataSet, list, list2);
				}
				num += UpdateDeletedRows(dataSet, list);
				dbTransaction.Commit();
				if (0 < list2.Count)
				{
					DataRow[] array = new DataRow[list2.Count - 1 + 1];
					list2.CopyTo(array);
					foreach (DataRow dataRow in array)
					{
						dataRow.AcceptChanges();
					}
				}
				if (0 < list.Count)
				{
					DataRow[] array2 = new DataRow[list.Count - 1 + 1];
					list.CopyTo(array2);
					foreach (DataRow dataRow2 in array2)
					{
						dataRow2.AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				dbTransaction.Rollback();
				if (BackupDataSetBeforeUpdate)
				{
					Debug.Assert(dataSet2 != null);
					dataSet.Clear();
					dataSet.Merge(dataSet2);
				}
				else if (0 < list2.Count)
				{
					DataRow[] array3 = new DataRow[list2.Count - 1 + 1];
					list2.CopyTo(array3);
					foreach (DataRow dataRow3 in array3)
					{
						dataRow3.AcceptChanges();
						dataRow3.SetAdded();
					}
				}
				throw ex2;
			}
			finally
			{
				if (flag)
				{
					connection.Close();
				}
				if (_lockTableAdapter != null)
				{
					_lockTableAdapter.Connection = (OleDbConnection)dictionary[_lockTableAdapter];
					_lockTableAdapter.Transaction = null;
				}
				if (0 < list3.Count)
				{
					DataAdapter[] array4 = new DataAdapter[list3.Count - 1 + 1];
					list3.CopyTo(array4);
					foreach (DataAdapter dataAdapter in array4)
					{
						dataAdapter.AcceptChangesDuringUpdate = true;
					}
				}
			}
			return num;
		}
	}

	[DebuggerNonUserCode]
	protected virtual void SortSelfReferenceRows(DataRow[] rows, DataRelation relation, bool childFirst)
	{
		Array.Sort(rows, new SelfReferenceComparer(relation, childFirst));
	}

	[DebuggerNonUserCode]
	protected virtual bool MatchTableAdapterConnection(IDbConnection inputConnection)
	{
		if (_connection != null)
		{
			return true;
		}
		if (Connection == null || inputConnection == null)
		{
			return true;
		}
		if (string.Equals(Connection.ConnectionString, inputConnection.ConnectionString, StringComparison.Ordinal))
		{
			return true;
		}
		return false;
	}
}
