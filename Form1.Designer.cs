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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            pnlSidebar = new Panel();
            btnNavListado = new Button();
            btnNavAgregar = new Button();
            picLogo = new PictureBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.Location = new Point(200, 0);
            tabControl1.Multiline = true;
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(566, 670);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.WhiteSmoke;
            tabPage1.Controls.Add(Novalido);
            tabPage1.Controls.Add(Nombre);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(Clear);
            tabPage1.Controls.Add(Generar);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(No);
            tabPage1.Controls.Add(label1);
            tabPage1.Location = new Point(4, 5);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(558, 661);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Agregar";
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
            Nombre.BackColor = Color.WhiteSmoke;
            Nombre.Location = new Point(35, 157);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(235, 27);
            Nombre.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(35, 103);
            label4.Name = "label4";
            label4.Size = new Size(272, 23);
            label4.TabIndex = 6;
            label4.Text = "Ingresar el nombre del estudiante:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 64, 0);
            label3.Location = new Point(18, 35);
            label3.Name = "label3";
            label3.Size = new Size(502, 91);
            label3.TabIndex = 5;
            label3.Text = "Generador de código de seguridad";
            // 
            // Clear
            // 
            Clear.BackColor = Color.LightGray;
            Clear.FlatStyle = FlatStyle.Flat;
            Clear.Font = new Font("Sans Serif Collection", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Clear.Location = new Point(153, 393);
            Clear.Name = "Clear";
            Clear.Size = new Size(106, 45);
            Clear.TabIndex = 4;
            Clear.Text = "Limpiar";
            Clear.UseVisualStyleBackColor = false;
            // 
            // Generar
            // 
            Generar.BackColor = Color.FromArgb(0, 64, 0);
            Generar.FlatStyle = FlatStyle.Flat;
            Generar.Font = new Font("Sans Serif Collection", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Generar.ForeColor = Color.White;
            Generar.Location = new Point(35, 393);
            Generar.Name = "Generar";
            Generar.Size = new Size(112, 45);
            Generar.TabIndex = 3;
            Generar.Text = "Generar";
            Generar.UseVisualStyleBackColor = false;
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
            No.BackColor = Color.WhiteSmoke;
            No.Location = new Point(35, 281);
            No.Name = "No";
            No.Size = new Size(235, 27);
            No.TabIndex = 1;
            No.TextChanged += NoCarne_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(35, 232);
            label1.Name = "label1";
            label1.Size = new Size(205, 23);
            label1.TabIndex = 0;
            label1.Text = "Ingrese un carnet Valido: ";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(250, 250, 250);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(List);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 5);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(558, 661);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Listado";
            // 
            // button2
            // 
            button2.BackColor = Color.Crimson;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(440, 147);
            button2.Name = "button2";
            button2.Size = new Size(94, 35);
            button2.TabIndex = 3;
            button2.Text = "Eliminar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 64, 0);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(440, 95);
            button1.Name = "button1";
            button1.Size = new Size(94, 35);
            button1.TabIndex = 2;
            button1.Text = "Verificar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // List
            // 
            List.AutoSize = true;
            List.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            List.ForeColor = Color.FromArgb(0, 64, 0);
            List.Location = new Point(22, 35);
            List.Name = "List";
            List.Size = new Size(225, 28);
            List.TabIndex = 1;
            List.Text = "Listado Carné+Codigo:";
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 248, 233);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 64, 0);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.LightGray;
            dataGridView1.Location = new Point(20, 80);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(400, 550);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(0, 64, 0);
            pnlSidebar.Controls.Add(btnNavListado);
            pnlSidebar.Controls.Add(btnNavAgregar);
            pnlSidebar.Controls.Add(picLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(200, 670);
            pnlSidebar.TabIndex = 1;
            // 
            // btnNavListado
            // 
            btnNavListado.BackColor = Color.FromArgb(0, 64, 0);
            btnNavListado.FlatAppearance.BorderSize = 0;
            btnNavListado.FlatStyle = FlatStyle.Flat;
            btnNavListado.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNavListado.ForeColor = Color.White;
            btnNavListado.Location = new Point(0, 230);
            btnNavListado.Name = "btnNavListado";
            btnNavListado.Size = new Size(200, 50);
            btnNavListado.TabIndex = 2;
            btnNavListado.Text = "Listado";
            btnNavListado.UseVisualStyleBackColor = false;
            btnNavListado.Click += btnNavListado_Click;
            // 
            // btnNavAgregar
            // 
            btnNavAgregar.BackColor = Color.FromArgb(0, 64, 0);
            btnNavAgregar.FlatAppearance.BorderSize = 0;
            btnNavAgregar.FlatStyle = FlatStyle.Flat;
            btnNavAgregar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNavAgregar.ForeColor = Color.WhiteSmoke;
            btnNavAgregar.Location = new Point(0, 180);
            btnNavAgregar.Name = "btnNavAgregar";
            btnNavAgregar.Size = new Size(200, 50);
            btnNavAgregar.TabIndex = 1;
            btnNavAgregar.Text = "Agregar";
            btnNavAgregar.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.Variaciones_de_Logotipo_06;
            picLogo.Location = new Point(12, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(176, 150);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 250);
            ClientSize = new Size(766, 670);
            Controls.Add(tabControl1);
            Controls.Add(pnlSidebar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "UMES";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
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
        private Panel pnlSidebar;
        private PictureBox picLogo;
        private Button btnNavAgregar;
        private Button btnNavListado;
    }
}
