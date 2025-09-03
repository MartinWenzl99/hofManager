using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HofManager.Data; // Namespace mit FuhrparkRepository und FuhrparkItem

namespace HofManager.Forms
{
    public partial class FuhrparkForm : Form
    {
        private readonly FuhrparkRepository _repo = new FuhrparkRepository();

          public FuhrparkForm()
          {
              InitializeComponent();
              LoadData();
          }

          public FuhrparkForm(FuhrparkRepository repo)
          {
              InitializeComponent();
              _repo = repo;
              LoadData();
          }

          private void cmbTyp_SelectedIndexChanged(object sender, EventArgs e)
          {
              UpdateInputFieldsVisibility();
          }

          private void UpdateInputFieldsVisibility()
          {
              string typ = cmbTyp.SelectedItem?.ToString();

              bool istFahrzeug = typ == "Traktor" || typ == "Auto";
              bool istMaschine = typ == "Maschine";

              lblTUEVIntervall.Visible = istFahrzeug;
              txtTUEVIntervall.Visible = istFahrzeug;
              lblLetzterTUEV.Visible = istFahrzeug;
              dtpLetzterTUEV.Visible = istFahrzeug;

              lblWartungsIntervall.Visible = istMaschine;
              txtWartungsIntervall.Visible = istMaschine;
              lblLetzteWartung.Visible = istMaschine;
              dtpLetzteWartung.Visible = istMaschine;
          }

        private void LoadData()
        {
            dgvFuhrpark.Rows.Clear();
            List<FuhrparkItem> items = _repo.GetAll();

            foreach (var item in items)
            {
                dgvFuhrpark.Rows.Add(
                    item.Id,
                    item.Name,
                    item.Typ,
                    item.TUEVIntervall?.ToString() ?? "",
                    item.LetzterTUEV?.ToShortDateString() ?? "",
                    item.WartungsIntervall?.ToString() ?? "",
                    item.LetzteWartung?.ToShortDateString() ?? ""
                );
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbTyp.SelectedItem == null)
            {
                MessageBox.Show("Bitte Name und Typ auswählen.");
                return;
            }

            string typ = cmbTyp.SelectedItem.ToString();
            string name = txtName.Text.Trim();

            int? tuevIntervall = null;
            DateTime? letzterTUEV = null;
            int? wartungsIntervall = null;
            DateTime? letzteWartung = null;

            if (typ == "Traktor" || typ == "Auto")
            {
                if (!int.TryParse(txtTUEVIntervall.Text, out int ti))
                {
                    MessageBox.Show("Bitte gültigen TÜV-Intervall (Monate) eingeben.");
                    return;
                }
                tuevIntervall = ti;
                letzterTUEV = dtpLetzterTUEV.Value.Date;
            }
            else if (typ == "Maschine")
            {
                if (!int.TryParse(txtWartungsIntervall.Text, out int wi))
                {
                    MessageBox.Show("Bitte gültigen Wartungsintervall (Monate) eingeben.");
                    return;
                }
                wartungsIntervall = wi;
                letzteWartung = dtpLetzteWartung.Value.Date;
            }

            var newItem = new FuhrparkItem
            {
                Name = name,
                Typ = typ,
                TUEVIntervall = tuevIntervall,
                LetzterTUEV = letzterTUEV,
                WartungsIntervall = wartungsIntervall,
                LetzteWartung = letzteWartung
            };

            _repo.Add(newItem);

            LoadData();

            // Eingabefelder zurücksetzen
            txtName.Clear();
            txtTUEVIntervall.Clear();
            txtWartungsIntervall.Clear();
            cmbTyp.SelectedIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFuhrpark.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte eine Zeile zum Löschen auswählen.");
                return;
            }

            // Id aus der ausgewählten Zeile auslesen (Id ist int)
            int id = Convert.ToInt32(dgvFuhrpark.SelectedRows[0].Cells[0].Value);

            _repo.Delete(id);

            LoadData();
        }
    }
}
