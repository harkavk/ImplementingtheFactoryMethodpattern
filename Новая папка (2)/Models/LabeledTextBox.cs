namespace LabeledTextBoxDecoratorApp.Models
{
    public abstract class LabeledTextBox
    {
        public string Заголовок { get; protected set; }
        public string Текст { get; protected set; }

        protected LabeledTextBox(string заголовок, string текст)
        {
            Заголовок = заголовок;
            Текст = текст;
        }

        public abstract string Відобразити();
    }

    public class ПростеПолеВведення : LabeledTextBox
    {
        public ПростеПолеВведення(string заголовок, string текст)
            : base(заголовок, текст)
        {
        }

        public override string Відобразити()
        {
            return "Заголовок: " + Заголовок + System.Environment.NewLine
                 + "Введений текст: " + Текст;
        }
    }
}
