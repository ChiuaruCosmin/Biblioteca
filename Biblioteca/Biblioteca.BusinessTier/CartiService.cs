using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Biblioteca.DataSet;
using Biblioteca.DataTier;

namespace Biblioteca.BusinessTier
{
	public class CarteDetaliuDto
	{
		public int CarteId { get; set; }
		public string Titlu { get; set; } = "";
		public int AnPublicare { get; set; }
		public string Descriere { get; set; }
		public int EdituraId { get; set; }
		public List<int> AutorIds { get; set; } = new List<int>();
	}
	public class CartiService : IDisposable
	{
		private readonly BibliotecaDataSet _ds = new BibliotecaDataSet();
		private readonly EdituriAdapterComponent _edituri = new EdituriAdapterComponent();
		private readonly AutoriAdapterComponent _autori = new AutoriAdapterComponent();
		private readonly CartiAdapterComponent _carti = new CartiAdapterComponent();
		private readonly CarteAutoriAdapterComponent _carteAutori = new CarteAutoriAdapterComponent();
		private bool _loaded;
		private void EnsureLoaded()
		{
			if (_loaded)
				return;
			var ca = _ds.CarteAutori;
			var deSters = new System.Collections.Generic.List<System.Data.Constraint>();
			foreach (System.Data.Constraint c in ca.Constraints)
			{
				var uc = c as System.Data.UniqueConstraint;
				if (uc != null && uc.Columns.Length == 1 && (uc.Columns[0] == ca.AutorIdColumn || uc.Columns[0] == ca.CarteIdColumn))
				{
					deSters.Add(c);
				}
			}
			foreach (var c in deSters) ca.Constraints.Remove(c);
			ca.AutorIdColumn.Unique = false;
			ca.CarteIdColumn.Unique = false;
			ca.PrimaryKey = new[] { ca.CarteIdColumn, ca.AutorIdColumn };
			var ed = _ds.Edituri;
			if (ed.PrimaryKey == null || ed.PrimaryKey.Length == 0)
				ed.PrimaryKey = new[] { ed.EdituraIdColumn };
			var au = _ds.Autori;
			if (au.PrimaryKey == null || au.PrimaryKey.Length == 0)
				au.PrimaryKey = new[] { au.AutorIdColumn };
			var caCarti = _ds.Carti;
			if (caCarti.PrimaryKey == null || caCarti.PrimaryKey.Length == 0)
				caCarti.PrimaryKey = new[] { caCarti.CarteIdColumn };
			_edituri.Fill(_ds);
			_autori.Fill(_ds);
			_carti.Fill(_ds);
			_carteAutori.Fill(_ds);
			_loaded = true;
		}
		public void Dispose()
		{
			_edituri.Dispose();
			_autori.Dispose();
			_carti.Dispose();
			_carteAutori.Dispose();
		}
		public DataTable GetListaCarti()
		{
			EnsureLoaded();
			var table = new DataTable();
			table.Columns.Add("CarteId", typeof(int));
			table.Columns.Add("Titlu", typeof(string));
			table.Columns.Add("AnPublicare", typeof(int));
			table.Columns.Add("Editura", typeof(string));
			table.Columns.Add("Autori", typeof(string));
			foreach (BibliotecaDataSet.CartiRow c in _ds.Carti.Rows)
			{
				var e = _ds.Edituri.Rows.Find(new object[] { c.EdituraId }) as BibliotecaDataSet.EdituriRow;
				var numeEditura = e != null ? e.Nume : "";
				var autoriIds = _ds.CarteAutori
								.Where(ca => ca.CarteId == c.CarteId)
								.Select(ca => ca.AutorId)
								.ToList();
				var autoriNume = string.Join(", ",
											 autoriIds
											 .Select(id => _ds.Autori.Rows.Find(new object[] { id }) as BibliotecaDataSet.AutoriRow)
											 .Where(a => a != null)
											 .Select(a => a.NumeComplet));
				table.Rows.Add(c.CarteId, c.Titlu, c.AnPublicare, numeEditura, autoriNume);
			}

			return table;
		}
		public CarteDetaliuDto GetCarteDetaliu(int carteId)
		{
			EnsureLoaded();
			var c = _ds.Carti.Rows.Find(new object[] { carteId }) as BibliotecaDataSet.CartiRow;
			if (c == null)
				throw new InvalidOperationException("Cartea nu exista.");
			var autorIds = _ds.CarteAutori
						   .Where(x => x.CarteId == carteId)
						   .Select(x => x.AutorId)
						   .ToList();
			return new CarteDetaliuDto
			{
				CarteId = c.CarteId,
				Titlu = c.Titlu,
				AnPublicare = c.AnPublicare,
				Descriere = c.IsDescriereNull() ? null : c.Descriere,
				EdituraId = c.EdituraId,
				AutorIds = autorIds
			};
		}
		private static void ValidateCarte(string titlu, int an, int edituraId, IEnumerable<int> autorIds)
		{
			if (string.IsNullOrWhiteSpace(titlu))
				throw new ArgumentException("Titlul este obligatoriu.");
			if (edituraId <= 0)
				throw new ArgumentException("Selecteaza o editura.");
			if (autorIds == null || !autorIds.Any())
				throw new ArgumentException("Selecteaza cel putin un autor.");
		}
		public int AdaugaCarte(string titlu, int anPublicare, string descriere, int edituraId, IEnumerable<int> autorIds)
		{
			EnsureLoaded();
			ValidateCarte(titlu, anPublicare, edituraId, autorIds);
			var c = _ds.Carti.NewCartiRow();
			c.Titlu = titlu.Trim();
			c.AnPublicare = anPublicare;
			if (string.IsNullOrWhiteSpace(descriere))
				c.SetDescriereNull();
			else
				c.Descriere = descriere.Trim();
			c.EdituraId = edituraId;
			_ds.Carti.AddCartiRow(c);
			_carti.Update(_ds);
			foreach (var aid in autorIds.Distinct())
			{
				var link = _ds.CarteAutori.NewCarteAutoriRow();
				link.CarteId = c.CarteId;
				link.AutorId = aid;
				_ds.CarteAutori.AddCarteAutoriRow(link);
			}
			_carteAutori.Update(_ds);
			return c.CarteId;
		}
		public void ModificaCarte(int carteId, string titlu, int anPublicare, string descriere, int edituraId, IEnumerable<int> autorIds)
		{
			EnsureLoaded();
			ValidateCarte(titlu, anPublicare, edituraId, autorIds);
			var c = _ds.Carti.Rows.Find(new object[] { carteId }) as BibliotecaDataSet.CartiRow;
			if (c == null)
				throw new InvalidOperationException("Cartea nu exista.");
			c.Titlu = titlu.Trim();
			c.AnPublicare = anPublicare;
			if (string.IsNullOrWhiteSpace(descriere))
				c.SetDescriereNull();
			else
				c.Descriere = descriere.Trim();
			c.EdituraId = edituraId;
			_carti.Update(_ds);
			var noi = new HashSet<int>(autorIds.Distinct());
			var curente = _ds.CarteAutori.Where(x => x.CarteId == carteId).ToList();
			foreach (var row in curente)
				if (!noi.Contains(row.AutorId))
					row.Delete();
			var curenteSet = new HashSet<int>(
				curente.Where(r => r.RowState != DataRowState.Deleted).Select(r => r.AutorId));
			foreach (var aid in noi)
				if (!curenteSet.Contains(aid))
				{
					var link = _ds.CarteAutori.NewCarteAutoriRow();
					link.CarteId = carteId;
					link.AutorId = aid;
					_ds.CarteAutori.AddCarteAutoriRow(link);
				}
			_carteAutori.Update(_ds);
		}
		public void StergeCarte(int carteId)
		{
			EnsureLoaded();
			_carteAutori.DeleteByCarteId(carteId);
			_carti.DeleteById(carteId);
			var links = _ds.CarteAutori.Where(x => x.CarteId == carteId).ToList();
			foreach (var l in links) l.Delete();
			var c = _ds.Carti.Rows.Find(new object[] { carteId }) as BibliotecaDataSet.CartiRow;
			if (c != null)
				c.Delete();
			_ds.AcceptChanges();
		}
		public System.Data.DataTable GetListaCartiFiltrata(int? anDeLa, int? anPana, int? edituraId, string titluContine = null, System.Collections.Generic.IEnumerable<int> autorIds = null)
		{
			EnsureLoaded();
			var table = new System.Data.DataTable();
			table.Columns.Add("Titlu", typeof(string));
			table.Columns.Add("AnPublicare", typeof(int));
			table.Columns.Add("Editura", typeof(string));
			table.Columns.Add("Autori", typeof(string));
			string q = string.IsNullOrWhiteSpace(titluContine) ? null : titluContine.Trim();
			var filterAutori = (autorIds == null) ? null : new System.Collections.Generic.HashSet<int>(autorIds);
			foreach (BibliotecaDataSet.CartiRow c in _ds.Carti.Rows)
			{
				if (q != null && c.Titlu.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0)
					continue;
				if (anDeLa.HasValue && c.AnPublicare < anDeLa.Value)
					continue;
				if (anPana.HasValue && c.AnPublicare > anPana.Value)
					continue;
				if (edituraId.HasValue && c.EdituraId != edituraId.Value)
					continue;
				var autoriIdsCarte = _ds.CarteAutori
									 .Where(ca => ca.CarteId == c.CarteId)
									 .Select(ca => ca.AutorId)
									 .ToList();
				if (filterAutori != null && filterAutori.Count > 0)
				{
					bool ok = filterAutori.All(a => autoriIdsCarte.Contains(a));
					if (!ok)
						continue;
				}
				var e = _ds.Edituri.Rows.Find(new object[] { c.EdituraId }) as BibliotecaDataSet.EdituriRow;
				var numeEditura = e != null ? e.Nume : "";
				var autoriNume = string.Join(", ",
											 autoriIdsCarte
											 .Select(id => _ds.Autori.Rows.Find(new object[] { id }) as BibliotecaDataSet.AutoriRow)
											 .Where(a => a != null)
											 .Select(a => a.NumeComplet));
				table.Rows.Add(c.Titlu, c.AnPublicare, numeEditura, autoriNume);
			}
			return table;
		}
		public DataView GetEdituri()
		{
			EnsureLoaded();
			return _ds.Edituri.DefaultView;
		}
		public DataView GetAutori()
		{
			EnsureLoaded();
			return _ds.Autori.DefaultView;
		}
	}
}
