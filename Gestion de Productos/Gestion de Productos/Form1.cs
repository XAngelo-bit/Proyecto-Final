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
			Application.Exit();
		}
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{
			Form2 gestion = new Form2();
			
			gestion.MdiParent=this;
			gestion.WindowState=FormWindowState.Maximized;
			gestion.Show();
		}
	}
}
