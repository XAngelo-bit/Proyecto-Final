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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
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
			this.btnBuscar = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.dgvVideojuegos)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Kristen ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label1.Location = new System.Drawing.Point(298, 36);
			this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(133, 28);
			this.label1.TabIndex = 0;
			this.label1.Text = "Videojuego:";
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("Kristen ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label2.Location = new System.Drawing.Point(21, 94);
			this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(133, 28);
			this.label2.TabIndex = 1;
			this.label2.Text = "Categoria:";
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("Kristen ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label3.Location = new System.Drawing.Point(339, 93);
			this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(133, 28);
			this.label3.TabIndex = 2;
			this.label3.Text = "Precio:";
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("Kristen ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.label4.Location = new System.Drawing.Point(540, 93);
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
			this.dgvVideojuegos.Margin = new System.Windows.Forms.Padding(4);
			this.dgvVideojuegos.MultiSelect = false;
			this.dgvVideojuegos.Name = "dgvVideojuegos";
			this.dgvVideojuegos.ReadOnly = true;
			this.dgvVideojuegos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvVideojuegos.Size = new System.Drawing.Size(737, 353);
			this.dgvVideojuegos.TabIndex = 4;
			this.dgvVideojuegos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvVideojuegosCellClick);
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.Plum;
			this.btnAgregar.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAgregar.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregar.Image")));
			this.btnAgregar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnAgregar.Location = new System.Drawing.Point(810, 25);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(4);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(114, 56);
			this.btnAgregar.TabIndex = 5;
			this.btnAgregar.Text = "Agregar";
			this.btnAgregar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnAgregar.UseVisualStyleBackColor = false;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// btnEditar
			// 
			this.btnEditar.BackColor = System.Drawing.Color.Plum;
			this.btnEditar.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEditar.Image = ((System.Drawing.Image)(resources.GetObject("btnEditar.Image")));
			this.btnEditar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnEditar.Location = new System.Drawing.Point(810, 169);
			this.btnEditar.Margin = new System.Windows.Forms.Padding(4);
			this.btnEditar.Name = "btnEditar";
			this.btnEditar.Size = new System.Drawing.Size(114, 56);
			this.btnEditar.TabIndex = 6;
			this.btnEditar.Text = "Editar";
			this.btnEditar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnEditar.UseVisualStyleBackColor = false;
			this.btnEditar.Click += new System.EventHandler(this.BtnEditarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.Plum;
			this.btnEliminar.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEliminar.Image = ((System.Drawing.Image)(resources.GetObject("btnEliminar.Image")));
			this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnEliminar.Location = new System.Drawing.Point(810, 247);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(4);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(114, 56);
			this.btnEliminar.TabIndex = 7;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.BackColor = System.Drawing.Color.Plum;
			this.btnLimpiar.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnLimpiar.Image")));
			this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnLimpiar.Location = new System.Drawing.Point(810, 98);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(114, 56);
			this.btnLimpiar.TabIndex = 8;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnLimpiar.UseVisualStyleBackColor = false;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// btnVolver
			// 
			this.btnVolver.BackColor = System.Drawing.Color.Plum;
			this.btnVolver.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnVolver.Image = ((System.Drawing.Image)(resources.GetObject("btnVolver.Image")));
			this.btnVolver.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnVolver.Location = new System.Drawing.Point(810, 408);
			this.btnVolver.Margin = new System.Windows.Forms.Padding(4);
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.Size = new System.Drawing.Size(114, 56);
			this.btnVolver.TabIndex = 9;
			this.btnVolver.Text = "Volver";
			this.btnVolver.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnVolver.UseVisualStyleBackColor = false;
			this.btnVolver.Click += new System.EventHandler(this.BtnVolverClick);
			// 
			// txtVideojuego
			// 
			this.txtVideojuego.Location = new System.Drawing.Point(439, 40);
			this.txtVideojuego.Margin = new System.Windows.Forms.Padding(4);
			this.txtVideojuego.Name = "txtVideojuego";
			this.txtVideojuego.Size = new System.Drawing.Size(175, 22);
			this.txtVideojuego.TabIndex = 10;
			// 
			// txtGenero
			// 
			this.txtGenero.Location = new System.Drawing.Point(140, 97);
			this.txtGenero.Margin = new System.Windows.Forms.Padding(4);
			this.txtGenero.Name = "txtGenero";
			this.txtGenero.Size = new System.Drawing.Size(175, 22);
			this.txtGenero.TabIndex = 11;
			// 
			// txtPrecio
			// 
			this.txtPrecio.Location = new System.Drawing.Point(423, 94);
			this.txtPrecio.Margin = new System.Windows.Forms.Padding(4);
			this.txtPrecio.Name = "txtPrecio";
			this.txtPrecio.Size = new System.Drawing.Size(102, 22);
			this.txtPrecio.TabIndex = 12;
			// 
			// txtDescuento
			// 
			this.txtDescuento.Location = new System.Drawing.Point(666, 97);
			this.txtDescuento.Margin = new System.Windows.Forms.Padding(4);
			this.txtDescuento.Name = "txtDescuento";
			this.txtDescuento.Size = new System.Drawing.Size(87, 22);
			this.txtDescuento.TabIndex = 0;
			// 
			// lblId
			// 
			this.lblId.BackColor = System.Drawing.Color.Transparent;
			this.lblId.Font = new System.Drawing.Font("Kristen ITC", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblId.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
			this.lblId.Location = new System.Drawing.Point(168, 36);
			this.lblId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(56, 28);
			this.lblId.TabIndex = 13;
			this.lblId.Text = "Id:";
			// 
			// txtId
			// 
			this.txtId.Location = new System.Drawing.Point(208, 38);
			this.txtId.Margin = new System.Windows.Forms.Padding(4);
			this.txtId.Name = "txtId";
			this.txtId.ReadOnly = true;
			this.txtId.Size = new System.Drawing.Size(51, 22);
			this.txtId.TabIndex = 14;
			this.txtId.TextChanged += new System.EventHandler(this.TxtIdTextChanged);
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.Plum;
			this.btnBuscar.Font = new System.Drawing.Font("Franklin Gothic Demi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBuscar.Image = ((System.Drawing.Image)(resources.GetObject("btnBuscar.Image")));
			this.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnBuscar.Location = new System.Drawing.Point(810, 327);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(4);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(114, 56);
			this.btnBuscar.TabIndex = 15;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnBuscar.UseVisualStyleBackColor = false;
			// 
			// label5
			// 
			this.label5.BackColor = System.Drawing.Color.Thistle;
			this.label5.Location = new System.Drawing.Point(778, -6);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(169, 787);
			this.label5.TabIndex = 16;
			this.label5.Text = "  ";
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
			this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.ClientSize = new System.Drawing.Size(943, 534);
			this.Controls.Add(this.btnBuscar);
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
			this.Controls.Add(this.label5);
			this.DoubleBuffered = true;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "Form2";
			this.Text = "Form2";
			this.Load += new System.EventHandler(this.Form2Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvVideojuegos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Button btnBuscar;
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
