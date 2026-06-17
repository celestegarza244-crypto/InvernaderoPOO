namespace InvernaderoPOO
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            nudLuz = new NumericUpDown();
            nudHum = new NumericUpDown();
            nudTenp = new NumericUpDown();
            txtNombre = new TextBox();
            lblLuz = new Label();
            lblHumedad = new Label();
            lblTemperatura = new Label();
            lblNombre = new Label();
            label1 = new Label();
            label2 = new Label();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            txtBuscar = new TextBox();
            btnRefresh = new Button();
            dgvModulos = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colTemperatura = new DataGridViewTextBoxColumn();
            colHumedad = new DataGridViewTextBoxColumn();
            colLuz = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLuz).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTenp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvModulos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudLuz);
            groupBox1.Controls.Add(nudHum);
            groupBox1.Controls.Add(nudTenp);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Controls.Add(lblLuz);
            groupBox1.Controls.Add(lblHumedad);
            groupBox1.Controls.Add(lblTemperatura);
            groupBox1.Controls.Add(lblNombre);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(30, 65);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(359, 187);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Detalles del Modulo";
            // 
            // nudLuz
            // 
            nudLuz.Location = new Point(181, 144);
            nudLuz.Name = "nudLuz";
            nudLuz.Size = new Size(160, 27);
            nudLuz.TabIndex = 1;
            // 
            // nudHum
            // 
            nudHum.Location = new Point(181, 109);
            nudHum.Name = "nudHum";
            nudHum.Size = new Size(160, 27);
            nudHum.TabIndex = 1;
            // 
            // nudTenp
            // 
            nudTenp.Location = new Point(181, 70);
            nudTenp.Name = "nudTenp";
            nudTenp.Size = new Size(160, 27);
            nudTenp.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(181, 31);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(160, 27);
            txtNombre.TabIndex = 1;
            // 
            // lblLuz
            // 
            lblLuz.AutoSize = true;
            lblLuz.Location = new Point(6, 144);
            lblLuz.Name = "lblLuz";
            lblLuz.Size = new Size(41, 20);
            lblLuz.TabIndex = 2;
            lblLuz.Text = "LUZ:";
            // 
            // lblHumedad
            // 
            lblHumedad.AutoSize = true;
            lblHumedad.Location = new Point(6, 111);
            lblHumedad.Name = "lblHumedad";
            lblHumedad.Size = new Size(90, 20);
            lblHumedad.TabIndex = 1;
            lblHumedad.Text = "HUMEDAD:";
            // 
            // lblTemperatura
            // 
            lblTemperatura.AutoSize = true;
            lblTemperatura.Location = new Point(6, 72);
            lblTemperatura.Name = "lblTemperatura";
            lblTemperatura.Size = new Size(122, 20);
            lblTemperatura.TabIndex = 1;
            lblTemperatura.Text = "TEMPERATURA:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(6, 34);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(179, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "NOMBRE DEL MODULO:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(30, 19);
            label1.Name = "label1";
            label1.Size = new Size(312, 25);
            label1.TabIndex = 1;
            label1.Text = "INVERNADERO INTELIGENTE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 350);
            label2.Name = "label2";
            label2.Size = new Size(114, 28);
            label2.TabIndex = 2;
            label2.Text = "ACCIONES ";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Green;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.Black;
            btnAgregar.Location = new Point(30, 390);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(359, 43);
            btnAgregar.TabIndex = 3;
            btnAgregar.Text = "+ AGERGAR MODULO";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.Gold;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(30, 439);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(359, 43);
            btnActualizar.TabIndex = 4;
            btnActualizar.Text = " ⟳ ACTUALIZAR MODULO";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(30, 488);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(359, 45);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = " \t🗑️ELIMINAR SELECCIONADO";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Gray;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(30, 539);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(359, 40);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "X SALIR ";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.LightSlateGray;
            txtBuscar.Location = new Point(817, 65);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(370, 27);
            txtBuscar.TabIndex = 7;
            txtBuscar.Text = "Buscar";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.SlateGray;
            btnRefresh.Location = new Point(1221, 63);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(50, 29);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "⟳";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvModulos
            // 
            dgvModulos.BackgroundColor = Color.LightSlateGray;
            dgvModulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModulos.Columns.AddRange(new DataGridViewColumn[] { colNombre, colTemperatura, colHumedad, colLuz, colEstado });
            dgvModulos.Location = new Point(594, 113);
            dgvModulos.Name = "dgvModulos";
            dgvModulos.RowHeadersWidth = 51;
            dgvModulos.Size = new Size(677, 234);
            dgvModulos.TabIndex = 9;
            // 
            // colNombre
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle1.BackColor = Color.CadetBlue;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colNombre.DefaultCellStyle = dataGridViewCellStyle1;
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.Width = 125;
            // 
            // colTemperatura
            // 
            dataGridViewCellStyle2.BackColor = Color.CadetBlue;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colTemperatura.DefaultCellStyle = dataGridViewCellStyle2;
            colTemperatura.HeaderText = "Temperatura";
            colTemperatura.MinimumWidth = 6;
            colTemperatura.Name = "colTemperatura";
            colTemperatura.Width = 125;
            // 
            // colHumedad
            // 
            dataGridViewCellStyle3.BackColor = Color.CadetBlue;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colHumedad.DefaultCellStyle = dataGridViewCellStyle3;
            colHumedad.HeaderText = "Humedad";
            colHumedad.MinimumWidth = 6;
            colHumedad.Name = "colHumedad";
            colHumedad.Width = 125;
            // 
            // colLuz
            // 
            dataGridViewCellStyle4.BackColor = Color.CadetBlue;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colLuz.DefaultCellStyle = dataGridViewCellStyle4;
            colLuz.HeaderText = "Luz";
            colLuz.MinimumWidth = 6;
            colLuz.Name = "colLuz";
            colLuz.Width = 125;
            // 
            // colEstado
            // 
            dataGridViewCellStyle5.BackColor = Color.CadetBlue;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colEstado.DefaultCellStyle = dataGridViewCellStyle5;
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.Width = 125;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 35, 48);
            ClientSize = new Size(1316, 683);
            Controls.Add(dgvModulos);
            Controls.Add(btnRefresh);
            Controls.Add(txtBuscar);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Invernadero Inteligente - Panel de Control Pro.";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLuz).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHum).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTenp).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvModulos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblTemperatura;
        private Label lblNombre;
        private Label lblLuz;
        private Label lblHumedad;
        private NumericUpDown nudLuz;
        private NumericUpDown nudHum;
        private NumericUpDown nudTenp;
        private TextBox txtNombre;
        private Label label1;
        private Label label2;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnSalir;
        private TextBox txtBuscar;
        private Button btnRefresh;
        private DataGridView dgvModulos;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colTemperatura;
        private DataGridViewTextBoxColumn colHumedad;
        private DataGridViewTextBoxColumn colLuz;
        private DataGridViewTextBoxColumn colEstado;
    }
}
