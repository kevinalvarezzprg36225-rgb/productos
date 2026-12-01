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
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
			Form2 Tabla = new Form2();
			Tabla.AgregarFila(
				txtClave.Text,
				txtNombre.Text,
				txtPrecio.Text,
				txtStock.Text
			);
			
			
			Tabla.Show();
			this.Hide();
		}
	}
}
