using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace WindowsApplication1.My;

[EditorBrowsable(EditorBrowsableState.Never)]
[CompilerGenerated]
[DebuggerNonUserCode]
internal sealed class InternalXmlHelper
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	private sealed class RemoveNamespaceAttributesClosure
	{
		private readonly XNamespace[] m_ns;

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal RemoveNamespaceAttributesClosure(XNamespace[] ns)
		{
			m_ns = ns;
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal XElement ProcessXElement(XElement elem)
		{
			return RemoveNamespaceAttributes(m_ns, elem);
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal object ProcessObject(object obj)
		{
			XElement val = (XElement)((obj is XElement) ? obj : null);
			if (val != null)
			{
				return RemoveNamespaceAttributes(m_ns, val);
			}
			return obj;
		}
	}

	public static string Value
	{
		get
		{
			using (IEnumerator<XElement> enumerator = source.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					XElement current = enumerator.Current;
					return current.Value;
				}
			}
			return null;
		}
		set
		{
			using IEnumerator<XElement> enumerator = source.GetEnumerator();
			if (enumerator.MoveNext())
			{
				XElement current = enumerator.Current;
				current.Value = value;
			}
		}
	}

	public static string AttributeValue
	{
		get
		{
			using (IEnumerator<XElement> enumerator = source.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					XElement current = enumerator.Current;
					return (string)current.Attribute(name);
				}
			}
			return null;
		}
		set
		{
			using IEnumerator<XElement> enumerator = source.GetEnumerator();
			if (enumerator.MoveNext())
			{
				XElement current = enumerator.Current;
				current.SetAttributeValue(name, (object)value);
			}
		}
	}

	public static string AttributeValue
	{
		get
		{
			return (string)source.Attribute(name);
		}
		set
		{
			source.SetAttributeValue(name, (object)value);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	private InternalXmlHelper()
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static XAttribute CreateAttribute(XName name, object value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (value == null)
		{
			return null;
		}
		return new XAttribute(name, RuntimeHelpers.GetObjectValue(value));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static XAttribute CreateNamespaceAttribute(XName name, XNamespace ns)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		XAttribute val = new XAttribute(name, (object)ns.NamespaceName);
		((XObject)val).AddAnnotation((object)ns);
		return val;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static object RemoveNamespaceAttributes(XNamespace[] ns, object obj)
	{
		if ((ns != null && obj != null) ? true : false)
		{
			XElement val = (XElement)((obj is XElement) ? obj : null);
			if (val != null)
			{
				return RemoveNamespaceAttributes(ns, val);
			}
			if (obj is IEnumerable obj2)
			{
				return RemoveNamespaceAttributes(ns, obj2);
			}
		}
		return obj;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IEnumerable RemoveNamespaceAttributes(XNamespace[] ns, IEnumerable obj)
	{
		if ((ns != null && obj != null) ? true : false)
		{
			if (obj is IEnumerable<XElement> source)
			{
				return source.Select(new RemoveNamespaceAttributesClosure(ns).ProcessXElement);
			}
			return obj.Cast<object>().Select(new RemoveNamespaceAttributesClosure(ns).ProcessObject);
		}
		return obj;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static XElement RemoveNamespaceAttributes(XNamespace[] ns, XElement e)
	{
		checked
		{
			if ((ns != null && e != null) ? true : false)
			{
				XAttribute val = e.FirstAttribute;
				while (val != null)
				{
					XAttribute nextAttribute = val.NextAttribute;
					if (val.IsNamespaceDeclaration)
					{
						XNamespace val2 = ((XObject)val).Annotation<XNamespace>();
						if (val2 != null)
						{
							int num = ns.Length - 1;
							int num2 = num;
							int num3 = 0;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								if (val2 == ns[num3])
								{
									val.Remove();
									break;
								}
								num3++;
							}
						}
					}
					val = nextAttribute;
				}
			}
			return e;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static XNamespace GetNamespace(ref XNamespace xns, string ns)
	{
		if (xns == null)
		{
			xns = XNamespace.Get(ns);
		}
		return xns;
	}
}
