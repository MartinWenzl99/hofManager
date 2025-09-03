namespace HofManager.Forms
{
    partial class FuhrparkForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvFuhrpark;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbTyp;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblTyp;

        private System.Windows.Forms.Label lblTUEVIntervall;
        private System.Windows.Forms.TextBox txtTUEVIntervall;
        private System.Windows.Forms.Label lblLetzterTUEV;
        private System.Windows.Forms.DateTimePicker dtpLetzterTUEV;

        private System.Windows.Forms.Label lblWartungsIntervall;
        private System.Windows.Forms.TextBox txtWartungsIntervall;
        private System.Windows.Forms.Label lblLetzteWartung;
        private System.Windows.Forms.DateTimePicker dtpLetzteWartung;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFuhrpark = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbTyp = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblTyp = new System.Windows.Forms.Label();

            this.lblTUEVIntervall = new System.Windows.Forms.Label();
            this.txtTUEVIntervall = new System.Windows.Forms.TextBox();
            this.lblLetzterTUEV = new System.Windows.Forms.Label();
            this.dtpLetzterTUEV = new System.Windows.Forms.DateTimePicker();

            this.lblWartungsIntervall = new System.Windows.Forms.Label();
            this.txtWartungsIntervall = new System.Windows.Forms.TextBox();
            this.lblLetzteWartung = new System.Windows.Forms.Label();
            this.dtpLetzteWartung = new System.Windows.Forms.DateTimePicker();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFuhrpark)).BeginInit();
            this.SuspendLayout();

            // dgvFuhrpark
            this.dgvFuhrpark.AllowUserToAddRows = false;
            this.dgvFuhrpark.AllowUserToDeleteRows = false;
            this.dgvFuhrpark.ReadOnly = true;
            this.dgvFuhrpark.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFuhrpark.MultiSelect = false;
            this.dgvFuhrpark.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvFuhrpark.Height = 300;
            this.dgvFuhrpark.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFuhrpark.Columns.Add("Id", "ID");
            this.dgvFuhrpark.Columns.Add("Name", "Name");
            this.dgvFuhrpark.Columns.Add("Typ", "Typ");
            this.dgvFuhrpark.Columns.Add("TUEVIntervall", "TÜV Intervall (Tage)");
            this.dgvFuhrpark.Columns.Add("LetzterTUEV", "Letzter TÜV");
            this.dgvFuhrpark.Columns.Add("WartungsIntervall", "Wartungsintervall (Tage)");
            this.dgvFuhrpark.Columns.Add("LetzteWartung", "Letzte Wartung");

            // lblName
            this.lblName.Text = "Name:";
            this.lblName.Location = new System.Drawing.Point(12, 15);
            this.lblName.AutoSize = true;

            // txtName
            this.txtName.Location = new System.Drawing.Point(120, 12);
            this.txtName.Width = 200;

            // lblTyp
            this.lblTyp.Text = "Typ:";
            this.lblTyp.Location = new System.Drawing.Point(350, 15);
            this.lblTyp.AutoSize = true;

            // cmbTyp
            this.cmbTyp.Location = new System.Drawing.Point(400, 12);
            this.cmbTyp.Width = 150;
            this.cmbTyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTyp.Items.AddRange(new string[] { "Traktor", "Auto", "Maschine" });
            this.cmbTyp.SelectedIndexChanged += new System.EventHandler(this.cmbTyp_SelectedIndexChanged);

            // lblTUEVIntervall
            this.lblTUEVIntervall.Text = "TÜV Intervall (Tage):";
            this.lblTUEVIntervall.Location = new System.Drawing.Point(12, 50);
            this.lblTUEVIntervall.AutoSize = true;

            // txtTUEVIntervall
            this.txtTUEVIntervall.Location = new System.Drawing.Point(150, 47);
            this.txtTUEVIntervall.Width = 80;

            // lblLetzterTUEV
            this.lblLetzterTUEV.Text = "Letzter TÜV:";
            this.lblLetzterTUEV.Location = new System.Drawing.Point(250, 50);
            this.lblLetzterTUEV.AutoSize = true;

            // dtpLetzterTUEV
            this.dtpLetzterTUEV.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLetzterTUEV.Location = new System.Drawing.Point(320, 47);

            // lblWartungsIntervall
            this.lblWartungsIntervall.Text = "Wartungsintervall (Tage):";
            this.lblWartungsIntervall.Location = new System.Drawing.Point(12, 90);
            this.lblWartungsIntervall.AutoSize = true;

            // txtWartungsIntervall
            this.txtWartungsIntervall.Location = new System.Drawing.Point(180, 87);
            this.txtWartungsIntervall.Width = 80;

            // lblLetzteWartung
            this.lblLetzteWartung.Text = "Letzte Wartung:";
            this.lblLetzteWartung.Location = new System.Drawing.Point(280, 90);
            this.lblLetzteWartung.AutoSize = true;

            // dtpLetzteWartung
            this.dtpLetzteWartung.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLetzteWartung.Location = new System.Drawing.Point(370, 87);

            // btnAdd
            this.btnAdd.Text = "Hinzufügen";
            this.btnAdd.Location = new System.Drawing.Point(550, 20);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnDelete
            this.btnDelete.Text = "Löschen";
            this.btnDelete.Location = new System.Drawing.Point(550, 70);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // Form Einstellungen
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblTyp);
            this.Controls.Add(this.cmbTyp);

            this.Controls.Add(this.lblTUEVIntervall);
            this.Controls.Add(this.txtTUEVIntervall);
            this.Controls.Add(this.lblLetzterTUEV);
            this.Controls.Add(this.dtpLetzterTUEV);

            this.Controls.Add(this.lblWartungsIntervall);
            this.Controls.Add(this.txtWartungsIntervall);
            this.Controls.Add(this.lblLetzteWartung);
            this.Controls.Add(this.dtpLetzteWartung);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvFuhrpark);

            this.Text = "Fuhrpark verwalten";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvFuhrpark)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            // Initial Sichtbarkeit der Felder setzen
            UpdateInputFieldsVisibility();
        }
    }
}
