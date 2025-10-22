using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sol_Minimarket.Entidades;
using Sol_Minimarket.Negocio;

namespace Sol_Minimarket_Presentacion
{
    public partial class Frm_Marcas : Form
    {
        public Frm_Marcas()
        {
            InitializeComponent();
        }

        //Organización de Variables en formulario
        #region "Mis variables" 
        int codigo_ma = 0; //nos va ayudar para el proceso de actualizacion y eliminación para guardar el id
        int EstadoGuarda = 0; //Sin ninguna accion pero tambien nos ayuda a decidir la acción

        #endregion


        //Organización de metodos en formulario
        #region "Mis metodos"

        private void Formato_ma()
        {
            Dgv_Principal.Columns[0].Width = 100;
            Dgv_Principal.Columns[0].HeaderText = "CÓDIGO_MA";
            Dgv_Principal.Columns[1].Width = 300;
            Dgv_Principal.Columns[1].HeaderText = "MARCA";
        }

        private void Listado_ma(string cTexto)
        {
            try
            {
                Dgv_Principal.DataSource = N_Marcas.Listado_ma(cTexto);
                this.Formato_ma();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void Estado_BotonesPrincipales(bool lEstado)
        {
            this.Btn_Nuevo.Enabled = lEstado;
            this.Btn_Actualizar.Enabled = lEstado;
            this.Btn_Eliminar.Enabled = lEstado;
            this.Btn_Reporte.Enabled = lEstado;
            this.Btn_Salir.Enabled = lEstado;
        }

        private void Estado_BotonesProcesos(bool lEstado)
        {
            this.Btn_Cancelar.Visible = lEstado;
            this.Btn_Guardar.Visible = lEstado;
            this.Btn_Retornar.Visible = !lEstado;
        }

        private void Selecciona_item()
        {
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_Principal.CurrentRow.Cells["codigo_ma"].Value)))
            {
                MessageBox.Show("No se tiene información para visualizar","Aviso del sistema",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.codigo_ma = Convert.ToInt32(Dgv_Principal.CurrentRow.Cells["codigo_ma"].Value);
                Txt_descripcion_ma.Text = Convert.ToString(Dgv_Principal.CurrentRow.Cells["descripcion_ma"].Value);
            }
        }

        #endregion

        //Organización de Eventos en formulario
        #region "Mis Eventos"

        private void Frm_Marcas_Load(object sender, EventArgs e)
        {
            this.Listado_ma("%");
        }

        private void Btn_Guardar_Click(object sender, EventArgs e)
        {
            if (Txt_descripcion_ma.Text == String.Empty)
            {
                MessageBox.Show("Falta ingresar datos requeridos (*)","Aviso del sistema",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else //Se procederia a ingresar la información
            {
                E_Marcas oMa = new E_Marcas();
                string Rpta = "";
                oMa.Codigo_ma = this.codigo_ma;
                oMa.Descripcion_ma = Txt_descripcion_ma.Text.Trim();
                Rpta = N_Marcas.Guardar_ma(EstadoGuarda, oMa);
                if (Rpta == "OK")
                {
                    this.Listado_ma("%");
                    MessageBox.Show("Los datos han sido guardados correctamente", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EstadoGuarda = 0; //Sin ninguna acción
                    this.Estado_BotonesPrincipales(true);
                    this.Estado_BotonesProcesos(false);
                    Txt_descripcion_ma.Text = "";
                    Txt_descripcion_ma.ReadOnly = true;
                    Tbc_Principal.SelectedIndex = 0;
                    this.codigo_ma = 0;
                }
                else
                {
                    MessageBox.Show(Rpta, "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            EstadoGuarda = 1; //Nuevo registro
            this.Estado_BotonesPrincipales(false); // con esto los botones se desactivan
            this.Estado_BotonesProcesos(true); // Para activar ciertos botones
            Txt_descripcion_ma.Text = "";
            Txt_descripcion_ma.ReadOnly = false;
            Tbc_Principal.SelectedIndex = 1;
            Txt_descripcion_ma.Focus();

        }

        private void Btn_Actualizar_Click(object sender, EventArgs e)
        {
            EstadoGuarda = 2; //Actualizar registro
            this.Estado_BotonesPrincipales(false); // con esto los botones se desactivan
            this.Estado_BotonesProcesos(true); // Para activar ciertos botones
            this.Selecciona_item();
            Txt_descripcion_ma.ReadOnly = false;
            Tbc_Principal.SelectedIndex = 1;
            Txt_descripcion_ma.Focus();
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            EstadoGuarda = 0; //Sin ninguna acción
            this.codigo_ma = 0;
            Txt_descripcion_ma.Text = "";
            Txt_descripcion_ma.ReadOnly=true;
            this.Estado_BotonesPrincipales(true);
            this.Estado_BotonesProcesos(false);
            Tbc_Principal.SelectedIndex = 0; //con esto regresmoa a la pestaña
        }

        private void Dgv_Principal_DoubleClick(object sender, EventArgs e)
        {
            this.Selecciona_item();
            this.Estado_BotonesProcesos(false);
            Tbc_Principal.SelectedIndex = 1;
        }

        private void Btn_Retornar_Click(object sender, EventArgs e)
        {
            this.Estado_BotonesProcesos(false);
            Tbc_Principal.SelectedIndex = 0; //con esto regresmoa a la pestaña
            this.codigo_ma = 0;
        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_Principal.CurrentRow.Cells["codigo_ma"].Value)))
            {
                MessageBox.Show("No se tiene información para visualizar", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult Opcion;
                Opcion = MessageBox.Show("¿Estas seguro de eliminar el registro seleccionado?", "Aviso del sistema", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if(Opcion == DialogResult.Yes)
                {
                    string Rpta = "";
                    this.codigo_ma = Convert.ToInt32(Dgv_Principal.CurrentRow.Cells["codigo_ma"].Value);
                    //Enviar a ejecutar la eliminación de datos
                    Rpta = N_Marcas.Eliminar_ma(this.codigo_ma);

                    if (Rpta.Equals("OK"))
                    {
                        this.Listado_ma("%");
                        this.codigo_ma = 0;
                        MessageBox.Show("Registro Eliminado", "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        MessageBox.Show(Rpta, "Aviso del sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                                
            }
        }

        private void Btn_Buscar_Click(object sender, EventArgs e)
        {
            this.Listado_ma(Txt_Buscar.Text.Trim());
        }

        private void Btn_Reporte_Click(object sender, EventArgs e)
        {
            Reportes.Frm_Rpt_Marcas oRpt2 = new Reportes.Frm_Rpt_Marcas();
            oRpt2.Txt_P1.Text = Txt_Buscar.Text;
            oRpt2.ShowDialog();
        }

        private void Btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion


    }
}
