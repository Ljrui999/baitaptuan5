using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
    
        private string currentFilePath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            cmbFonts.Items.Clear();
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily font in fonts.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

          
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizes)
            {
                cmbSizes.Items.Add(size);
            }

            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        
        private void TaoMoi_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentFilePath = "";
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

       
        private void MoTapTin_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt";

            if (open.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = open.FileName;
                try
                {
                    if (currentFilePath.EndsWith(".rtf"))
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);

                    MessageBox.Show("Mở file thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        
        private void LuuNoiDung_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Rich Text Format (*.rtf)|*.rtf";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = save.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu file thành công!");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Lưu thành công!");
            }
        }

       
        private void Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void DinhDang_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionColor = fontDlg.Color;
                richTextBox1.SelectionFont = fontDlg.Font;
            }
        }


        private void ChangeFontStyle_Click(FontStyle style)
        {
         
            Font currentFont = richTextBox1.SelectionFont;
            if (currentFont != null)
            {
                FontStyle newStyle;

              
                if (currentFont.Style.HasFlag(style))
                    newStyle = currentFont.Style & ~style; 
                else
                    newStyle = currentFont.Style | style;  

                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            ChangeFontStyle_Click(FontStyle.Bold);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            ChangeFontStyle_Click(FontStyle.Italic);
        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            ChangeFontStyle_Click(FontStyle.Underline);
        }

  
        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (richTextBox1.SelectionFont != null)
                {
                   
                    richTextBox1.SelectionFont = new Font(cmbFonts.Text, richTextBox1.SelectionFont.Size, richTextBox1.SelectionFont.Style);
                }
            }
            catch { }
        }

     
        private void cmbSizes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (richTextBox1.SelectionFont != null)
                {
                   
                    float newSize = float.Parse(cmbSizes.Text);
                    richTextBox1.SelectionFont = new Font(richTextBox1.SelectionFont.FontFamily, newSize, richTextBox1.SelectionFont.Style);
                }
            }
            catch { }
        }
    }
}