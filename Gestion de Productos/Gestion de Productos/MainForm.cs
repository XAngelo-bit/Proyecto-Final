/*
 * Creado por SharpDevelop.
 * Usuario: CC2_PC47
 * Fecha: 08/12/2026
 * Hora: 07:29 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gestion_de_Productos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\DB.mdb;";
		
		public MainForm()
		{
			
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnContraseñaClick(object sender, EventArgs e)
		{
			
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor, ingresa Usuario y Contraseña","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			
			using (OleDbConnection conn= new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query="SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND Clave=?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						
						cmd.Parameters.AddWithValue("@Usuario",txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Clave",txtContraseña.Text.Trim());
						
						int coincidencias=Convert.ToInt32(cmd.ExecuteScalar());
						
						if(coincidencias > 0)
						{
							MessageBox.Show("!Bienvenido al Sistema, " + txtUsuario.Text + "!","Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
							
							Form1 AbrirMenu = new Form1();
							AbrirMenu.Show();
							this.Hide();
							
						}
						else
						{
							MessageBox.Show("Usuario o Contraseña Incorrectos","Error de Acceso", MessageBoxButtons.OK,MessageBoxIcon.Error);
						}
					}
				} catch (Exception ex) {
					
					MessageBox.Show("ERROR DE CONEXION CON LA BASE DE DATOS:\n", ex.Message +"ERROR CRITICO", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
					
			}
		}
		
		
		
		void TxtUsuarioTextChanged(object sender, EventArgs e)
		{
			
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
