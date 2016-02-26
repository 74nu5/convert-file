using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace ConvertFile.Modele
{
	class Conversion
	{
		private Format from;
		private Format to;
		private FileStream fileFrom;
		private string type;

		public Format From
		{
			get
			{
				return from;
			}
		}

		public Format To
		{
			get
			{
				return to;
			}
		}

		public FileStream FileTo
		{
			get
			{
				return fileFrom;
			}
		}

		public string Type
		{
			get
			{
				return type;
			}
		}

		public string Nom
		{
			get
			{
				return from.Nom + "-->" + to.Nom;
			}
		}

		public Conversion(Format source, Format target, string typ, FileStream file)
		{
			from = source;
			to = target;
			type = typ;
			fileFrom = file;
		}

		public Conversion(Format source, Format target, FileStream file)
		{
			from = source;
			to = target;
			type = "";
			fileFrom = file;
		}

		public FileStream convertir()
		{
			FileStream f = null;
			Console.WriteLine("Conversion de " + from.Nom + " vers " + to.Nom + " en cours...");
			return f;
		}
	}
}
