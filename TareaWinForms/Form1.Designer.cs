namespace TareaWinForms
{
    partial class CarnetLbl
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
            NameTxtBx = new TextBox();
            NameLbl = new Label();
            label1 = new Label();
            CareerLbl = new Label();
            CarnetTxtBx = new TextBox();
            CareerTxtBx = new TextBox();
            ResultLbl = new Label();
            StudentsListLbl = new Label();
            AddButton = new Button();
            CleanButton = new Button();
            ErrorMessageLbl = new Label();
            SuspendLayout();
            // 
            // NameTxtBx
            // 
            NameTxtBx.Location = new Point(112, 36);
            NameTxtBx.Name = "NameTxtBx";
            NameTxtBx.Size = new Size(189, 27);
            NameTxtBx.TabIndex = 1;
            // 
            // NameLbl
            // 
            NameLbl.AutoSize = true;
            NameLbl.Location = new Point(39, 36);
            NameLbl.Name = "NameLbl";
            NameLbl.Size = new Size(67, 20);
            NameLbl.TabIndex = 0;
            NameLbl.Text = "Nombre:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 82);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Carnet:";
            label1.Click += label1_Click;
            // 
            // CareerLbl
            // 
            CareerLbl.AutoSize = true;
            CareerLbl.Location = new Point(39, 128);
            CareerLbl.Name = "CareerLbl";
            CareerLbl.Size = new Size(60, 20);
            CareerLbl.TabIndex = 0;
            CareerLbl.Text = "Carrera:";
            CareerLbl.Click += CareerLbl_Click;
            // 
            // CarnetTxtBx
            // 
            CarnetTxtBx.Location = new Point(112, 82);
            CarnetTxtBx.Name = "CarnetTxtBx";
            CarnetTxtBx.Size = new Size(125, 27);
            CarnetTxtBx.TabIndex = 2;
            // 
            // CareerTxtBx
            // 
            CareerTxtBx.Location = new Point(112, 128);
            CareerTxtBx.Name = "CareerTxtBx";
            CareerTxtBx.Size = new Size(189, 27);
            CareerTxtBx.TabIndex = 3;
            CareerTxtBx.TextChanged += CareerTxtBx_TextChanged;
            // 
            // ResultLbl
            // 
            ResultLbl.AutoSize = true;
            ResultLbl.Location = new Point(454, 9);
            ResultLbl.Name = "ResultLbl";
            ResultLbl.Size = new Size(217, 20);
            ResultLbl.TabIndex = 0;
            ResultLbl.Text = "Lista de estudiantes agregados:";
            // 
            // StudentsListLbl
            // 
            StudentsListLbl.AutoSize = true;
            StudentsListLbl.Location = new Point(454, 43);
            StudentsListLbl.Name = "StudentsListLbl";
            StudentsListLbl.Size = new Size(113, 20);
            StudentsListLbl.TabIndex = 0;
            StudentsListLbl.Text = "                          ";
            StudentsListLbl.Click += StudentsListLbl_Click;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(39, 208);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(94, 29);
            AddButton.TabIndex = 4;
            AddButton.Text = "Agregar";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // CleanButton
            // 
            CleanButton.Location = new Point(207, 208);
            CleanButton.Name = "CleanButton";
            CleanButton.Size = new Size(94, 29);
            CleanButton.TabIndex = 5;
            CleanButton.Text = "Limpiar";
            CleanButton.UseVisualStyleBackColor = true;
            CleanButton.Click += CleanButton_Click;
            // 
            // ErrorMessageLbl
            // 
            ErrorMessageLbl.AutoSize = true;
            ErrorMessageLbl.Location = new Point(128, 287);
            ErrorMessageLbl.Name = "ErrorMessageLbl";
            ErrorMessageLbl.Size = new Size(81, 20);
            ErrorMessageLbl.TabIndex = 0;
            ErrorMessageLbl.Text = "                  ";
            // 
            // CarnetLbl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ErrorMessageLbl);
            Controls.Add(CleanButton);
            Controls.Add(AddButton);
            Controls.Add(StudentsListLbl);
            Controls.Add(ResultLbl);
            Controls.Add(CareerTxtBx);
            Controls.Add(CarnetTxtBx);
            Controls.Add(CareerLbl);
            Controls.Add(label1);
            Controls.Add(NameLbl);
            Controls.Add(NameTxtBx);
            Name = "CarnetLbl";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameTxtBx;
        private Label NameLbl;
        private Label label1;
        private Label CareerLbl;
        private TextBox CarnetTxtBx;
        private TextBox CareerTxtBx;
        private Label ResultLbl;
        private Label StudentsListLbl;
        private Button AddButton;
        private Button CleanButton;
        private Label ErrorMessageLbl;
    }
}
