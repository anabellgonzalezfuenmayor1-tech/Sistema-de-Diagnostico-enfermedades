namespace proyectoDiagnostico
{
    partial class Form1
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
            lblSintomas = new Label();
            CboxFiebre = new CheckBox();
            CboxTos = new CheckBox();
            CboxDolorCabeza = new CheckBox();
            CboxFatiga = new CheckBox();
            CboxDolorGarganta = new CheckBox();
            CboxEscalofrios = new CheckBox();
            CboxCongestion = new CheckBox();
            CboxDolorMuscular = new CheckBox();
            lblPreguntas = new Label();
            CboxContactoNo = new CheckBox();
            label1 = new Label();
            lblContacto = new Label();
            CboxContactoSi = new CheckBox();
            lblVacuna = new Label();
            CboxVacunaSi = new CheckBox();
            CboxVacunaNo = new CheckBox();
            lblViaje = new Label();
            CboxViajoSi = new CheckBox();
            CboxViajoNo = new CheckBox();
            btnDiagnosticar = new Button();
            SuspendLayout();
            // 
            // lblSintomas
            // 
            lblSintomas.AutoSize = true;
            lblSintomas.Location = new Point(29, 23);
            lblSintomas.Name = "lblSintomas";
            lblSintomas.Size = new Size(73, 20);
            lblSintomas.TabIndex = 0;
            lblSintomas.Text = "Sintomas:";
            // 
            // CboxFiebre
            // 
            CboxFiebre.AutoSize = true;
            CboxFiebre.Location = new Point(29, 63);
            CboxFiebre.Name = "CboxFiebre";
            CboxFiebre.Size = new Size(72, 24);
            CboxFiebre.TabIndex = 1;
            CboxFiebre.Text = "Fiebre";
            CboxFiebre.UseVisualStyleBackColor = true;
            CboxFiebre.CheckedChanged += CboxFiebre_CheckedChanged;
            // 
            // CboxTos
            // 
            CboxTos.AutoSize = true;
            CboxTos.Location = new Point(29, 93);
            CboxTos.Name = "CboxTos";
            CboxTos.Size = new Size(53, 24);
            CboxTos.TabIndex = 2;
            CboxTos.Text = "Tos";
            CboxTos.UseVisualStyleBackColor = true;
            CboxTos.CheckedChanged += CboxTos_CheckedChanged;
            // 
            // CboxDolorCabeza
            // 
            CboxDolorCabeza.AutoSize = true;
            CboxDolorCabeza.Location = new Point(29, 123);
            CboxDolorCabeza.Name = "CboxDolorCabeza";
            CboxDolorCabeza.Size = new Size(137, 24);
            CboxDolorCabeza.TabIndex = 3;
            CboxDolorCabeza.Text = "Dolor De Cabza";
            CboxDolorCabeza.UseVisualStyleBackColor = true;
            CboxDolorCabeza.CheckedChanged += CboxDolorCabeza_CheckedChanged;
            // 
            // CboxFatiga
            // 
            CboxFatiga.AutoSize = true;
            CboxFatiga.Location = new Point(29, 153);
            CboxFatiga.Name = "CboxFatiga";
            CboxFatiga.Size = new Size(71, 24);
            CboxFatiga.TabIndex = 4;
            CboxFatiga.Text = "Fatiga";
            CboxFatiga.UseVisualStyleBackColor = true;
            CboxFatiga.CheckedChanged += CboxFatiga_CheckedChanged;
            // 
            // CboxDolorGarganta
            // 
            CboxDolorGarganta.AutoSize = true;
            CboxDolorGarganta.Location = new Point(226, 153);
            CboxDolorGarganta.Name = "CboxDolorGarganta";
            CboxDolorGarganta.Size = new Size(134, 24);
            CboxDolorGarganta.TabIndex = 8;
            CboxDolorGarganta.Text = "Dolor Garganta";
            CboxDolorGarganta.UseVisualStyleBackColor = true;
            CboxDolorGarganta.CheckedChanged += CboxDolorGarganta_CheckedChanged;
            // 
            // CboxEscalofrios
            // 
            CboxEscalofrios.AutoSize = true;
            CboxEscalofrios.Location = new Point(226, 123);
            CboxEscalofrios.Name = "CboxEscalofrios";
            CboxEscalofrios.Size = new Size(102, 24);
            CboxEscalofrios.TabIndex = 7;
            CboxEscalofrios.Text = "Escalofrios";
            CboxEscalofrios.UseVisualStyleBackColor = true;
            CboxEscalofrios.CheckedChanged += CboxEscalofrios_CheckedChanged;
            // 
            // CboxCongestion
            // 
            CboxCongestion.AutoSize = true;
            CboxCongestion.Location = new Point(226, 93);
            CboxCongestion.Name = "CboxCongestion";
            CboxCongestion.Size = new Size(147, 24);
            CboxCongestion.TabIndex = 6;
            CboxCongestion.Text = "Congestion Nasal";
            CboxCongestion.UseVisualStyleBackColor = true;
            CboxCongestion.CheckedChanged += CboxCongestion_CheckedChanged;
            // 
            // CboxDolorMuscular
            // 
            CboxDolorMuscular.AutoSize = true;
            CboxDolorMuscular.Location = new Point(226, 63);
            CboxDolorMuscular.Name = "CboxDolorMuscular";
            CboxDolorMuscular.Size = new Size(132, 24);
            CboxDolorMuscular.TabIndex = 5;
            CboxDolorMuscular.Text = "Dolor Muscular";
            CboxDolorMuscular.UseVisualStyleBackColor = true;
            CboxDolorMuscular.CheckedChanged += CboxDolorMuscular_CheckedChanged;
            // 
            // lblPreguntas
            // 
            lblPreguntas.AutoSize = true;
            lblPreguntas.Location = new Point(32, 216);
            lblPreguntas.Name = "lblPreguntas";
            lblPreguntas.Size = new Size(245, 20);
            lblPreguntas.TabIndex = 9;
            lblPreguntas.Text = "Responder las siguientes preguntas:";
            // 
            // CboxContactoNo
            // 
            CboxContactoNo.AutoSize = true;
            CboxContactoNo.Location = new Point(32, 281);
            CboxContactoNo.Name = "CboxContactoNo";
            CboxContactoNo.Size = new Size(51, 24);
            CboxContactoNo.TabIndex = 10;
            CboxContactoNo.Text = "No";
            CboxContactoNo.UseVisualStyleBackColor = true;
            CboxContactoNo.CheckedChanged += CboxContactoNo_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 236);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 11;
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Location = new Point(29, 246);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(258, 20);
            lblContacto.TabIndex = 12;
            lblContacto.Text = "¿Tuvo contacto con alguien enfermo?";
            // 
            // CboxContactoSi
            // 
            CboxContactoSi.AutoSize = true;
            CboxContactoSi.Location = new Point(176, 281);
            CboxContactoSi.Name = "CboxContactoSi";
            CboxContactoSi.Size = new Size(43, 24);
            CboxContactoSi.TabIndex = 13;
            CboxContactoSi.Text = "Si";
            CboxContactoSi.UseVisualStyleBackColor = true;
            CboxContactoSi.CheckedChanged += CboxContactoSi_CheckedChanged;
            // 
            // lblVacuna
            // 
            lblVacuna.AutoSize = true;
            lblVacuna.Location = new Point(29, 322);
            lblVacuna.Name = "lblVacuna";
            lblVacuna.Size = new Size(118, 20);
            lblVacuna.TabIndex = 14;
            lblVacuna.Text = "¿Está vacunado?";
            // 
            // CboxVacunaSi
            // 
            CboxVacunaSi.AutoSize = true;
            CboxVacunaSi.Location = new Point(176, 363);
            CboxVacunaSi.Name = "CboxVacunaSi";
            CboxVacunaSi.Size = new Size(43, 24);
            CboxVacunaSi.TabIndex = 16;
            CboxVacunaSi.Text = "Si";
            CboxVacunaSi.UseVisualStyleBackColor = true;
            CboxVacunaSi.CheckedChanged += CboxVacunaSi_CheckedChanged;
            // 
            // CboxVacunaNo
            // 
            CboxVacunaNo.AutoSize = true;
            CboxVacunaNo.Location = new Point(32, 363);
            CboxVacunaNo.Name = "CboxVacunaNo";
            CboxVacunaNo.Size = new Size(51, 24);
            CboxVacunaNo.TabIndex = 15;
            CboxVacunaNo.Text = "No";
            CboxVacunaNo.UseVisualStyleBackColor = true;
            CboxVacunaNo.CheckedChanged += CboxVacunaNo_CheckedChanged;
            // 
            // lblViaje
            // 
            lblViaje.AutoSize = true;
            lblViaje.Location = new Point(29, 402);
            lblViaje.Name = "lblViaje";
            lblViaje.Size = new Size(156, 20);
            lblViaje.TabIndex = 17;
            lblViaje.Text = "¿Viajo recientemente?";
            // 
            // CboxViajoSi
            // 
            CboxViajoSi.AutoSize = true;
            CboxViajoSi.Location = new Point(176, 445);
            CboxViajoSi.Name = "CboxViajoSi";
            CboxViajoSi.Size = new Size(43, 24);
            CboxViajoSi.TabIndex = 19;
            CboxViajoSi.Text = "Si";
            CboxViajoSi.UseVisualStyleBackColor = true;
            CboxViajoSi.CheckedChanged += CboxViajoSi_CheckedChanged;
            // 
            // CboxViajoNo
            // 
            CboxViajoNo.AutoSize = true;
            CboxViajoNo.Location = new Point(32, 445);
            CboxViajoNo.Name = "CboxViajoNo";
            CboxViajoNo.Size = new Size(51, 24);
            CboxViajoNo.TabIndex = 18;
            CboxViajoNo.Text = "No";
            CboxViajoNo.UseVisualStyleBackColor = true;
            CboxViajoNo.CheckedChanged += CboxViajoNo_CheckedChanged;
            // 
            // btnDiagnosticar
            // 
            btnDiagnosticar.Enabled = false;
            btnDiagnosticar.Location = new Point(29, 494);
            btnDiagnosticar.Name = "btnDiagnosticar";
            btnDiagnosticar.Size = new Size(118, 35);
            btnDiagnosticar.TabIndex = 20;
            btnDiagnosticar.Text = "Diagnosticar";
            btnDiagnosticar.UseVisualStyleBackColor = true;
            btnDiagnosticar.Click += btnDiagnosticar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 554);
            Controls.Add(btnDiagnosticar);
            Controls.Add(CboxViajoSi);
            Controls.Add(CboxViajoNo);
            Controls.Add(lblViaje);
            Controls.Add(CboxVacunaSi);
            Controls.Add(CboxVacunaNo);
            Controls.Add(lblVacuna);
            Controls.Add(CboxContactoSi);
            Controls.Add(lblContacto);
            Controls.Add(label1);
            Controls.Add(CboxContactoNo);
            Controls.Add(lblPreguntas);
            Controls.Add(CboxDolorGarganta);
            Controls.Add(CboxEscalofrios);
            Controls.Add(CboxCongestion);
            Controls.Add(CboxDolorMuscular);
            Controls.Add(CboxFatiga);
            Controls.Add(CboxDolorCabeza);
            Controls.Add(CboxTos);
            Controls.Add(CboxFiebre);
            Controls.Add(lblSintomas);
            Name = "Form1";
            Text = "Diagnostico de enfermedades";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSintomas;
        private CheckBox CboxFiebre;
        private CheckBox CboxTos;
        private CheckBox CboxDolorCabeza;
        private CheckBox CboxFatiga;
        private CheckBox CboxDolorGarganta;
        private CheckBox CboxEscalofrios;
        private CheckBox CboxCongestion;
        private CheckBox CboxDolorMuscular;
        private Label lblPreguntas;
        private CheckBox CboxContactoNo;
        private Label label1;
        private Label lblContacto;
        private CheckBox CboxContactoSi;
        private Label lblVacuna;
        private CheckBox CboxVacunaSi;
        private CheckBox CboxVacunaNo;
        private Label lblViaje;
        private CheckBox CboxViajoSi;
        private CheckBox CboxViajoNo;
        private Button btnDiagnosticar;
    }
}
