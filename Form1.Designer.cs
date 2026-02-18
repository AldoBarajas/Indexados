namespace GestionIndexadaApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox lstIndice;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.TextBox txtContenido;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstIndice = new System.Windows.Forms.ListBox();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.txtContenido = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // Clave e ID
            this.lbl1.Text = "Clave (Índice):";
            this.lbl1.Location = new System.Drawing.Point(20, 20);
            this.txtClave.Location = new System.Drawing.Point(110, 20);
            this.txtClave.Size = new System.Drawing.Size(160, 20);

            // Contenido
            this.lbl2.Text = "Contenido:";
            this.lbl2.Location = new System.Drawing.Point(20, 50);
            this.txtContenido.Location = new System.Drawing.Point(110, 50);
            this.txtContenido.Multiline = true;
            this.txtContenido.Size = new System.Drawing.Size(160, 100);

            // Lista (Índice visual)
            this.lbl3.Text = "Índice Secuencial:";
            this.lbl3.Location = new System.Drawing.Point(290, 20);
            this.lstIndice.Location = new System.Drawing.Point(290, 40);
            this.lstIndice.Size = new System.Drawing.Size(150, 220);
            this.lstIndice.SelectedIndexChanged += new System.EventHandler(this.lstIndice_SelectedIndexChanged);

            // Botones
            this.btnAgregar.Text = "Agregar Clave";
            this.btnAgregar.Location = new System.Drawing.Point(20, 160);
            this.btnAgregar.Size = new System.Drawing.Size(120, 30);
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);

            this.btnGuardar.Text = "Guardar Cambios";
            this.btnGuardar.Location = new System.Drawing.Point(150, 160);
            this.btnGuardar.Size = new System.Drawing.Size(120, 30);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnModificar.Text = "Renombrar Clave";
            this.btnModificar.Location = new System.Drawing.Point(20, 200);
            this.btnModificar.Size = new System.Drawing.Size(120, 30);
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);

            this.btnCopiar.Text = "Duplicar Clave";
            this.btnCopiar.Location = new System.Drawing.Point(150, 200);
            this.btnCopiar.Size = new System.Drawing.Size(120, 30);
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);

            this.btnBorrar.Text = "ELIMINAR REGISTRO";
            this.btnBorrar.BackColor = System.Drawing.Color.MistyRose;
            this.btnBorrar.Location = new System.Drawing.Point(20, 240);
            this.btnBorrar.Size = new System.Drawing.Size(250, 30);
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);

            this.ClientSize = new System.Drawing.Size(460, 290);
            this.Controls.Add(this.lstIndice);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.txtContenido);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnCopiar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lbl1);
            this.Controls.Add(this.lbl2);
            this.Controls.Add(this.lbl3);
            this.Text = "Gestor Secuencial Indexado";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}