/*
 * Creado por SharpDevelop.
 * Usuario: zavala
 * Fecha: 01/12/2026
 * Hora: 07:20 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace productos
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		public Form2()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		public void AgregarFila(string clave, string nombre, string precio, string stock)
		{
			dataGridView1.Rows.Add(clave, nombre, precio, stock);
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			Form1 FF = new Form1();
			FF.Show();
			this.Hide();
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			Form1 RR = new Form1();
			RR.Show();
			this.Hide();
		}
	}
}
