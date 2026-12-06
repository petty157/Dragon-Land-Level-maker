using System;

namespace SocialPoint.Attributes
{
	public class TransitionAttrStorage : IAttrStorage
	{
		public IAttrStorage From;

		public IAttrStorage To;

		public TransitionAttrStorage(IAttrStorage from, IAttrStorage to)
		{
			From = from;
			To = to;
		}

		public Attr Load(string key)
		{
			Attr attr = From.Load(key);
			if (attr != null)
			{
				To.Save(key, attr);
			}
			else
			{
				attr = To.Load(key);
				if (attr != null)
				{
					From.Save(key, attr);
				}
			}
			return attr;
		}

		public bool Has(string key)
		{
			return From.Has(key) || To.Has(key);
		}

		public void Save(string key, Attr attr)
		{
			Attr attr2 = From.Load(key);
			From.Save(key, attr);
			try
			{
				To.Save(key, attr);
			}
			catch (Exception ex)
			{
				if (attr2 == null)
				{
					From.Remove(key);
				}
				else
				{
					From.Save(key, attr2);
				}
				throw ex;
			}
		}

		public void Remove(string key)
		{
			Attr attr = From.Load(key);
			From.Remove(key);
			try
			{
				To.Remove(key);
			}
			catch (Exception ex)
			{
				if (attr != null)
				{
					From.Save(key, attr);
				}
				throw ex;
			}
		}
	}
}
