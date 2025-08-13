using System.ComponentModel.Design;

namespace TareaWinForms
{
    public partial class CarnetLbl : Form
    {
        List<string> estudiantes = new List<string>();
        
        public CarnetLbl()
        {
            InitializeComponent();
            this.AcceptButton = AddButton;
            this.CancelButton = CleanButton;
        }

        private void CareerTxtBx_TextChanged(object sender, EventArgs e)
        {

        }

        private void StudentsListLbl_Click(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            bool ValidName = !string.IsNullOrWhiteSpace(NameTxtBx.Text);
            bool ValidCarnet = !string.IsNullOrWhiteSpace(CarnetTxtBx.Text) && CarnetTxtBx.Text.Length == 7 && int.TryParse(CarnetTxtBx.Text, out int carnetNumero);
            bool ValidCareer = !string.IsNullOrWhiteSpace(CareerTxtBx.Text);
            if (string.IsNullOrWhiteSpace(NameTxtBx.Text) || string.IsNullOrWhiteSpace(CarnetTxtBx.Text) || string.IsNullOrWhiteSpace(CareerTxtBx.Text))
            {
                ErrorMessageLbl.Text = "Por favor, llene todos los campos.";
                return;
            }
            else if (!ValidCarnet)
            {
                ErrorMessageLbl.Text = "Número de carnet no es válido.";
                return;
            }
            else
            {
                estudiantes.Add($"Estudiante {estudiantes.Count + 1}: {NameTxtBx.Text}, Carnet: {CarnetTxtBx.Text}, Carrera: {CareerTxtBx.Text}");
                StudentsListLbl.Text = string.Join("\n", estudiantes);
                ErrorMessageLbl.Text = "Estudiante agregado exitosamente.";
                NameTxtBx.Clear();
                CarnetTxtBx.Clear();
                CareerTxtBx.Clear();
            }


        }

        private void CareerLbl_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CleanButton_Click(object sender, EventArgs e)
        {
            NameTxtBx.Clear();
            CarnetTxtBx.Clear();
            CareerTxtBx.Clear();
            ErrorMessageLbl.Text = " ";
        }
    }
}
