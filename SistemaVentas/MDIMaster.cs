using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using CapaModelo;

namespace SistemaVentas
{
    public partial class MDIMaster : Form
    {
        public static int IdUsuario;
        public MDIMaster(int pIdUsuario = 0)
        {
            InitializeComponent();
            IdUsuario = pIdUsuario;
            //DEFINIMOS DISEÑO DEL FORMULARIO MDI
            this.IsMdiContainer = true;
            //this.MaximizeBox = false;
            //this.MinimizeBox = false;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(28, 28, 28);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (IdUsuario == 0)
            {
                this.Close();
            }

            Configuracion.oUsuario = CD_Usuario.ObtenerDetalleUsuario(IdUsuario);

            StatusStrip sttStrip = new StatusStrip();
            sttStrip.Dock = DockStyle.Top;
            sttStrip.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            sttStrip.BackColor = Color.FromArgb(45, 45, 48);
            sttStrip.ForeColor = Color.White;

            ToolStripStatusLabel tslblUsuario = new ToolStripStatusLabel(Properties.Resources.MDIMaster_UserLabel);
            ToolStripStatusLabel tslblData1 = new ToolStripStatusLabel(Configuracion.oUsuario.Nombres + " " + Configuracion.oUsuario.Apellidos);
            tslblUsuario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            tslblUsuario.Spring = true;
            tslblUsuario.TextAlign = ContentAlignment.MiddleRight;

            ToolStripStatusLabel tslblTipoUsuario = new ToolStripStatusLabel(Properties.Resources.MDIMaster_RoleLabel);
            ToolStripStatusLabel tslblData2 = new ToolStripStatusLabel(Configuracion.oUsuario.oRol.Descripcion);
            tslblTipoUsuario.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            ToolStripStatusLabel tslblTienda = new ToolStripStatusLabel(Properties.Resources.MDIMaster_StoreLabel);
            ToolStripStatusLabel tslblData3 = new ToolStripStatusLabel(Configuracion.oUsuario.oTienda.Nombre);
            tslblTienda.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            sttStrip.Items.AddRange(new ToolStripItem[] { tslblUsuario, tslblData1, tslblTipoUsuario, tslblData2, tslblTienda, tslblData3 });
            Controls.Add(sttStrip);

            MenuStrip MnuStrip = new MenuStrip();
            MnuStrip.BackColor = Color.FromArgb(45, 45, 48);
            MnuStrip.ForeColor = Color.White;
            MnuStrip.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            MnuStrip.Renderer = new MenuRenderer();

            foreach (CapaModelo.Menu oMenu in Configuracion.oUsuario.oListaMenu)
            {
                ToolStripMenuItem MnuStripItem = new ToolStripMenuItem(oMenu.Nombre);
                string pathImage1 = Path.GetFullPath(Path.Combine(Application.StartupPath, @"../../") + @"\Iconos\" + oMenu.Icono);
                if (File.Exists(pathImage1))
                {
                    MnuStripItem.Image = new Bitmap(pathImage1);
                }

                if (oMenu.oSubMenu != null)
                {
                    foreach (SubMenu oSubMenu in oMenu.oSubMenu.Where(x => x.Activo == true))
                    {
                        ToolStripMenuItem SubMenuStringItem = new ToolStripMenuItem(oSubMenu.Nombre, null, ToolStripMenuItem_Click, oSubMenu.NombreFormulario);
                        SubMenuStringItem.Font = new System.Drawing.Font("Segoe UI", 12F);
                        string pathImage2 = Path.GetFullPath(Path.Combine(Application.StartupPath, @"../../") + @"\Iconos\icon_item.png");
                        if (File.Exists(pathImage2))
                        {
                            SubMenuStringItem.Image = new Bitmap(pathImage2);
                        }
                        MnuStripItem.DropDownItems.Add(SubMenuStringItem);
                    }
                }
                MnuStrip.Items.Add(MnuStripItem);
            }

            ToolStripMenuItem MnuStripItemExit = new ToolStripMenuItem(Properties.Resources.MDIMaster_ExitButton, null, ToolStripMenuItemSalir_Click, "");
            string pathImage3 = Path.GetFullPath(Path.Combine(Application.StartupPath, @"../../") + @"\Iconos\icon_exit.png");
            if (File.Exists(pathImage3))
            {
                MnuStripItemExit.Image = new Bitmap(pathImage3);
            }
            MnuStrip.Items.Add(MnuStripItemExit);

            this.MainMenuStrip = MnuStrip;
            Controls.Add(MnuStrip);
        }

        public static Bitmap ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        private void ToolStripMenuItemSalir_Click(object sender, System.EventArgs e)
        {
            if (MessageBox.Show(Properties.Resources.MDIMaster_LogoutConfirmation_Message, Properties.Resources.MDIMaster_LogoutConfirmation_Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void ToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ToolStripMenuItem oMenuSelect = (ToolStripMenuItem)sender;

            if (oMenuSelect.Name != "")
            {
                Assembly asm = Assembly.GetEntryAssembly();

                Type formtype = asm.GetType(string.Format("{0}.{1}", asm.GetName().Name, oMenuSelect.Name));

                if (formtype == null)
                {
                    MessageBox.Show(Properties.Resources.MDIMaster_FormNotFound_Message, Properties.Resources.MDIMaster_FormNotFound_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    Form formulario = (Form)Activator.CreateInstance(formtype);
                    MostrarFormulario(formulario, this);

                    formulario.WindowState = FormWindowState.Normal;
                    formulario.StartPosition = FormStartPosition.CenterScreen;
                    formulario.Activate();
                }
            }
        }

        public void MostrarFormulario(Form frmhijo, Form frmpapa)
        {
            Form FormularioEncontrado = new Form();
            bool cargado = false;
            foreach (Form Formulario in frmpapa.MdiChildren)
            {
                if (Formulario.Name == frmhijo.Name)
                {
                    FormularioEncontrado = Formulario;
                    cargado = true;
                    break;
                }
            }
            
            if (!cargado)
            {
                frmhijo.MdiParent = frmpapa;
                frmhijo.Show();
            }
            else
            {
                FormularioEncontrado.WindowState = FormWindowState.Normal;
                FormularioEncontrado.Activate();
            }
           
        }
    }

    public class MenuRenderer : ToolStripProfessionalRenderer
    {
        public MenuRenderer() : base(new MyColors()) { }
    }

    public class MyColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected
        {
            get { return Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemSelectedGradientBegin
        {
            get { return Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemSelectedGradientEnd
        {
            get { return Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemPressedGradientBegin
        {
            get { return Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemPressedGradientEnd
        {
            get { return Color.FromArgb(0, 122, 204); }
        }
        public override Color ToolStripDropDownBackground
        {
            get { return Color.FromArgb(45, 45, 48); }
        }
        public override Color ImageMarginGradientBegin
        {
            get { return Color.FromArgb(45, 45, 48); }
        }
        public override Color ImageMarginGradientMiddle
        {
            get { return Color.FromArgb(45, 45, 48); }
        }
        public override Color ImageMarginGradientEnd
        {
            get { return Color.FromArgb(45, 45, 48); }
        }
    }
}
