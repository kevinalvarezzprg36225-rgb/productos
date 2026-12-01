/*
 * Creado por SharpDevelop.
 * Usuario: zavala
 * Fecha: 30/11/2026
 * Hora: 07:39 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace productos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public static string Usuario;
		public static string Contraseña;
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void SalirToolStripMenuItemClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void ReiniciarToolStripMenuItemClick(object sender, EventArgs e)
		{
			textBox1.Text="";
			textBox2.Text="";
			textBox1.Focus();
		}
		
		void BtnIniciarClick(object sender, EventArgs e)
		{
			Usuario="Popeye";
			Contraseña="321";
			string U, C;
			U=textBox1.Text;
			C=textBox2.Text;
			if(U==Usuario && C==Contraseña)
			{
				Form1 z=new Form1();
				z.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("Contraseña o Usuario !Incorrectas¡", "Error al logearse");
			}
		}
	}
}
