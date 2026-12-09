/*
 * Created by SharpDevelop.
 * User: CC2_PC48
 * Date: 08/12/2026
 * Time: 08:32 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Gestion_de_Productos
{
	partial class Form2
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.dgvVideojuegos = new System.Windows.Forms.DataGridView();
			this.btnAgregar = new System.Windows.Forms.Button();
			this.btnEditar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.btnVolver = new System.Windows.Forms.Button();
			this.txtVideojuego = new System.Windows.Forms.TextBox();
			this.txtGenero = new System.Windows.Forms.TextBox();
			this.txtPrecio = new System.Windows.Forms.TextBox();
			this.txtDescuento = new System.Windows.Forms.TextBox();
			this.lblId = new System.Windows.Forms.Label();
			this.txtId = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvVideojuegos)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(4, 62);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(133, 28);
			this.label1.TabIndex = 0;
			this.label1.Text = "Videojuego:";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(4, 112);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(133, 28);
			this.label2.TabIndex = 1;
			this.label2.Text = "Categoria:";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(295, 11);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(133, 28);
			this.label3.TabIndex = 2;
			this.label3.Text = "Precio:";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(295, 62);
			this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(133, 28);
			this.label4.TabIndex = 3;
			this.label4.Text = "Descuento:";
			// 
			// dgvVideojuegos
			// 
			this.dgvVideojuegos.AllowUserToAddRows = false;
			this.dgvVideojuegos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvVideojuegos.Location = new System.Drawing.Point(16, 159);
			this.dgvVideojuegos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.dgvVideojuegos.MultiSelect = false;
			this.dgvVideojuegos.Name = "dgvVideojuegos";
			this.dgvVideojuegos.ReadOnly = true;
			this.dgvVideojuegos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvVideojuegos.Size = new System.Drawing.Size(703, 185);
			this.dgvVideojuegos.TabIndex = 4;
			// 
			// btnAgregar
			// 
			this.btnAgregar.Location = new System.Drawing.Point(260, 368);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(100, 28);
			this.btnAgregar.TabIndex = 5;
			this.btnAgregar.Text = "Agregar";
			this.btnAgregar.UseVisualStyleBackColor = true;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnEditar
			// 
			this.btnEditar.Location = new System.Drawing.Point(393, 368);
			this.btnEditar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnEditar.Name = "btnEditar";
			this.btnEditar.Size = new System.Drawing.Size(100, 28);
			this.btnEditar.TabIndex = 6;
			this.btnEditar.Text = "Editar";
			this.btnEditar.UseVisualStyleBackColor = true;
			this.btnEditar.Click += new System.EventHandler(this.BtnEditarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.Location = new System.Drawing.Point(16, 368);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(100, 28);
			this.btnEliminar.TabIndex = 7;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = true;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.Location = new System.Drawing.Point(133, 368);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(100, 28);
			this.btnLimpiar.TabIndex = 8;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = true;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// btnVolver
			// 
			this.btnVolver.Location = new System.Drawing.Point(533, 368);
			this.btnVolver.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.Size = new System.Drawing.Size(100, 28);
			this.btnVolver.TabIndex = 9;
			this.btnVolver.Text = "Volver";
			this.btnVolver.UseVisualStyleBackColor = true;
			this.btnVolver.Click += new System.EventHandler(this.BtnVolverClick);
			// 
			// txtVideojuego
			// 
			this.txtVideojuego.Location = new System.Drawing.Point(111, 58);
			this.txtVideojuego.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtVideojuego.Name = "txtVideojuego";
			this.txtVideojuego.Size = new System.Drawing.Size(132, 22);
			this.txtVideojuego.TabIndex = 10;
			// 
			// txtGenero
			// 
			this.txtGenero.Location = new System.Drawing.Point(111, 108);
			this.txtGenero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtGenero.Name = "txtGenero";
			this.txtGenero.Size = new System.Drawing.Size(132, 22);
			this.txtGenero.TabIndex = 11;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(436, 7);
			this.txtPrecio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(132, 22);
			this.txtPrecio.TabIndex = 12;
			// 
			// txtDescuento
			// 
			this.txtDescuento.Location = new System.Drawing.Point(436, 58);
			this.txtDescuento.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtDescuento.Name = "txtDescuento";
			this.txtDescuento.Size = new System.Drawing.Size(132, 22);
			this.txtDescuento.TabIndex = 0;
			// 
			// lblId
			// 
			this.lblId.Location = new System.Drawing.Point(4, 11);
			this.lblId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(133, 28);
			this.lblId.TabIndex = 13;
			this.lblId.Text = "Id:";
			// 
			// txtId
			// 
			this.txtId.Location = new System.Drawing.Point(111, 7);
			this.txtId.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new System.Drawing.Size(132, 22);
			this.txtId.TabIndex = 14;
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(765, 409);
			this.Controls.Add(this.txtId);
			this.Controls.Add(this.lblId);
			this.Controls.Add(this.txtDescuento);
			this.Controls.Add(this.txtPrecio);
			this.Controls.Add(this.txtGenero);
			this.Controls.Add(this.txtVideojuego);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnEditar);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.dgvVideojuegos);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.Name = "Form2";
			this.Text = "Form2";
			((System.ComponentModel.ISupportInitialize)(this.dgvVideojuegos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtId;
		private System.Windows.Forms.Label lblId;
		private System.Windows.Forms.TextBox txtDescuento;
		private System.Windows.Forms.TextBox txtPrecio;
		private System.Windows.Forms.TextBox txtGenero;
		private System.Windows.Forms.TextBox txtVideojuego;
		private System.Windows.Forms.Button btnVolver;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnEditar;
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.DataGridView dgvVideojuegos;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
	}
}
