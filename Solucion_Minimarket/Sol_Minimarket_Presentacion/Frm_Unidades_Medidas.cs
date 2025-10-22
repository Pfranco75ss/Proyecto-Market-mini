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
    public partial class Frm_Unidades_Medidas : Form
    {
        public Frm_Unidades_Medidas()
        {
            InitializeComponent();
        }

        //Organización de Variables en formulario
        #region "Mis variables" 
        int codigo_um = 0; //nos va ayudar para el proceso de actualizacion y eliminación para guardar el id
        int EstadoGuarda = 0; //Sin ninguna accion pero tambien nos ayuda a decidir la acción

        #endregion


        //Organización de metodos en formulario
        #region "Mis metodos"

        private void Formato_um()
        {
            Dgv_Principal.Columns[0].Width = 100;
            Dgv_Principal.Columns[0].HeaderText = "CÓDIGO_UM";
            Dgv_Principal.Columns[1].Width = 100;
            Dgv_Principal.Columns[1].HeaderText = "ABREVIATURA";
            Dgv_Principal.Columns[2].Width = 300;
            Dgv_Principal.Columns[2].HeaderText = "MEDIDA";
        }

        private void Listado_um(string cTexto)
        {
            try
            {
                Dgv_Principal.DataSource = N_Unidades_medidas.Listado_um(cTexto);
                this.Formato_um();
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
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_Principal.CurrentRow.Cells["codigo_um"].Value)))
            {
                MessageBox.Show("No se tiene información para visualizar","Aviso del sistema",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.codigo_um = Convert.ToInt32(Dgv_Principal.CurrentRow.Cells["codigo_um"].Value);
                Txt_Abreviatura_um.Text = Convert.ToString(Dgv_Principal.CurrentRow.Cells["abreviatura_um"].Value);
                Txt_descripcion_um.Text = Convert.ToString(Dgv_Principal.CurrentRow.Cells["descripcion_um"].Value);
            }
        }

        #endregion

        //Organización de Eventos en formulario
        #region "Mis Eventos"

        private void Frm_Unidades_Medidas_Load(object sender, EventArgs e)
        {
            this.Listado_um("%");
        }

        private void Btn_Guardar_Click(object sender, EventArgs e)
        {
            if (Txt_Abreviatura_um.Text == String.Empty || Txt_descripcion_um.Text == String.Empty)
            {
                MessageBox.Show("Falta ingresar datos requeridos (*)","Aviso del sistema",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else //Se procederia a ingresar la información
            {
                E_Unidades_Medidas oUm = new E_Unidades_Medidas();
                string Rpta = "";
                oUm.Codigo_um = this.codigo_um;
                oUm.Abreviatura_um = Txt_Abreviatura_um.Text.Trim();
                oUm.Descripcion_um = Txt_descripcion_um.Text.Trim();
                Rpta = N_Unidades_medidas.Guardar_um(EstadoGuarda, oUm);
                if (Rpta == "OK")
                {
                    this.Listado_um("%");
                    MessageBox.Show("Los datos han sido guardados correctamente", "Aviso del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    EstadoGuarda = 0; //Sin ninguna acción
                    this.Estado_BotonesPrincipales(true);
                    this.Estado_BotonesProcesos(false);
                    Txt_Abreviatura_um.Text = "";
                    Txt_descripcion_um.Text = "";
                    Txt_descripcion_um.ReadOnly = true;
                    Tbc_Principal.SelectedIndex = 0;
                    this.codigo_um = 0;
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
            Txt_Abreviatura_um.Text = "";
            Txt_descripcion_um.Text = "";
            Txt_Abreviatura_um.ReadOnly = false;
            Txt_descripcion_um.ReadOnly = false;
            Tbc_Principal.SelectedIndex = 1;
            Txt_Abreviatura_um.Focus();

        }

        private void Btn_Actualizar_Click(object sender, EventArgs e)
        {
            EstadoGuarda = 2; //Actualizar registro
            this.Estado_BotonesPrincipales(false); // con esto los botones se desactivan
            this.Estado_BotonesProcesos(true); // Para activar ciertos botones
            this.Selecciona_item();
            Txt_Abreviatura_um.ReadOnly = false;
            Txt_descripcion_um.ReadOnly = false;
            Tbc_Principal.SelectedIndex = 1;
            Txt_descripcion_um.Focus();
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            EstadoGuarda = 0; //Sin ninguna acción
            this.codigo_um = 0;
            Txt_Abreviatura_um.Text = "";
            Txt_descripcion_um.Text = "";
            Txt_Abreviatura_um.ReadOnly = true;
            Txt_descripcion_um.ReadOnly=true;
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
            this.codigo_um = 0;
        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Convert.ToString(Dgv_Principal.CurrentRow.Cells["codigo_um"].Value)))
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
                    this.codigo_um = Convert.ToInt32(Dgv_Principal.CurrentRow.Cells["codigo_um"].Value);
                    //Enviar a ejecutar la eliminación de datos
                    Rpta = N_Unidades_medidas.Eliminar_um(this.codigo_um);

                    if (Rpta.Equals("OK"))
                    {
                        this.Listado_um("%");
                        this.codigo_um = 0;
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
            this.Listado_um(Txt_Buscar.Text.Trim());
        }

        private void Btn_Reporte_Click(object sender, EventArgs e)
        {
            Reportes.Frm_Rpt_Unidades_Medidas oRpt3 = new Reportes.Frm_Rpt_Unidades_Medidas();
            oRpt3.Txt_P1.Text = Txt_Buscar.Text;
            oRpt3.ShowDialog();
        }

        private void Btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #endregion

    }
}
