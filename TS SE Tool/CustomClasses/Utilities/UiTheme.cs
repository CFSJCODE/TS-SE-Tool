/*
   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
using System;
using System.Drawing;
using System.Windows.Forms;

namespace TS_SE_Tool.Utilities
{
    /// <summary>
    /// Tema visual moderno (claro) aplicado a todos os formulários.
    /// Troca a fonte antiga (Microsoft Sans Serif) por Segoe UI no mesmo tamanho,
    /// deixa botões planos com cantos de cor suave, colore menus e barras de status
    /// e uniformiza as grades de dados. Controles com cor própria (amostras de cor,
    /// botões de habilidade etc.) não são alterados.
    /// </summary>
    public static class UiTheme
    {
        // Paleta
        public static readonly Color Background      = Color.FromArgb(245, 247, 250);
        public static readonly Color Surface         = Color.White;
        public static readonly Color Border          = Color.FromArgb(203, 210, 217);
        public static readonly Color Text            = Color.FromArgb(31, 41, 51);
        public static readonly Color TextMuted       = Color.FromArgb(82, 96, 109);
        public static readonly Color Accent          = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover     = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentPressed   = Color.FromArgb(30, 64, 175);
        public static readonly Color HoverSoft       = Color.FromArgb(232, 240, 254);
        public static readonly Color PressedSoft     = Color.FromArgb(210, 227, 252);

        public const string FontFamilyName = "Segoe UI";
        private const string LegacyFontFamilyName = "Microsoft Sans Serif";

        // Botões de ação principal recebem a cor de destaque (só quando não têm imagem).
        private static readonly string[] PrimaryButtons =
        {
            "buttonMainLoadSave", "buttonMainWriteSave", "buttonOK", "buttonAccept", "buttonApply",
            "buttonSave", "buttonFreightMarketAddJob", "buttonExportImport", "m_cmd_OK"
        };

        private static bool fontAvailable = IsFontInstalled(FontFamilyName);

        /// <summary>Aplica o renderizador moderno a todos os menus e barras (chamar uma vez no início).</summary>
        public static void ApplyGlobal()
        {
            ToolStripManager.Renderer = new ToolStripProfessionalRenderer(new ModernColorTable())
            {
                RoundedEdges = false
            };
        }

        /// <summary>Aplica o tema ao formulário e a todos os controles filhos.</summary>
        public static void Apply(Form form)
        {
            if (form == null)
                return;

            form.SuspendLayout();

            try
            {
                if (IsDefaultBackColor(form.BackColor))
                    form.BackColor = Background;

                ApplyToChildren(form);
            }
            catch
            {
                // O tema é apenas visual: qualquer falha mantém o visual padrão do Windows.
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        private static void ApplyToChildren(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                ModernizeFont(c);

                if (c is Button)
                    StyleButton((Button)c);
                else if (c is DataGridView)
                    StyleGrid((DataGridView)c);
                else if (c is ToolStrip)
                    ((ToolStrip)c).Font = ModernFont(((ToolStrip)c).Font);
                else if (c is TabPage && IsDefaultBackColor(c.BackColor) && !((TabPage)c).UseVisualStyleBackColor)
                    c.BackColor = Background;

                if (c.HasChildren)
                    ApplyToChildren(c);
            }
        }

        private static void ModernizeFont(Control c)
        {
            // Contêineres com escala automática própria ficam com a fonte herdada:
            // trocar a fonte deles redimensionaria todo o conteúdo.
            if (!fontAvailable || c is ContainerControl)
                return;

            if (c.Font.Name == LegacyFontFamilyName)
                c.Font = ModernFont(c.Font);
        }

        private static Font ModernFont(Font f)
        {
            if (!fontAvailable || f.Name != LegacyFontFamilyName)
                return f;

            return new Font(FontFamilyName, f.SizeInPoints, f.Style, GraphicsUnit.Point, f.GdiCharSet);
        }

        private static void StyleButton(Button b)
        {
            // Botões com cor própria (amostras, indicadores) ficam como estão.
            if (b.FlatStyle != FlatStyle.Standard || !IsDefaultBackColor(b.BackColor))
                return;

            bool primary = Array.IndexOf(PrimaryButtons, b.Name) >= 0 && b.Image == null && b.BackgroundImage == null;

            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;

            if (primary)
            {
                b.FlatAppearance.MouseOverBackColor = AccentHover;
                b.FlatAppearance.MouseDownBackColor = AccentPressed;
                PaintPrimary(b);
                // Desabilitado, o botão de destaque volta ao estilo neutro para não ficar
                // com texto cinza sobre fundo azul.
                b.EnabledChanged += (sender, e) => PaintPrimary((Button)sender);
            }
            else
            {
                b.BackColor = Surface;
                b.ForeColor = Text;
                b.FlatAppearance.BorderColor = Border;
                b.FlatAppearance.MouseOverBackColor = HoverSoft;
                b.FlatAppearance.MouseDownBackColor = PressedSoft;
            }

            b.FlatAppearance.BorderSize = 1;
        }

        private static void PaintPrimary(Button b)
        {
            b.BackColor = b.Enabled ? Accent : Surface;
            b.ForeColor = b.Enabled ? Color.White : TextMuted;
            b.FlatAppearance.BorderColor = b.Enabled ? AccentHover : Border;
        }

        private static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.GridColor = Color.FromArgb(228, 231, 235);
            g.BorderStyle = BorderStyle.FixedSingle;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 246);
            g.DefaultCellStyle.SelectionBackColor = PressedSoft;
            g.DefaultCellStyle.SelectionForeColor = Text;
            g.ColumnHeadersDefaultCellStyle.Font = ModernFont(g.ColumnHeadersDefaultCellStyle.Font ?? g.Font);
        }

        private static bool IsDefaultBackColor(Color c)
        {
            return c == SystemColors.Control || c == Color.Empty;
        }

        private static bool IsFontInstalled(string name)
        {
            try
            {
                using (Font f = new Font(name, 9f))
                    return string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Cores dos menus, menus de contexto e barra de status.</summary>
        private class ModernColorTable : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => Surface;
            public override Color MenuStripGradientEnd => Surface;
            public override Color StatusStripGradientBegin => Surface;
            public override Color StatusStripGradientEnd => Surface;
            public override Color ToolStripDropDownBackground => Surface;
            public override Color ImageMarginGradientBegin => Surface;
            public override Color ImageMarginGradientMiddle => Surface;
            public override Color ImageMarginGradientEnd => Surface;
            public override Color MenuBorder => Border;
            public override Color MenuItemBorder => HoverSoft;
            public override Color MenuItemSelected => HoverSoft;
            public override Color MenuItemSelectedGradientBegin => HoverSoft;
            public override Color MenuItemSelectedGradientEnd => HoverSoft;
            public override Color MenuItemPressedGradientBegin => PressedSoft;
            public override Color MenuItemPressedGradientMiddle => PressedSoft;
            public override Color MenuItemPressedGradientEnd => PressedSoft;
            public override Color SeparatorDark => Border;
            public override Color SeparatorLight => Surface;
            public override Color ToolStripBorder => Border;
            public override Color ToolStripGradientBegin => Surface;
            public override Color ToolStripGradientMiddle => Surface;
            public override Color ToolStripGradientEnd => Surface;
            public override Color ButtonSelectedHighlight => HoverSoft;
            public override Color ButtonSelectedBorder => Border;
            public override Color ButtonPressedHighlight => PressedSoft;
            public override Color CheckBackground => PressedSoft;
            public override Color CheckSelectedBackground => PressedSoft;
            public override Color CheckPressedBackground => PressedSoft;
        }
    }
}
