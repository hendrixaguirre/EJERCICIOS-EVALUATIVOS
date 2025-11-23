namespace EJERCICIOSCLASE.FORMS
{
    partial class FrmEJER4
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
            this.label1 = new System.Windows.Forms.Label();
            this.lbEstudiantes = new System.Windows.Forms.ListBox();
            this.btnBuscarID = new System.Windows.Forms.Button();
            this.btnBuscarN = new System.Windows.Forms.Button();
            this.lbResultadoID = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.lbResultadoN = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Estudiantes:";
            // 
            // lbEstudiantes
            // 
            this.lbEstudiantes.FormattingEnabled = true;
            this.lbEstudiantes.Location = new System.Drawing.Point(18, 33);
            this.lbEstudiantes.Name = "lbEstudiantes";
            this.lbEstudiantes.Size = new System.Drawing.Size(190, 160);
            this.lbEstudiantes.TabIndex = 7;
            // 
            // btnBuscarID
            // 
            this.btnBuscarID.Location = new System.Drawing.Point(373, 35);
            this.btnBuscarID.Name = "btnBuscarID";
            this.btnBuscarID.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarID.TabIndex = 2;
            this.btnBuscarID.Text = "Buscar";
            this.btnBuscarID.UseVisualStyleBackColor = true;
            this.btnBuscarID.Click += new System.EventHandler(this.btnBuscarID_Click);
            // 
            // btnBuscarN
            // 
            this.btnBuscarN.Location = new System.Drawing.Point(421, 79);
            this.btnBuscarN.Name = "btnBuscarN";
            this.btnBuscarN.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarN.TabIndex = 4;
            this.btnBuscarN.Text = "Buscar";
            this.btnBuscarN.UseVisualStyleBackColor = true;
            this.btnBuscarN.Click += new System.EventHandler(this.btnBuscarN_Click);
            // 
            // lbResultadoID
            // 
            this.lbResultadoID.FormattingEnabled = true;
            this.lbResultadoID.Location = new System.Drawing.Point(225, 144);
            this.lbResultadoID.Name = "lbResultadoID";
            this.lbResultadoID.Size = new System.Drawing.Size(120, 43);
            this.lbResultadoID.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(219, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Buscar por ID:";
            // 
            // tbID
            // 
            this.tbID.Location = new System.Drawing.Point(297, 36);
            this.tbID.Name = "tbID";
            this.tbID.Size = new System.Drawing.Size(68, 20);
            this.tbID.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(218, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Buscar por nombre:";
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(319, 80);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(96, 20);
            this.tbNombre.TabIndex = 3;
            // 
            // lbResultadoN
            // 
            this.lbResultadoN.FormattingEnabled = true;
            this.lbResultadoN.Location = new System.Drawing.Point(376, 144);
            this.lbResultadoN.Name = "lbResultadoN";
            this.lbResultadoN.Size = new System.Drawing.Size(120, 43);
            this.lbResultadoN.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(222, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Resultado:";
            // 
            // FrmEJER4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(517, 220);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbResultadoN);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbResultadoID);
            this.Controls.Add(this.btnBuscarN);
            this.Controls.Add(this.btnBuscarID);
            this.Controls.Add(this.lbEstudiantes);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.Name = "FrmEJER4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ejercicio 4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbEstudiantes;
        private System.Windows.Forms.Button btnBuscarID;
        private System.Windows.Forms.Button btnBuscarN;
        private System.Windows.Forms.ListBox lbResultadoID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.ListBox lbResultadoN;
        private System.Windows.Forms.Label label4;
    }
}