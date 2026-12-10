/*
 * Created by SharpDevelop.
 * User: CC2_PC48
 * Date: 08/12/2026
 * Time: 08:32 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Gestion_de_Productos
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\DB.mdb;";
		int claveSiguiete = 1;
		 
		public Form2()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			 txtId.Text = claveSiguiete.ToString();
        	 txtId.Enabled = false;
        	 CargarDatos();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		private void CargarDatos()
         {
         	using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                   	string query = "SELECT [Id], [Nombre de Juego], [Género], [Precio], [Descuento] FROM [Principal]";
                    OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvVideojuegos.DataSource = dt;
                }
                catch (Exception ex) {
                    MessageBox.Show("Error al cargar datos:\n"+ ex.Message,"Error Crítico",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
                 
        }
		
		void BtnVolverClick(object sender, EventArgs e)
		{
			this.Close();
		}
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			Limpiar();
		}
		
		private void Limpiar()
		{
			txtId.Text = claveSiguiete.ToString(); 
			txtVideojuego.Clear();
            txtGenero.Clear();
            txtPrecio.Clear();
            txtDescuento.Clear();
            dgvVideojuegos.ClearSelection();
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			   if (dgvVideojuegos.SelectedRows.Count > 0)
         {
             DialogResult respuesta = MessageBox.Show("¿Deseas eliminar este videojuego?","Confirmar",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
 
             if (respuesta == DialogResult.Yes)
         {
                 int fila = dgvVideojuegos.SelectedRows[0].Index;
 
 
                 int id = Convert.ToInt32(dgvVideojuegos.Rows[fila].Cells[0].Value);
 
 
             using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
             {
                 conn.Open();
 
 
                 string query = "DELETE FROM Principal WHERE Id=?";
 
 
                 using (OleDbCommand cmd = new OleDbCommand(query, conn))
                 {
                     cmd.Parameters.AddWithValue("@id", id);
 
 
                     cmd.ExecuteNonQuery();
                 }
             }
 
 
             dgvVideojuegos.Rows.RemoveAt(fila);
 
 
             MessageBox.Show("Videojuego eliminado correctamente");
 
 
             Limpiar();
         }
     }
     else
     {
         MessageBox.Show("Selecciona un videojuego");
     }
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			if (dgvVideojuegos.SelectedRows.Count > 0)
         {
             if (txtVideojuego.Text == "" || txtGenero.Text == "" || txtPrecio.Text == "" || txtDescuento.Text == "")
         {
                 MessageBox.Show("Completa todos los campos");
         }
         else
         {
             int fila = dgvVideojuegos.SelectedRows[0].Index;
 
             int id = Convert.ToInt32(dgvVideojuegos.Rows[fila].Cells[0].Value);
 
 
             using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
             {
                 conn.Open();
 
 
                 string query = "UPDATE Principal SET [Nombre de Juego]=?, [Género]=?, Precio=?, Descuento=? WHERE Id=?";
 
 
                 using (OleDbCommand cmd = new OleDbCommand(query, conn))
                 {
                     cmd.Parameters.AddWithValue("@nombre", txtVideojuego.Text);
                     cmd.Parameters.AddWithValue("@genero", txtGenero.Text);
                     cmd.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text));
                     cmd.Parameters.AddWithValue("@descuento", Convert.ToDecimal(txtDescuento.Text) / 100);
                     cmd.Parameters.AddWithValue("@id", id);
 
 
                     cmd.ExecuteNonQuery();
                 }
             }
 
 
             dgvVideojuegos.Rows[fila].Cells[1].Value = txtVideojuego.Text;
             dgvVideojuegos.Rows[fila].Cells[2].Value = txtGenero.Text;
             dgvVideojuegos.Rows[fila].Cells[3].Value = txtPrecio.Text;
             dgvVideojuegos.Rows[fila].Cells[4].Value = txtDescuento.Text + "%";
 
 
             MessageBox.Show("Juego actualizado");
 
 
             Limpiar();
         }
     }
     else
     {
         MessageBox.Show("Selecciona un videojuego");
     }
		}
		void BtnAgregarClick(object sender, EventArgs e)
		{
			 if(string.IsNullOrWhiteSpace(txtVideojuego.Text) || string.IsNullOrWhiteSpace(txtGenero.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text) || string.IsNullOrWhiteSpace(txtDescuento.Text)){
                 MessageBox.Show("Completa los Campos","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                 return;
             }
             using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
             {
                 try
                 {
                     conn.Open();
                     string query = "INSERT INTO [Principal] ([Nombre de Juego], [Género], [Precio], [Descuento]) VALUES (?, ?, ?, ?)";
                     using (OleDbCommand cmd = new OleDbCommand(query, conn))
                     {
                         cmd.Parameters.AddWithValue("@Nombre de Juego", txtVideojuego.Text.Trim());
                         cmd.Parameters.AddWithValue("@Género",txtGenero.Text.Trim());
                         cmd.Parameters.AddWithValue("@Precio",txtPrecio.Text.Trim());
                         cmd.Parameters.AddWithValue("@Descuento",txtDescuento.Text.Trim());
                         cmd.ExecuteNonQuery();
                         MessageBox.Show("Videojuego registrado correctamente","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
                         Limpiar();
                         CargarDatos();
                     }
                 }
                 
                 catch (Exception ex)
                 {
                     MessageBox.Show("Error al guardar:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 }
             }
		}
		
		void dgvVideojuegosCellClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
         {
             if(e.RowIndex >= 0)
             {
                 DataGridViewRow fila = dgvVideojuegos.Rows[e.RowIndex];
                 txtId.Text = fila.Cells["Id"].Value.ToString();
                 txtVideojuego.Text = fila.Cells["Nombre de Juego"].Value.ToString();
                 txtGenero.Text = fila.Cells["Género"].Value.ToString();
                 txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
                 txtDescuento.Text = fila.Cells["Descuento"].Value.ToString();
             }
         }
		
		void Form2Load(object sender, EventArgs e)
		{
			
		}
		
		void TxtIdTextChanged(object sender, EventArgs e)
		{
			
		}
		
		
		void BtnBuscarClick(object sender, EventArgs e)
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT [Id], [Nombre de Juego], [Género], [Precio], [Descuento] FROM [Principal] WHERE [Nombre de Juego] LIKE ?";
					OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
					da.SelectCommand.Parameters.AddWithValue("@Nombre de Juego", "%" + txtVideojuego.Text.Trim() + "%");
					DataTable dt = new DataTable();
					da.Fill(dt);
					dgvVideojuegos.DataSource = dt;
				}
				catch (Exception ex) {
					MessageBox.Show("Error al cargar datos:\n"+ ex.Message,"Error Crítico",MessageBoxButtons.OK,MessageBoxIcon.Information);
				}
			}
		}
	}
}
