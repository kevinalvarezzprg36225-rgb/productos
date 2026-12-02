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
		
		public void AgregarFila(string producto, string codigo, string precio, string stock, string marca)
		{
    		dataGridView1.Rows.Add(producto, codigo, precio, stock, marca);
		}
		
		void BtnEditarClick(object sender, EventArgs e)
		{
			Form1 FF = new Form1();
			FF.Show();
			this.Hide();
		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
   	 		Form1 RR = new Form1(this);
    		RR.Show();
    		this.Hide();
		
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
    		if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
    		{
        		DialogResult respuesta = MessageBox.Show(
            	"¿Quieres borrar esto?", 
            	"Confirmar eliminación", 
            	MessageBoxButtons.YesNoCancel, 
            	MessageBoxIcon.Warning
        	);
        	if (respuesta == DialogResult.Yes)
        	{
            	dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        	}
    		}
   	 		else
    		{
        		MessageBox.Show("Por favor, selecciona una fila válida para eliminar.", "Aviso");
    		}
		}
		
	}
}
