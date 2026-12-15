namespace CAFECCINO_INGENIERIA_DE_SOFTWARE
{
    partial class frmReporteInteligente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReporteInteligente));
            this.lblTipo_389ME = new System.Windows.Forms.Label();
            this.cmbTipo_389ME = new System.Windows.Forms.ComboBox();
            this.dgvReporte_389ME = new System.Windows.Forms.DataGridView();
            this.txtConclusion_389ME = new System.Windows.Forms.TextBox();
            this.btnGenerar_389ME = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte_389ME)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTipo_389ME
            // 
            this.lblTipo_389ME.AutoSize = true;
            this.lblTipo_389ME.Location = new System.Drawing.Point(180, 19);
            this.lblTipo_389ME.Name = "lblTipo_389ME";
            this.lblTipo_389ME.Size = new System.Drawing.Size(82, 13);
            this.lblTipo_389ME.TabIndex = 0;
            this.lblTipo_389ME.Text = "Tipo de reporte:";
            // 
            // cmbTipo_389ME
            // 
            this.cmbTipo_389ME.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo_389ME.Location = new System.Drawing.Point(270, 15);
            this.cmbTipo_389ME.Name = "cmbTipo_389ME";
            this.cmbTipo_389ME.Size = new System.Drawing.Size(340, 21);
            this.cmbTipo_389ME.TabIndex = 1;
            this.cmbTipo_389ME.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged_389ME);
            // 
            // dgvReporte_389ME
            // 
            this.dgvReporte_389ME.AllowUserToAddRows = false;
            this.dgvReporte_389ME.AllowUserToDeleteRows = false;
            this.dgvReporte_389ME.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReporte_389ME.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReporte_389ME.Location = new System.Drawing.Point(40, 48);
            this.dgvReporte_389ME.Name = "dgvReporte_389ME";
            this.dgvReporte_389ME.ReadOnly = true;
            this.dgvReporte_389ME.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReporte_389ME.Size = new System.Drawing.Size(720, 260);
            this.dgvReporte_389ME.TabIndex = 2;
            // 
            // txtConclusion_389ME
            // 
            this.txtConclusion_389ME.Location = new System.Drawing.Point(40, 318);
            this.txtConclusion_389ME.Multiline = true;
            this.txtConclusion_389ME.Name = "txtConclusion_389ME";
            this.txtConclusion_389ME.ReadOnly = true;
            this.txtConclusion_389ME.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConclusion_389ME.Size = new System.Drawing.Size(720, 70);
            this.txtConclusion_389ME.TabIndex = 3;
            // 
            // btnGenerar_389ME
            // 
            this.btnGenerar_389ME.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.btnGenerar_389ME.Location = new System.Drawing.Point(230, 400);
            this.btnGenerar_389ME.Name = "btnGenerar_389ME";
            this.btnGenerar_389ME.Size = new System.Drawing.Size(340, 70);
            this.btnGenerar_389ME.TabIndex = 4;
            this.btnGenerar_389ME.Text = "Generar reporte";
            this.btnGenerar_389ME.UseVisualStyleBackColor = true;
            this.btnGenerar_389ME.Click += new System.EventHandler(this.btnGenerar_Click_389ME);
            // 
            // frmReporteInteligente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Chocolate;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.btnGenerar_389ME);
            this.Controls.Add(this.txtConclusion_389ME);
            this.Controls.Add(this.dgvReporte_389ME);
            this.Controls.Add(this.cmbTipo_389ME);
            this.Controls.Add(this.lblTipo_389ME);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReporteInteligente";
            this.Text = "Reporte inteligente";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmReporteInteligente_FormClosing_389ME);
            this.VisibleChanged += new System.EventHandler(this.frmReporteInteligente_VisibleChanged_389ME);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte_389ME)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTipo_389ME;
        private System.Windows.Forms.ComboBox cmbTipo_389ME;
        private System.Windows.Forms.DataGridView dgvReporte_389ME;
        private System.Windows.Forms.TextBox txtConclusion_389ME;
        private System.Windows.Forms.Button btnGenerar_389ME;
    }
}
