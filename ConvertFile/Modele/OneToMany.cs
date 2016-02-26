using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConvertFile.Modele {
	class OneToMany<T> where T : new() {
		private T one;
		private List<T> many;

		public OneToMany(T un, T firstElement) {
			one = un;
			many = new List<T>();
			many.Add(firstElement);
		}

		public OneToMany(T un, List<T> listElement) {
			one = un;
			many = listElement;
		}

		public OneToMany() {
			one = new T();
			many = new List<T>();
		}

		public List<T> Many {
			get {
				return many;
			}
		}

		public T One {
			get {
				return one;
			}
		}

	}
}
