namespace Proyecto
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lstSeleccion = new System.Windows.Forms.ListBox();
            this.btnEjecutarAnalisis = new System.Windows.Forms.Button();
            this.dgvResultados = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).BeginInit();
            this.SuspendLayout();
            // 
            // lstSeleccion
            // 
            this.lstSeleccion.FormattingEnabled = true;
            this.lstSeleccion.Location = new System.Drawing.Point(33, 92);
            this.lstSeleccion.Name = "lstSeleccion";
            this.lstSeleccion.Size = new System.Drawing.Size(148, 199);
            this.lstSeleccion.TabIndex = 0;
            // 
            // btnEjecutarAnalisis
            // 
            this.btnEjecutarAnalisis.Location = new System.Drawing.Point(271, 75);
            this.btnEjecutarAnalisis.Name = "btnEjecutarAnalisis";
            this.btnEjecutarAnalisis.Size = new System.Drawing.Size(108, 52);
            this.btnEjecutarAnalisis.TabIndex = 3;
            this.btnEjecutarAnalisis.Text = "Ejecutar Análisis";
            this.btnEjecutarAnalisis.UseVisualStyleBackColor = true;
            this.btnEjecutarAnalisis.Click += new System.EventHandler(this.btnEjecutarAnalisis_Click);
            // 
            // dgvResultados
            // 
            this.dgvResultados.AllowUserToAddRows = false;
            this.dgvResultados.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResultados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultados.Location = new System.Drawing.Point(217, 159);
            this.dgvResultados.Name = "dgvResultados";
            this.dgvResultados.ReadOnly = true;
            this.dgvResultados.RowHeadersVisible = false;
            this.dgvResultados.Size = new System.Drawing.Size(240, 150);
            this.dgvResultados.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(571, 450);
            this.Controls.Add(this.dgvResultados);
            this.Controls.Add(this.btnEjecutarAnalisis);
            this.Controls.Add(this.lstSeleccion);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultados)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstSeleccion;
        private System.Windows.Forms.Button btnEjecutarAnalisis;
        private System.Windows.Forms.DataGridView dgvResultados;
    }
}

