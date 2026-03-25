using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using Biblioteca.BusinessTier;

namespace Biblioteca.UI
{
	public partial class ListeazaForm : Form
	{
		private readonly CartiService _service;
		private DataTable _current;
		public ListeazaForm(CartiService service)
		{
			InitializeComponent();
			_service = service;
		}
		private void ListeazaForm_Load(object sender, EventArgs e)
		{
			this.FormBorderStyle = FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.AcceptButton = btnTipareste;
			this.StartPosition = FormStartPosition.CenterParent;
			numDeLa.Minimum = 0;
			numDeLa.Maximum = 10000;
			numDeLa.Value = 0;
			numPana.Minimum = 0;
			numPana.Maximum = 10000;
			numPana.Value = 0;
			var dvE = _service.GetEdituri();
			var dtE = dvE.ToTable();
			var rAll = dtE.NewRow();
			rAll["Nume"] = "- toate -";
			rAll["EdituraId"] = 0;
			dtE.Rows.InsertAt(rAll, 0);
			cboEditura.DropDownStyle = ComboBoxStyle.DropDownList;
			cboEditura.DisplayMember = "Nume";
			cboEditura.ValueMember = "EdituraId";
			cboEditura.DataSource = dtE;
			cboEditura.SelectedIndex = 0;
			var dvA = _service.GetAutori();
			clbAutori.DataSource = dvA;
			clbAutori.DisplayMember = "NumeComplet";
			clbAutori.ValueMember = "AutorId";
			clbAutori.CheckOnClick = true;
			dgvPreview.AutoGenerateColumns = true;
			dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvPreview.ReadOnly = true;
			dgvPreview.RowHeadersVisible = false;
			dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			this.Text = "Listeaza - 0 rezultate";
		}
		private IEnumerable<int> GetCheckedAutorIds()
		{
			foreach (var item in clbAutori.CheckedItems)
			{
				var drv = item as DataRowView;
				if (drv != null)
					yield return Convert.ToInt32(drv["AutorId"]);
			}
		}
		private void btnTipareste_Click(object sender, EventArgs e)
		{
			string q = string.IsNullOrWhiteSpace(txtTitlu.Text) ? null : txtTitlu.Text.Trim();
			int deLaRaw = (int)numDeLa.Value;
			int panaRaw = (int)numPana.Value;
			int? anDeLa = deLaRaw == 0 ? (int?)null : deLaRaw;
			int? anPana = panaRaw == 0 ? (int?)null : panaRaw;
			if (anDeLa.HasValue && anPana.HasValue && anDeLa.Value > anPana.Value)
			{
				MessageBox.Show("Anul „între” trebuie să fie ≤ anul „și”.", "Filtre invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			int rawEditura = (int)cboEditura.SelectedValue;
			int? edituraId = rawEditura == 0 ? (int?)null : rawEditura;
			var autoriSelectati = GetCheckedAutorIds().ToList();
			_current = _service.GetListaCartiFiltrata(anDeLa, anPana, edituraId, q, autoriSelectati);
			dgvPreview.AutoGenerateColumns = true;
			dgvPreview.DataSource = _current;
			dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvPreview.ReadOnly = true;
			dgvPreview.RowHeadersVisible = false;
			dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			if (dgvPreview.Columns.Contains("Titlu"))
				dgvPreview.Columns["Titlu"].FillWeight = 45;
			if (dgvPreview.Columns.Contains("AnPublicare"))
				dgvPreview.Columns["AnPublicare"].FillWeight = 12;
			if (dgvPreview.Columns.Contains("Editura"))
				dgvPreview.Columns["Editura"].FillWeight = 18;
			if (dgvPreview.Columns.Contains("Autori"))
				dgvPreview.Columns["Autori"].FillWeight = 25;
			this.Text = $"Listeaza — { _current.Rows.Count } rezultate";
		}
	}
}