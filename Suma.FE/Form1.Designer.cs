namespace Suma.FE
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblOper1 = new System.Windows.Forms.Label();
            this.lblOperacion = new System.Windows.Forms.Label();
            this.lblOper2 = new System.Windows.Forms.Label();
            this.txtOper2 = new System.Windows.Forms.TextBox();
            this.txtOper1 = new System.Windows.Forms.TextBox();
            this.btIgual = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblOper1
            // 
            this.lblOper1.AutoSize = true;
            this.lblOper1.Location = new System.Drawing.Point(26, 16);
            this.lblOper1.Name = "lblOper1";
            this.lblOper1.Size = new System.Drawing.Size(98, 20);
            this.lblOper1.TabIndex = 0;
            this.lblOper1.Text = "Operando 1";
            // 
            // lblOperacion
            // 
            this.lblOperacion.AutoSize = true;
            this.lblOperacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOperacion.Location = new System.Drawing.Point(146, 26);
            this.lblOperacion.Name = "lblOperacion";
            this.lblOperacion.Size = new System.Drawing.Size(38, 39);
            this.lblOperacion.TabIndex = 2;
            this.lblOperacion.Text = "+";
            // 
            // lblOper2
            // 
            this.lblOper2.AutoSize = true;
            this.lblOper2.Location = new System.Drawing.Point(187, 16);
            this.lblOper2.Name = "lblOper2";
            this.lblOper2.Size = new System.Drawing.Size(78, 16);
            this.lblOper2.TabIndex = 3;
            this.lblOper2.Text = "Operando 2";
            // 
            // txtOper2
            // 
            this.txtOper2.Location = new System.Drawing.Point(190, 41);
            this.txtOper2.Name = "txtOper2";
            this.txtOper2.Size = new System.Drawing.Size(100, 22);
            this.txtOper2.TabIndex = 4;
            // 
            // txtOper1
            // 
            this.txtOper1.Location = new System.Drawing.Point(29, 41);
            this.txtOper1.Name = "txtOper1";
            this.txtOper1.Size = new System.Drawing.Size(100, 22);
            this.txtOper1.TabIndex = 5;
            // 
            // btIgual
            // 
            this.btIgual.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btIgual.Location = new System.Drawing.Point(296, 18);
            this.btIgual.Name = "btIgual";
            this.btIgual.Size = new System.Drawing.Size(75, 49);
            this.btIgual.TabIndex = 6;
            this.btIgual.Text = "=";
            this.btIgual.UseVisualStyleBackColor = true;
            this.btIgual.Click += new System.EventHandler(this.btIgual_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(407, 41);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 16);
            this.lblResultado.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 83);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btIgual);
            this.Controls.Add(this.txtOper1);
            this.Controls.Add(this.txtOper2);
            this.Controls.Add(this.lblOper2);
            this.Controls.Add(this.lblOperacion);
            this.Controls.Add(this.lblOper1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOper1;
        private System.Windows.Forms.Label lblOperacion;
        private System.Windows.Forms.Label lblOper2;
        private System.Windows.Forms.TextBox txtOper2;
        private System.Windows.Forms.TextBox txtOper1;
        private System.Windows.Forms.Button btIgual;
        private System.Windows.Forms.Label lblResultado;
    }
}

