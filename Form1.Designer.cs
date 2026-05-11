namespace Validador_Carnet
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            Novalido = new Label();
            Nombre = new TextBox();
            label4 = new Label();
            label3 = new Label();
            Clear = new Button();
            Generar = new Button();
            label2 = new Label();
            No = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            button2 = new Button();
            button1 = new Button();
            List = new Label();
            dataGridView1 = new DataGridView();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(4, 9);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(750, 656);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(Novalido);
            tabPage1.Controls.Add(Nombre);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(Clear);
            tabPage1.Controls.Add(Generar);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(No);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(742, 623);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Agregar";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // Novalido
            // 
            Novalido.AutoSize = true;
            Novalido.ForeColor = Color.Crimson;
            Novalido.Location = new Point(35, 328);
            Novalido.Name = "Novalido";
            Novalido.Size = new Size(0, 20);
            Novalido.TabIndex = 8;
            // 
            // Nombre
            // 
            Nombre.Location = new Point(339, 157);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(235, 27);
            Nombre.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 103);
            label4.Name = "label4";
            label4.Size = new Size(235, 20);
            label4.TabIndex = 6;
            label4.Text = "Ingresar el nombre del estudiante:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 36);
            label3.Name = "label3";
            label3.Size = new Size(242, 20);
            label3.TabIndex = 5;
            label3.Text = "Generador de código de seguridad";
            label3.Click += label3_Click;
            // 
            // Clear
            // 
            Clear.Location = new Point(153, 393);
            Clear.Name = "Clear";
            Clear.Size = new Size(94, 29);
            Clear.TabIndex = 4;
            Clear.Text = "Limpiar";
            Clear.UseVisualStyleBackColor = true;
            // 
            // Generar
            // 
            Generar.Location = new Point(35, 393);
            Generar.Name = "Generar";
            Generar.Size = new Size(94, 29);
            Generar.TabIndex = 3;
            Generar.Text = "Generar";
            Generar.UseVisualStyleBackColor = true;
            Generar.Click += Generar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 190);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 2;
            // 
            // No
            // 
            No.Location = new Point(35, 281);
            No.Name = "No";
            No.Size = new Size(235, 27);
            No.TabIndex = 1;
            No.TextChanged += NoCarne_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 232);
            label1.Name = "label1";
            label1.Size = new Size(175, 20);
            label1.TabIndex = 0;
            label1.Text = "Ingrese un carnet Valido: ";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(List);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(742, 623);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Listado";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(495, 147);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 3;
            button2.Text = "Eliminar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(495, 95);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Verificar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // List
            // 
            List.AutoSize = true;
            List.Location = new Point(22, 35);
            List.Name = "List";
            List.Size = new Size(161, 20);
            List.TabIndex = 1;
            List.Text = "Listado Carné+Codigo:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(20, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(441, 489);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(766, 670);
            Controls.Add(tabControl1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "UMES";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label label3;
        private Button Clear;
        private Button Generar;
        private Label label2;
        private TextBox No;
        private Label label1;
        private Button button2;
        private Button button1;
        private Label List;
        private DataGridView dataGridView1;
        private TextBox Nombre;
        private Label label4;
        private Label Novalido;
    }
}
