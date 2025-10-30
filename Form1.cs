using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaEnlazada
{
    public partial class Form1 : Form
    {
        private Pila pila = new Pila();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPush_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int valor))
            {
                pila.Push(valor);
                txtSalida.AppendText($"Se insertó: {valor}\r\n");
                txtValor.Clear();
                txtValor.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese un número entero válido.");
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        {
            try
            {
                int cima = pila.Peek();
                txtSalida.AppendText($"Elemento en la cima: {cima}\r\n");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPop_Click(object sender, EventArgs e)
        {
            try
            {
                int eliminado = pila.Pop();
                txtSalida.AppendText($"Elemento eliminado: {eliminado}\r\n");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                int eliminado = pila.Pop();
                txtSalida.AppendText($"Elemento eliminado: {eliminado}\r\n");
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
