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
    Form2 Tabla;

    public Form1()
    {
        InitializeComponent();
        Tabla = new Form2();
    }

    public Form1(Form2 tablaExistente)
    {
        InitializeComponent();
        Tabla = tablaExistente;
    }

    void BtnAgregarClick(object sender, EventArgs e)
    {
        Tabla.AgregarFila(
    		txtNombre.Text,   // 1. Va a Producto
    		txtClave.Text,    // 2. Va a Codigo
    		txtPrecio.Text,   // 3. Va a Precio
    		txtStock.Text,    // 4. Va a Stock/Cantidad
    		""
		);
        txtClave.Clear();
        txtNombre.Clear();
        txtPrecio.Clear();
        txtStock.Clear();
		//Mostrar mi tabla
        Tabla.Show();
        this.Hide();
        
 
        }
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			txtClave.Clear();
        	txtNombre.Clear();
        	txtPrecio.Clear();
        	txtStock.Clear();
		}
    }
}
