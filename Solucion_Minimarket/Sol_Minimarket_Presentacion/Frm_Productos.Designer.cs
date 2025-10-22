namespace Sol_Minimarket_Presentacion
{
    partial class Frm_Productos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Productos));
            this.Tbc_Principal = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Dgv_Principal = new System.Windows.Forms.DataGridView();
            this.Btn_Buscar = new System.Windows.Forms.Button();
            this.Txt_Buscar = new System.Windows.Forms.TextBox();
            this.Lbl_Buscar = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.Btn_Retornar = new System.Windows.Forms.Button();
            this.Btn_Guardar = new System.Windows.Forms.Button();
            this.Btn_Cancelar = new System.Windows.Forms.Button();
            this.Txt_descripcion_pr = new System.Windows.Forms.TextBox();
            this.Lbl_Productos = new System.Windows.Forms.Label();
            this.Btn_Nuevo = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.Btn_Actualizar = new System.Windows.Forms.Button();
            this.Btn_Eliminar = new System.Windows.Forms.Button();
            this.Btn_Reporte = new System.Windows.Forms.Button();
            this.Btn_Salir = new System.Windows.Forms.Button();
            this.Txt_descripcion_ma = new System.Windows.Forms.TextBox();
            this.Lbl_Marca2 = new System.Windows.Forms.Label();
            this.Btn_lupa1 = new System.Windows.Forms.Button();
            this.Btn_lupa2 = new System.Windows.Forms.Button();
            this.Txt_descripcion_um = new System.Windows.Forms.TextBox();
            this.Lbl_Medida2 = new System.Windows.Forms.Label();
            this.Btn_lupa3 = new System.Windows.Forms.Button();
            this.Txt_Categoria_ca = new System.Windows.Forms.TextBox();
            this.Lbl_categoria2 = new System.Windows.Forms.Label();
            this.Txt_stock_min = new System.Windows.Forms.TextBox();
            this.Lbl_stockMin = new System.Windows.Forms.Label();
            this.Lbl_stockMax = new System.Windows.Forms.Label();
            this.Txt_stock_max = new System.Windows.Forms.TextBox();
            this.Tbc_Principal.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_Principal)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Tbc_Principal
            // 
            this.Tbc_Principal.Controls.Add(this.tabPage1);
            this.Tbc_Principal.Controls.Add(this.tabPage2);
            this.Tbc_Principal.Location = new System.Drawing.Point(13, 13);
            this.Tbc_Principal.Name = "Tbc_Principal";
            this.Tbc_Principal.SelectedIndex = 0;
            this.Tbc_Principal.Size = new System.Drawing.Size(1057, 412);
            this.Tbc_Principal.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.Dgv_Principal);
            this.tabPage1.Controls.Add(this.Btn_Buscar);
            this.tabPage1.Controls.Add(this.Txt_Buscar);
            this.tabPage1.Controls.Add(this.Lbl_Buscar);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1049, 383);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Listado";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // Dgv_Principal
            // 
            this.Dgv_Principal.AllowUserToAddRows = false;
            this.Dgv_Principal.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Menu;
            this.Dgv_Principal.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.Dgv_Principal.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.Dgv_Principal.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.LightSkyBlue;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Dgv_Principal.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.Dgv_Principal.ColumnHeadersHeight = 35;
            this.Dgv_Principal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.Dgv_Principal.EnableHeadersVisualStyles = false;
            this.Dgv_Principal.Location = new System.Drawing.Point(18, 54);
            this.Dgv_Principal.Name = "Dgv_Principal";
            this.Dgv_Principal.ReadOnly = true;
            this.Dgv_Principal.RowHeadersWidth = 51;
            this.Dgv_Principal.RowTemplate.Height = 24;
            this.Dgv_Principal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Dgv_Principal.Size = new System.Drawing.Size(1014, 302);
            this.Dgv_Principal.TabIndex = 11;
            this.Dgv_Principal.DoubleClick += new System.EventHandler(this.Dgv_Principal_DoubleClick);
            // 
            // Btn_Buscar
            // 
            this.Btn_Buscar.BackColor = System.Drawing.Color.RoyalBlue;
            this.Btn_Buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Buscar.ForeColor = System.Drawing.Color.White;
            this.Btn_Buscar.Location = new System.Drawing.Point(390, 22);
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.Size = new System.Drawing.Size(75, 26);
            this.Btn_Buscar.TabIndex = 10;
            this.Btn_Buscar.Text = "Buscar";
            this.Btn_Buscar.UseVisualStyleBackColor = false;
            this.Btn_Buscar.Click += new System.EventHandler(this.Btn_Buscar_Click);
            // 
            // Txt_Buscar
            // 
            this.Txt_Buscar.Location = new System.Drawing.Point(87, 23);
            this.Txt_Buscar.Name = "Txt_Buscar";
            this.Txt_Buscar.Size = new System.Drawing.Size(297, 22);
            this.Txt_Buscar.TabIndex = 9;
            // 
            // Lbl_Buscar
            // 
            this.Lbl_Buscar.AutoSize = true;
            this.Lbl_Buscar.Location = new System.Drawing.Point(15, 30);
            this.Lbl_Buscar.Name = "Lbl_Buscar";
            this.Lbl_Buscar.Size = new System.Drawing.Size(49, 16);
            this.Lbl_Buscar.TabIndex = 8;
            this.Lbl_Buscar.Text = "Buscar";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.Txt_stock_max);
            this.tabPage2.Controls.Add(this.Lbl_stockMax);
            this.tabPage2.Controls.Add(this.Txt_stock_min);
            this.tabPage2.Controls.Add(this.Lbl_stockMin);
            this.tabPage2.Controls.Add(this.Btn_lupa3);
            this.tabPage2.Controls.Add(this.Txt_Categoria_ca);
            this.tabPage2.Controls.Add(this.Lbl_categoria2);
            this.tabPage2.Controls.Add(this.Btn_lupa2);
            this.tabPage2.Controls.Add(this.Txt_descripcion_um);
            this.tabPage2.Controls.Add(this.Lbl_Medida2);
            this.tabPage2.Controls.Add(this.Btn_lupa1);
            this.tabPage2.Controls.Add(this.Txt_descripcion_ma);
            this.tabPage2.Controls.Add(this.Lbl_Marca2);
            this.tabPage2.Controls.Add(this.Btn_Retornar);
            this.tabPage2.Controls.Add(this.Btn_Guardar);
            this.tabPage2.Controls.Add(this.Btn_Cancelar);
            this.tabPage2.Controls.Add(this.Txt_descripcion_pr);
            this.tabPage2.Controls.Add(this.Lbl_Productos);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1049, 383);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Mantenimiento";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // Btn_Retornar
            // 
            this.Btn_Retornar.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.Btn_Retornar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Retornar.ForeColor = System.Drawing.Color.White;
            this.Btn_Retornar.Location = new System.Drawing.Point(286, 320);
            this.Btn_Retornar.Name = "Btn_Retornar";
            this.Btn_Retornar.Size = new System.Drawing.Size(75, 26);
            this.Btn_Retornar.TabIndex = 4;
            this.Btn_Retornar.Text = "Retornar";
            this.Btn_Retornar.UseVisualStyleBackColor = false;
            this.Btn_Retornar.Visible = false;
            this.Btn_Retornar.Click += new System.EventHandler(this.Btn_Retornar_Click);
            // 
            // Btn_Guardar
            // 
            this.Btn_Guardar.BackColor = System.Drawing.Color.SteelBlue;
            this.Btn_Guardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Guardar.ForeColor = System.Drawing.Color.White;
            this.Btn_Guardar.Location = new System.Drawing.Point(199, 320);
            this.Btn_Guardar.Name = "Btn_Guardar";
            this.Btn_Guardar.Size = new System.Drawing.Size(75, 26);
            this.Btn_Guardar.TabIndex = 3;
            this.Btn_Guardar.Text = "Guardar";
            this.Btn_Guardar.UseVisualStyleBackColor = false;
            this.Btn_Guardar.Visible = false;
            this.Btn_Guardar.Click += new System.EventHandler(this.Btn_Guardar_Click);
            // 
            // Btn_Cancelar
            // 
            this.Btn_Cancelar.BackColor = System.Drawing.Color.LightCoral;
            this.Btn_Cancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Cancelar.ForeColor = System.Drawing.Color.White;
            this.Btn_Cancelar.Location = new System.Drawing.Point(118, 320);
            this.Btn_Cancelar.Name = "Btn_Cancelar";
            this.Btn_Cancelar.Size = new System.Drawing.Size(75, 26);
            this.Btn_Cancelar.TabIndex = 2;
            this.Btn_Cancelar.Text = "Cancelar";
            this.Btn_Cancelar.UseVisualStyleBackColor = false;
            this.Btn_Cancelar.Visible = false;
            this.Btn_Cancelar.Click += new System.EventHandler(this.Btn_Cancelar_Click);
            // 
            // Txt_descripcion_pr
            // 
            this.Txt_descripcion_pr.Location = new System.Drawing.Point(96, 28);
            this.Txt_descripcion_pr.Name = "Txt_descripcion_pr";
            this.Txt_descripcion_pr.ReadOnly = true;
            this.Txt_descripcion_pr.Size = new System.Drawing.Size(432, 22);
            this.Txt_descripcion_pr.TabIndex = 1;
            // 
            // Lbl_Productos
            // 
            this.Lbl_Productos.AutoSize = true;
            this.Lbl_Productos.Location = new System.Drawing.Point(10, 31);
            this.Lbl_Productos.Name = "Lbl_Productos";
            this.Lbl_Productos.Size = new System.Drawing.Size(80, 16);
            this.Lbl_Productos.TabIndex = 0;
            this.Lbl_Productos.Text = "Producto: (*)";
            // 
            // Btn_Nuevo
            // 
            this.Btn_Nuevo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(114)))), ((int)(((byte)(175)))));
            this.Btn_Nuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Nuevo.ImageKey = "Nuevo.png";
            this.Btn_Nuevo.ImageList = this.imageList1;
            this.Btn_Nuevo.Location = new System.Drawing.Point(17, 431);
            this.Btn_Nuevo.Name = "Btn_Nuevo";
            this.Btn_Nuevo.Size = new System.Drawing.Size(99, 66);
            this.Btn_Nuevo.TabIndex = 1;
            this.Btn_Nuevo.Text = "Nuevo";
            this.Btn_Nuevo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Btn_Nuevo.UseVisualStyleBackColor = false;
            this.Btn_Nuevo.Click += new System.EventHandler(this.Btn_Nuevo_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Nuevo.png");
            this.imageList1.Images.SetKeyName(1, "Actualizar.png");
            this.imageList1.Images.SetKeyName(2, "Eliminar.png");
            this.imageList1.Images.SetKeyName(3, "Reporte.png");
            this.imageList1.Images.SetKeyName(4, "Salir.png");
            // 
            // Btn_Actualizar
            // 
            this.Btn_Actualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(114)))), ((int)(((byte)(175)))));
            this.Btn_Actualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Actualizar.ImageKey = "Actualizar.png";
            this.Btn_Actualizar.ImageList = this.imageList1;
            this.Btn_Actualizar.Location = new System.Drawing.Point(122, 431);
            this.Btn_Actualizar.Name = "Btn_Actualizar";
            this.Btn_Actualizar.Size = new System.Drawing.Size(99, 66);
            this.Btn_Actualizar.TabIndex = 2;
            this.Btn_Actualizar.Text = "Actualizar";
            this.Btn_Actualizar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Btn_Actualizar.UseVisualStyleBackColor = false;
            this.Btn_Actualizar.Click += new System.EventHandler(this.Btn_Actualizar_Click);
            // 
            // Btn_Eliminar
            // 
            this.Btn_Eliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(114)))), ((int)(((byte)(175)))));
            this.Btn_Eliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Eliminar.ImageKey = "Eliminar.png";
            this.Btn_Eliminar.ImageList = this.imageList1;
            this.Btn_Eliminar.Location = new System.Drawing.Point(227, 431);
            this.Btn_Eliminar.Name = "Btn_Eliminar";
            this.Btn_Eliminar.Size = new System.Drawing.Size(99, 66);
            this.Btn_Eliminar.TabIndex = 3;
            this.Btn_Eliminar.Text = "Eliminar";
            this.Btn_Eliminar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Btn_Eliminar.UseVisualStyleBackColor = false;
            this.Btn_Eliminar.Click += new System.EventHandler(this.Btn_Eliminar_Click);
            // 
            // Btn_Reporte
            // 
            this.Btn_Reporte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(114)))), ((int)(((byte)(175)))));
            this.Btn_Reporte.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Reporte.ImageKey = "Reporte.png";
            this.Btn_Reporte.ImageList = this.imageList1;
            this.Btn_Reporte.Location = new System.Drawing.Point(332, 431);
            this.Btn_Reporte.Name = "Btn_Reporte";
            this.Btn_Reporte.Size = new System.Drawing.Size(99, 66);
            this.Btn_Reporte.TabIndex = 4;
            this.Btn_Reporte.Text = "Reporte";
            this.Btn_Reporte.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Btn_Reporte.UseVisualStyleBackColor = false;
            this.Btn_Reporte.Click += new System.EventHandler(this.Btn_Reporte_Click);
            // 
            // Btn_Salir
            // 
            this.Btn_Salir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(114)))), ((int)(((byte)(175)))));
            this.Btn_Salir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Salir.ImageKey = "Salir.png";
            this.Btn_Salir.ImageList = this.imageList1;
            this.Btn_Salir.Location = new System.Drawing.Point(446, 431);
            this.Btn_Salir.Name = "Btn_Salir";
            this.Btn_Salir.Size = new System.Drawing.Size(99, 66);
            this.Btn_Salir.TabIndex = 5;
            this.Btn_Salir.Text = "Salir";
            this.Btn_Salir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Btn_Salir.UseVisualStyleBackColor = false;
            this.Btn_Salir.Click += new System.EventHandler(this.Btn_Salir_Click);
            // 
            // Txt_descripcion_ma
            // 
            this.Txt_descripcion_ma.Location = new System.Drawing.Point(96, 77);
            this.Txt_descripcion_ma.Name = "Txt_descripcion_ma";
            this.Txt_descripcion_ma.ReadOnly = true;
            this.Txt_descripcion_ma.Size = new System.Drawing.Size(226, 22);
            this.Txt_descripcion_ma.TabIndex = 6;
            // 
            // Lbl_Marca2
            // 
            this.Lbl_Marca2.AutoSize = true;
            this.Lbl_Marca2.Location = new System.Drawing.Point(10, 80);
            this.Lbl_Marca2.Name = "Lbl_Marca2";
            this.Lbl_Marca2.Size = new System.Drawing.Size(64, 16);
            this.Lbl_Marca2.TabIndex = 5;
            this.Lbl_Marca2.Text = "Marca: (*)";
            // 
            // Btn_lupa1
            // 
            this.Btn_lupa1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_lupa1.Location = new System.Drawing.Point(328, 77);
            this.Btn_lupa1.Name = "Btn_lupa1";
            this.Btn_lupa1.Size = new System.Drawing.Size(33, 24);
            this.Btn_lupa1.TabIndex = 7;
            this.Btn_lupa1.Text = ":::";
            this.Btn_lupa1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Btn_lupa1.UseVisualStyleBackColor = true;
            // 
            // Btn_lupa2
            // 
            this.Btn_lupa2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_lupa2.Location = new System.Drawing.Point(328, 122);
            this.Btn_lupa2.Name = "Btn_lupa2";
            this.Btn_lupa2.Size = new System.Drawing.Size(33, 24);
            this.Btn_lupa2.TabIndex = 10;
            this.Btn_lupa2.Text = ":::";
            this.Btn_lupa2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Btn_lupa2.UseVisualStyleBackColor = true;
            // 
            // Txt_descripcion_um
            // 
            this.Txt_descripcion_um.Location = new System.Drawing.Point(96, 122);
            this.Txt_descripcion_um.Name = "Txt_descripcion_um";
            this.Txt_descripcion_um.ReadOnly = true;
            this.Txt_descripcion_um.Size = new System.Drawing.Size(226, 22);
            this.Txt_descripcion_um.TabIndex = 9;
            // 
            // Lbl_Medida2
            // 
            this.Lbl_Medida2.AutoSize = true;
            this.Lbl_Medida2.Location = new System.Drawing.Point(10, 125);
            this.Lbl_Medida2.Name = "Lbl_Medida2";
            this.Lbl_Medida2.Size = new System.Drawing.Size(72, 16);
            this.Lbl_Medida2.TabIndex = 8;
            this.Lbl_Medida2.Text = "Medida: (*)";
            // 
            // Btn_lupa3
            // 
            this.Btn_lupa3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_lupa3.Location = new System.Drawing.Point(328, 167);
            this.Btn_lupa3.Name = "Btn_lupa3";
            this.Btn_lupa3.Size = new System.Drawing.Size(33, 24);
            this.Btn_lupa3.TabIndex = 13;
            this.Btn_lupa3.Text = ":::";
            this.Btn_lupa3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Btn_lupa3.UseVisualStyleBackColor = true;
            // 
            // Txt_Categoria_ca
            // 
            this.Txt_Categoria_ca.Location = new System.Drawing.Point(96, 167);
            this.Txt_Categoria_ca.Name = "Txt_Categoria_ca";
            this.Txt_Categoria_ca.ReadOnly = true;
            this.Txt_Categoria_ca.Size = new System.Drawing.Size(226, 22);
            this.Txt_Categoria_ca.TabIndex = 12;
            // 
            // Lbl_categoria2
            // 
            this.Lbl_categoria2.AutoSize = true;
            this.Lbl_categoria2.Location = new System.Drawing.Point(10, 170);
            this.Lbl_categoria2.Name = "Lbl_categoria2";
            this.Lbl_categoria2.Size = new System.Drawing.Size(85, 16);
            this.Lbl_categoria2.TabIndex = 11;
            this.Lbl_categoria2.Text = "Categoria: (*)";
            // 
            // Txt_stock_min
            // 
            this.Txt_stock_min.Location = new System.Drawing.Point(96, 249);
            this.Txt_stock_min.Name = "Txt_stock_min";
            this.Txt_stock_min.ReadOnly = true;
            this.Txt_stock_min.Size = new System.Drawing.Size(103, 22);
            this.Txt_stock_min.TabIndex = 15;
            // 
            // Lbl_stockMin
            // 
            this.Lbl_stockMin.AutoSize = true;
            this.Lbl_stockMin.Location = new System.Drawing.Point(93, 230);
            this.Lbl_stockMin.Name = "Lbl_stockMin";
            this.Lbl_stockMin.Size = new System.Drawing.Size(106, 16);
            this.Lbl_stockMin.TabIndex = 14;
            this.Lbl_stockMin.Text = "Stock Minimo: (*)";
            // 
            // Lbl_stockMax
            // 
            this.Lbl_stockMax.AutoSize = true;
            this.Lbl_stockMax.Location = new System.Drawing.Point(216, 230);
            this.Lbl_stockMax.Name = "Lbl_stockMax";
            this.Lbl_stockMax.Size = new System.Drawing.Size(110, 16);
            this.Lbl_stockMax.TabIndex = 16;
            this.Lbl_stockMax.Text = "Stock Maximo: (*)";
            // 
            // Txt_stock_max
            // 
            this.Txt_stock_max.Location = new System.Drawing.Point(219, 249);
            this.Txt_stock_max.Name = "Txt_stock_max";
            this.Txt_stock_max.ReadOnly = true;
            this.Txt_stock_max.Size = new System.Drawing.Size(103, 22);
            this.Txt_stock_max.TabIndex = 17;
            // 
            // Frm_Productos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(226)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1082, 520);
            this.Controls.Add(this.Btn_Salir);
            this.Controls.Add(this.Btn_Reporte);
            this.Controls.Add(this.Btn_Eliminar);
            this.Controls.Add(this.Btn_Actualizar);
            this.Controls.Add(this.Btn_Nuevo);
            this.Controls.Add(this.Tbc_Principal);
            this.Name = "Frm_Productos";
            this.Text = "Productos";
            this.Load += new System.EventHandler(this.Frm_Productos_Load);
            this.Tbc_Principal.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Dgv_Principal)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Tbc_Principal;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView Dgv_Principal;
        private System.Windows.Forms.Button Btn_Buscar;
        private System.Windows.Forms.TextBox Txt_Buscar;
        private System.Windows.Forms.Label Lbl_Buscar;
        private System.Windows.Forms.Button Btn_Nuevo;
        private System.Windows.Forms.Button Btn_Actualizar;
        private System.Windows.Forms.Button Btn_Eliminar;
        private System.Windows.Forms.Button Btn_Reporte;
        private System.Windows.Forms.Button Btn_Salir;
        private System.Windows.Forms.Button Btn_Guardar;
        private System.Windows.Forms.Button Btn_Cancelar;
        private System.Windows.Forms.TextBox Txt_descripcion_pr;
        private System.Windows.Forms.Label Lbl_Productos;
        private System.Windows.Forms.Button Btn_Retornar;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TextBox Txt_descripcion_ma;
        private System.Windows.Forms.Label Lbl_Marca2;
        private System.Windows.Forms.Button Btn_lupa1;
        private System.Windows.Forms.Button Btn_lupa2;
        private System.Windows.Forms.TextBox Txt_descripcion_um;
        private System.Windows.Forms.Label Lbl_Medida2;
        private System.Windows.Forms.Button Btn_lupa3;
        private System.Windows.Forms.TextBox Txt_Categoria_ca;
        private System.Windows.Forms.Label Lbl_categoria2;
        private System.Windows.Forms.TextBox Txt_stock_min;
        private System.Windows.Forms.Label Lbl_stockMin;
        private System.Windows.Forms.Label Lbl_stockMax;
        private System.Windows.Forms.TextBox Txt_stock_max;
    }
}