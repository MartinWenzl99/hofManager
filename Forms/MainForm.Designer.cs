namespace HofManager.Forms
{
    partial class MainForm
    {
        private System.Windows.Forms.Button btnFuhrpark;
        private System.Windows.Forms.Button btnReparieren;  // Neuer Button
        private System.Windows.Forms.DataGridView dgvDue;
        private System.Windows.Forms.Panel panelTop;

        private void InitializeComponent()
        {
            this.btnFuhrpark = new System.Windows.Forms.Button();
            this.btnReparieren = new System.Windows.Forms.Button(); // Initialisieren
            this.dgvDue = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDue)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 60;
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Controls.Add(this.btnReparieren);  // Neuer Button zum Panel hinzufügen
            this.panelTop.Controls.Add(this.btnFuhrpark);

            // btnFuhrpark
            this.btnFuhrpark.Text = "Fuhrpark verwalten";
            this.btnFuhrpark.AutoSize = true;
            this.btnFuhrpark.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnFuhrpark.Location = new System.Drawing.Point(this.panelTop.Width - 320, 10);  // weiter links positioniert
            this.btnFuhrpark.Click += new System.EventHandler(this.btnFuhrpark_Click);

            // btnReparieren
            this.btnReparieren.Text = "Wartung abgeschlossen";
            this.btnReparieren.AutoSize = true;
            this.btnReparieren.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnReparieren.Location = new System.Drawing.Point(this.panelTop.Width - 160, 10); // rechts vom btnFuhrpark
            this.btnReparieren.Click += new System.EventHandler(this.btnReparieren_Click);

            // dgvDue
            this.dgvDue.AllowUserToAddRows = false;
            this.dgvDue.AllowUserToDeleteRows = false;
            this.dgvDue.ReadOnly = true;
            this.dgvDue.RowTemplate.Height = 25;
            this.dgvDue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDue.Columns.Add("Name", "Name");
            this.dgvDue.Columns.Add("Typ", "Typ");
            this.dgvDue.Columns.Add("NaechsteWartung", "Nächste Wartung");

            // MainForm
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvDue);
            this.Controls.Add(this.panelTop);
            this.Text = "HofManager";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            ((System.ComponentModel.ISupportInitialize)(this.dgvDue)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
