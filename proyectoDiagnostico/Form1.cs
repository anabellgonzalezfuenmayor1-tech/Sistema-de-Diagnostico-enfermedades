namespace proyectoDiagnostico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ValidarBoton()
        {
            bool sintomasSeleccionados =
                CboxFiebre.Checked ||
                CboxTos.Checked ||
                CboxDolorCabeza.Checked ||
                CboxDolorGarganta.Checked ||
                CboxFatiga.Checked ||
                CboxDolorMuscular.Checked ||
                CboxCongestion.Checked ||
                CboxEscalofrios.Checked;

            bool contactoRespondido =
                CboxContactoSi.Checked ||
                CboxContactoNo.Checked;

            bool viajeRespondido =
                CboxViajoSi.Checked ||
                CboxViajoNo.Checked;

            bool vacunadoRespondido =
                CboxVacunaSi.Checked ||
                CboxVacunaNo.Checked;
            if (
                sintomasSeleccionados &&
                contactoRespondido &&
                viajeRespondido &&
                vacunadoRespondido
               )
            {
                btnDiagnosticar.Enabled = true;
            }
            else
            {
                btnDiagnosticar.Enabled = false;
            }
        }

        private void CboxContactoNo_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxContactoNo.Checked)
            {
                CboxContactoSi.Checked = false;
            }


        }

        private void CboxContactoSi_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxContactoSi.Checked)
            {
                CboxContactoNo.Checked = false;
            }
        }

        private void CboxVacunaNo_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxVacunaNo.Checked)
            {
                CboxVacunaSi.Checked = false;
            }

        }

        private void CboxVacunaSi_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxVacunaSi.Checked)
            {
                CboxVacunaNo.Checked = false;
            }
        }

        private void CboxViajoNo_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxViajoNo.Checked)
            {
                CboxViajoSi.Checked = false;
            }
        }

        private void btnDiagnosticar_Click(object sender, EventArgs e)
        {
            string diagnostico = string.Empty;

            // gripe
            if (
                CboxFiebre.Checked &&
                CboxTos.Checked &&
                CboxCongestion.Checked &&
                !CboxFatiga.Checked &&
                CboxContactoSi.Checked
               )
            {
                diagnostico = "El paciente tiene Gripe Común";
            }

            // covid
            else if (
                     CboxFiebre.Checked &&
                     CboxFatiga.Checked &&
                     CboxContactoSi.Checked &&
                     CboxVacunaNo.Checked
                    )
            {
                diagnostico = "El paciente posiblemente tiene Covid 19";
            }

            // resfriado
            else if (
                     CboxDolorGarganta.Checked &&
                     CboxCongestion.Checked &&
                     !CboxFiebre.Checked
                    )
            {
                diagnostico = "El paciente tiene Resfriado";
            }

            // influencer
            else if (
                     CboxFiebre.Checked &&
                     CboxDolorMuscular.Checked &&
                     CboxEscalofrios.Checked
                    )
            {
                diagnostico = "El paciente tiene Influenza";
            }

            // infeccion fuerte
            else if (
                     CboxFiebre.Checked &&
                     CboxFatiga.Checked &&
                     CboxDolorCabeza.Checked &&
                     CboxEscalofrios.Checked
                    )
            {
                diagnostico = "El paciente tiene una Infección Fuerte";
            }

            else
            {
                diagnostico = "No se pudo realizar el diagnostico";
            }

            MessageBox.Show(diagnostico);
            //Sistoma para limpiar los checkbox despues de mostrar el diagnostico
            CboxFiebre.Checked = false;
            CboxTos.Checked = false;
            CboxCongestion.Checked = false;
            CboxFatiga.Checked = false;
            CboxDolorGarganta.Checked = false;
            CboxDolorMuscular.Checked = false; 
            CboxDolorCabeza.Checked = false;
            CboxEscalofrios.Checked = false;

            // Limpiar los checkbox de contacto, viaje y vacuna
            CboxContactoSi.Checked = false;
            CboxContactoNo.Checked = false;
            CboxVacunaNo.Checked = false;
            CboxVacunaSi.Checked = false;
            CboxViajoNo.Checked = false;
            CboxViajoSi.Checked = false;


        }

        private void CboxFiebre_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxDolorMuscular_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxTos_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxCongestion_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxEscalofrios_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxDolorCabeza_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxFatiga_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxDolorGarganta_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
        }

        private void CboxViajoSi_CheckedChanged(object sender, EventArgs e)
        {
            ValidarBoton();
            if (CboxViajoSi.Checked)
            {
                CboxViajoNo.Checked = false;
            }
        }
    }
}
