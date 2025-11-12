namespace PryAgorioAppSorteo
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            lblNombreParticipante = new Label();
            txtNombreParticipante = new TextBox();
            lblFechaSorteo = new Label();
            lblCantidadParticipantes = new Label();
            txtCantidadParticipantes = new TextBox();
            btnRegistrar = new Button();
            dtpFechaSorteo = new DateTimePicker();
            lstResultado = new ListBox();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblNombreParticipante
            // 
            lblNombreParticipante.AutoSize = true;
            lblNombreParticipante.BackColor = Color.Transparent;
            lblNombreParticipante.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreParticipante.Location = new Point(24, 43);
            lblNombreParticipante.Name = "lblNombreParticipante";
            lblNombreParticipante.Size = new Size(155, 20);
            lblNombreParticipante.TabIndex = 0;
            lblNombreParticipante.Text = "Nombre participante";
            // 
            // txtNombreParticipante
            // 
            txtNombreParticipante.BackColor = Color.FromArgb(255, 255, 128);
            txtNombreParticipante.Location = new Point(212, 40);
            txtNombreParticipante.Margin = new Padding(3, 4, 3, 4);
            txtNombreParticipante.Name = "txtNombreParticipante";
            txtNombreParticipante.Size = new Size(119, 27);
            txtNombreParticipante.TabIndex = 1;
            txtNombreParticipante.TextChanged += txtNombreParticipante_TextChanged;
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.BackColor = Color.Transparent;
            lblFechaSorteo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaSorteo.Location = new Point(24, 98);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(123, 20);
            lblFechaSorteo.TabIndex = 2;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.BackColor = Color.Transparent;
            lblCantidadParticipantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidadParticipantes.Location = new Point(24, 162);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(187, 20);
            lblCantidadParticipantes.TabIndex = 3;
            lblCantidadParticipantes.Text = "Cantidad de participantes";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.BackColor = Color.FromArgb(255, 255, 128);
            txtCantidadParticipantes.Enabled = false;
            txtCantidadParticipantes.Location = new Point(217, 162);
            txtCantidadParticipantes.Margin = new Padding(3, 4, 3, 4);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(114, 27);
            txtCantidadParticipantes.TabIndex = 5;
            txtCantidadParticipantes.KeyPress += txtCantidadParticipantes_KeyPress;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(255, 255, 128);
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(186, 237);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(114, 39);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // dtpFechaSorteo
            // 
            dtpFechaSorteo.CalendarForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarMonthBackground = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTitleBackColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTitleForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTrailingForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.Format = DateTimePickerFormat.Short;
            dtpFechaSorteo.Location = new Point(217, 98);
            dtpFechaSorteo.Margin = new Padding(3, 4, 3, 4);
            dtpFechaSorteo.Name = "dtpFechaSorteo";
            dtpFechaSorteo.Size = new Size(114, 27);
            dtpFechaSorteo.TabIndex = 7;
            // 
            // lstResultado
            // 
            lstResultado.FormattingEnabled = true;
            lstResultado.Location = new Point(33, 304);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(267, 84);
            lstResultado.TabIndex = 8;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(255, 255, 128);
            btnCancelar.Enabled = false;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(47, 237);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(114, 39);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(378, 446);
            Controls.Add(btnCancelar);
            Controls.Add(lstResultado);
            Controls.Add(dtpFechaSorteo);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(txtNombreParticipante);
            Controls.Add(lblNombreParticipante);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APP SORTEOS";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreParticipante;
        private TextBox txtNombreParticipante;
        private Label lblFechaSorteo;
        private Label lblCantidadParticipantes;
        private TextBox txtCantidadParticipantes;
        private Button btnRegistrar;
        private DateTimePicker dtpFechaSorteo;
        private ListBox lstResultado;
        private Button btnCancelar;
    }
}
