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
            lblNombreParticipante = new Label();
            txtNombreParticipante = new TextBox();
            lblFechaSorteo = new Label();
            lblCantidadParticipantes = new Label();
            txtCantidadParticipantes = new TextBox();
            btnRegistrar = new Button();
            dtpFechaSorteo = new DateTimePicker();
            SuspendLayout();
            // 
            // lblNombreParticipante
            // 
            lblNombreParticipante.AutoSize = true;
            lblNombreParticipante.BackColor = Color.FromArgb(255, 255, 128);
            lblNombreParticipante.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreParticipante.Location = new Point(83, 35);
            lblNombreParticipante.Name = "lblNombreParticipante";
            lblNombreParticipante.Size = new Size(123, 15);
            lblNombreParticipante.TabIndex = 0;
            lblNombreParticipante.Text = "Nombre participante";
            // 
            // txtNombreParticipante
            // 
            txtNombreParticipante.BackColor = Color.FromArgb(255, 255, 128);
            txtNombreParticipante.Location = new Point(272, 32);
            txtNombreParticipante.Name = "txtNombreParticipante";
            txtNombreParticipante.Size = new Size(200, 23);
            txtNombreParticipante.TabIndex = 1;
            // 
            // lblFechaSorteo
            // 
            lblFechaSorteo.AutoSize = true;
            lblFechaSorteo.BackColor = Color.FromArgb(255, 255, 128);
            lblFechaSorteo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaSorteo.Location = new Point(83, 106);
            lblFechaSorteo.Name = "lblFechaSorteo";
            lblFechaSorteo.Size = new Size(98, 15);
            lblFechaSorteo.TabIndex = 2;
            lblFechaSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidadParticipantes
            // 
            lblCantidadParticipantes.AutoSize = true;
            lblCantidadParticipantes.BackColor = Color.FromArgb(255, 255, 128);
            lblCantidadParticipantes.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidadParticipantes.Location = new Point(83, 199);
            lblCantidadParticipantes.Name = "lblCantidadParticipantes";
            lblCantidadParticipantes.Size = new Size(147, 15);
            lblCantidadParticipantes.TabIndex = 3;
            lblCantidadParticipantes.Text = "Cantidad de participantes";
            // 
            // txtCantidadParticipantes
            // 
            txtCantidadParticipantes.BackColor = Color.FromArgb(255, 255, 128);
            txtCantidadParticipantes.Location = new Point(272, 196);
            txtCantidadParticipantes.Name = "txtCantidadParticipantes";
            txtCantidadParticipantes.Size = new Size(100, 23);
            txtCantidadParticipantes.TabIndex = 5;
            txtCantidadParticipantes.TextChanged += textBox2_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(255, 255, 128);
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(272, 301);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(200, 45);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // dtpFechaSorteo
            // 
            dtpFechaSorteo.CalendarForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarMonthBackground = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTitleBackColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTitleForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.CalendarTrailingForeColor = Color.FromArgb(255, 255, 128);
            dtpFechaSorteo.Location = new Point(272, 106);
            dtpFechaSorteo.Name = "dtpFechaSorteo";
            dtpFechaSorteo.Size = new Size(200, 23);
            dtpFechaSorteo.TabIndex = 7;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(637, 408);
            Controls.Add(dtpFechaSorteo);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCantidadParticipantes);
            Controls.Add(lblCantidadParticipantes);
            Controls.Add(lblFechaSorteo);
            Controls.Add(txtNombreParticipante);
            Controls.Add(lblNombreParticipante);
            Name = "frmPrincipal";
            Text = "Form1";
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
    }
}
