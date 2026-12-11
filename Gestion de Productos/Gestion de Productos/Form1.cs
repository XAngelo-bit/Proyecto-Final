/*
 * Created by SharpDevelop.
 * User: CC2_PC48
 * Date: 08/12/2026
 * Time: 08:09 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gestion_de_Productos
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		Form2 variable2;
		Form3 variable3;
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{
			DialogResult seguro = MessageBox.Show("Seguro que deseas Cerrar el Programa?","Salir del Programa",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
			if(seguro == DialogResult.Yes)
			{
				Application.Exit();
			}
			else{
				
			}
		}
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{	
			//Comprobar si ya se abrio la ventana
			if (variable2== null || variable2.IsDisposed)
		    {
				variable2 = new Form2();
		    	variable2.MdiParent = this;
		        variable2.WindowState = FormWindowState.Maximized;
		        variable2.Show();
		        label1.Hide();
		        label2.Hide();
		    }
		    else
		    {
		        //Si la ventana estaba minimizada la maximisa
		        if (variable2.WindowState == FormWindowState.Minimized)
		        {
		            variable2.WindowState = FormWindowState.Maximized;
		        }
		
		        //Trae la ventana al frente
		        variable2.BringToFront();
		        variable2.Activate();
		    }
		}
		
		
		void ToolStripButton2Click(object sender, EventArgs e)
		{
			//Comprobar si ya se abrio la ventana
			if (variable3== null || variable3.IsDisposed)
		    {
				variable3 = new Form3();
		    	variable3.MdiParent = this;
		        variable3.WindowState = FormWindowState.Maximized;
		        variable3.Show();
		        label1.Hide();
		        label2.Hide();
		    }
		    else
		    {
		        //Si la ventana estaba minimizada la maximisa
		        if (variable3.WindowState == FormWindowState.Minimized)
		        {
		            variable3.WindowState = FormWindowState.Maximized;
		        }
		
		        //Se trae la ventana al frente
		        variable3.BringToFront();
		        variable3.Activate();
		    }		
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
			MainForm main = new MainForm();
			main.Show();
			this.Close();
		}
		
		void Label2Click(object sender, EventArgs e)
		{
			
		}
		}
	}
