using System;
using System.Windows.Forms;
using System.ComponentModel;


namespace HofManager.Forms
{
    public partial class MainForm : Form
    {
        private FuhrparkRepository _repo;
        
        public MainForm()
        {
            InitializeComponent();
            _repo = new FuhrparkRepository();
            LoadFuhrparkData();

        }

        private void btnFuhrpark_Click(object sender, EventArgs e)
        {
            using (var form = new FuhrparkForm(_repo))
            {
                form.ShowDialog();
                LoadFuhrparkData();
                
            }
        }

        private void btnReparieren_Click(object sender, EventArgs e)
        {
            if (dgvDue.SelectedRows.Count == 0)
            {
                MessageBox.Show("Bitte eine Zeile auswählen.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedRow = dgvDue.SelectedRows[0];
            int id = Convert.ToInt32(selectedRow.Cells[0].Value);

            // Hole das Item aus dem Repository
            var item = _repo.GetAll().FirstOrDefault(f => f.Id == id);
            if (item == null)
            {
                MessageBox.Show("Das ausgewählte Fahrzeug wurde nicht gefunden.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update je nach Typ
            if (item.Typ == "Traktor" || item.Typ == "Auto")
            {
                item.LetzterTUEV = DateTime.Today;
            }
            else if (item.Typ == "Maschine")
            {
                item.LetzteWartung = DateTime.Today;
            }
            else
            {
                MessageBox.Show("Unbekannter Fahrzeugtyp.", "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update im Repository speichern
            _repo.Update(item);

            // Daten neu laden
            LoadFuhrparkData();
        }

        private void LoadFuhrparkData()
        {
            var daten = _repo.GetAll();
            dgvDue.Rows.Clear();

            foreach (var item in daten)
            {
                DateTime? naechsterTermin = null;
                if (item.Typ == "Traktor" || item.Typ == "Auto")
                {
                    if (item.LetzterTUEV.HasValue && item.TUEVIntervall.HasValue)
                        naechsterTermin = item.LetzterTUEV.Value.AddMonths(item.TUEVIntervall.Value);
                }
                else if (item.Typ == "Maschine")
                {
                    if (item.LetzteWartung.HasValue && item.WartungsIntervall.HasValue)
                        naechsterTermin = item.LetzteWartung.Value.AddMonths(item.WartungsIntervall.Value);
                }

                int rowIndex = dgvDue.Rows.Add(item.Name, item.Typ, naechsterTermin?.ToShortDateString() ?? "");

                if (naechsterTermin.HasValue && naechsterTermin.Value.Date < DateTime.Today)
                {
                    // Zeile rot einfärben
                    dgvDue.Rows[rowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    dgvDue.Rows[rowIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.White; // Optional für bessere Lesbarkeit
                }
            }
            dgvDue.Sort(dgvDue.Columns["NaechsteWartung"], ListSortDirection.Descending);

        }
    }
}
