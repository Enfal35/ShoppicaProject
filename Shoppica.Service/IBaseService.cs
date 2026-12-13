using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shoppica.Service
{
	/// <summary>
	/// T1:for SET
	/// T2:for GET
	/// </summary>
	/// <typeparam name="T1">Model</typeparam>
	/// <typeparam name="T2">ModelDTO</typeparam>
	public interface IBaseService<T1, T2> where T1 : class where T2 : class
	{
		void Add(T1 entity);
		void Update(T1 entity);
		void Delete(T1 entity);
		//IEnumerable<T2> GetAll();
		//T2 GetById(int id);
		//T2 Model2DTO(T1 entity);
		//T1 DTO2Model(T2 entity);

	}
}
