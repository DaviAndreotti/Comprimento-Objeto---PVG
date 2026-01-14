using System;
using System.Windows.Forms;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Drawing;
using System.IO;
using static System.Windows.Forms.DataFormats;
using Comprimento_Objeto___PVG;

namespace Comprimento_Objeto___PVG
{
    internal static class Program
    {
        public static PrivateFontCollection fontCollection = new PrivateFontCollection();
        public static Font FontePixeBoy;

        [STAThread]
        static void Main()
        {
            try
            {
                // Tentamos obter os dados da fonte a partir do recurso.
                byte[] fontData = null;

                // Caso o recurso retorne um byte[] diretamente:
                object res = Properties.Resources.pixeboy_font;
                if (res is byte[] b)
                {
                    fontData = b;
                }
                // Caso retorne um stream (algumas vezes Resources adiciona como UnmanagedMemoryStream)
                else if (res is UnmanagedMemoryStream ums)
                {
                    using (var ms = new MemoryStream())
                    {
                        ums.CopyTo(ms);
                        fontData = ms.ToArray();
                    }
                }
                // Caso seja outro tipo estranho, tentamos converter com ToString (não ideal)
                else if (res != null)
                {
                    // tenta extrair via ResourceManager (fallback)
                    var obj = Properties.Resources.ResourceManager.GetObject("pixeboy");
                    if (obj is byte[] bb) fontData = bb;
                }

                if (fontData == null || fontData.Length == 0)
                {
                    throw new Exception("Dados da fonte não foram carregados a partir de Properties.Resources.pixeboy. Verifique o Resources e o nome do recurso.");
                }

                // Carrega a fonte na memória
                IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);
                try
                {
                    Marshal.Copy(fontData, 0, fontPtr, fontData.Length);
                    fontCollection.AddMemoryFont(fontPtr, fontData.Length);
                }
                finally
                {
                    Marshal.FreeCoTaskMem(fontPtr);
                }

                // Verifica se a família foi carregada
                if (fontCollection.Families == null || fontCollection.Families.Length == 0)
                {
                    throw new Exception("A PrivateFontCollection não contém famílias após AddMemoryFont. A fonte pode estar inválida ou incompatível.");
                }

                // Cria a Font padrão (tamanho 18)
                FontePixeBoy = new Font(fontCollection.Families[0], 18f, FontStyle.Regular);
            }
            catch (Exception ex)
            {
                // Se algo falhar, mostra o erro e usa uma fonte padrão para não travar o app.
                MessageBox.Show("Erro ao carregar fonte pixeboy do Resources:\n\n" + ex.Message + "\n\nSerá usada a fonte de sistema como fallback.",
                                "Aviso - Fonte", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                FontePixeBoy = SystemFonts.DefaultFont; // fallback seguro
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FRM_Comprimento_Objeto());
        }
    }
}