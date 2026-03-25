using System;
using System.Data;
using System.Windows.Forms;
using Biblioteca.BusinessTier;

namespace Biblioteca.UI
{
    public partial class HomeForm : Form
    {
        private CartiService _service;
        public HomeForm()
        {
            InitializeComponent();
        }
        private void HomeForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _service?.Dispose();
        }
        private void HomeForm_Load(object sender, EventArgs e)
        {
            _service = new CartiService();
            RefreshGrid();
        }
        private void RefreshGrid()
        {
            var table = _service.GetListaCarti();
            dgvCarti.AutoGenerateColumns = true;
            dgvCarti.DataSource = table;
            if (dgvCarti.Columns.Contains("CarteId"))
                dgvCarti.Columns["CarteId"].Visible = false;
            this.Text = $"Home — Carti: {table.Rows.Count}";
        }
        private int? GetSelectedCarteId()
        {
            if (dgvCarti.CurrentRow == null)
                return null;
            var rowView = dgvCarti.CurrentRow.DataBoundItem as DataRowView;
            if (rowView == null)
                return null;
            if (!rowView.Row.Table.Columns.Contains("CarteId"))
                return null;
            return Convert.ToInt32(rowView["CarteId"]);
        }
        private void btnAdauga_Click(object sender, EventArgs e)
        {
            using (var frm = new CarteForm(_service, null))
                if (frm.ShowDialog(this) == DialogResult.OK)
                    RefreshGrid();
        }
        private void btnModifica_Click(object sender, EventArgs e)
        {
            var id = GetSelectedCarteId();
            if (id == null)
            {
                MessageBox.Show("Selectati o carte.");
                return;
            }
            using (var frm = new CarteForm(_service, id.Value))
                if (frm.ShowDialog(this) == DialogResult.OK)
                    RefreshGrid();
        }
        private void btnSterge_Click(object sender, EventArgs e)
        {
            var id = GetSelectedCarteId();
            if (id == null)
            {
                MessageBox.Show("Selectati o carte.");
                return;
            }
            if (MessageBox.Show("Doriti sa stergeti cartea selectata?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _service.StergeCarte(id.Value); RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnListeaza_Click(object sender, EventArgs e)
        {
            using (var frm = new ListeazaForm(_service))
                frm.ShowDialog(this);
        }
    }
}
