using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace ConvertFile.Modele {
	class Conversions {
		private static Conversions ts;

		private Dictionary<String, Format> listTypesSupported;
		private Dictionary<Format, List<Format>> mapConversions;

		private string style;

		public string Style {
			get {
				return style;
			}
		}

		public Dictionary<String, Format> Types {
			get {
				return listTypesSupported;
			}
		}

		public Dictionary<Format, List<Format>> ListConversions {
			get {
				return mapConversions;
			}
		}

		private Conversions() {
			XmlDocument document = new XmlDocument();
			document.Load("../../Ressources/conversions.xml");
			Console.WriteLine(document.NamespaceURI);
			//Instantiate an XmlNamespaceManager object.
			System.Xml.XmlNamespaceManager xmlnsManager = new System.Xml.XmlNamespaceManager(document.NameTable);

			xmlnsManager.AddNamespace("conv", "http://www.avonde.net/2010/convertFile/conv");
			Console.WriteLine(xmlnsManager.DefaultNamespace);

			listTypesSupported = new Dictionary<string, Format>();
			mapConversions = new Dictionary<Format, List<Format>>();

			style = document.SelectSingleNode("/conv:root/conv:style", xmlnsManager).SelectSingleNode("@id").Value; ;

			foreach (XmlNode elementExtensions in document.SelectNodes("/conv:root/*/conv:ext", xmlnsManager)) {
				string nom = elementExtensions.SelectSingleNode("@id").Value;
				string info = elementExtensions.SelectSingleNode("@info").Value;
				string path = elementExtensions.SelectSingleNode("@icon").Value;
				string type = elementExtensions.ParentNode.SelectSingleNode("@id").Value;
				Format ext = new Format(nom,info,path,type);
				Console.WriteLine(ext);
				listTypesSupported.Add(elementExtensions.SelectSingleNode("@id").Value, ext);
			}

			foreach (XmlNode elementExtensions in document.SelectNodes("/conv:root/*/conv:conversion", xmlnsManager)) {
				Format from = listTypesSupported[elementExtensions.SelectSingleNode("@from").Value];
				Format to = listTypesSupported[elementExtensions.SelectSingleNode("@to").Value];
				string type = elementExtensions.ParentNode.SelectSingleNode("@id").Value;
				if (!mapConversions.ContainsKey(from)) {
					mapConversions.Add(from, new List<Format>());
				}
				mapConversions[from].Add(to);
			}
		}

		public static Conversions getTypesSupported() {
			if (ts == null)
				ts = new Conversions();
			return ts;
		}
	}
}
