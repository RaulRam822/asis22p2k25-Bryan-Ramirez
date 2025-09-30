
namespace CapaVista_Menu
{
    partial class mantenimiento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Buscar = new System.Windows.Forms.GroupBox();
            this.Btn_Buscar = new System.Windows.Forms.Button();
            this.Cbo_Empleados = new System.Windows.Forms.ComboBox();
            this.Datos = new System.Windows.Forms.GroupBox();
            this.Txt_Departamento = new System.Windows.Forms.TextBox();
            this.Txt_Puesto = new System.Windows.Forms.TextBox();
            this.Lbl_Deparatamento = new System.Windows.Forms.Label();
            this.Puesto = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Txt_Nombre = new System.Windows.Forms.TextBox();
            this.Gbp_opc = new System.Windows.Forms.GroupBox();
            this.Btn_Eliminar = new System.Windows.Forms.Button();
            this.Btn_salir = new System.Windows.Forms.Button();
            this.Btn_nuevo = new System.Windows.Forms.Button();
            this.Btn_cancelar = new System.Windows.Forms.Button();
            this.Btn_modificar = new System.Windows.Forms.Button();
            this.Btn_guardar = new System.Windows.Forms.Button();
            this.Buscar.SuspendLayout();
            this.Datos.SuspendLayout();
            this.Gbp_opc.SuspendLayout();
            this.SuspendLayout();
            // 
            // Buscar
            // 
            this.Buscar.Controls.Add(this.Btn_Buscar);
            this.Buscar.Controls.Add(this.Cbo_Empleados);
            this.Buscar.Location = new System.Drawing.Point(12, 24);
            this.Buscar.Name = "Buscar";
            this.Buscar.Size = new System.Drawing.Size(776, 129);
            this.Buscar.TabIndex = 5;
            this.Buscar.TabStop = false;
            this.Buscar.Text = "Buscar";
            // 
            // Btn_Buscar
            // 
            this.Btn_Buscar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_Buscar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_Buscar.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_Buscar.ForeColor = System.Drawing.Color.Black;
            this.Btn_Buscar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_Buscar.Location = new System.Drawing.Point(598, 30);
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.Size = new System.Drawing.Size(143, 68);
            this.Btn_Buscar.TabIndex = 3;
            this.Btn_Buscar.Text = "Buscar";
            this.Btn_Buscar.UseVisualStyleBackColor = false;
            // 
            // Cbo_Empleados
            // 
            this.Cbo_Empleados.FormattingEnabled = true;
            this.Cbo_Empleados.Location = new System.Drawing.Point(119, 54);
            this.Cbo_Empleados.Name = "Cbo_Empleados";
            this.Cbo_Empleados.Size = new System.Drawing.Size(452, 24);
            this.Cbo_Empleados.TabIndex = 0;
            // 
            // Datos
            // 
            this.Datos.Controls.Add(this.Txt_Departamento);
            this.Datos.Controls.Add(this.Txt_Puesto);
            this.Datos.Controls.Add(this.Lbl_Deparatamento);
            this.Datos.Controls.Add(this.Puesto);
            this.Datos.Controls.Add(this.label3);
            this.Datos.Controls.Add(this.Txt_Nombre);
            this.Datos.Location = new System.Drawing.Point(12, 175);
            this.Datos.Name = "Datos";
            this.Datos.Size = new System.Drawing.Size(776, 345);
            this.Datos.TabIndex = 6;
            this.Datos.TabStop = false;
            this.Datos.Text = "Datos";
            // 
            // Txt_Departamento
            // 
            this.Txt_Departamento.Location = new System.Drawing.Point(266, 197);
            this.Txt_Departamento.Name = "Txt_Departamento";
            this.Txt_Departamento.Size = new System.Drawing.Size(415, 22);
            this.Txt_Departamento.TabIndex = 5;
            // 
            // Txt_Puesto
            // 
            this.Txt_Puesto.Location = new System.Drawing.Point(266, 122);
            this.Txt_Puesto.Name = "Txt_Puesto";
            this.Txt_Puesto.Size = new System.Drawing.Size(415, 22);
            this.Txt_Puesto.TabIndex = 4;
            // 
            // Lbl_Deparatamento
            // 
            this.Lbl_Deparatamento.AutoSize = true;
            this.Lbl_Deparatamento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Deparatamento.Location = new System.Drawing.Point(108, 197);
            this.Lbl_Deparatamento.Name = "Lbl_Deparatamento";
            this.Lbl_Deparatamento.Size = new System.Drawing.Size(150, 25);
            this.Lbl_Deparatamento.TabIndex = 3;
            this.Lbl_Deparatamento.Text = "Estatus Bodega";
            // 
            // Puesto
            // 
            this.Puesto.AutoSize = true;
            this.Puesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Puesto.Location = new System.Drawing.Point(108, 118);
            this.Puesto.Name = "Puesto";
            this.Puesto.Size = new System.Drawing.Size(152, 25);
            this.Puesto.TabIndex = 2;
            this.Puesto.Text = "Nombre bodega";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(108, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Codigo Bodega";
            // 
            // Txt_Nombre
            // 
            this.Txt_Nombre.Location = new System.Drawing.Point(266, 50);
            this.Txt_Nombre.Name = "Txt_Nombre";
            this.Txt_Nombre.Size = new System.Drawing.Size(415, 22);
            this.Txt_Nombre.TabIndex = 0;
            // 
            // Gbp_opc
            // 
            this.Gbp_opc.Controls.Add(this.Btn_Eliminar);
            this.Gbp_opc.Controls.Add(this.Btn_salir);
            this.Gbp_opc.Controls.Add(this.Btn_nuevo);
            this.Gbp_opc.Controls.Add(this.Btn_cancelar);
            this.Gbp_opc.Controls.Add(this.Btn_modificar);
            this.Gbp_opc.Controls.Add(this.Btn_guardar);
            this.Gbp_opc.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gbp_opc.Location = new System.Drawing.Point(794, 37);
            this.Gbp_opc.Name = "Gbp_opc";
            this.Gbp_opc.Size = new System.Drawing.Size(197, 472);
            this.Gbp_opc.TabIndex = 7;
            this.Gbp_opc.TabStop = false;
            this.Gbp_opc.Text = "Opciones";
            // 
            // Btn_Eliminar
            // 
            this.Btn_Eliminar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_Eliminar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_Eliminar.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_Eliminar.ForeColor = System.Drawing.Color.Black;
            this.Btn_Eliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_Eliminar.Location = new System.Drawing.Point(30, 241);
            this.Btn_Eliminar.Name = "Btn_Eliminar";
            this.Btn_Eliminar.Size = new System.Drawing.Size(143, 54);
            this.Btn_Eliminar.TabIndex = 5;
            this.Btn_Eliminar.Text = "Eliminar";
            this.Btn_Eliminar.UseVisualStyleBackColor = false;
            // 
            // Btn_salir
            // 
            this.Btn_salir.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_salir.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_salir.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_salir.ForeColor = System.Drawing.Color.Black;
            this.Btn_salir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_salir.Location = new System.Drawing.Point(30, 381);
            this.Btn_salir.Name = "Btn_salir";
            this.Btn_salir.Size = new System.Drawing.Size(143, 54);
            this.Btn_salir.TabIndex = 4;
            this.Btn_salir.Text = "Salir";
            this.Btn_salir.UseVisualStyleBackColor = false;
            // 
            // Btn_nuevo
            // 
            this.Btn_nuevo.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_nuevo.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_nuevo.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_nuevo.ForeColor = System.Drawing.Color.Black;
            this.Btn_nuevo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_nuevo.Location = new System.Drawing.Point(30, 171);
            this.Btn_nuevo.Name = "Btn_nuevo";
            this.Btn_nuevo.Size = new System.Drawing.Size(143, 54);
            this.Btn_nuevo.TabIndex = 1;
            this.Btn_nuevo.Text = "Nuevo";
            this.Btn_nuevo.UseVisualStyleBackColor = false;
            // 
            // Btn_cancelar
            // 
            this.Btn_cancelar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_cancelar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_cancelar.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_cancelar.ForeColor = System.Drawing.Color.Black;
            this.Btn_cancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_cancelar.Location = new System.Drawing.Point(30, 311);
            this.Btn_cancelar.Name = "Btn_cancelar";
            this.Btn_cancelar.Size = new System.Drawing.Size(143, 54);
            this.Btn_cancelar.TabIndex = 3;
            this.Btn_cancelar.Text = "Cancelar";
            this.Btn_cancelar.UseVisualStyleBackColor = false;
            // 
            // Btn_modificar
            // 
            this.Btn_modificar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_modificar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_modificar.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_modificar.ForeColor = System.Drawing.Color.Black;
            this.Btn_modificar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_modificar.Location = new System.Drawing.Point(30, 26);
            this.Btn_modificar.Name = "Btn_modificar";
            this.Btn_modificar.Size = new System.Drawing.Size(143, 54);
            this.Btn_modificar.TabIndex = 2;
            this.Btn_modificar.Text = "Modificar";
            this.Btn_modificar.UseVisualStyleBackColor = false;
            // 
            // Btn_guardar
            // 
            this.Btn_guardar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.Btn_guardar.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonShadow;
            this.Btn_guardar.Font = new System.Drawing.Font("Rockwell", 10F);
            this.Btn_guardar.ForeColor = System.Drawing.Color.Black;
            this.Btn_guardar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Btn_guardar.Location = new System.Drawing.Point(30, 97);
            this.Btn_guardar.Name = "Btn_guardar";
            this.Btn_guardar.Size = new System.Drawing.Size(143, 54);
            this.Btn_guardar.TabIndex = 0;
            this.Btn_guardar.Text = "Guardar";
            this.Btn_guardar.UseVisualStyleBackColor = false;
            // 
            // mantenimiento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1012, 521);
            this.Controls.Add(this.Gbp_opc);
            this.Controls.Add(this.Datos);
            this.Controls.Add(this.Buscar);
            this.Name = "mantenimiento";
            this.Text = "mantenimiento";
            this.Load += new System.EventHandler(this.mantenimiento_Load);
            this.Buscar.ResumeLayout(false);
            this.Datos.ResumeLayout(false);
            this.Datos.PerformLayout();
            this.Gbp_opc.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Buscar;
        private System.Windows.Forms.Button Btn_Buscar;
        private System.Windows.Forms.ComboBox Cbo_Empleados;
        private System.Windows.Forms.GroupBox Datos;
        private System.Windows.Forms.TextBox Txt_Departamento;
        private System.Windows.Forms.TextBox Txt_Puesto;
        private System.Windows.Forms.Label Lbl_Deparatamento;
        private System.Windows.Forms.Label Puesto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Txt_Nombre;
        private System.Windows.Forms.GroupBox Gbp_opc;
        private System.Windows.Forms.Button Btn_Eliminar;
        private System.Windows.Forms.Button Btn_salir;
        private System.Windows.Forms.Button Btn_nuevo;
        private System.Windows.Forms.Button Btn_cancelar;
        private System.Windows.Forms.Button Btn_modificar;
        private System.Windows.Forms.Button Btn_guardar;
    }
}