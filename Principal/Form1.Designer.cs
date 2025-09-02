namespace Principal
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
            label1 = new Label();
            lblId = new Label();
            lblNombre = new Label();
            lblEdad = new Label();
            lblTelefono = new Label();
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            txtTelefono = new TextBox();
            btnGuardar = new Button();
            btnVer = new Button();
            btnActualiz = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(122, 24);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 0;
            label1.Text = "Formulario";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(59, 77);
            lblId.Name = "lblId";
            lblId.Size = new Size(20, 16);
            lblId.TabIndex = 1;
            lblId.Text = "ID";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(59, 151);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(59, 16);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEdad.Location = new Point(59, 228);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(41, 16);
            lblEdad.TabIndex = 3;
            lblEdad.Text = "Edad";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTelefono.Location = new Point(59, 311);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(61, 16);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Telefono";
            // 
            // txtId
            // 
            txtId.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(59, 96);
            txtId.Name = "txtId";
            txtId.Size = new Size(259, 26);
            txtId.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(59, 170);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(259, 26);
            txtNombre.TabIndex = 6;
            // 
            // txtEdad
            // 
            txtEdad.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEdad.Location = new Point(59, 247);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(259, 26);
            txtEdad.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Century Gothic", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefono.Location = new Point(59, 330);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(259, 26);
            txtTelefono.TabIndex = 8;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ActiveCaption;
            btnGuardar.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(59, 417);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(113, 31);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnVer
            // 
            btnVer.BackColor = SystemColors.ActiveCaption;
            btnVer.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVer.Location = new Point(205, 417);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(113, 31);
            btnVer.TabIndex = 10;
            btnVer.Text = "Ver";
            btnVer.UseVisualStyleBackColor = false;
            btnVer.Click += btnVer_Click;
            // 
            // btnActualiz
            // 
            btnActualiz.BackColor = SystemColors.ActiveCaption;
            btnActualiz.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualiz.Location = new Point(59, 454);
            btnActualiz.Name = "btnActualiz";
            btnActualiz.Size = new Size(113, 31);
            btnActualiz.TabIndex = 11;
            btnActualiz.Text = "Actualizar";
            btnActualiz.UseVisualStyleBackColor = false;
            btnActualiz.Click += btnActualiz_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.ActiveCaption;
            btnEliminar.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(205, 454);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(113, 31);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.ActiveCaption;
            btnBuscar.Font = new Font("Century Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.Location = new Point(131, 380);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(113, 31);
            btnBuscar.TabIndex = 13;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 497);
            Controls.Add(btnBuscar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualiz);
            Controls.Add(btnVer);
            Controls.Add(btnGuardar);
            Controls.Add(txtTelefono);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtId);
            Controls.Add(lblTelefono);
            Controls.Add(lblEdad);
            Controls.Add(lblNombre);
            Controls.Add(lblId);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblId;
        private Label lblNombre;
        private Label lblEdad;
        private Label lblTelefono;
        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private TextBox txtTelefono;
        private Button btnGuardar;
        private Button btnVer;
        private Button btnActualiz;
        private Button btnEliminar;
        private Button btnBuscar;
    }
}
