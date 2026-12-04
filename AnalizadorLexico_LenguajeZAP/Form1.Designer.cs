namespace AnalizadorLexico_LenguajeZAP
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.panelBrand = new System.Windows.Forms.Panel();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandIcon = new System.Windows.Forms.Label();
            this.panelTopActions = new System.Windows.Forms.FlowLayoutPanel();
            this.badgeDbStatus = new AnalizadorLexico_LenguajeZAP.StatusBadge();
            this.btnCargarPrograma = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.btnEditarPrograma = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.btnGuardarArchivo = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.btnAnalizarCodigo = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.panelBottomBar = new System.Windows.Forms.Panel();
            this.lblStatusRight = new System.Windows.Forms.Label();
            this.lblStatusLeft = new System.Windows.Forms.Label();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelSidebarContent = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblVersionBadge = new System.Windows.Forms.Label();
            this.panelDivider1 = new System.Windows.Forms.Panel();
            this.lblTeamTitle = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelDivider2 = new System.Windows.Forms.Panel();
            this.lblPipelineTitle = new System.Windows.Forms.Label();
            this.lblPipelineContent = new System.Windows.Forms.Label();
            this.panelDivider3 = new System.Windows.Forms.Panel();
            this.lblSchoolTitle = new System.Windows.Forms.Label();
            this.lblSchoolContent = new System.Windows.Forms.Label();
            this.panelMainArea = new System.Windows.Forms.Panel();
            this.tabCompilador = new AnalizadorLexico_LenguajeZAP.ModernTabControl();
            this.tabCodigo = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rTxtCodigoFuente = new System.Windows.Forms.RichTextBox();
            this.panelDividerEditor = new System.Windows.Forms.Panel();
            this.rTxtNumeros = new System.Windows.Forms.RichTextBox();
            this.panelCodigoHeader = new System.Windows.Forms.Panel();
            this.lblCodigoHeaderTip = new System.Windows.Forms.Label();
            this.lblCodigoHeaderTitle = new System.Windows.Forms.Label();
            this.tabToken = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rTxtTokens = new System.Windows.Forms.RichTextBox();
            this.panelDividerTokens = new System.Windows.Forms.Panel();
            this.rTxtNumerosTokens = new System.Windows.Forms.RichTextBox();
            this.panelTokenHeader = new System.Windows.Forms.Panel();
            this.lblTokenHeaderTitle = new System.Windows.Forms.Label();
            this.btnGuardarArchivoTokens = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.tabError = new System.Windows.Forms.TabPage();
            this.panelErrorCard = new System.Windows.Forms.Panel();
            this.rTxtErrores = new System.Windows.Forms.RichTextBox();
            this.panelErrorHeader = new System.Windows.Forms.Panel();
            this.lblErrorHeaderTitle = new System.Windows.Forms.Label();
            this.tabTablaSimbolos = new System.Windows.Forms.TabPage();
            this.panelSimbolosCard = new System.Windows.Forms.Panel();
            this.dtgTablaSimbolos = new System.Windows.Forms.DataGridView();
            this.panelSimbolosHeader = new System.Windows.Forms.Panel();
            this.lblSimbolosHeaderTitle = new System.Windows.Forms.Label();
            this.tabCodigoIntermedio = new System.Windows.Forms.TabPage();
            this.panelIntermedioCard = new System.Windows.Forms.Panel();
            this.rtCodigoIntermedio = new System.Windows.Forms.RichTextBox();
            this.panelIntermedioHeader = new System.Windows.Forms.Panel();
            this.lblIntermedioHeaderTitle = new System.Windows.Forms.Label();
            this.tabTriplosCuadruplos = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtgCuadruplos = new System.Windows.Forms.DataGridView();
            this.dtgTriplos = new System.Windows.Forms.DataGridView();
            this.tabNotacionesCodigoTAC = new System.Windows.Forms.TabPage();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.rtCodigoTAC = new System.Windows.Forms.RichTextBox();
            this.rtNotacionPostfija = new System.Windows.Forms.RichTextBox();
            this.rtNotacionInfija = new System.Windows.Forms.RichTextBox();
            this.rtNotacionPrefija = new System.Windows.Forms.RichTextBox();
            this.tabOptimizacion = new System.Windows.Forms.TabPage();
            this.tabTecnicasOptimizacion = new AnalizadorLexico_LenguajeZAP.ModernTabControl();
            this.tabCostos = new System.Windows.Forms.TabPage();
            this.dtgCostosOptimizacion = new System.Windows.Forms.DataGridView();
            this.tabOptLocal = new System.Windows.Forms.TabPage();
            this.rtBitLocal = new System.Windows.Forms.RichTextBox();
            this.rtOptLocal = new System.Windows.Forms.RichTextBox();
            this.tabOptCiclos = new System.Windows.Forms.TabPage();
            this.rtBitCiclos = new System.Windows.Forms.RichTextBox();
            this.rtOptCiclos = new System.Windows.Forms.RichTextBox();
            this.tabOptGlobal = new System.Windows.Forms.TabPage();
            this.rtBitGlobal = new System.Windows.Forms.RichTextBox();
            this.rtOptGlobal = new System.Windows.Forms.RichTextBox();
            this.tabOptMirilla = new System.Windows.Forms.TabPage();
            this.rtBitMirilla = new System.Windows.Forms.RichTextBox();
            this.rtOptMirilla = new System.Windows.Forms.RichTextBox();
            this.tabCodigoFinal = new System.Windows.Forms.TabPage();
            this.rtCodigoEnsamblador = new System.Windows.Forms.RichTextBox();
            this.rtPilaLlamadas = new System.Windows.Forms.RichTextBox();
            this.dtgRegistroVariables = new System.Windows.Forms.DataGridView();
            this.btnAbrirConsola = new AnalizadorLexico_LenguajeZAP.ModernButton();
            this.panelTopBar.SuspendLayout();
            this.panelBrand.SuspendLayout();
            this.panelTopActions.SuspendLayout();
            this.panelBottomBar.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelSidebarContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelMainArea.SuspendLayout();
            this.tabCompilador.SuspendLayout();
            this.tabCodigo.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panelCodigoHeader.SuspendLayout();
            this.tabToken.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelTokenHeader.SuspendLayout();
            this.tabError.SuspendLayout();
            this.panelErrorCard.SuspendLayout();
            this.panelErrorHeader.SuspendLayout();
            this.tabTablaSimbolos.SuspendLayout();
            this.panelSimbolosCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTablaSimbolos)).BeginInit();
            this.panelSimbolosHeader.SuspendLayout();
            this.tabCodigoIntermedio.SuspendLayout();
            this.panelIntermedioCard.SuspendLayout();
            this.panelIntermedioHeader.SuspendLayout();
            this.tabTriplosCuadruplos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCuadruplos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTriplos)).BeginInit();
            this.tabNotacionesCodigoTAC.SuspendLayout();
            this.tabOptimizacion.SuspendLayout();
            this.tabTecnicasOptimizacion.SuspendLayout();
            this.tabCostos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCostosOptimizacion)).BeginInit();
            this.tabOptLocal.SuspendLayout();
            this.tabOptCiclos.SuspendLayout();
            this.tabOptGlobal.SuspendLayout();
            this.tabOptMirilla.SuspendLayout();
            this.tabCodigoFinal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgRegistroVariables)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.panelTopBar.Controls.Add(this.panelBrand);
            this.panelTopBar.Controls.Add(this.panelTopActions);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(0, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelTopBar.Size = new System.Drawing.Size(1350, 68);
            this.panelTopBar.TabIndex = 0;
            this.panelTopBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopBar_Paint);
            // 
            // panelBrand
            // 
            this.panelBrand.Controls.Add(this.lblBrandSubtitle);
            this.panelBrand.Controls.Add(this.lblBrandTitle);
            this.panelBrand.Controls.Add(this.lblBrandIcon);
            this.panelBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelBrand.Location = new System.Drawing.Point(16, 12);
            this.panelBrand.Name = "panelBrand";
            this.panelBrand.Size = new System.Drawing.Size(340, 44);
            this.panelBrand.TabIndex = 0;
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblBrandSubtitle.Location = new System.Drawing.Point(42, 25);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(204, 13);
            this.lblBrandSubtitle.TabIndex = 2;
            this.lblBrandSubtitle.Text = "Studio IDE • Compilador Director\'s Cut";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(40, 0);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(149, 25);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Text = "LENGUAJE ZAP";
            // 
            // lblBrandIcon
            // 
            this.lblBrandIcon.AutoSize = true;
            this.lblBrandIcon.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(204)))), ((int)(((byte)(21)))));
            this.lblBrandIcon.Location = new System.Drawing.Point(0, 4);
            this.lblBrandIcon.Name = "lblBrandIcon";
            this.lblBrandIcon.Size = new System.Drawing.Size(47, 32);
            this.lblBrandIcon.TabIndex = 0;
            this.lblBrandIcon.Text = "⚡";
            // 
            // panelTopActions
            // 
            this.panelTopActions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTopActions.Controls.Add(this.badgeDbStatus);
            this.panelTopActions.Controls.Add(this.btnCargarPrograma);
            this.panelTopActions.Controls.Add(this.btnEditarPrograma);
            this.panelTopActions.Controls.Add(this.btnGuardarArchivo);
            this.panelTopActions.Controls.Add(this.btnAnalizarCodigo);
            this.panelTopActions.Location = new System.Drawing.Point(450, 12);
            this.panelTopActions.Name = "panelTopActions";
            this.panelTopActions.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panelTopActions.Size = new System.Drawing.Size(884, 44);
            this.panelTopActions.TabIndex = 1;
            // 
            // badgeDbStatus
            // 
            this.badgeDbStatus.BadgeBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.badgeDbStatus.BadgeTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.badgeDbStatus.DotColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.badgeDbStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.badgeDbStatus.Location = new System.Drawing.Point(3, 8);
            this.badgeDbStatus.Margin = new System.Windows.Forms.Padding(3, 8, 12, 3);
            this.badgeDbStatus.Name = "badgeDbStatus";
            this.badgeDbStatus.Size = new System.Drawing.Size(125, 28);
            this.badgeDbStatus.TabIndex = 4;
            this.badgeDbStatus.Text = "BD Conectada";
            this.badgeDbStatus.Visible = false;
            // 
            // btnCargarPrograma
            // 
            this.btnCargarPrograma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCargarPrograma.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnCargarPrograma.BorderRadius = 6;
            this.btnCargarPrograma.BorderSize = 1;
            this.btnCargarPrograma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCargarPrograma.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCargarPrograma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarPrograma.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCargarPrograma.ForeColor = System.Drawing.Color.White;
            this.btnCargarPrograma.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCargarPrograma.Location = new System.Drawing.Point(143, 2);
            this.btnCargarPrograma.Margin = new System.Windows.Forms.Padding(3, 2, 6, 2);
            this.btnCargarPrograma.Name = "btnCargarPrograma";
            this.btnCargarPrograma.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCargarPrograma.Size = new System.Drawing.Size(135, 40);
            this.btnCargarPrograma.TabIndex = 0;
            this.btnCargarPrograma.Text = "Abrir (.zap)";
            this.btnCargarPrograma.UseVisualStyleBackColor = true;
            this.btnCargarPrograma.Click += new System.EventHandler(this.btnCargarPrograma_Click);
            // 
            // btnEditarPrograma
            // 
            this.btnEditarPrograma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnEditarPrograma.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnEditarPrograma.BorderRadius = 6;
            this.btnEditarPrograma.BorderSize = 1;
            this.btnEditarPrograma.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditarPrograma.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnEditarPrograma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarPrograma.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnEditarPrograma.ForeColor = System.Drawing.Color.White;
            this.btnEditarPrograma.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnEditarPrograma.Location = new System.Drawing.Point(287, 2);
            this.btnEditarPrograma.Margin = new System.Windows.Forms.Padding(3, 2, 6, 2);
            this.btnEditarPrograma.Name = "btnEditarPrograma";
            this.btnEditarPrograma.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnEditarPrograma.Size = new System.Drawing.Size(125, 40);
            this.btnEditarPrograma.TabIndex = 1;
            this.btnEditarPrograma.Text = "Editar Código";
            this.btnEditarPrograma.UseVisualStyleBackColor = true;
            this.btnEditarPrograma.Click += new System.EventHandler(this.btnEditarPrograma_Click);
            // 
            // btnGuardarArchivo
            // 
            this.btnGuardarArchivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGuardarArchivo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardarArchivo.BorderRadius = 6;
            this.btnGuardarArchivo.BorderSize = 1;
            this.btnGuardarArchivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarArchivo.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGuardarArchivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarArchivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnGuardarArchivo.ForeColor = System.Drawing.Color.White;
            this.btnGuardarArchivo.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardarArchivo.Location = new System.Drawing.Point(421, 2);
            this.btnGuardarArchivo.Margin = new System.Windows.Forms.Padding(3, 2, 8, 2);
            this.btnGuardarArchivo.Name = "btnGuardarArchivo";
            this.btnGuardarArchivo.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnGuardarArchivo.Size = new System.Drawing.Size(140, 40);
            this.btnGuardarArchivo.TabIndex = 2;
            this.btnGuardarArchivo.Text = "Guardar (.zap)";
            this.btnGuardarArchivo.UseVisualStyleBackColor = true;
            this.btnGuardarArchivo.Click += new System.EventHandler(this.btnGuardarArchivo_Click);
            // 
            // btnAnalizarCodigo
            // 
            this.btnAnalizarCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAnalizarCodigo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.btnAnalizarCodigo.BorderRadius = 6;
            this.btnAnalizarCodigo.BorderSize = 1;
            this.btnAnalizarCodigo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalizarCodigo.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAnalizarCodigo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalizarCodigo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnalizarCodigo.ForeColor = System.Drawing.Color.White;
            this.btnAnalizarCodigo.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnAnalizarCodigo.Location = new System.Drawing.Point(572, 2);
            this.btnAnalizarCodigo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAnalizarCodigo.Name = "btnAnalizarCodigo";
            this.btnAnalizarCodigo.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAnalizarCodigo.Size = new System.Drawing.Size(195, 40);
            this.btnAnalizarCodigo.TabIndex = 3;
            this.btnAnalizarCodigo.Text = "▶  Compilar y Analizar";
            this.btnAnalizarCodigo.UseVisualStyleBackColor = true;
            this.btnAnalizarCodigo.Click += new System.EventHandler(this.btnAnalizarCodigo_Click);
            // 
            // panelBottomBar
            // 
            this.panelBottomBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(6)))), ((int)(((byte)(23)))));
            this.panelBottomBar.Controls.Add(this.lblStatusRight);
            this.panelBottomBar.Controls.Add(this.lblStatusLeft);
            this.panelBottomBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottomBar.Location = new System.Drawing.Point(0, 772);
            this.panelBottomBar.Name = "panelBottomBar";
            this.panelBottomBar.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelBottomBar.Size = new System.Drawing.Size(1350, 28);
            this.panelBottomBar.TabIndex = 1;
            this.panelBottomBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBottomBar_Paint);
            // 
            // lblStatusRight
            // 
            this.lblStatusRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblStatusRight.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblStatusRight.Location = new System.Drawing.Point(750, 0);
            this.lblStatusRight.Name = "lblStatusRight";
            this.lblStatusRight.Size = new System.Drawing.Size(584, 28);
            this.lblStatusRight.TabIndex = 1;
            this.lblStatusRight.Text = "Lenguaje ZAP  •  SQL Server: localhost (ZAP)  •  UTF-8  •  .NET Framework 4.7.2";
            this.lblStatusRight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatusLeft
            // 
            this.lblStatusLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblStatusLeft.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.lblStatusLeft.Location = new System.Drawing.Point(16, 0);
            this.lblStatusLeft.Name = "lblStatusLeft";
            this.lblStatusLeft.Size = new System.Drawing.Size(300, 28);
            this.lblStatusLeft.TabIndex = 0;
            this.lblStatusLeft.Text = "● Listo para compilar (F5)";
            this.lblStatusLeft.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatusLeft.Click += new System.EventHandler(this.lblStatusLeft_Click);
            // 
            // panelSidebar
            // 
            this.panelSidebar.AutoScroll = true;
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(17)))), ((int)(((byte)(32)))));
            this.panelSidebar.Controls.Add(this.panelSidebarContent);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSidebar.Location = new System.Drawing.Point(1050, 68);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(300, 704);
            this.panelSidebar.TabIndex = 2;
            this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
            // 
            // panelSidebarContent
            // 
            this.panelSidebarContent.Controls.Add(this.pictureBox1);
            this.panelSidebarContent.Controls.Add(this.label1);
            this.panelSidebarContent.Controls.Add(this.lblVersionBadge);
            this.panelSidebarContent.Controls.Add(this.panelDivider1);
            this.panelSidebarContent.Controls.Add(this.lblTeamTitle);
            this.panelSidebarContent.Controls.Add(this.label2);
            this.panelSidebarContent.Controls.Add(this.panelDivider2);
            this.panelSidebarContent.Controls.Add(this.lblPipelineTitle);
            this.panelSidebarContent.Controls.Add(this.lblPipelineContent);
            this.panelSidebarContent.Controls.Add(this.panelDivider3);
            this.panelSidebarContent.Controls.Add(this.lblSchoolTitle);
            this.panelSidebarContent.Controls.Add(this.lblSchoolContent);
            this.panelSidebarContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSidebarContent.Location = new System.Drawing.Point(0, 0);
            this.panelSidebarContent.Name = "panelSidebarContent";
            this.panelSidebarContent.Padding = new System.Windows.Forms.Padding(14);
            this.panelSidebarContent.Size = new System.Drawing.Size(300, 580);
            this.panelSidebarContent.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(90, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(120, 120);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(14, 132);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(272, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "LENGUAJE ZAP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVersionBadge
            // 
            this.lblVersionBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVersionBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblVersionBadge.Location = new System.Drawing.Point(14, 156);
            this.lblVersionBadge.Name = "lblVersionBadge";
            this.lblVersionBadge.Size = new System.Drawing.Size(272, 18);
            this.lblVersionBadge.TabIndex = 2;
            this.lblVersionBadge.Text = "● VERSIÓN 2.0 (DIRECTOR\'S CUT)";
            this.lblVersionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelDivider1
            // 
            this.panelDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelDivider1.Location = new System.Drawing.Point(16, 180);
            this.panelDivider1.Name = "panelDivider1";
            this.panelDivider1.Size = new System.Drawing.Size(268, 1);
            this.panelDivider1.TabIndex = 3;
            // 
            // lblTeamTitle
            // 
            this.lblTeamTitle.AutoSize = true;
            this.lblTeamTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTeamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.lblTeamTitle.Location = new System.Drawing.Point(16, 190);
            this.lblTeamTitle.Name = "lblTeamTitle";
            this.lblTeamTitle.Size = new System.Drawing.Size(150, 13);
            this.lblTeamTitle.TabIndex = 4;
            this.lblTeamTitle.Text = "▸ EQUIPO DE DESARROLLO";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.label2.Location = new System.Drawing.Point(16, 208);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(268, 110);
            this.label2.TabIndex = 5;
            this.label2.Text = "• Emmanuel Blanco Samaniego\r\n   Control: 23100139\r\n\r\n• Derek Alexander Camarena Z" +
    "equeida\r\n   Control: 23100141\r\n\r\n• Carlos Eduardo Contreras Hernández\r\n   Contro" +
    "l: 23100151";
            // 
            // panelDivider2
            // 
            this.panelDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelDivider2.Location = new System.Drawing.Point(16, 324);
            this.panelDivider2.Name = "panelDivider2";
            this.panelDivider2.Size = new System.Drawing.Size(268, 1);
            this.panelDivider2.TabIndex = 6;
            // 
            // lblPipelineTitle
            // 
            this.lblPipelineTitle.AutoSize = true;
            this.lblPipelineTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPipelineTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPipelineTitle.Location = new System.Drawing.Point(16, 334);
            this.lblPipelineTitle.Name = "lblPipelineTitle";
            this.lblPipelineTitle.Size = new System.Drawing.Size(161, 13);
            this.lblPipelineTitle.TabIndex = 7;
            this.lblPipelineTitle.Text = "⚡ ETAPAS DEL COMPILADOR";
            // 
            // lblPipelineContent
            // 
            this.lblPipelineContent.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPipelineContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPipelineContent.Location = new System.Drawing.Point(16, 352);
            this.lblPipelineContent.Name = "lblPipelineContent";
            this.lblPipelineContent.Size = new System.Drawing.Size(268, 73);
            this.lblPipelineContent.TabIndex = 8;
            this.lblPipelineContent.Text = "✔ 1. Análisis Léxico (Matriz SQL)\r\n✔ 2. Análisis Sintáctico (Pushdown)\r\n✔ 3. Anál" +
    "isis Semántico (Scope & Tipos)\r\n✔ 4. Código Intermedio (Máquina P)\r\n✔ 5. Optimiz" +
    "acion de Codigo\r\n";
            // 
            // panelDivider3
            // 
            this.panelDivider3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelDivider3.Location = new System.Drawing.Point(16, 428);
            this.panelDivider3.Name = "panelDivider3";
            this.panelDivider3.Size = new System.Drawing.Size(268, 1);
            this.panelDivider3.TabIndex = 9;
            // 
            // lblSchoolTitle
            // 
            this.lblSchoolTitle.AutoSize = true;
            this.lblSchoolTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSchoolTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSchoolTitle.Location = new System.Drawing.Point(16, 438);
            this.lblSchoolTitle.Name = "lblSchoolTitle";
            this.lblSchoolTitle.Size = new System.Drawing.Size(150, 13);
            this.lblSchoolTitle.TabIndex = 10;
            this.lblSchoolTitle.Text = "▸ INSTITUCIÓN EDUCATIVA";
            // 
            // lblSchoolContent
            // 
            this.lblSchoolContent.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSchoolContent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSchoolContent.Location = new System.Drawing.Point(16, 456);
            this.lblSchoolContent.Name = "lblSchoolContent";
            this.lblSchoolContent.Size = new System.Drawing.Size(268, 48);
            this.lblSchoolContent.TabIndex = 11;
            this.lblSchoolContent.Text = "Tecnológico Nacional de México\r\nInstituto Tecnológico de Nuevo Laredo\r\nIngeniería" +
    " en Sistemas Computacionales";
            // 
            // panelMainArea
            // 
            this.panelMainArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelMainArea.Controls.Add(this.tabCompilador);
            this.panelMainArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainArea.Location = new System.Drawing.Point(0, 68);
            this.panelMainArea.Name = "panelMainArea";
            this.panelMainArea.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.panelMainArea.Size = new System.Drawing.Size(1050, 704);
            this.panelMainArea.TabIndex = 3;
            // 
            // tabCompilador
            // 
            this.tabCompilador.Controls.Add(this.tabCodigo);
            this.tabCompilador.Controls.Add(this.tabToken);
            this.tabCompilador.Controls.Add(this.tabError);
            this.tabCompilador.Controls.Add(this.tabTablaSimbolos);
            this.tabCompilador.Controls.Add(this.tabCodigoIntermedio);
            this.tabCompilador.Controls.Add(this.tabTriplosCuadruplos);
            this.tabCompilador.Controls.Add(this.tabNotacionesCodigoTAC);
            this.tabCompilador.Controls.Add(this.tabOptimizacion);
            this.tabCompilador.Controls.Add(this.tabCodigoFinal);
            this.tabCompilador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCompilador.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabCompilador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.tabCompilador.ItemSize = new System.Drawing.Size(185, 42);
            this.tabCompilador.Location = new System.Drawing.Point(8, 4);
            this.tabCompilador.Name = "tabCompilador";
            this.tabCompilador.SelectedIndex = 0;
            this.tabCompilador.Size = new System.Drawing.Size(1034, 692);
            this.tabCompilador.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabCompilador.TabIndex = 0;
            this.tabCompilador.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabCodigo
            // 
            this.tabCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabCodigo.Controls.Add(this.panel1);
            this.tabCodigo.Controls.Add(this.panelCodigoHeader);
            this.tabCodigo.Location = new System.Drawing.Point(4, 46);
            this.tabCodigo.Name = "tabCodigo";
            this.tabCodigo.Padding = new System.Windows.Forms.Padding(6);
            this.tabCodigo.Size = new System.Drawing.Size(1026, 642);
            this.tabCodigo.TabIndex = 0;
            this.tabCodigo.Text = "Código Fuente";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.rTxtCodigoFuente);
            this.panel1.Controls.Add(this.panelDividerEditor);
            this.panel1.Controls.Add(this.rTxtNumeros);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(6, 40);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1014, 596);
            this.panel1.TabIndex = 1;
            // 
            // rTxtCodigoFuente
            // 
            this.rTxtCodigoFuente.AcceptsTab = true;
            this.rTxtCodigoFuente.BackColor = System.Drawing.Color.White;
            this.rTxtCodigoFuente.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtCodigoFuente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rTxtCodigoFuente.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtCodigoFuente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rTxtCodigoFuente.Location = new System.Drawing.Point(53, 0);
            this.rTxtCodigoFuente.Name = "rTxtCodigoFuente";
            this.rTxtCodigoFuente.Size = new System.Drawing.Size(961, 596);
            this.rTxtCodigoFuente.TabIndex = 2;
            this.rTxtCodigoFuente.Text = "";
            this.rTxtCodigoFuente.TextChanged += new System.EventHandler(this.rTxtCodigoFuente_TextChanged);
            // 
            // panelDividerEditor
            // 
            this.panelDividerEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelDividerEditor.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDividerEditor.Location = new System.Drawing.Point(52, 0);
            this.panelDividerEditor.Name = "panelDividerEditor";
            this.panelDividerEditor.Size = new System.Drawing.Size(1, 596);
            this.panelDividerEditor.TabIndex = 1;
            // 
            // rTxtNumeros
            // 
            this.rTxtNumeros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.rTxtNumeros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtNumeros.Dock = System.Windows.Forms.DockStyle.Left;
            this.rTxtNumeros.Enabled = false;
            this.rTxtNumeros.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rTxtNumeros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.rTxtNumeros.Location = new System.Drawing.Point(0, 0);
            this.rTxtNumeros.Name = "rTxtNumeros";
            this.rTxtNumeros.ReadOnly = true;
            this.rTxtNumeros.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.rTxtNumeros.Size = new System.Drawing.Size(52, 596);
            this.rTxtNumeros.TabIndex = 0;
            this.rTxtNumeros.Text = "";
            // 
            // panelCodigoHeader
            // 
            this.panelCodigoHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelCodigoHeader.Controls.Add(this.lblCodigoHeaderTip);
            this.panelCodigoHeader.Controls.Add(this.lblCodigoHeaderTitle);
            this.panelCodigoHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCodigoHeader.Location = new System.Drawing.Point(6, 6);
            this.panelCodigoHeader.Name = "panelCodigoHeader";
            this.panelCodigoHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelCodigoHeader.Size = new System.Drawing.Size(1014, 34);
            this.panelCodigoHeader.TabIndex = 0;
            // 
            // lblCodigoHeaderTip
            // 
            this.lblCodigoHeaderTip.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblCodigoHeaderTip.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCodigoHeaderTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblCodigoHeaderTip.Location = new System.Drawing.Point(552, 0);
            this.lblCodigoHeaderTip.Name = "lblCodigoHeaderTip";
            this.lblCodigoHeaderTip.Size = new System.Drawing.Size(450, 34);
            this.lblCodigoHeaderTip.TabIndex = 1;
            this.lblCodigoHeaderTip.Text = "✦ Ctrl+V: pegar texto plano  |  F5: Compilar y Analizar";
            this.lblCodigoHeaderTip.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCodigoHeaderTitle
            // 
            this.lblCodigoHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCodigoHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblCodigoHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblCodigoHeaderTitle.Location = new System.Drawing.Point(12, 0);
            this.lblCodigoHeaderTitle.Name = "lblCodigoHeaderTitle";
            this.lblCodigoHeaderTitle.Size = new System.Drawing.Size(250, 34);
            this.lblCodigoHeaderTitle.TabIndex = 0;
            this.lblCodigoHeaderTitle.Text = "▸  Editor de Código Fuente ZAP";
            this.lblCodigoHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabToken
            // 
            this.tabToken.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabToken.Controls.Add(this.panel2);
            this.tabToken.Controls.Add(this.panelTokenHeader);
            this.tabToken.Location = new System.Drawing.Point(4, 46);
            this.tabToken.Name = "tabToken";
            this.tabToken.Padding = new System.Windows.Forms.Padding(6);
            this.tabToken.Size = new System.Drawing.Size(1026, 642);
            this.tabToken.TabIndex = 1;
            this.tabToken.Text = "Lista de Tokens";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.rTxtTokens);
            this.panel2.Controls.Add(this.panelDividerTokens);
            this.panel2.Controls.Add(this.rTxtNumerosTokens);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(6, 48);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1014, 588);
            this.panel2.TabIndex = 1;
            // 
            // rTxtTokens
            // 
            this.rTxtTokens.BackColor = System.Drawing.Color.White;
            this.rTxtTokens.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtTokens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rTxtTokens.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtTokens.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rTxtTokens.Location = new System.Drawing.Point(53, 0);
            this.rTxtTokens.Name = "rTxtTokens";
            this.rTxtTokens.ReadOnly = true;
            this.rTxtTokens.Size = new System.Drawing.Size(961, 588);
            this.rTxtTokens.TabIndex = 2;
            this.rTxtTokens.Text = "";
            // 
            // panelDividerTokens
            // 
            this.panelDividerTokens.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelDividerTokens.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelDividerTokens.Location = new System.Drawing.Point(52, 0);
            this.panelDividerTokens.Name = "panelDividerTokens";
            this.panelDividerTokens.Size = new System.Drawing.Size(1, 588);
            this.panelDividerTokens.TabIndex = 1;
            // 
            // rTxtNumerosTokens
            // 
            this.rTxtNumerosTokens.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.rTxtNumerosTokens.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtNumerosTokens.Dock = System.Windows.Forms.DockStyle.Left;
            this.rTxtNumerosTokens.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.rTxtNumerosTokens.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.rTxtNumerosTokens.Location = new System.Drawing.Point(0, 0);
            this.rTxtNumerosTokens.Name = "rTxtNumerosTokens";
            this.rTxtNumerosTokens.ReadOnly = true;
            this.rTxtNumerosTokens.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.rTxtNumerosTokens.Size = new System.Drawing.Size(52, 588);
            this.rTxtNumerosTokens.TabIndex = 0;
            this.rTxtNumerosTokens.Text = "";
            // 
            // panelTokenHeader
            // 
            this.panelTokenHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelTokenHeader.Controls.Add(this.lblTokenHeaderTitle);
            this.panelTokenHeader.Controls.Add(this.btnGuardarArchivoTokens);
            this.panelTokenHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTokenHeader.Location = new System.Drawing.Point(6, 6);
            this.panelTokenHeader.Name = "panelTokenHeader";
            this.panelTokenHeader.Padding = new System.Windows.Forms.Padding(12, 4, 8, 4);
            this.panelTokenHeader.Size = new System.Drawing.Size(1014, 42);
            this.panelTokenHeader.TabIndex = 0;
            // 
            // lblTokenHeaderTitle
            // 
            this.lblTokenHeaderTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTokenHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTokenHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblTokenHeaderTitle.Location = new System.Drawing.Point(12, 4);
            this.lblTokenHeaderTitle.Name = "lblTokenHeaderTitle";
            this.lblTokenHeaderTitle.Size = new System.Drawing.Size(400, 34);
            this.lblTokenHeaderTitle.TabIndex = 0;
            this.lblTokenHeaderTitle.Text = "▸  Tokens extraídos por el analizador léxico";
            this.lblTokenHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnGuardarArchivoTokens
            // 
            this.btnGuardarArchivoTokens.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarArchivoTokens.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGuardarArchivoTokens.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardarArchivoTokens.BorderRadius = 6;
            this.btnGuardarArchivoTokens.BorderSize = 1;
            this.btnGuardarArchivoTokens.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarArchivoTokens.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnGuardarArchivoTokens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarArchivoTokens.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.btnGuardarArchivoTokens.ForeColor = System.Drawing.Color.White;
            this.btnGuardarArchivoTokens.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGuardarArchivoTokens.Location = new System.Drawing.Point(825, 4);
            this.btnGuardarArchivoTokens.Name = "btnGuardarArchivoTokens";
            this.btnGuardarArchivoTokens.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.btnGuardarArchivoTokens.Size = new System.Drawing.Size(180, 34);
            this.btnGuardarArchivoTokens.TabIndex = 1;
            this.btnGuardarArchivoTokens.Text = "Guardar Tokens (.ztk)";
            this.btnGuardarArchivoTokens.UseVisualStyleBackColor = true;
            this.btnGuardarArchivoTokens.Click += new System.EventHandler(this.btnGuardarArchivoTokens_Click);
            // 
            // tabError
            // 
            this.tabError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabError.Controls.Add(this.panelErrorCard);
            this.tabError.Controls.Add(this.panelErrorHeader);
            this.tabError.Location = new System.Drawing.Point(4, 46);
            this.tabError.Name = "tabError";
            this.tabError.Padding = new System.Windows.Forms.Padding(6);
            this.tabError.Size = new System.Drawing.Size(1026, 642);
            this.tabError.TabIndex = 2;
            this.tabError.Text = "Lista de Errores";
            // 
            // panelErrorCard
            // 
            this.panelErrorCard.BackColor = System.Drawing.Color.White;
            this.panelErrorCard.Controls.Add(this.rTxtErrores);
            this.panelErrorCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelErrorCard.Location = new System.Drawing.Point(6, 40);
            this.panelErrorCard.Name = "panelErrorCard";
            this.panelErrorCard.Padding = new System.Windows.Forms.Padding(8);
            this.panelErrorCard.Size = new System.Drawing.Size(1014, 596);
            this.panelErrorCard.TabIndex = 1;
            // 
            // rTxtErrores
            // 
            this.rTxtErrores.BackColor = System.Drawing.Color.White;
            this.rTxtErrores.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rTxtErrores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rTxtErrores.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rTxtErrores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rTxtErrores.Location = new System.Drawing.Point(8, 8);
            this.rTxtErrores.Name = "rTxtErrores";
            this.rTxtErrores.ReadOnly = true;
            this.rTxtErrores.Size = new System.Drawing.Size(998, 580);
            this.rTxtErrores.TabIndex = 0;
            this.rTxtErrores.Text = "";
            // 
            // panelErrorHeader
            // 
            this.panelErrorHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelErrorHeader.Controls.Add(this.lblErrorHeaderTitle);
            this.panelErrorHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelErrorHeader.Location = new System.Drawing.Point(6, 6);
            this.panelErrorHeader.Name = "panelErrorHeader";
            this.panelErrorHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelErrorHeader.Size = new System.Drawing.Size(1014, 34);
            this.panelErrorHeader.TabIndex = 0;
            // 
            // lblErrorHeaderTitle
            // 
            this.lblErrorHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblErrorHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblErrorHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblErrorHeaderTitle.Location = new System.Drawing.Point(12, 0);
            this.lblErrorHeaderTitle.Name = "lblErrorHeaderTitle";
            this.lblErrorHeaderTitle.Size = new System.Drawing.Size(990, 34);
            this.lblErrorHeaderTitle.TabIndex = 0;
            this.lblErrorHeaderTitle.Text = "▸  Consola de Diagnóstico (Léxico, Sintáctico y Semántico)";
            this.lblErrorHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabTablaSimbolos
            // 
            this.tabTablaSimbolos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabTablaSimbolos.Controls.Add(this.panelSimbolosCard);
            this.tabTablaSimbolos.Controls.Add(this.panelSimbolosHeader);
            this.tabTablaSimbolos.Location = new System.Drawing.Point(4, 46);
            this.tabTablaSimbolos.Name = "tabTablaSimbolos";
            this.tabTablaSimbolos.Padding = new System.Windows.Forms.Padding(6);
            this.tabTablaSimbolos.Size = new System.Drawing.Size(1026, 642);
            this.tabTablaSimbolos.TabIndex = 3;
            this.tabTablaSimbolos.Text = "Tabla de Símbolos";
            // 
            // panelSimbolosCard
            // 
            this.panelSimbolosCard.BackColor = System.Drawing.Color.White;
            this.panelSimbolosCard.Controls.Add(this.dtgTablaSimbolos);
            this.panelSimbolosCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSimbolosCard.Location = new System.Drawing.Point(6, 40);
            this.panelSimbolosCard.Name = "panelSimbolosCard";
            this.panelSimbolosCard.Size = new System.Drawing.Size(1014, 596);
            this.panelSimbolosCard.TabIndex = 1;
            // 
            // dtgTablaSimbolos
            // 
            this.dtgTablaSimbolos.AllowUserToAddRows = false;
            this.dtgTablaSimbolos.AllowUserToDeleteRows = false;
            this.dtgTablaSimbolos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgTablaSimbolos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dtgTablaSimbolos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dtgTablaSimbolos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dtgTablaSimbolos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dtgTablaSimbolos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dtgTablaSimbolos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgTablaSimbolos.EnableHeadersVisualStyles = false;
            this.dtgTablaSimbolos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dtgTablaSimbolos.Location = new System.Drawing.Point(0, 0);
            this.dtgTablaSimbolos.Name = "dtgTablaSimbolos";
            this.dtgTablaSimbolos.ReadOnly = true;
            this.dtgTablaSimbolos.RowHeadersVisible = false;
            this.dtgTablaSimbolos.RowTemplate.Height = 32;
            this.dtgTablaSimbolos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgTablaSimbolos.Size = new System.Drawing.Size(1014, 596);
            this.dtgTablaSimbolos.TabIndex = 0;
            // 
            // panelSimbolosHeader
            // 
            this.panelSimbolosHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelSimbolosHeader.Controls.Add(this.lblSimbolosHeaderTitle);
            this.panelSimbolosHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSimbolosHeader.Location = new System.Drawing.Point(6, 6);
            this.panelSimbolosHeader.Name = "panelSimbolosHeader";
            this.panelSimbolosHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelSimbolosHeader.Size = new System.Drawing.Size(1014, 34);
            this.panelSimbolosHeader.TabIndex = 0;
            // 
            // lblSimbolosHeaderTitle
            // 
            this.lblSimbolosHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSimbolosHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSimbolosHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblSimbolosHeaderTitle.Location = new System.Drawing.Point(12, 0);
            this.lblSimbolosHeaderTitle.Name = "lblSimbolosHeaderTitle";
            this.lblSimbolosHeaderTitle.Size = new System.Drawing.Size(990, 34);
            this.lblSimbolosHeaderTitle.TabIndex = 0;
            this.lblSimbolosHeaderTitle.Text = "▸  Tabla de Símbolos en Memoria (Ámbitos, Tipos, Direcciones y Valores)";
            this.lblSimbolosHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabCodigoIntermedio
            // 
            this.tabCodigoIntermedio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabCodigoIntermedio.Controls.Add(this.panelIntermedioCard);
            this.tabCodigoIntermedio.Controls.Add(this.panelIntermedioHeader);
            this.tabCodigoIntermedio.Location = new System.Drawing.Point(4, 46);
            this.tabCodigoIntermedio.Name = "tabCodigoIntermedio";
            this.tabCodigoIntermedio.Padding = new System.Windows.Forms.Padding(6);
            this.tabCodigoIntermedio.Size = new System.Drawing.Size(1026, 642);
            this.tabCodigoIntermedio.TabIndex = 4;
            this.tabCodigoIntermedio.Text = "Código Intermedio";
            // 
            // panelIntermedioCard
            // 
            this.panelIntermedioCard.BackColor = System.Drawing.Color.White;
            this.panelIntermedioCard.Controls.Add(this.rtCodigoIntermedio);
            this.panelIntermedioCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIntermedioCard.Location = new System.Drawing.Point(6, 40);
            this.panelIntermedioCard.Name = "panelIntermedioCard";
            this.panelIntermedioCard.Padding = new System.Windows.Forms.Padding(8);
            this.panelIntermedioCard.Size = new System.Drawing.Size(1014, 596);
            this.panelIntermedioCard.TabIndex = 1;
            // 
            // rtCodigoIntermedio
            // 
            this.rtCodigoIntermedio.BackColor = System.Drawing.Color.White;
            this.rtCodigoIntermedio.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtCodigoIntermedio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtCodigoIntermedio.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtCodigoIntermedio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.rtCodigoIntermedio.Location = new System.Drawing.Point(8, 8);
            this.rtCodigoIntermedio.Name = "rtCodigoIntermedio";
            this.rtCodigoIntermedio.ReadOnly = true;
            this.rtCodigoIntermedio.Size = new System.Drawing.Size(998, 580);
            this.rtCodigoIntermedio.TabIndex = 0;
            this.rtCodigoIntermedio.Text = "";
            // 
            // panelIntermedioHeader
            // 
            this.panelIntermedioHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelIntermedioHeader.Controls.Add(this.lblIntermedioHeaderTitle);
            this.panelIntermedioHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelIntermedioHeader.Location = new System.Drawing.Point(6, 6);
            this.panelIntermedioHeader.Name = "panelIntermedioHeader";
            this.panelIntermedioHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.panelIntermedioHeader.Size = new System.Drawing.Size(1014, 34);
            this.panelIntermedioHeader.TabIndex = 0;
            // 
            // lblIntermedioHeaderTitle
            // 
            this.lblIntermedioHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIntermedioHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblIntermedioHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblIntermedioHeaderTitle.Location = new System.Drawing.Point(12, 0);
            this.lblIntermedioHeaderTitle.Name = "lblIntermedioHeaderTitle";
            this.lblIntermedioHeaderTitle.Size = new System.Drawing.Size(990, 34);
            this.lblIntermedioHeaderTitle.TabIndex = 0;
            this.lblIntermedioHeaderTitle.Text = "▸  Instrucciones de Código Intermedio Generadas (Máquina de Pila P-Code)";
            this.lblIntermedioHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabTriplosCuadruplos
            // 
            this.tabTriplosCuadruplos.Controls.Add(this.label4);
            this.tabTriplosCuadruplos.Controls.Add(this.label3);
            this.tabTriplosCuadruplos.Controls.Add(this.dtgCuadruplos);
            this.tabTriplosCuadruplos.Controls.Add(this.dtgTriplos);
            this.tabTriplosCuadruplos.Location = new System.Drawing.Point(4, 46);
            this.tabTriplosCuadruplos.Name = "tabTriplosCuadruplos";
            this.tabTriplosCuadruplos.Padding = new System.Windows.Forms.Padding(3);
            this.tabTriplosCuadruplos.Size = new System.Drawing.Size(1026, 642);
            this.tabTriplosCuadruplos.TabIndex = 5;
            this.tabTriplosCuadruplos.Text = "Triplos y Cuadruplos";
            this.tabTriplosCuadruplos.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 483);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Cuadruplos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Triplos";
            // 
            // dtgCuadruplos
            // 
            this.dtgCuadruplos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgCuadruplos.Location = new System.Drawing.Point(122, 343);
            this.dtgCuadruplos.Name = "dtgCuadruplos";
            this.dtgCuadruplos.Size = new System.Drawing.Size(886, 293);
            this.dtgCuadruplos.TabIndex = 1;
            // 
            // dtgTriplos
            // 
            this.dtgTriplos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgTriplos.Location = new System.Drawing.Point(122, 19);
            this.dtgTriplos.Name = "dtgTriplos";
            this.dtgTriplos.Size = new System.Drawing.Size(886, 293);
            this.dtgTriplos.TabIndex = 0;
            // 
            // tabNotacionesCodigoTAC
            // 
            this.tabNotacionesCodigoTAC.Controls.Add(this.label8);
            this.tabNotacionesCodigoTAC.Controls.Add(this.label7);
            this.tabNotacionesCodigoTAC.Controls.Add(this.label6);
            this.tabNotacionesCodigoTAC.Controls.Add(this.label5);
            this.tabNotacionesCodigoTAC.Controls.Add(this.rtCodigoTAC);
            this.tabNotacionesCodigoTAC.Controls.Add(this.rtNotacionPostfija);
            this.tabNotacionesCodigoTAC.Controls.Add(this.rtNotacionInfija);
            this.tabNotacionesCodigoTAC.Controls.Add(this.rtNotacionPrefija);
            this.tabNotacionesCodigoTAC.Location = new System.Drawing.Point(4, 46);
            this.tabNotacionesCodigoTAC.Name = "tabNotacionesCodigoTAC";
            this.tabNotacionesCodigoTAC.Size = new System.Drawing.Size(1026, 642);
            this.tabNotacionesCodigoTAC.TabIndex = 6;
            this.tabNotacionesCodigoTAC.Text = "Notaciones y Codigo TAC";
            this.tabNotacionesCodigoTAC.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(529, 343);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(170, 17);
            this.label8.TabIndex = 7;
            this.label8.Text = "Codigo de Tres Direcciones";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(22, 343);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Notacion Postfija";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(529, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Notacion Infija";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Notacion Prefija";
            // 
            // rtCodigoTAC
            // 
            this.rtCodigoTAC.Location = new System.Drawing.Point(532, 363);
            this.rtCodigoTAC.Name = "rtCodigoTAC";
            this.rtCodigoTAC.ReadOnly = true;
            this.rtCodigoTAC.Size = new System.Drawing.Size(467, 258);
            this.rtCodigoTAC.TabIndex = 3;
            this.rtCodigoTAC.Text = "";
            // 
            // rtNotacionPostfija
            // 
            this.rtNotacionPostfija.Location = new System.Drawing.Point(25, 363);
            this.rtNotacionPostfija.Name = "rtNotacionPostfija";
            this.rtNotacionPostfija.ReadOnly = true;
            this.rtNotacionPostfija.Size = new System.Drawing.Size(467, 258);
            this.rtNotacionPostfija.TabIndex = 2;
            this.rtNotacionPostfija.Text = "";
            // 
            // rtNotacionInfija
            // 
            this.rtNotacionInfija.Location = new System.Drawing.Point(532, 39);
            this.rtNotacionInfija.Name = "rtNotacionInfija";
            this.rtNotacionInfija.ReadOnly = true;
            this.rtNotacionInfija.Size = new System.Drawing.Size(467, 258);
            this.rtNotacionInfija.TabIndex = 1;
            this.rtNotacionInfija.Text = "";
            // 
            // rtNotacionPrefija
            // 
            this.rtNotacionPrefija.Location = new System.Drawing.Point(25, 39);
            this.rtNotacionPrefija.Name = "rtNotacionPrefija";
            this.rtNotacionPrefija.ReadOnly = true;
            this.rtNotacionPrefija.Size = new System.Drawing.Size(467, 258);
            this.rtNotacionPrefija.TabIndex = 0;
            this.rtNotacionPrefija.Text = "";
            // 
            // tabOptimizacion
            // 
            this.tabOptimizacion.Controls.Add(this.tabTecnicasOptimizacion);
            this.tabOptimizacion.Location = new System.Drawing.Point(4, 46);
            this.tabOptimizacion.Name = "tabOptimizacion";
            this.tabOptimizacion.Padding = new System.Windows.Forms.Padding(3);
            this.tabOptimizacion.Size = new System.Drawing.Size(1026, 642);
            this.tabOptimizacion.TabIndex = 7;
            this.tabOptimizacion.Text = "Optimizacion";
            this.tabOptimizacion.UseVisualStyleBackColor = true;
            // 
            // tabTecnicasOptimizacion
            // 
            this.tabTecnicasOptimizacion.Controls.Add(this.tabCostos);
            this.tabTecnicasOptimizacion.Controls.Add(this.tabOptLocal);
            this.tabTecnicasOptimizacion.Controls.Add(this.tabOptCiclos);
            this.tabTecnicasOptimizacion.Controls.Add(this.tabOptGlobal);
            this.tabTecnicasOptimizacion.Controls.Add(this.tabOptMirilla);
            this.tabTecnicasOptimizacion.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabTecnicasOptimizacion.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.tabTecnicasOptimizacion.ItemSize = new System.Drawing.Size(185, 44);
            this.tabTecnicasOptimizacion.Location = new System.Drawing.Point(4, 6);
            this.tabTecnicasOptimizacion.Name = "tabTecnicasOptimizacion";
            this.tabTecnicasOptimizacion.SelectedIndex = 0;
            this.tabTecnicasOptimizacion.Size = new System.Drawing.Size(1016, 630);
            this.tabTecnicasOptimizacion.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabTecnicasOptimizacion.TabIndex = 0;
            // 
            // tabCostos
            // 
            this.tabCostos.Controls.Add(this.dtgCostosOptimizacion);
            this.tabCostos.Location = new System.Drawing.Point(4, 48);
            this.tabCostos.Name = "tabCostos";
            this.tabCostos.Padding = new System.Windows.Forms.Padding(3);
            this.tabCostos.Size = new System.Drawing.Size(1008, 578);
            this.tabCostos.TabIndex = 0;
            this.tabCostos.Text = "Costos";
            this.tabCostos.UseVisualStyleBackColor = true;
            // 
            // dtgCostosOptimizacion
            // 
            this.dtgCostosOptimizacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgCostosOptimizacion.Location = new System.Drawing.Point(6, 3);
            this.dtgCostosOptimizacion.Name = "dtgCostosOptimizacion";
            this.dtgCostosOptimizacion.Size = new System.Drawing.Size(996, 569);
            this.dtgCostosOptimizacion.TabIndex = 0;
            // 
            // tabOptLocal
            // 
            this.tabOptLocal.Controls.Add(this.rtBitLocal);
            this.tabOptLocal.Controls.Add(this.rtOptLocal);
            this.tabOptLocal.Location = new System.Drawing.Point(4, 48);
            this.tabOptLocal.Name = "tabOptLocal";
            this.tabOptLocal.Padding = new System.Windows.Forms.Padding(3);
            this.tabOptLocal.Size = new System.Drawing.Size(1008, 578);
            this.tabOptLocal.TabIndex = 1;
            this.tabOptLocal.Text = "Local";
            this.tabOptLocal.UseVisualStyleBackColor = true;
            // 
            // rtBitLocal
            // 
            this.rtBitLocal.Location = new System.Drawing.Point(484, 6);
            this.rtBitLocal.Name = "rtBitLocal";
            this.rtBitLocal.Size = new System.Drawing.Size(513, 572);
            this.rtBitLocal.TabIndex = 1;
            this.rtBitLocal.Text = "";
            // 
            // rtOptLocal
            // 
            this.rtOptLocal.Location = new System.Drawing.Point(3, 3);
            this.rtOptLocal.Name = "rtOptLocal";
            this.rtOptLocal.Size = new System.Drawing.Size(475, 572);
            this.rtOptLocal.TabIndex = 0;
            this.rtOptLocal.Text = "";
            // 
            // tabOptCiclos
            // 
            this.tabOptCiclos.Controls.Add(this.rtBitCiclos);
            this.tabOptCiclos.Controls.Add(this.rtOptCiclos);
            this.tabOptCiclos.Location = new System.Drawing.Point(4, 48);
            this.tabOptCiclos.Name = "tabOptCiclos";
            this.tabOptCiclos.Size = new System.Drawing.Size(1008, 578);
            this.tabOptCiclos.TabIndex = 2;
            this.tabOptCiclos.Text = "Ciclos";
            this.tabOptCiclos.UseVisualStyleBackColor = true;
            // 
            // rtBitCiclos
            // 
            this.rtBitCiclos.Location = new System.Drawing.Point(500, 3);
            this.rtBitCiclos.Name = "rtBitCiclos";
            this.rtBitCiclos.Size = new System.Drawing.Size(505, 572);
            this.rtBitCiclos.TabIndex = 1;
            this.rtBitCiclos.Text = "";
            // 
            // rtOptCiclos
            // 
            this.rtOptCiclos.Location = new System.Drawing.Point(3, 3);
            this.rtOptCiclos.Name = "rtOptCiclos";
            this.rtOptCiclos.Size = new System.Drawing.Size(477, 572);
            this.rtOptCiclos.TabIndex = 0;
            this.rtOptCiclos.Text = "";
            // 
            // tabOptGlobal
            // 
            this.tabOptGlobal.Controls.Add(this.rtBitGlobal);
            this.tabOptGlobal.Controls.Add(this.rtOptGlobal);
            this.tabOptGlobal.Location = new System.Drawing.Point(4, 48);
            this.tabOptGlobal.Name = "tabOptGlobal";
            this.tabOptGlobal.Size = new System.Drawing.Size(1008, 578);
            this.tabOptGlobal.TabIndex = 3;
            this.tabOptGlobal.Text = "Global";
            this.tabOptGlobal.UseVisualStyleBackColor = true;
            // 
            // rtBitGlobal
            // 
            this.rtBitGlobal.Location = new System.Drawing.Point(498, 3);
            this.rtBitGlobal.Name = "rtBitGlobal";
            this.rtBitGlobal.Size = new System.Drawing.Size(507, 572);
            this.rtBitGlobal.TabIndex = 3;
            this.rtBitGlobal.Text = "";
            // 
            // rtOptGlobal
            // 
            this.rtOptGlobal.Location = new System.Drawing.Point(0, 3);
            this.rtOptGlobal.Name = "rtOptGlobal";
            this.rtOptGlobal.Size = new System.Drawing.Size(492, 572);
            this.rtOptGlobal.TabIndex = 2;
            this.rtOptGlobal.Text = "";
            // 
            // tabOptMirilla
            // 
            this.tabOptMirilla.Controls.Add(this.rtBitMirilla);
            this.tabOptMirilla.Controls.Add(this.rtOptMirilla);
            this.tabOptMirilla.Location = new System.Drawing.Point(4, 48);
            this.tabOptMirilla.Name = "tabOptMirilla";
            this.tabOptMirilla.Size = new System.Drawing.Size(1008, 578);
            this.tabOptMirilla.TabIndex = 4;
            this.tabOptMirilla.Text = "Mirilla";
            this.tabOptMirilla.UseVisualStyleBackColor = true;
            // 
            // rtBitMirilla
            // 
            this.rtBitMirilla.Location = new System.Drawing.Point(491, 3);
            this.rtBitMirilla.Name = "rtBitMirilla";
            this.rtBitMirilla.Size = new System.Drawing.Size(514, 572);
            this.rtBitMirilla.TabIndex = 3;
            this.rtBitMirilla.Text = "";
            // 
            // rtOptMirilla
            // 
            this.rtOptMirilla.Location = new System.Drawing.Point(3, 3);
            this.rtOptMirilla.Name = "rtOptMirilla";
            this.rtOptMirilla.Size = new System.Drawing.Size(482, 572);
            this.rtOptMirilla.TabIndex = 2;
            this.rtOptMirilla.Text = "";
            // 
            // tabCodigoFinal
            // 
            this.tabCodigoFinal.Controls.Add(this.btnAbrirConsola);
            this.tabCodigoFinal.Controls.Add(this.dtgRegistroVariables);
            this.tabCodigoFinal.Controls.Add(this.rtPilaLlamadas);
            this.tabCodigoFinal.Controls.Add(this.rtCodigoEnsamblador);
            this.tabCodigoFinal.Location = new System.Drawing.Point(4, 46);
            this.tabCodigoFinal.Name = "tabCodigoFinal";
            this.tabCodigoFinal.Padding = new System.Windows.Forms.Padding(3);
            this.tabCodigoFinal.Size = new System.Drawing.Size(1026, 642);
            this.tabCodigoFinal.TabIndex = 8;
            this.tabCodigoFinal.Text = "Codigo Final";
            this.tabCodigoFinal.UseVisualStyleBackColor = true;
            // 
            // rtCodigoEnsamblador
            // 
            this.rtCodigoEnsamblador.Location = new System.Drawing.Point(0, 2);
            this.rtCodigoEnsamblador.Name = "rtCodigoEnsamblador";
            this.rtCodigoEnsamblador.Size = new System.Drawing.Size(706, 634);
            this.rtCodigoEnsamblador.TabIndex = 0;
            this.rtCodigoEnsamblador.Text = "";
            // 
            // rtPilaLlamadas
            // 
            this.rtPilaLlamadas.Location = new System.Drawing.Point(712, 82);
            this.rtPilaLlamadas.Name = "rtPilaLlamadas";
            this.rtPilaLlamadas.Size = new System.Drawing.Size(308, 285);
            this.rtPilaLlamadas.TabIndex = 1;
            this.rtPilaLlamadas.Text = "";
            // 
            // dtgRegistroVariables
            // 
            this.dtgRegistroVariables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgRegistroVariables.Location = new System.Drawing.Point(712, 373);
            this.dtgRegistroVariables.Name = "dtgRegistroVariables";
            this.dtgRegistroVariables.Size = new System.Drawing.Size(308, 266);
            this.dtgRegistroVariables.TabIndex = 2;
            // 
            // btnAbrirConsola
            // 
            this.btnAbrirConsola.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAbrirConsola.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnAbrirConsola.BorderRadius = 8;
            this.btnAbrirConsola.BorderSize = 1;
            this.btnAbrirConsola.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirConsola.CustomBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAbrirConsola.FlatAppearance.BorderSize = 0;
            this.btnAbrirConsola.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirConsola.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnAbrirConsola.ForeColor = System.Drawing.Color.White;
            this.btnAbrirConsola.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAbrirConsola.Location = new System.Drawing.Point(722, 6);
            this.btnAbrirConsola.Name = "btnAbrirConsola";
            this.btnAbrirConsola.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAbrirConsola.Size = new System.Drawing.Size(295, 63);
            this.btnAbrirConsola.TabIndex = 3;
            this.btnAbrirConsola.Text = "Ejecutar Consola";
            this.btnAbrirConsola.UseVisualStyleBackColor = false;
            this.btnAbrirConsola.Click += new System.EventHandler(this.btnAbrirConsola_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1350, 800);
            this.Controls.Add(this.panelMainArea);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelBottomBar);
            this.Controls.Add(this.panelTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1150, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ZAP Studio — Compilador e Intérprete (Lenguaje ZAP)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTopBar.ResumeLayout(false);
            this.panelBrand.ResumeLayout(false);
            this.panelBrand.PerformLayout();
            this.panelTopActions.ResumeLayout(false);
            this.panelBottomBar.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebarContent.ResumeLayout(false);
            this.panelSidebarContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelMainArea.ResumeLayout(false);
            this.tabCompilador.ResumeLayout(false);
            this.tabCodigo.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panelCodigoHeader.ResumeLayout(false);
            this.tabToken.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panelTokenHeader.ResumeLayout(false);
            this.tabError.ResumeLayout(false);
            this.panelErrorCard.ResumeLayout(false);
            this.panelErrorHeader.ResumeLayout(false);
            this.tabTablaSimbolos.ResumeLayout(false);
            this.panelSimbolosCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgTablaSimbolos)).EndInit();
            this.panelSimbolosHeader.ResumeLayout(false);
            this.tabCodigoIntermedio.ResumeLayout(false);
            this.panelIntermedioCard.ResumeLayout(false);
            this.panelIntermedioHeader.ResumeLayout(false);
            this.tabTriplosCuadruplos.ResumeLayout(false);
            this.tabTriplosCuadruplos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgCuadruplos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgTriplos)).EndInit();
            this.tabNotacionesCodigoTAC.ResumeLayout(false);
            this.tabNotacionesCodigoTAC.PerformLayout();
            this.tabOptimizacion.ResumeLayout(false);
            this.tabTecnicasOptimizacion.ResumeLayout(false);
            this.tabCostos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgCostosOptimizacion)).EndInit();
            this.tabOptLocal.ResumeLayout(false);
            this.tabOptCiclos.ResumeLayout(false);
            this.tabOptGlobal.ResumeLayout(false);
            this.tabOptMirilla.ResumeLayout(false);
            this.tabCodigoFinal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgRegistroVariables)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // Contenedores estructurales
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.Panel panelBrand;
        private System.Windows.Forms.Label lblBrandIcon;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.FlowLayoutPanel panelTopActions;
        private AnalizadorLexico_LenguajeZAP.StatusBadge badgeDbStatus;

        private System.Windows.Forms.Panel panelBottomBar;
        private System.Windows.Forms.Label lblStatusLeft;
        private System.Windows.Forms.Label lblStatusRight;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelSidebarContent;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblVersionBadge;
        private System.Windows.Forms.Panel panelDivider1;
        private System.Windows.Forms.Label lblTeamTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelDivider2;
        private System.Windows.Forms.Label lblPipelineTitle;
        private System.Windows.Forms.Label lblPipelineContent;
        private System.Windows.Forms.Panel panelDivider3;
        private System.Windows.Forms.Label lblSchoolTitle;
        private System.Windows.Forms.Label lblSchoolContent;

        private System.Windows.Forms.Panel panelMainArea;
        private AnalizadorLexico_LenguajeZAP.ModernTabControl tabCompilador;

        // Pestaña Código
        private System.Windows.Forms.TabPage tabCodigo;
        private System.Windows.Forms.Panel panelCodigoHeader;
        private System.Windows.Forms.Label lblCodigoHeaderTitle;
        private System.Windows.Forms.Label lblCodigoHeaderTip;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox rTxtNumeros;
        private System.Windows.Forms.Panel panelDividerEditor;
        private System.Windows.Forms.RichTextBox rTxtCodigoFuente;
        private AnalizadorLexico_LenguajeZAP.ModernButton btnCargarPrograma;
        private AnalizadorLexico_LenguajeZAP.ModernButton btnEditarPrograma;
        private AnalizadorLexico_LenguajeZAP.ModernButton btnGuardarArchivo;
        private AnalizadorLexico_LenguajeZAP.ModernButton btnAnalizarCodigo;

        // Pestaña Tokens
        private System.Windows.Forms.TabPage tabToken;
        private System.Windows.Forms.Panel panelTokenHeader;
        private System.Windows.Forms.Label lblTokenHeaderTitle;
        private AnalizadorLexico_LenguajeZAP.ModernButton btnGuardarArchivoTokens;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RichTextBox rTxtNumerosTokens;
        private System.Windows.Forms.Panel panelDividerTokens;
        private System.Windows.Forms.RichTextBox rTxtTokens;

        // Pestaña Errores
        private System.Windows.Forms.TabPage tabError;
        private System.Windows.Forms.Panel panelErrorHeader;
        private System.Windows.Forms.Label lblErrorHeaderTitle;
        private System.Windows.Forms.Panel panelErrorCard;
        private System.Windows.Forms.RichTextBox rTxtErrores;

        // Pestaña Tabla de Símbolos
        private System.Windows.Forms.TabPage tabTablaSimbolos;
        private System.Windows.Forms.Panel panelSimbolosHeader;
        private System.Windows.Forms.Label lblSimbolosHeaderTitle;
        private System.Windows.Forms.Panel panelSimbolosCard;
        private System.Windows.Forms.DataGridView dtgTablaSimbolos;

        // Pestaña Código Intermedio
        private System.Windows.Forms.TabPage tabCodigoIntermedio;
        private System.Windows.Forms.Panel panelIntermedioHeader;
        private System.Windows.Forms.Label lblIntermedioHeaderTitle;
        private System.Windows.Forms.Panel panelIntermedioCard;
        private System.Windows.Forms.RichTextBox rtCodigoIntermedio;
        private System.Windows.Forms.TabPage tabTriplosCuadruplos;
        private System.Windows.Forms.DataGridView dtgCuadruplos;
        private System.Windows.Forms.DataGridView dtgTriplos;
        private System.Windows.Forms.TabPage tabNotacionesCodigoTAC;
        private System.Windows.Forms.RichTextBox rtCodigoTAC;
        private System.Windows.Forms.RichTextBox rtNotacionPostfija;
        private System.Windows.Forms.RichTextBox rtNotacionInfija;
        private System.Windows.Forms.RichTextBox rtNotacionPrefija;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabPage tabOptimizacion;
        private ModernTabControl tabTecnicasOptimizacion;
        private System.Windows.Forms.TabPage tabCostos;
        private System.Windows.Forms.TabPage tabOptLocal;
        private System.Windows.Forms.TabPage tabOptCiclos;
        private System.Windows.Forms.TabPage tabOptGlobal;
        private System.Windows.Forms.TabPage tabOptMirilla;
        private System.Windows.Forms.RichTextBox rtOptLocal;
        private System.Windows.Forms.RichTextBox rtOptCiclos;
        private System.Windows.Forms.RichTextBox rtOptGlobal;
        private System.Windows.Forms.RichTextBox rtOptMirilla;
        private System.Windows.Forms.DataGridView dtgCostosOptimizacion;
        private System.Windows.Forms.RichTextBox rtBitLocal;
        private System.Windows.Forms.RichTextBox rtBitCiclos;
        private System.Windows.Forms.RichTextBox rtBitGlobal;
        private System.Windows.Forms.RichTextBox rtBitMirilla;
        private System.Windows.Forms.TabPage tabCodigoFinal;
        private System.Windows.Forms.RichTextBox rtCodigoEnsamblador;
        private System.Windows.Forms.RichTextBox rtPilaLlamadas;
        private System.Windows.Forms.DataGridView dtgRegistroVariables;
        private ModernButton btnAbrirConsola;
    }
}
