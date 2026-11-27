
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LabeledTextBoxDecoratorApp.Models;
using Microsoft.Win32.SafeHandles;
using System.Text;

namespace LabeledTextBoxDecoratorApp
{
    public partial class Form1 : Form
    {
        private LabeledTextBox поточнеПоле;
        private bool консольВідкрита;

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();
        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleOutputCP(uint wCodePageID);

        [DllImport("kernel32.dll")]
        private static extern bool SetConsoleCP(uint wCodePageID);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern SafeFileHandle CreateFile(
        string fileName,
       uint desiredAccess,
       uint shareMode,
       IntPtr securityAttributes,
       uint creationDisposition,
       uint flagsAndAttributes,
       IntPtr templateFile
);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetConsoleWindow();

        public Form1()
        {
            InitializeComponent();
        }

        private bool СтворитиБазовеПоле()
        {
            string заголовок = txtHeading.Text.Trim();
            string текст = txtValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(заголовок))
            {
                MessageBox.Show(
                    "Введіть заголовок поля!",
                    "Перевірка даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtHeading.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(текст))
            {
                MessageBox.Show(
                    "Введіть текст у поле!",
                    "Перевірка даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtValue.Focus();
                return false;
            }

            поточнеПоле = new ПростеПолеВведення(заголовок, текст);

            txtOutput.Text = поточнеПоле.Відобразити();

            lblStatus.Text = "Поле введення успішно створено";

            return true;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (СтворитиБазовеПоле())
            {
                lblVisualHeading.Text = поточнеПоле.Заголовок;
                lblVisualValue.Text = поточнеПоле.Текст;

                MessageBox.Show(
                    "Поле введення успішно створено!",
                    "Результат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnConsole_Click(object sender, EventArgs e)
        {
            if (поточнеПоле == null)
            {
                MessageBox.Show("Спочатку створіть поле введення!");
                return;
            }

            try
            {
                if (GetConsoleWindow() == IntPtr.Zero)
                {
                    if (!AllocConsole())
                    {
                        MessageBox.Show(
                            "Не вдалося відкрити консоль. Код: " +
                            Marshal.GetLastWin32Error()
                        );
                        return;
                    }
                }

                if (!консольВідкрита)
                {
                    SafeFileHandle handle = CreateFile(
                        "CONOUT$",
                        0x40000000,
                        0x00000003,
                        IntPtr.Zero,
                        3,
                        0,
                        IntPtr.Zero
                    );

                    if (handle.IsInvalid)
                    {
                        MessageBox.Show(
                            "Помилка підключення до консолі. Код: " +
                            Marshal.GetLastWin32Error()
                        );

                        handle.Dispose();
                        return;
                    }

                    FileStream stream = new FileStream(
                        handle,
                        FileAccess.Write
                    );

                    StreamWriter writer = new StreamWriter(stream)
                    {
                        AutoFlush = true
                    };

                    Console.SetOut(writer);
                    Console.SetError(writer);

                    консольВідкрита = true;
                    SetConsoleOutputCP(65001);
                    SetConsoleCP(65001);

                    Console.OutputEncoding = Encoding.UTF8;
                    Console.InputEncoding = Encoding.UTF8;
                }

                Console.WriteLine();
                Console.WriteLine("====================================");
                Console.WriteLine("     ДЕКОРАТОР LabeledTextBox");
                Console.WriteLine("====================================");

                LabeledTextBox декоратор =
                    new ДекораторКонсолі(поточнеПоле);

                декоратор.Відобразити();

                Console.WriteLine();
                Console.WriteLine("Дані успішно відображено!");
                Console.WriteLine("====================================");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Помилка консолі",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnVisual_Click(object sender, EventArgs e)
        {
            if (поточнеПоле == null && !СтворитиБазовеПоле())
            {
                return;
            }

            LabeledTextBox декоратор =
                new ВізуальнийДекоратор(поточнеПоле);

            txtOutput.Text = декоратор.Відобразити();

            lblVisualHeading.Text = поточнеПоле.Заголовок;
            lblVisualValue.Text = поточнеПоле.Текст;

            lblStatus.Text =
                "Дані відображено у графічному інтерфейсі";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeading.Clear();
            txtValue.Clear();
            txtOutput.Clear();

            поточнеПоле = null;

            lblVisualHeading.Text =
                "Заголовок поля з'явиться тут";

            lblVisualValue.Text =
                "Введений текст з'явиться тут";

            lblStatus.Text =
                "Дані очищено. Створіть нове поле";
        }
    }
}
