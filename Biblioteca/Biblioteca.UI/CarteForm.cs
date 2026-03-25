using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Biblioteca.BusinessTier;

namespace Biblioteca.UI
{
    public partial class CarteForm : Form
    {
        private readonly CartiService _service;
        private readonly int? _carteId;
        public CarteForm(CartiService service, int? carteId)
        {
            InitializeComponent();
            _service = service;
            _carteId = carteId;
        }
        private void CarteForm_Load(object sender, EventArgs e)
        {
            var dvEdituri = _service.GetEdituri();
            cboEditura.DataSource = dvEdituri;
            cboEditura.DisplayMember = "Nume";
            cboEditura.ValueMember = "EdituraId";
            var dvAutori = _service.GetAutori();
            clbAutori.DataSource = dvAutori;
            clbAutori.DisplayMember = "NumeComplet";
            clbAutori.ValueMember = "AutorId";
            if (_carteId.HasValue)
            {
                var d = _service.GetCarteDetaliu(_carteId.Value);
                txtTitlu.Text = d.Titlu;
                numAn.Value = d.AnPublicare;
                txtDescriere.Text = d.Descriere ?? "";
                cboEditura.SelectedValue = d.EdituraId;
                var set = new HashSet<int>(d.AutorIds);
                for (int i = 0; i < clbAutori.Items.Count; i++)
                {
                    var drv = clbAutori.Items[i] as DataRowView;
                    if (drv == null)
                        continue;
                    int aid = Convert.ToInt32(drv["AutorId"]);
                    if (set.Contains(aid))
                        clbAutori.SetItemChecked(i, true);
                }
                this.Text = "Modifica carte";
            }
            else
            {
                this.Text = "Adauga carte";
                if (cboEditura.Items.Count > 0)
                    cboEditura.SelectedIndex = 0;
            }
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
        private void btnSalveaza_Click(object sender, EventArgs e)
        {
            try
            {
                string titlu = txtTitlu.Text;
                int an = Convert.ToInt32(numAn.Value);
                string descriere = string.IsNullOrWhiteSpace(txtDescriere.Text) ? null : txtDescriere.Text;
                int edituraId = cboEditura.SelectedValue != null ? Convert.ToInt32(cboEditura.SelectedValue) : 0;
                var autorIds = GetCheckedAutorIds().ToList();
                if (_carteId.HasValue)
                    _service.ModificaCarte(_carteId.Value, titlu, an, descriere, edituraId, autorIds);
                else
                    _service.AdaugaCarte(titlu, an, descriere, edituraId, autorIds);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
