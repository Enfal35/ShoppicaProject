using Shoppica.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	public class BaseService
	{
		public ShoppicaContext DB;
		public BaseService()
		{
			DB = new ShoppicaContext();
		}
	}
}
