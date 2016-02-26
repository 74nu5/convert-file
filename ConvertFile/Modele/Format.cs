using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConvertFile.Modele {
	class Format {
		private string name;
		private string info;
		private string pathIcone;

		private string type;

		public string Nom {
			get {
				return name;
			}
		}

		public string Extension {
			get {
				return "." + Nom;
			}
		}

		public string Info {
			get {
				return info;
			}
		}

		public string PathIcone {
			get {
				return pathIcone;
			}
		}

		public string Type {
			get {
				return type;
			}
		}

		public Format(string nom, string information, string path, string typ) {
			name = nom;
			info = information;
			pathIcone = path;
			type = typ;
		}

		public Format() {
			name = "";
			info = "";
			pathIcone = "";
			type = "";
		}

		public override string ToString() {
			return Nom + " : " + Info;
		}
	}
}
