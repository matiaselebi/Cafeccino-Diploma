namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    partial class frmAuditoriaCambios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuditoriaCambios));
            this.dgvVersiones_389ME = new System.Windows.Forms.DataGridView();
            this.lblCodigo_389ME = new System.Windows.Forms.Label();
            this.cmbCodigo_389ME = new System.Windows.Forms.ComboBox();
            this.lblNombre_389ME = new System.Windows.Forms.Label();
            this.cmbNombre_389ME = new System.Windows.Forms.ComboBox();
            this.btnAplicar_389ME = new System.Windows.Forms.Button();
            this.btnActivar_389ME = new System.Windows.Forms.Button();
            this.btnSalir_389ME = new System.Windows.Forms.Button();
            this.lblFechaInicio_389ME = new System.Windows.Forms.Label();
            this.dtpFechaInicio_389ME = new System.Windows.Forms.DateTimePicker();
            this.lblFechaFin_389ME = new System.Windows.Forms.Label();
            this.dtpFechaFin_389ME = new System.Windows.Forms.DateTimePicker();
            this.btnLimpiar_389ME = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiones_389ME)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvVersiones_389ME
            // 
            this.dgvVersiones_389ME.AllowUserToAddRows = false;
            this.dgvVersiones_389ME.AllowUserToDeleteRows = false;
            this.dgvVersiones_389ME.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVersiones_389ME.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVersiones_389ME.MultiSelect = false;
            this.dgvVersiones_389ME.ReadOnly = true;
            this.dgvVersiones_389ME.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVersiones_389ME.Location = new System.Drawing.Point(12, 12);
            this.dgvVersiones_389ME.Name = "dgvVersiones_389ME";
            this.dgvVersiones_389ME.Size = new System.Drawing.Size(836, 316);
            this.dgvVersiones_389ME.TabIndex = 0;
            // 
            // lblCodigo_389ME
            // 
            this.lblCodigo_389ME.AutoSize = true;
            this.lblCodigo_389ME.Location = new System.Drawing.Point(12, 349);
            this.lblCodigo_389ME.Name = "lblCodigo_389ME";
            this.lblCodigo_389ME.Size = new System.Drawing.Size(61, 13);
            this.lblCodigo_389ME.TabIndex = 1;
            this.lblCodigo_389ME.Text = "Cod. Prod.";
            // 
            // cmbCodigo_389ME
            // 
            this.cmbCodigo_389ME.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCodigo_389ME.Location = new System.Drawing.Point(100, 345);
            this.cmbCodigo_389ME.Name = "cmbCodigo_389ME";
            this.cmbCodigo_389ME.Size = new System.Drawing.Size(110, 21);
            this.cmbCodigo_389ME.TabIndex = 2;
            // 
            // lblNombre_389ME
            // 
            this.lblNombre_389ME.AutoSize = true;
            this.lblNombre_389ME.Location = new System.Drawing.Point(240, 349);
            this.lblNombre_389ME.Name = "lblNombre_389ME";
            this.lblNombre_389ME.Size = new System.Drawing.Size(44, 13);
            this.lblNombre_389ME.TabIndex = 3;
            this.lblNombre_389ME.Text = "Nombre";
            // 
            // cmbNombre_389ME
            // 
            this.cmbNombre_389ME.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNombre_389ME.Location = new System.Drawing.Point(300, 345);
            this.cmbNombre_389ME.Name = "cmbNombre_389ME";
            this.cmbNombre_389ME.Size = new System.Drawing.Size(200, 21);
            this.cmbNombre_389ME.TabIndex = 4;
            // 
            // btnAplicar_389ME
            // 
            this.btnAplicar_389ME.Location = new System.Drawing.Point(300, 379);
            this.btnAplicar_389ME.Name = "btnAplicar_389ME";
            this.btnAplicar_389ME.Size = new System.Drawing.Size(100, 25);
            this.btnAplicar_389ME.TabIndex = 9;
            this.btnAplicar_389ME.Text = "Aplicar";
            this.btnAplicar_389ME.UseVisualStyleBackColor = true;
            this.btnAplicar_389ME.Click += new System.EventHandler(this.btnAplicar_Click_389ME);
            // 
            // btnActivar_389ME
            // 
            this.btnActivar_389ME.Location = new System.Drawing.Point(414, 414);
            this.btnActivar_389ME.Name = "btnActivar_389ME";
            this.btnActivar_389ME.Size = new System.Drawing.Size(100, 25);
            this.btnActivar_389ME.TabIndex = 12;
            this.btnActivar_389ME.Text = "Activar";
            this.btnActivar_389ME.UseVisualStyleBackColor = true;
            this.btnActivar_389ME.Click += new System.EventHandler(this.btnActivar_Click_389ME);
            // 
            // btnSalir_389ME
            // 
            this.btnSalir_389ME.Location = new System.Drawing.Point(414, 379);
            this.btnSalir_389ME.Name = "btnSalir_389ME";
            this.btnSalir_389ME.Size = new System.Drawing.Size(100, 25);
            this.btnSalir_389ME.TabIndex = 10;
            this.btnSalir_389ME.Text = "Salir";
            this.btnSalir_389ME.UseVisualStyleBackColor = true;
            this.btnSalir_389ME.Click += new System.EventHandler(this.btnSalir_Click_389ME);
            // 
            // lblFechaInicio_389ME
            // 
            this.lblFechaInicio_389ME.AutoSize = true;
            this.lblFechaInicio_389ME.Location = new System.Drawing.Point(12, 384);
            this.lblFechaInicio_389ME.Name = "lblFechaInicio_389ME";
            this.lblFechaInicio_389ME.Size = new System.Drawing.Size(57, 13);
            this.lblFechaInicio_389ME.TabIndex = 5;
            this.lblFechaInicio_389ME.Text = "Fecha Ini.";
            // 
            // dtpFechaInicio_389ME
            // 
            this.dtpFechaInicio_389ME.Checked = false;
            this.dtpFechaInicio_389ME.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaInicio_389ME.Location = new System.Drawing.Point(100, 380);
            this.dtpFechaInicio_389ME.Name = "dtpFechaInicio_389ME";
            this.dtpFechaInicio_389ME.ShowCheckBox = true;
            this.dtpFechaInicio_389ME.Size = new System.Drawing.Size(130, 20);
            this.dtpFechaInicio_389ME.TabIndex = 6;
            // 
            // lblFechaFin_389ME
            // 
            this.lblFechaFin_389ME.AutoSize = true;
            this.lblFechaFin_389ME.Location = new System.Drawing.Point(12, 419);
            this.lblFechaFin_389ME.Name = "lblFechaFin_389ME";
            this.lblFechaFin_389ME.Size = new System.Drawing.Size(55, 13);
            this.lblFechaFin_389ME.TabIndex = 7;
            this.lblFechaFin_389ME.Text = "Fecha Fin";
            // 
            // dtpFechaFin_389ME
            // 
            this.dtpFechaFin_389ME.Checked = false;
            this.dtpFechaFin_389ME.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaFin_389ME.Location = new System.Drawing.Point(100, 415);
            this.dtpFechaFin_389ME.Name = "dtpFechaFin_389ME";
            this.dtpFechaFin_389ME.ShowCheckBox = true;
            this.dtpFechaFin_389ME.Size = new System.Drawing.Size(130, 20);
            this.dtpFechaFin_389ME.TabIndex = 8;
            // 
            // btnLimpiar_389ME
            // 
            this.btnLimpiar_389ME.Location = new System.Drawing.Point(300, 414);
            this.btnLimpiar_389ME.Name = "btnLimpiar_389ME";
            this.btnLimpiar_389ME.Size = new System.Drawing.Size(100, 25);
            this.btnLimpiar_389ME.TabIndex = 11;
            this.btnLimpiar_389ME.Text = "Limpiar";
            this.btnLimpiar_389ME.UseVisualStyleBackColor = true;
            this.btnLimpiar_389ME.Click += new System.EventHandler(this.btnLimpiar_Click_389ME);
            // 
            // frmAuditoriaCambios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Chocolate;
            this.ClientSize = new System.Drawing.Size(860, 455);
            this.Controls.Add(this.btnLimpiar_389ME);
            this.Controls.Add(this.dtpFechaFin_389ME);
            this.Controls.Add(this.lblFechaFin_389ME);
            this.Controls.Add(this.dtpFechaInicio_389ME);
            this.Controls.Add(this.lblFechaInicio_389ME);
            this.Controls.Add(this.btnSalir_389ME);
            this.Controls.Add(this.btnActivar_389ME);
            this.Controls.Add(this.btnAplicar_389ME);
            this.Controls.Add(this.cmbNombre_389ME);
            this.Controls.Add(this.lblNombre_389ME);
            this.Controls.Add(this.cmbCodigo_389ME);
            this.Controls.Add(this.lblCodigo_389ME);
            this.Controls.Add(this.dgvVersiones_389ME);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAuditoriaCambios";
            this.Text = "Bitacora de cambios";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAuditoriaCambios_FormClosing);
            this.VisibleChanged += new System.EventHandler(this.frmAuditoriaCambios_VisibleChanged_389ME);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVersiones_389ME)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvVersiones_389ME;
        private System.Windows.Forms.Label lblCodigo_389ME;
        private System.Windows.Forms.ComboBox cmbCodigo_389ME;
        private System.Windows.Forms.Label lblNombre_389ME;
        private System.Windows.Forms.ComboBox cmbNombre_389ME;
        private System.Windows.Forms.Button btnAplicar_389ME;
        private System.Windows.Forms.Button btnActivar_389ME;
        private System.Windows.Forms.Button btnSalir_389ME;
        private System.Windows.Forms.Label lblFechaInicio_389ME;
        private System.Windows.Forms.DateTimePicker dtpFechaInicio_389ME;
        private System.Windows.Forms.Label lblFechaFin_389ME;
        private System.Windows.Forms.DateTimePicker dtpFechaFin_389ME;
        private System.Windows.Forms.Button btnLimpiar_389ME;
    }
}